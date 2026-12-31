using EmitMapper;
using Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon;
using Mc.Gift.Entity;
using Mc.Gift.Enum;
using Mc.Gift.MP.ContractModel.Base;
using Mc.Gift.MP.ContractModel.Gift.Model.Order;
using Mc.Gift.MP.ContractModel.Gift.Request;
using Mc.Gift.Repository;
using Mc.Mall.Code;
using MongoDB.Driver;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Gift.MP.Service.Gift
{
    public class GiftOrderService : BaseService
    {
        GiftOrderRepo giftOrderRepo;
        GiftOrderLogRepo giftOrderLogRepo;
        GiftInfoRepo giftInfoRepo;
        ExchangeStatisticsRepo exchangeStatisticsRepo;

        public GiftOrderService(GiftOrderRepo _giftOrderRepo, GiftOrderLogRepo _giftOrderLogRepo, GiftInfoRepo _giftInfoRepo, ExchangeStatisticsRepo _exchangeStatisticsRepo)
        {
            giftOrderRepo = _giftOrderRepo;
            giftOrderLogRepo = _giftOrderLogRepo;
            giftInfoRepo = _giftInfoRepo;
            exchangeStatisticsRepo = _exchangeStatisticsRepo;
        }


        /// <summary>
        /// 获取礼品列表
        /// </summary>
        /// <returns></returns>
        public async Task<BasePageResponse<GiftOrderModel>> GetOrderPageList(OrderPageListRequest request)
        {
            if (!request.EndTime.HasValue|| !request.StartTime.HasValue) {
                return new BasePageResponse<GiftOrderModel>()
                {
                    Code = 0,
                    Message = "兑换日期必须选择"
                };
            }
            if (request.EndTime.HasValue)
            {
                request.EndTime = request.EndTime.Value.AddDays(1);
            }
            if ( request.EndTime.Value > request.StartTime.Value.AddYears(1)){
                return new BasePageResponse<GiftOrderModel>()
                {
                    Code = 0,
                    Message = "兑换日期的开始时间和结束时间的时间差不能大于1年"
                };
            }
            var orderlist = await giftOrderRepo.GetList(request.MallID, request.GID, request.StartTime, request.EndTime, request.Keyword, request.OrderStatus, request.SendCouponStatus, request.ReduceFeeStatus,
                request.GiftType, request.SortBy, request.SortDirection, request.PageIndex, request.PageSize, payType: request.PayType, GiftCategoryID: request.GiftCategoryID, IsMPGift: request.IsMPGift,orderNo:request.OrderNo,cardNo:request.CardNo,mobile:request.Mobile,giftIds:request.GiftIds);
            return new BasePageResponse<GiftOrderModel>()
            {
                Data = ObjectMapperManager.DefaultInstance.GetMapper<List<GiftOrder>, List<GiftOrderModel>>().Map(orderlist.Item2),
                Count = orderlist.Item1
            };
        }

        /// <summary>
        /// 不分页获取礼品列表
        /// </summary>
        /// <returns></returns>
        public async Task<Tuple<long, List<GiftOrder>>> GetGiftOrderListNoPage(OrderPageListRequest request)
        {

            return await giftOrderRepo.GetListNoPage(request.MallID, request.GID, request.StartTime, request.EndTime, request.Keyword, request.OrderStatus, request.SendCouponStatus,
                       request.ReduceFeeStatus, request.GiftType, payType: request.PayType, GiftCategoryID: request.GiftCategoryID, IsMPGift: request.IsMPGift);
        }

        /// <summary>
        /// 根据id获取订单日志
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<BaseResponse<GiftOrderLogModel>> GetLogByOrderId(BaseIDRequest request)
        {
            var logs = await giftOrderLogRepo.GetListAsync(GiftOrderLogRepo.Filter.Where(e => e.OrderID == request.ID && e.MallID == request.MallID), sort: GiftOrderLogRepo.Sort.Ascending(e => e.ID));
            var order = await giftOrderRepo.GetAsync(request.ID);
            var result = new GiftOrderLogModel();
            result.Logs = ObjectMapperManager.DefaultInstance.GetMapper<List<GiftOrderLog>, List<GiftOrderLogItemModel>>().Map(logs);
            result.IsMpBackground = (order.ExchangeSource == ExchangeSource.MpBackground && order.OperatorId != null);
            return new BaseResponse<GiftOrderLogModel>()
            {
                Data = result,
            };
        }

        /// <summary>
        /// 确认发货
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<BaseResponse> ConfirmSend(ConfirmSendRequest request)
        {
            var order = await giftOrderRepo.GetAsync(request.ID, readPreference: ReadPreference.Primary);
            if (order == null || order.MallID != request.MallID)
            {
                return new BaseResponse()
                {
                    Code = 0,
                    Message = "无效订单"
                };
            }
            if (order.ExpressType != ExpressType.Express)
            {
                return new BaseResponse()
                {
                    Code = 0,
                    Message = "该订单为'自提'方式不支持快递!"
                };
            }
            // 更新发货状态
            order.ShipStatus = ShipStatus.Shipped;
            order.ExpressCompany = request.ExpressName;
            order.TrackingNumber = request.TrackingNumber;
            order.ExpressCode = request.ExpressCode;
            order.ExpressTime = DateTime.Now;
            var flag = await giftOrderRepo.UpdateExpressInfo(order);
            // 记录日志
            var orderLog = new GiftOrderLog
            {
                CreateTime = DateTime.Now,
                GiftID = order.GiftID,
                MallID = order.MallID,
                Mobile = order.Mobile,
                OrderID = order.ID,
                OrderNo = order.OrderNo,
                Status = GiftOrderLogStatus.SendOut,
                UID = order.UID,
                UserName = order.UserName,
                OperationDesc = $"已发货,快递单号：{request.TrackingNumber}({request.ExpressName})"
            };
            await giftOrderLogRepo.InsertAsync(orderLog);
            return new BaseResponse();
        }

        /// <summary>
        /// 修改订单(超时处理,已退积分，已发券，补发券)
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<BaseResponse> UpdateGiftOrder(UpdateGiftOrderRequest request)
        {
            var order = await giftOrderRepo.GetAsync(request.ID, readPreference: ReadPreference.Primary);
            if (order == null || order.MallID != request.MallID)
            {
                return new BaseResponse()
                {
                    Code = 0,
                    Message = "当前操作的礼品订单不存在!"
                };
            }
            if (order.Status == OrderStatus.Success && order.SendCouponStatus == SendCouponStatus.SentCoupon)
            {
                return new BaseResponse()
                {
                    Code = 0,
                    Message = "当前操作的礼品订单已发券!"
                };
            }
            // 订单log
            var log = new GiftOrderLog
            {
                MallID = order.MallID,
                GiftID = order.GiftID,
                Mobile = order.Mobile,
                OrderID = order.ID,
                OrderNo = order.OrderNo,
                UID = CurrentUser.UserId,
                UserName = CurrentUser.UserName,
                CreateTime = DateTime.Now,
            };
            int optype = request.OpType;
            int opval = request.OpVal;
            if (optype == 1)
            {
                order.ReduceFeeStatus = (opval == 0 ? ReduceFeeStatus.UnReduce : ReduceFeeStatus.Returned);
                log.Status = (opval == 0 ? GiftOrderLogStatus.ReduceFail : GiftOrderLogStatus.ReturnFeeSuccess);
                log.OperationDesc = $"CMS后台-订单扣积分状态从“超时”修改成“{order.ReduceFeeStatus.GetDesc()}”";
            }
            else if (optype == 2)
            {
                if (opval == 0)//已发券
                {
                    log.Status = GiftOrderLogStatus.SendCouponSuccess;
                    log.OperationDesc = $"CMS后台-发券状态从“{order.SendCouponStatus.GetDesc()}”修改成“已发券”";
                    order.SendCouponStatus = SendCouponStatus.SentCoupon;
                    order.Status = OrderStatus.Success;
                }
                else
                {

                    log.Status = GiftOrderLogStatus.SendCouponFail;
                    log.OperationDesc = $"CMS后台-扣积分状态为“已退还”,释放礼品库存{order.RealCount}";
                    order.ReduceFeeStatus = ReduceFeeStatus.Returned;
                    order.SendCouponStatus = SendCouponStatus.UnSendCoupon;
                    order.Status = OrderStatus.Failed;
                    await DiscounRreturn(order);
                    // 已扣积分未发券，此处还原库存，还原限购信息
                    await UpdateStockAndStatics(order);
                }
            }
            else if (optype == 3)
            {
                order.ReduceFeeStatus = ReduceFeeStatus.Returned;
                order.SendCouponStatus = SendCouponStatus.UnSendCoupon;
                order.Status = OrderStatus.Failed;

                log.Status = GiftOrderLogStatus.SendCouponFail;
                log.OperationDesc = $"CMS后台-订单由“已扣积分未发券”修改为“已退还积分”";
            }
            else
            {
                // 补发券
                await ReissuedCoupon(order, log);
                if (order.SendCouponStatus == SendCouponStatus.UnSendCoupon)// 发券失败
                {
                    // 添加日志
                    await giftOrderLogRepo.InsertAsync(log);
                    // 更新Order
                    order = await UpdateOrderStatus(order);
                    return new BaseResponse()
                    {
                        Code = 0,
                        Message = log.OperationDesc
                    };
                }
            }
            // 添加日志
            await giftOrderLogRepo.InsertAsync(log);
            // 更新Order
            order = await UpdateOrderStatus(order);
            if (order == null)
            {
                return new BaseResponse()
                {
                    Code = 0,
                    Message = "操作失败,请重试!"
                };
            }
            return new BaseResponse();
        }

        public async Task<GiftOrder> UpdateOrderStatus(GiftOrder order)
        {
            var filter = GiftOrderRepo.Filter.Where(e => e.ID == order.ID);
            var updator = Builders<GiftOrder>.Update.Set(e => e.UpdateTime, DateTime.Now).Set(e => e.Status, order.Status)
                .Set(e => e.ReduceFeeStatus, order.ReduceFeeStatus).Set(e => e.SendCouponStatus, order.SendCouponStatus).Set(e => e.CouponList, order.CouponList);
            return await giftOrderRepo.FindOneAndUpdateAsync(filter, updator);
        }
        /// <summary>
        /// 还原库存及限购信息
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        public async Task UpdateStockAndStatics(GiftOrder order)
        {
            await giftInfoRepo.UpdateCouponCount(order.GiftID, -order.RealCount);
            if (!string.IsNullOrEmpty(order.StaticsID))
            {
                // 还原限购信息
                await exchangeStatisticsRepo.UpdateExchangedCountByID(order.StaticsID, -order.RealCount);
            }
        }


        /// <summary>
        /// 退还机会
        /// </summary>
        /// <param name="order"></param>
        /// <param name="gift"></param>
        /// <param name="cardInfo"></param>
        /// <returns></returns>
        public async Task DiscounRreturn(GiftOrder order)
        {
            // 订单log
            var log = new GiftOrderLog
            {
                MallID = order.MallID,
                GiftID = order.GiftID,
                Mobile = order.Mobile,
                OrderID = order.ID,
                OrderNo = order.OrderNo,
                UID = CurrentUser.UserId,
                UserName = CurrentUser.UserName,
                CreateTime = DateTime.Now,
            };
            if (order.DiscountCoreDeductStatus == DiscountCoreDeductStatus.Deducted && order.DiscountCoreDeduct != null) //没有发券且扣除成功，则退还次数
            {
                try
                {
                    var DiscountRollBackRes = await Mc.ZGDiscount.Service.Client.ServiceClient.GetInstance.DiscountRollBack(new Mc.ZGDiscount.Service.ContractModel.DiscountCore.RollbackRequest()
                    {
                        BusinessID = order.GiftID.ToString(),
                        MallID = order.MallID,
                        BusiType = Mc.ZGDiscount.Service.ContractModel.QualificationDiscount.BusiType.ExchangeGift,
                        SceneID = Mc.ZGDiscount.Service.ContractModel.QualificationDiscount.SceneType.PointExchange,
                        SerialNo = order.DiscountCoreDeduct.SerialNo,
                        UID = order.UID,
                        CardNo = order.CardNo,
                        Mobile = order.Mobile,
                        RightsID = order.DiscountCoreDeduct.RightsID

                    });
                    log.ThirdLog = JsonConvert.SerializeObject(DiscountRollBackRes);
                    log.OperationDesc = $"CMS后台-扣积分状态为“已退还”,退还参与机会";
                    if (DiscountRollBackRes.Code == 1 && DiscountRollBackRes.Data != null)
                    {

                        if (!DiscountRollBackRes.Data.IsSuc)
                        {
                            log.Status = GiftOrderLogStatus.SendCouponFail;
                            order.DiscountCoreDeductStatus = DiscountCoreDeductStatus.ReturnFail;
                            log.OperationDesc += "失败-" + DiscountRollBackRes.Data.Msg;
                        }
                        else
                        {
                            log.OperationDesc += "成功";
                            order.DiscountCoreDeduct.OrderRecord = DiscountRollBackRes.Data.OrderRecord;
                            order.DiscountCoreDeductStatus = DiscountCoreDeductStatus.Return;
                        }
                    }
                    else
                    {
                        log.Status = GiftOrderLogStatus.DiscountCoreReturnFail;
                        order.DiscountCoreDeductStatus = DiscountCoreDeductStatus.DeductFail;
                        log.OperationDesc += "失败-" + DiscountRollBackRes.Message;
                    }

                }
                catch (Exception ex)
                {
                    log.Status = GiftOrderLogStatus.DiscountCoreReturnTimeout;
                    order.DiscountCoreDeductStatus = DiscountCoreDeductStatus.ReturnTimeout;
                    log.OperationDesc += "失败-" + ex.Message;
                }
                // 添加日志
                await giftOrderLogRepo.InsertAsync(log);
                //var updator = Builders<GiftOrder>.Update
                // .Set(e => e.UpdateTime, DateTime.Now)
                // .Set(x => x.DiscountCoreDeductStatus, order.DiscountCoreDeductStatus).Set(x => x.DiscountCoreDeduct, order.DiscountCoreDeduct);
                await UpdateDiscountCoreDeductStatus(order);
            }

        }
        private async Task ReissuedCoupon(GiftOrder order, GiftOrderLog log)
        {
            var gift = await giftInfoRepo.GetAsync(e => e.ID == order.GiftID && e.MallID == order.MallID);
            var userCouponList = new List<SendCoupon_UserInfo>();
            #region 处理数据
            if (gift.VoucherCoupon != null)
            {
                gift.VoucherCoupons = new List<MutiVoucherCoupon> {
                       new MutiVoucherCoupon {
                           BeginTime = gift.VoucherCoupon.BeginTime,
                           CardVoucherRealID = gift.CardVoucherRealID,
                           Count = 1,
                           EndTime = gift.VoucherCoupon.EndTime,
                           ID = gift.VoucherCoupon.ID,
                           IsPwdForVerify = gift.VoucherCoupon.IsPwdForVerify,
                           JoinShopStr = gift.VoucherCoupon.JoinShopStr,
                           LockCount = gift.StockCount,
                           Name  = gift.VoucherCoupon.Name,
                           RuleNo = gift.VoucherCoupon.RuleNo,
                           StatuName =gift.VoucherCoupon.StatuName,
                           StoreCount = gift.VoucherCoupon.StoreCount,
                           StoreOverCount = gift.VoucherCoupon.StoreOverCount,
                           TypeName = gift.VoucherCoupon.TypeName,
                           Verification = gift.VoucherCoupon.Verification,
                           YXQ = gift.VoucherCoupon.YXQ,
                           PlatformType =  CouponPlatformType.MallcooCoupon
                       }
                    };
            }
            foreach (var coupon in gift.VoucherCoupons)
            {
                for (int i = 0; i < (order.RealCount * coupon.Count); i++)
                {
                    userCouponList.Add(new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCoupon_UserInfo
                    {
                        CardNo = order.CardNo,
                        Mobile = order.Mobile,
                        PICMID = long.Parse(coupon.CardVoucherRealID),
                        UserID = order.UID,
                        UserName = order.UserName,
                        TraceID = $"{order.ID}-n-{coupon.ID}-{i}",
                        BussinessID = order.OrderNo,
                    });
                }
            }
            #endregion
            try
            {
                var couponResult = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.SendCoupon(new SendCouponParam
                {
                    MallID = order.MallID,
                    ReceiveState = Mc.CouponCenter.Enum.ReceiveState.Receive,
                    ChangeChannel = Mc.CouponCenter.Enum.CouponChangeChannelV2.PointsForGift,
                    IsAllSuccess = true,
                    ChangePlatform = Mc.CouponCenter.Enum.CouponChangePlatformV2.Other,
                    UserList = userCouponList
                });

                if (couponResult.Code == Coupon.API.ClientCode.APIClientCode.Success)
                {
                    order.SendCouponStatus = SendCouponStatus.SentCoupon;
                    order.Status = OrderStatus.Success;
                    order.CouponSendList = gift.VoucherCoupons.Select(e => new CouponSend
                    {
                        ID = e.ID,
                        Count = e.Count * order.RealCount,
                        CardVoucherRealID = e.CardVoucherRealID,
                        Name = e.Name,
                        RuleNo = e.RuleNo,
                        TypeName = e.TypeName
                    }).ToList();
                    order.CouponList = new List<CouponItem>();
                    foreach (var bCoupon in couponResult.Data)
                    {
                        if (bCoupon.Code == Coupon.API.ClientCode.APIClientCode.Success || bCoupon.Code == Coupon.API.ClientCode.APIClientCode.CouponReceive)
                        {
                            order.CouponList.Add(new CouponItem
                            {
                                CouponID = bCoupon.CVIID,
                                ExpiredTime = bCoupon.OverdueTime,
                                MallCooVCode = bCoupon.VCode
                            });
                        }
                    }
                    // log
                    var bf = couponResult.Data.Count(e => e.Code == Coupon.API.ClientCode.APIClientCode.Success);
                    var yf = couponResult.Data.Count(e => e.Code == Coupon.API.ClientCode.APIClientCode.CouponReceive);
                    if (bf > 0)
                    {
                        log.CreateTime = DateTime.Now;
                        log.Status = GiftOrderLogStatus.ReSendCouponSuccess;
                        log.OperationDesc = $"CMS后台-调用补发券服务发券成功,补发券";
                        log.ThirdLog = Newtonsoft.Json.JsonConvert.SerializeObject(couponResult.Data);
                    }

                    if (yf > 0)
                    {
                        log.CreateTime = DateTime.Now;
                        log.Status = GiftOrderLogStatus.SendCouponSuccess;
                        log.OperationDesc = $"CMS后台-调用补发券服务发券成功,已发券";
                        log.ThirdLog = Newtonsoft.Json.JsonConvert.SerializeObject(couponResult.Data);
                    }

                    if (bf == 0 && yf == 0)
                    {
                        order.SendCouponStatus = SendCouponStatus.UnSendCoupon;
                        order.Status = OrderStatus.Exchanging;

                        log.CreateTime = DateTime.Now;
                        log.Status = GiftOrderLogStatus.ReSendCouponFail;
                        log.OperationDesc = $"CMS后台-调用补发券服务发券失败,{couponResult.Message}";
                        log.ThirdLog = Newtonsoft.Json.JsonConvert.SerializeObject(couponResult.Data);
                    }
                }
                else
                {
                    order.SendCouponStatus = SendCouponStatus.UnSendCoupon;
                    order.Status = OrderStatus.Exchanging;

                    log.CreateTime = DateTime.Now;
                    log.Status = GiftOrderLogStatus.ReSendCouponFail;
                    log.OperationDesc = $"CMS后台-调用补发券服务发券失败,{couponResult.Message}";
                    log.ThirdLog = Newtonsoft.Json.JsonConvert.SerializeObject(couponResult);
                }
            }
            catch (Exception ex)
            {
                order.SendCouponStatus = SendCouponStatus.UnSendCoupon;
                order.Status = OrderStatus.Failed;

                log.CreateTime = DateTime.Now;
                log.Status = GiftOrderLogStatus.ReSendCouponFail;
                log.OperationDesc = $"CMS后台-调用补发券服务异常";
                log.ThirdLog = Newtonsoft.Json.JsonConvert.SerializeObject(ex);
            }
        }

        private async Task<GiftOrder> UpdateDiscountCoreDeductStatus(GiftOrder order)
        {
            var filter = GiftOrderRepo.Filter.Where(e => e.ID == order.ID && e.Status != OrderStatus.Success);
            var updator = Builders<GiftOrder>.Update.Set(e => e.UpdateTime, DateTime.Now).Set(e => e.DiscountCoreDeductStatus, order.DiscountCoreDeductStatus)
                .Set(e => e.DiscountCoreDeduct, order.DiscountCoreDeduct);
            return await giftOrderRepo.FindOneAndUpdateAsync(filter, updator);
        }

        #region 更新备注
        public async Task<BaseResponse> updateRemarks(UpdateRemarksRequest request)
        {
            var order = await giftOrderRepo.GetAsync(request.ID, readPreference: ReadPreference.Primary);
            if (order == null || order.MallID != request.MallID)
            {
                return new BaseResponse()
                {
                    Code = 0,
                    Message = "当前操作的礼品订单不存在!"
                };
            }
            if (!CheckMallPermission(order.MallID))
            {
                return new BaseResponse()
                {
                    Code = 0,
                    Message = "您无权限操作该商场!"
                };
            }
            // 订单log
            var log = new GiftOrderLog
            {
                MallID = order.MallID,
                GiftID = order.GiftID,
                Mobile = order.Mobile,
                OrderID = order.ID,
                OrderNo = order.OrderNo,
                UID = CurrentUser.UserId,
                UserName = CurrentUser.UserName,
                CreateTime = DateTime.Now,
                OperatorId=CurrentUser.UserId,
                Operator=CurrentUser.UserName
            };
            var newOrder =await  giftOrderRepo.FindOneAndUpdateAsync(GiftOrderRepo.Filter.Where(e => e.ID == request.ID), Builders<GiftOrder>.Update.Set(e => e.Remarks, request.Remarks).Set(e => e.UpdateTime, DateTime.Now));
            if (newOrder != null)
            {
                log.Status = GiftOrderLogStatus.MpOperate;
                log.OperationDesc = $"CMS后台-订单备注由“{order.Remarks}”修改为“{newOrder.Remarks}”";
                // 添加日志
                await giftOrderLogRepo.InsertAsync(log);
                return new BaseResponse()
                {
                    Code = 1,
                };
            }
            else
            {
                return new BaseResponse()
                {
                    Code =0,
                    Message= "操作失败，请刷新后重试!"
                };
            }
        }
        #endregion

        #region  导出
        /// <summary>
        /// 不分页获取礼品列表
        /// </summary>
        /// <returns></returns>
        public async Task<List<GiftOrder>> GetListByExport(OrderPageListRequest request,long minId,long maxId)
        {
            return await giftOrderRepo.GetListByExport(request.MallID, request.GID, request.StartTime, request.EndTime, request.Keyword, request.OrderStatus, request.SendCouponStatus,
                       request.ReduceFeeStatus, request.GiftType, couponType: CouponType.MallCooCoupon, payType: request.PayType, GiftCategoryID: request.GiftCategoryID, IsMPGift: request.IsMPGift, orderNo: request.OrderNo, cardNo: request.CardNo, mobile: request.Mobile, giftIds: request.GiftIds, minId, maxId);
        }
        /// <summary>
        /// 获取导出数据的最大值和最小值
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<Tuple<long, long>> GetExportMinIdAndMaxId(OrderPageListRequest request)
        {
            return await giftOrderRepo.GetExportMinIdAndMaxId(request.MallID, request.GID, request.StartTime, request.EndTime, request.Keyword, request.OrderStatus, request.SendCouponStatus,
                       request.ReduceFeeStatus, request.GiftType, couponType: CouponType.MallCooCoupon, payType: request.PayType, GiftCategoryID: request.GiftCategoryID, IsMPGift: request.IsMPGift,orderNo:request.OrderNo,cardNo:request.CardNo,mobile:request.Mobile,giftIds:request.GiftIds);
        }
        #endregion
    }
}
