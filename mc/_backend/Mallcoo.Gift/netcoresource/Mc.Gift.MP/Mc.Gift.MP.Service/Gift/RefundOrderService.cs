using EmitMapper;
using Mc.ClientUser.Enum;
using Mc.ClientUser.Service.ContractModel;
using Mc.Gift.ClientApp.Repository;
using Mc.Gift.Entity;
using Mc.Gift.Enum;
using Mc.Gift.MP.ContractModel.Base;
using Mc.Gift.MP.ContractModel.Gift.Model.RefundOrder;
using Mc.Gift.MP.ContractModel.Gift.Request;
using Mc.Gift.Repository;
using Mc.Mall.Code;
using Mc.Mall.Enum;
using Mc.PayCenter.Protocol.Std;
using Mc.ZGDiscount.Service.ContractModel.DiscountCore;
using Mc.ZGDiscount.Service.ContractModel.QualificationDiscount;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Gift.MP.Service.Gift
{
    public class RefundOrderService : BaseService
    {
        GiftRefundOrderRepo giftRefundOrderRepo;

        GiftRefundOrderLogRepo giftRefundOrderLogRepo;

        GiftOrderItemRepo giftOrderItemRepo;

        GiftOrderRepo giftOrderRepo;

        ExchangeStatisticsRepo exchangeStatisticsRepo;

        AutoIncrementedRepo autoIncrementedRepo;

        GiftInfoRepo giftInfoRepo;

        public RefundOrderService(GiftRefundOrderRepo _giftRefundOrderRepo, GiftRefundOrderLogRepo _giftRefundOrderLogRepo, GiftOrderItemRepo _giftOrderItemRepo, GiftOrderRepo _giftOrderRepo, ExchangeStatisticsRepo _exchangeStatisticsRepo, AutoIncrementedRepo _autoIncrementedRepo, GiftInfoRepo _giftInfoRepo)
        {
            giftRefundOrderRepo = _giftRefundOrderRepo;
            giftRefundOrderLogRepo = _giftRefundOrderLogRepo;
            giftOrderItemRepo = _giftOrderItemRepo;
            giftOrderRepo = _giftOrderRepo;
            exchangeStatisticsRepo = _exchangeStatisticsRepo;
            autoIncrementedRepo = _autoIncrementedRepo;
            giftInfoRepo = _giftInfoRepo;
        }
        /// <summary>
        /// 获取退单列表
        /// </summary>
        /// <returns></returns>
        public async Task<BasePageResponse<GiftRefundOrderModel>> GetRefundOrderPageList(RefundOrderPageListRequest request)
        {
            if (!request.EndTime.HasValue || !request.StartTime.HasValue)
            {
                return new BasePageResponse<GiftRefundOrderModel>()
                {
                    Code = 0,
                    Message = "申请时间必须选择"
                };
            }
            if (request.EndTime.HasValue)
            {
                request.EndTime = request.EndTime.Value.AddDays(1);
            }
            if (request.RefundEndTime.HasValue)
            {
                request.RefundEndTime = request.RefundEndTime.Value.AddDays(1);
            }
            if (request.EndTime.Value > request.StartTime.Value.AddYears(1))
            {
                return new BasePageResponse<GiftRefundOrderModel>()
                {
                    Code = 0,
                    Message = "申请时间的开始时间和结束时间的时间差不能大于1年"
                };
            }
            var orderlist = await giftRefundOrderRepo.GetList(request.MallID, request.StartTime, request.EndTime, request.KeyWord, request.RefundStartTime, request.RefundEndTime, request.RefundNo, request.OrderNo, request.Mobile, request.GiftPayType, request.Status, request.PageIndex, request.PageSize);
            return new BasePageResponse<GiftRefundOrderModel>()
            {
                Data = ObjectMapperManager.DefaultInstance.GetMapper<List<GiftRefundOrder>, List<GiftRefundOrderModel>>().Map(orderlist.Item2),
                Count = orderlist.Item1
            };
        }

        /// <summary>
        /// 获取日志
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<BaseResponse<List<GiftRefundOrderLogModel>>> GetLogsByOrderId(BaseIDRequest request)
        {
            var result = await giftRefundOrderLogRepo.GetListAsync(GiftRefundOrderLogRepo.Filter.Where(e => e.RefundID == request.ID && e.MallID == request.MallID), sort: GiftRefundOrderLogRepo.Sort.Ascending(e => e.ID));
            return new BaseResponse<List<GiftRefundOrderLogModel>>()
            {
                Data = ObjectMapperManager.DefaultInstance.GetMapper<List<GiftRefundOrderLog>, List<GiftRefundOrderLogModel>>().Map(result),
            };
        }

        /// <summary>
        /// 获取订单项
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<BaseResponse<List<GiftOrderItemModel>>> GetOrderItem(OrderItemRequest request)
        {
            var orderItemList = await giftOrderItemRepo.GetGiftOrderItemByRefundId(request.MallID, request.RefundId);
            if (orderItemList != null && orderItemList.Count() > 0)
            {
                var order = await giftOrderRepo.GetAsync(x => x.ID == orderItemList[0].OrderId && x.MallID == request.MallID);
                if (!order.IsSplitOrder&&orderItemList.Any(x=>x.CouponList==null|| x.CouponList.Count<=0)) {
                    var orderItems = await giftOrderItemRepo.GetGiftOrderItems(order.MallID, order.ID);
                    var sendCoupons = order.CouponSendList;
                    var coupons = order.CouponList;
                    for (int i = 0; i < orderItems.Count; i++)
                    {
                        var orderItem = orderItems[i];
                        List<CouponItem> giftOrderCoupons = new List<CouponItem>();
                        foreach (var sendCouponItem in orderItem.CouponSendList)
                        {
                            var count = sendCouponItem.Count;
                            var giftOrderCouponItems = coupons.Where(x => x.CardVoucherRealID == sendCouponItem.CardVoucherRealID).Take(count).ToList();
                            if (giftOrderCouponItems != null)
                            {
                                giftOrderCoupons.AddRange(giftOrderCouponItems);
                                coupons.RemoveAll(x => giftOrderCouponItems.Contains(x));
                            }
                        }
                        orderItem.CouponList = giftOrderCoupons;
                    }
                    await giftOrderItemRepo.BatchUpdateCoupon(orderItems);
                    orderItemList = orderItems.Where(x => x.RefundId == request.RefundId).ToList();
                }
                if (order.ExpressType == ExpressType.SelfPickUp)
                {
                    #region 获取状态
                    List<string> businessIDList = new List<string> { order.OrderNo };
                    if (order.IsSplitOrder) {
                        businessIDList = orderItemList.Select(x => x.OrderItemNo).ToList();
                    }
                    var couponRes = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetCouponListByBusinessIDsAsync(new Coupon.API.ContractModel.DTO.V1.QueryCoupon.GetCouponListByBusinessIDsParam()
                    {
                        MallID = order.MallID,
                        BusinessIDList = businessIDList
                    });
                    if (couponRes.Code == Coupon.API.ClientCode.APIClientCode.Success)
                    {
                        var couponData= couponRes.Data;
                        if (couponData != null)
                        {
                            foreach (var orderItem in orderItemList)
                            {
                                var coupponKey = order.IsSplitOrder ? orderItem.OrderItemNo : order.OrderNo;
                                List<Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon.GetCouponListByBusinessIDs_Out> couponList = couponData.GetCouponListByBusinessIDsDic[coupponKey];
                                if (orderItem.CouponList != null && orderItem.CouponList.Count() > 0)
                                {
                                    foreach (var item in orderItem.CouponList)
                                    {
                                        var coupon = couponList.FirstOrDefault(x => x.VCode == item.MallCooVCode);
                                        if (coupon != null)
                                        {
                                            item.Name = coupon.Name;
                                            item.TypeStr = coupon.Type.GetDesc();
                                            item.ExpiredTime = coupon.OverdueTime;
                                            item.UseStateStr = coupon.UseState.GetDesc();
                                        }
                                    }
                                }
                            }
                        }
                    }
                    #endregion
                }
                return new BaseResponse<List<GiftOrderItemModel>>()
                {
                    Data = ObjectMapperManager.DefaultInstance.GetMapper<List<GiftOrderItem>, List<GiftOrderItemModel>>().Map(orderItemList),
                };
            }
            return new BaseResponse<List<GiftOrderItemModel>>() {
                Data = new List<GiftOrderItemModel>()
            };
        }

        /// <summary>
        /// 获取礼品兑换记录(不分页)
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<List<GiftRefundOrder>> GetRefundOrderListNoPage(RefundOrderPageListRequest request)
        {
            return await giftRefundOrderRepo.GetListNoPage(request.MallID, request.StartTime, request.EndTime, request.KeyWord, request.RefundStartTime, request.RefundEndTime, request.RefundNo, request.OrderNo, request.Mobile, request.GiftPayType, request.Status);
        }
        /// <summary>
        /// 查询订单
        /// </summary>
        /// <param name="oid"></param>
        /// <returns></returns>
        public async Task<GiftRefundOrder> GetRefundOrder(long mallId, long rId)
        {
            return await giftRefundOrderRepo.GetAsync(x => x.MallID == mallId && x.ID == rId, readPreference: ReadPreference.Primary);
        }
        /// <summary>
        /// 手动处理
        /// </summary>
        /// <returns></returns>
        public async Task<BaseResponse> UpdateRefundOrder(UpdateRefundOrderRequest request)
        {
            var refundOrder = await GetRefundOrder(request.MallID, request.ID);
            if (refundOrder == null)
            {
                return new BaseResponse()
                {
                    Code = 0,
                    Message = "当前操作的礼品退单不存在!"
                };
            }
            switch (request.Type)
            {
                case 1:
                    if (refundOrder.ReturnBonusStatus != ReturnStatus.ReturnedFail)
                    {
                        return new BaseResponse()
                        {
                            Code = 0,
                            Message = "该退单的退积分状态不允许标记！"
                        };
                    }
                    refundOrder = await giftRefundOrderRepo.FindOneAndUpdateAsync(Builders<GiftRefundOrder>.Filter.Where(x => x.ID == request.ID), Builders<GiftRefundOrder>.Update.Set(x => x.ReturnBonusStatus, ReturnStatus.Returned));
                    break;
                case 2:
                    if (refundOrder.ReturnAmountStatus != ReturnStatus.ReturnedFail)
                    {
                        return new BaseResponse()
                        {
                            Code = 0,
                            Message = "该退单的退金额状态不允许标记！"
                        };
                    }
                    refundOrder = await giftRefundOrderRepo.FindOneAndUpdateAsync(Builders<GiftRefundOrder>.Filter.Where(x => x.ID == request.ID), Builders<GiftRefundOrder>.Update.Set(x => x.ReturnAmountStatus, ReturnStatus.Returned));
                    break;
                case 3:
                    if (refundOrder.ReturnDiscountCoreStatus != ReturnStatus.ReturnedFail)
                    {
                        return new BaseResponse()
                        {
                            Code = 0,
                            Message = "该退单的退参与次数状态不允许标记！"
                        };
                    }
                    refundOrder = await giftRefundOrderRepo.FindOneAndUpdateAsync(Builders<GiftRefundOrder>.Filter.Where(x => x.ID == request.ID), Builders<GiftRefundOrder>.Update.Set(x => x.ReturnDiscountCoreStatus, ReturnStatus.Returned));
                    break;
                case 4:
                    if (refundOrder.ReturnDiscountStatus != ReturnStatus.ReturnedFail)
                    {
                        return new BaseResponse()
                        {
                            Code = 0,
                            Message = "该退单的退金额优惠状态不允许标记！"
                        };
                    }
                    refundOrder = await giftRefundOrderRepo.FindOneAndUpdateAsync(Builders<GiftRefundOrder>.Filter.Where(x => x.ID == request.ID), Builders<GiftRefundOrder>.Update.Set(x => x.ReturnDiscountStatus, ReturnStatus.Returned));
                    break;
                case 5:
                    if (refundOrder.ReturnCouponStatus != ReturnStatus.ReturnedFail)
                    {
                        return new BaseResponse()
                        {
                            Code = 0,
                            Message = "该退单的退券状态不允许标记！"
                        };
                    }
                    refundOrder = await giftRefundOrderRepo.FindOneAndUpdateAsync(Builders<GiftRefundOrder>.Filter.Where(x => x.ID == request.ID), Builders<GiftRefundOrder>.Update.Set(x => x.ReturnCouponStatus, ReturnStatus.Returned));
                    break;
                case 6:
                    if (refundOrder.ReturnAmountStatus != ReturnStatus.CreateRefundOrderFail)
                    {
                        return new BaseResponse()
                        {
                            Code = 0,
                            Message = "该退单不支持重新发起退款！"
                        };
                    }
                    var giftOrder = await giftOrderRepo.GetAsync(refundOrder.OrderId, readPreference: ReadPreference.Primary);
                    // 退款
                    var format = "退还金额:{0},创建退款单结果:{1}";
                    var refundAmountStatus = ReturnStatus.CreateRefundOrder;
                    var refundRes = await Mc.PayCenter.Client.PayService.Instance.RefundAsync(new Mc.PayCenter.Protocol.Std.RefundRequest
                    {
                        Amount = (decimal)refundOrder.RefundAmount,
                        OperatorName = refundOrder.UserName,
                        OperatorUserId = refundOrder.UID,
                        OrderNo = giftOrder.PayOrderId,
                        RefundDes = "申请退款",
                        RefundNo = refundOrder.RefundNo
                    });
                    var desc = string.Format(format, refundOrder.RefundAmount, (refundRes.Code == 1 ? "成功" : "失败-" + refundRes.Message));
                    if (refundRes.Code != 1)
                    {
                        refundAmountStatus = ReturnStatus.CreateRefundOrderFail;
                    }
                    refundOrder = await giftRefundOrderRepo.FindOneAndUpdateAsync(Builders<GiftRefundOrder>.Filter.Where(x => x.ID == request.ID), Builders<GiftRefundOrder>.Update.Set(x => x.ReturnAmountStatus, refundAmountStatus));
                    if (refundOrder.ReturnAmountStatus == ReturnStatus.CreateRefundOrderFail)
                    {
                        return new BaseResponse()
                        {
                            Code = 0,
                            Message = "创建退款单失败！"
                        };
                    }
                    else
                    {
                        return new BaseResponse()
                        {
                            Code = 0,
                            Message = "创建退款单成功！"
                        };
                    }
                default:
                    return new BaseResponse()
                    {
                        Code = 0,
                        Message = "参数异常！"
                    };
            }
            if (refundOrder.ReturnBonusStatus == ReturnStatus.ReturnedFail || refundOrder.ReturnAmountStatus == ReturnStatus.ReturnedFail || refundOrder.ReturnDiscountStatus == ReturnStatus.ReturnedFail || refundOrder.ReturnDiscountCoreStatus == ReturnStatus.ReturnedFail)
            {
                refundOrder = await giftRefundOrderRepo.FindOneAndUpdateAsync(Builders<GiftRefundOrder>.Filter.Where(x => x.ID == refundOrder.ID), Builders<GiftRefundOrder>.Update.Set(x => x.Status, RefundOrderStatus.RefundFailed));
            }
            else
            {
                refundOrder = await giftRefundOrderRepo.FindOneAndUpdateAsync(Builders<GiftRefundOrder>.Filter.Where(x => x.ID == refundOrder.ID), Builders<GiftRefundOrder>.Update.Set(x => x.Status, RefundOrderStatus.Refunded));
            }
            return new BaseResponse();
        }

        /// <summary>
        /// 标记状态
        /// </summary>
        /// <returns></returns>
        public async Task<BaseResponse> MarkStatus(MarkStatusRequest request)
        {
            var refundOrder = await giftRefundOrderRepo.GetAsync(x => x.ID == request.ID && x.MallID == request.MallID);
            if (refundOrder==null) {
                return new BaseResponse()
                {
                    Code = 0,
                    Message = "订单不存在!"
                };
            }
            if (refundOrder.Status != RefundOrderStatus.RefundFailed && refundOrder.Status != RefundOrderStatus.WaitRefund)
            {
                return new BaseResponse()
                {
                    Code = 0,
                    Message = "当前退单不支持标记!"
                };
            }
            refundOrder = await giftRefundOrderRepo.UpdateStatus(refundOrder.MallID, refundOrder.ID, RefundOrderStatus.Refunded, "", operateInfo: new OperateInfo()
            {
                OperateTime = DateTime.Now,
                Operator = CurrentUser.UserName,
                OperatorId = CurrentUser.UserId,
                Remarks = request.OperationDesc,
            }, refundTime: request.RefundTime);
            if (refundOrder == null)
            {
                return new BaseResponse()
                {
                    Code = 0,
                    Message = "标记失败!"
                };
            }
            var desc = string.Format("标记已退款，标记方式：{0}", request.OperationDesc);
            await giftRefundOrderLogRepo.AddLog(refundOrder, desc, Operator: CurrentUser.UserName, operatorId: CurrentUser.UserId);
            return new BaseResponse();
        }
        /// <summary>
        /// 退款审核
        /// </summary>
        /// <returns></returns>
        public async Task<BaseResponse> AuditRefund(AuditRefundRequest request)
        {
            var auditRefundRes = await Mc.Gift.Client.APIClient.GetInstance.AuditRefund(new ClientApp.ContractModel.AuditRefundRequest() { 
                RefundId=request.ID,
                MallID=request.MallID,
                Status=request.Status,
                OperationDesc=request.OperationDesc,
                Operator= CurrentUser.UserName,
                OperatorId= CurrentUser.UserId,
            });
            return new BaseResponse()
            {
                Code = auditRefundRes.Code,
                Message = auditRefundRes.Message
            };
            //   var refundOrder = await giftRefundOrderRepo.GetAsync(x => x.ID == request.ID && x.MallID == request.MallID);
            //   if (refundOrder.Status != RefundOrderStatus.Auditing)
            //   {//不等于审核中
            //       return new BaseResponse()
            //       {
            //           Code = 0,
            //           Message = "当前退单不支持审核!"
            //       };
            //   }
            //   var order = await giftOrderRepo.GetAsync(x => x.ID == refundOrder.OrderId && x.UID == refundOrder.UID && x.MallID == request.MallID);
            //   if (order == null)
            //   {
            //       return new BaseResponse()
            //       {
            //           Code = 0,
            //           Message = "未查询到订单!"
            //       };
            //   }
            //   if (request.Status == 1)
            //   {
            //       refundOrder.Status = RefundOrderStatus.WaitRefund;
            //       refundOrder.ReturnCouponStatus = ReturnStatus.NoReturn;
            //       #region  券作废
            //       if (order.CouponSendList != null && order.CouponSendList.Count > 0)
            //       {
            //           var cancelByBusinessIDRes = await CancelByBusinessID(refundOrder.MallID, refundOrder.UID, refundOrder.OrderNo, (DataSource)refundOrder.DataSource, 1, CurrentUser.UserName);
            //           if (!cancelByBusinessIDRes.Item1)
            //           {
            //               await giftRefundOrderLogRepo.AddLog(refundOrder,
            //$"审核通过,作废券失败:{cancelByBusinessIDRes.Item2}", operatorId: CurrentUser.UserId, Operator: CurrentUser.UserName);
            //               return new BaseResponse()
            //               {
            //                   Code = 0,
            //                   Message = cancelByBusinessIDRes.Item2
            //               };
            //           }
            //           refundOrder.ReturnCouponStatus = ReturnStatus.Returned;
            //       }
            //       await giftRefundOrderRepo.FindOneAndUpdateAsync(GiftRefundOrderRepo.Filter.Where(e => e.MallID == request.MallID && e.ID == request.ID), GiftRefundOrderRepo.Update.Set(x => x.ReturnCouponStatus, refundOrder.ReturnCouponStatus));
            //       #endregion
            //   }
            //   else if (request.Status == -1)
            //   {
            //       #region  券解冻
            //       if (order.CouponSendList != null && order.CouponSendList.Count > 0)
            //       {
            //           var freezeAndThawRes = await FreezeAndThaw(refundOrder.MallID, refundOrder.UID, refundOrder.OrderNo, (DataSource)refundOrder.DataSource, false, 1, CurrentUser.UserName);
            //           if (!freezeAndThawRes.Item1)
            //           {
            //               await giftRefundOrderLogRepo.AddLog(refundOrder,
            //$"审核驳回,解冻券失败:{freezeAndThawRes.Item2}", operatorId: CurrentUser.UserId, Operator: CurrentUser.UserName);
            //               return new BaseResponse()
            //               {
            //                   Code = 0,
            //                   Message = freezeAndThawRes.Item2
            //               };
            //           }
            //       }
            //       #endregion
            //       refundOrder.Status = RefundOrderStatus.AuditReject;
            //   }
            //   else
            //   {
            //       return new BaseResponse()
            //       {
            //           Code = 0,
            //           Message = "参数异常"
            //       };
            //   }
            //   refundOrder = await giftRefundOrderRepo.UpdateStatus(refundOrder.MallID, refundOrder.ID, refundOrder.Status, "", new OperateInfo()
            //   {
            //       OperateTime = DateTime.Now,
            //       Operator = CurrentUser.UserName,
            //       OperatorId = CurrentUser.UserId,
            //       Remarks = request.OperationDesc,
            //   });
            //   await giftRefundOrderLogRepo.AddLog(refundOrder,
            //       $"审核{(request.Status == 1 ? "通过" : "驳回")},审核人：{CurrentUser.UserName},{(request.Status == 1 ? "" : $"驳回原因：{request.OperationDesc}")}", "", CurrentUser.UserId, CurrentUser.UserName);
            //   await giftOrderItemRepo.UpdateStatus(refundOrder.MallID, refundOrder.OrderId, refundOrder.ID, refundOrder.Status == RefundOrderStatus.WaitRefund ? GiftOrderItemStatus.Refunded : GiftOrderItemStatus.Normal);
            //   if (refundOrder.Status == RefundOrderStatus.WaitRefund)
            //   {
            //       #region 回滚限购
            //       if (!string.IsNullOrEmpty(order.StaticsID))
            //       {
            //           // 还原高级限购
            //           await exchangeStatisticsRepo.UpdateExchangedCountByID(order.StaticsID, -refundOrder.Count);
            //           await giftRefundOrderLogRepo.AddLog(refundOrder, $"还原高级限购：{refundOrder.Count}", "", CurrentUser.UserId, CurrentUser.UserName);
            //       }
            //       #endregion
            //       #region 更新订单退款金额
            //       await giftOrderRepo.UpdateRefundAmountAndBonus(order.MallID, order.ID, refundOrder);
            //       #endregion
            //       ExecuteRefund(refundOrder, order);
            //   }
            //   return new BaseResponse();
        }

        /// <summary>
        /// 批量审核
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="refundIds"></param>
        /// <param name="status"></param>
        /// <param name="operatorId"></param>
        /// <param name="Operator"></param>
        /// <param name="operationDesc"></param>
        /// <returns></returns>
        public BaseResponse BatchAuditRefund(BatchAuditRefundRequest request)
        {
            //异步运行
            var _ = Task.Run(async () =>
            {
                foreach (var item in request.IDs)
                {
                    AuditRefundRequest auditRefundRequest = new AuditRefundRequest()
                    {
                        MallID = request.MallID,
                        ID = item,
                        Status = request.Status,
                        OperationDesc=request.OperationDesc
                    };
                    await AuditRefund(auditRefundRequest);
                }
            });
            return new BaseResponse();
        }

        #region 
        /// <summary>
        /// 执行退款
        /// </summary>
        /// <returns></returns>
        private void ExecuteRefund(GiftRefundOrder giftRefundOrder, GiftOrder order)
        {
            //异步处理
            var _ = Task.Run(async () =>
            {
                if (giftRefundOrder.Status != RefundOrderStatus.WaitRefund)//不等于退款中
                {
                    return;
                }
                if (order == null)
                {
                    order = await giftOrderRepo.GetAsync(x => x.ID == giftRefundOrder.OrderId && x.UID == giftRefundOrder.UID && x.MallID == giftRefundOrder.MallID);
                    if (order == null)
                    {
                        return;
                    }
                }
                #region 回滚券
                // await ReturnCoupon(giftRefundOrder, order);
                #endregion
                #region 退积分
                await ReturnBonus(giftRefundOrder, order);
                #endregion
                #region 退金额
                await ReturnAmount(giftRefundOrder, order);
                #endregion
                #region 退资格优惠
                await ReturnDiscountCore(giftRefundOrder, order);
                #endregion
                #region 退金额优惠
                await ReturnDiscount(giftRefundOrder, order);
                #endregion
                if (giftRefundOrder.ReturnAmountStatus == ReturnStatus.CreateRefundOrder || giftRefundOrder.ReturnAmountStatus == ReturnStatus.CreateRefundOrderFail)
                {
                    return;
                }
                if (giftRefundOrder.ReturnBonusStatus == ReturnStatus.ReturnedFail || giftRefundOrder.ReturnAmountStatus == ReturnStatus.ReturnedFail || giftRefundOrder.ReturnDiscountStatus == ReturnStatus.ReturnedFail || giftRefundOrder.ReturnDiscountCoreStatus == ReturnStatus.ReturnedFail)
                {
                    giftRefundOrder = await giftRefundOrderRepo.FindOneAndUpdateAsync(Builders<GiftRefundOrder>.Filter.Where(x => x.ID == giftRefundOrder.ID), Builders<GiftRefundOrder>.Update.Set(x => x.Status, RefundOrderStatus.RefundFailed));
                }
                else
                {
                    giftRefundOrder = await giftRefundOrderRepo.FindOneAndUpdateAsync(Builders<GiftRefundOrder>.Filter.Where(x => x.ID == giftRefundOrder.ID), Builders<GiftRefundOrder>.Update.Set(x => x.Status, RefundOrderStatus.Refunded).Set(x => x.RefundTime, DateTime.Now));
                }
            });

        }
        #region 退积分，金额，资格优惠，金额优惠，券
        /// <summary>
        ///退积分
        /// </summary>
        public async Task ReturnBonus(GiftRefundOrder refundOrder, GiftOrder giftOrder)
        {
            var format = "退还积分:{0},返回积分结果:{1}";
            var desc = "";
            ReturnStatus refundBonusStatus = ReturnStatus.NoReturn;
            try
            {
                if (refundOrder.RefundBonus > 0)
                {
                    var gift = await giftInfoRepo.GetAsync(e => e.MallID == giftOrder.MallID && e.ID == giftOrder.GiftID);
                    var other = "";
                    if (gift != null && (!string.IsNullOrEmpty(gift.Remark) || !string.IsNullOrEmpty(gift.ItemNo)))
                    {
                        other = Newtonsoft.Json.JsonConvert.SerializeObject(new
                        {
                            Name = gift.Name,
                            PromotionID = gift.Remark,
                            Worth = gift.MarketPrice.HasValue ? gift.MarketPrice.Value : 0,
                            IncrementedNo = string.Format("{0:0000}", autoIncrementedRepo.GetIncrementedNo(giftOrder.MallID)),
                            ItemNo = gift.ItemNo,
                            Count = giftOrder.RealCount//数量
                        });
                    }
                    refundBonusStatus = ReturnStatus.Returned;
                    var bonusRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.ModifyVipBonusRevokeAsync(new ModifyVipBonusRevokeRequest()
                    {
                        AppChannelID = "",
                        AppChannelName = "",
                        BusinessSourceID = 2,
                        MallID = refundOrder.MallID,
                        UserID = refundOrder.UID,
                        RefID = "gift-new-" + refundOrder.OrderId.ToString(),
                        BonusAction = BonusAction.Gift_Redu,
                        RollBackRefID = "gift-new-refund" + refundOrder.ID.ToString(),
                        Bonus = refundOrder.RefundBonus,
                        Reason = refundOrder.GiftName,
                        Other = other
                    });
                    desc = string.Format(format, refundOrder.RefundBonus, (bonusRes.Code == 1 ? "成功" : "失败-" + bonusRes.Message));
                    if (bonusRes.Code != 1)
                    {
                        refundBonusStatus = ReturnStatus.ReturnedFail;
                    }
                }
            }
            catch (Exception ex)
            {
                desc = string.Format(format, refundOrder.RefundBonus, "失败-" + ex.Message);
                refundBonusStatus = ReturnStatus.ReturnedFail;
            }
            finally
            {
                if (!string.IsNullOrEmpty(desc))
                {
                    await giftRefundOrderLogRepo.AddLog(refundOrder, desc);
                }
                #region 更新积分变更记录
                refundOrder.ReturnBonusStatus = refundBonusStatus;
                await giftRefundOrderRepo.FindOneAndUpdateAsync(Builders<GiftRefundOrder>.Filter.Where(x => x.ID == refundOrder.ID), Builders<GiftRefundOrder>.Update.Set(x => x.ReturnBonusStatus, refundBonusStatus));
                #endregion
            }
        }
        /// <summary>
        /// 退金额
        /// </summary>
        /// <param name="refundOrder"></param>
        /// <returns></returns>
        public async Task ReturnAmount(GiftRefundOrder refundOrder, GiftOrder giftOrder)
        {
            var format = "退还金额:{0},创建退款单结果:{1}";
            var desc = "";
            ReturnStatus refundAmountStatus = ReturnStatus.NoReturn;
            try
            {
                if (refundOrder.RefundAmount > 0)
                {
                    refundAmountStatus = ReturnStatus.CreateRefundOrder;
                    // 退款
                    var refundRes = await Mc.PayCenter.Client.PayService.Instance.RefundAsync(new RefundRequest
                    {
                        Amount = (decimal)refundOrder.RefundAmount,
                        OperatorName = refundOrder.UserName,
                        OperatorUserId = refundOrder.UID,
                        OrderNo = giftOrder.PayOrderId,
                        RefundDes = "申请退款",
                        RefundNo = refundOrder.RefundNo
                    });
                    desc = string.Format(format, refundOrder.RefundAmount, (refundRes.Code == 1 ? "成功" : "失败-" + refundRes.Message));
                    if (refundRes.Code != 1)
                    {
                        refundAmountStatus = ReturnStatus.CreateRefundOrderFail;
                    }
                }
            }
            catch (Exception ex)
            {
                desc = string.Format(format, refundOrder.RefundBonus, "失败-" + ex.Message);
                refundAmountStatus = ReturnStatus.CreateRefundOrderFail;
            }
            finally
            {
                if (!string.IsNullOrEmpty(desc))
                {
                    await giftRefundOrderLogRepo.AddLog(refundOrder, desc);
                }
                #region 更新积分变更记录
                refundOrder.ReturnAmountStatus = refundAmountStatus;
                refundOrder = await giftRefundOrderRepo.FindOneAndUpdateAsync(Builders<GiftRefundOrder>.Filter.Where(x => x.ID == refundOrder.ID), Builders<GiftRefundOrder>.Update.Set(x => x.ReturnAmountStatus, refundAmountStatus));
                #endregion
            }
        }
        /// <summary>
        /// 退资格优惠
        /// </summary>
        /// <returns></returns>
        public async Task ReturnDiscountCore(GiftRefundOrder refundOrder, GiftOrder giftOrder)
        {
            var format = "返还参与次数,返还参与次数结果：{0}";
            var desc = "";
            var returnDiscountCoreStatus = ReturnStatus.NoReturn;
            try
            {
                if (refundOrder.DiscountCoreDeduct != null && !string.IsNullOrEmpty(refundOrder.DiscountCoreDeduct.RightsID))
                {
                    returnDiscountCoreStatus = ReturnStatus.Returned;
                    var DiscountRollBackRes = await Mc.ZGDiscount.Service.Client.ServiceClient.GetInstance.DiscountRollBack(new RollbackRequest()
                    {
                        BusinessID = giftOrder.ID.ToString(),
                        MallID = giftOrder.MallID,
                        BusiType = BusiType.ExchangeGift,
                        SceneID = SceneType.PointExchange,
                        SerialNo = refundOrder.DiscountCoreDeduct.SerialNo,
                        UID = giftOrder.UID,
                        CardNo = giftOrder.CardNo,
                        Mobile = giftOrder.Mobile,
                        RightsID = refundOrder.DiscountCoreDeduct.RightsID,
                    });
                    desc = string.Format(format, "成功");
                    if (DiscountRollBackRes.Code == 1 && DiscountRollBackRes.Data != null)
                    {
                        if (!DiscountRollBackRes.Data.IsSuc)
                        {
                            desc = string.Format(format, "失败-" + DiscountRollBackRes.Data.Msg);
                            returnDiscountCoreStatus = ReturnStatus.ReturnedFail;
                        }
                    }
                    else
                    {
                        desc = string.Format(format, "失败-" + DiscountRollBackRes.Message);
                        returnDiscountCoreStatus = ReturnStatus.ReturnedFail;
                    }
                }
            }
            catch (Exception ex)
            {
                desc = string.Format(format, "失败-" + ex.Message);
                returnDiscountCoreStatus = ReturnStatus.ReturnedFail;
            }
            finally
            {
                if (!string.IsNullOrEmpty(desc))
                {
                    await giftRefundOrderLogRepo.AddLog(refundOrder, desc);
                }
                #region 变更状态
                refundOrder.ReturnDiscountCoreStatus = returnDiscountCoreStatus;
                await giftRefundOrderRepo.FindOneAndUpdateAsync(Builders<GiftRefundOrder>.Filter.Where(x => x.ID == refundOrder.ID), Builders<GiftRefundOrder>.Update.Set(x => x.ReturnDiscountCoreStatus, returnDiscountCoreStatus));
                #endregion
            }
        }
        /// <summary>
        /// 退金额优惠
        /// </summary>
        /// <returns></returns>
        public async Task ReturnDiscount(GiftRefundOrder refundOrder, GiftOrder giftOrder)
        {
            var format = "回滚优惠,回滚优惠结果：{0}";
            var desc = "";
            var returnDiscountStatus = ReturnStatus.NoReturn;
            try
            {
                if (refundOrder.RightsList != null && refundOrder.RightsList.Count > 0)
                {
                    returnDiscountStatus = ReturnStatus.Returned;
                    Park.DiscountService.ContractModel.RollBackDiscountResponse rollbackRes = await Mc.DiscountCore.Client.ServiceClient.GetInstance.RollBackDiscounts(new Park.DiscountService.ContractModel.RollBackDiscountRequest()
                    {
                        MallID = refundOrder.MallID,//商场ID，必填
                        BusiType = 4,//业务在优惠核心唯一标识字段（车场为0,电商为1），必填
                        BusinessID = refundOrder.OrderId.ToString(),// 业务订单唯一标识 (车场)，必填
                        UID = refundOrder.UID//用户ID，必填
                    });
                    if (rollbackRes.Code == 1)
                    {
                        desc = string.Format(format, "成功");
                    }
                    else
                    {
                        returnDiscountStatus = ReturnStatus.ReturnedFail;
                        desc = string.Format(format, "失败：" + rollbackRes.Message);
                    }
                }
            }
            catch (Exception ex)
            {
                desc = string.Format(format, "失败-" + ex.Message);
                returnDiscountStatus = ReturnStatus.ReturnedFail;
            }
            finally
            {
                if (!string.IsNullOrEmpty(desc))
                {
                    await giftRefundOrderLogRepo.AddLog(refundOrder, desc);
                }
                #region 更新状态
                refundOrder.ReturnDiscountStatus = returnDiscountStatus;
                refundOrder = await giftRefundOrderRepo.FindOneAndUpdateAsync(Builders<GiftRefundOrder>.Filter.Where(x => x.ID == refundOrder.ID), Builders<GiftRefundOrder>.Update.Set(x => x.ReturnDiscountStatus, returnDiscountStatus));
                #endregion
            }
        }
        /// <summary>
        /// 作废券
        /// </summary>
        /// <returns></returns>
        public async Task ReturnCoupon(GiftRefundOrder refundOrder, GiftOrder giftOrder)
        {
            var format = "作废券,作废券结果：{0}";
            var desc = "";
            var returnCouponStatus = ReturnStatus.NoReturn;
            try
            {
                if (giftOrder.CouponSendList != null && giftOrder.CouponSendList.Count > 0)
                {
                    returnCouponStatus = ReturnStatus.Returned;
                    Mc.Coupon.API.ContractModel.APIResponse<List<Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon.CancelByBusinessIDModel>> rollbackRes = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.CancelByBusinessID(new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.CancelByBusinessIDParam()
                    {
                        MallID = refundOrder.MallID,
                        UID = refundOrder.UID,
                        BussinessID = refundOrder.OrderNo,
                        ChangeChannel = Mc.CouponCenter.Enum.CouponChangeChannelV2.PointsForGift,
                        ChangePlatform = ConvertDataSourceToCouponChangePlatform((DataSource)refundOrder.DataSource),
                        ChangePeopleID = 1,
                        ChangePeople = "积分换礼",
                        IsAllSuccess = true
                    });
                    if (rollbackRes.Code != Mc.Coupon.API.ClientCode.APIClientCode.Success)
                    {
                        returnCouponStatus = ReturnStatus.ReturnedFail;
                        desc += "失败-" + rollbackRes.Message;
                    }
                }
            }
            catch (Exception ex)
            {
                desc = string.Format(format, "失败-" + ex.Message);
                returnCouponStatus = ReturnStatus.ReturnedFail;
            }
            finally
            {
                if (!string.IsNullOrEmpty(desc))
                {
                    await giftRefundOrderLogRepo.AddLog(refundOrder, desc);
                }
                #region 更新积分变更记录
                refundOrder = await giftRefundOrderRepo.FindOneAndUpdateAsync(Builders<GiftRefundOrder>.Filter.Where(x => x.ID == refundOrder.ID), Builders<GiftRefundOrder>.Update.Set(x => x.ReturnCouponStatus, returnCouponStatus));
                #endregion
            }
        }
        #endregion

        #endregion
        /// <summary>
        ///冻结或解冻已发送的券
        /// </summary>
        /// <returns></returns>
        public async Task<Tuple<bool, string>> FreezeAndThaw(long mallId, long userId, string businessId, DataSource dataSource, bool isFreeze, long changePeopleId, string changePeople)
        {
            var freezeRes = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.FreezeAndThawV2Async(new Coupon.API.ContractModel.DTO.V2.OperatingCoupon.FreezeAndThawV2Param()
            {
                IsAllSuccess = true,
                MallID = mallId,
                // UserID = userId,
                BussinessID = businessId,
                IsFreeze = isFreeze,
                ChangeChannel = Mc.CouponCenter.Enum.CouponChangeChannelV2.PointsForGift,
                ChangePlatform = ConvertDataSourceToCouponChangePlatform(dataSource),
                ChangePeopleID = changePeopleId,
                ChangePeople = changePeople
            });
            if (freezeRes.Code != Mc.Coupon.API.ClientCode.APIClientCode.Success)
            {
                return new Tuple<bool, string>(false, freezeRes.Message);
            }
            return new Tuple<bool, string>(true, "");
        }

        /// <summary>
        /// 作废券
        /// </summary>
        /// <returns></returns>
        public async Task<Tuple<bool, string>> CancelByBusinessID(long mallId, long userId, string businessId, DataSource dataSource, long changePeopleId, string changePeople)
        {
            var rollbackRes = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.CancelByBusinessID(new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.CancelByBusinessIDParam()
            {
                MallID = mallId,
                // UID = userId,
                BussinessID = businessId,
                ChangeChannel = Mc.CouponCenter.Enum.CouponChangeChannelV2.PointsForGift,
                ChangePlatform = ConvertDataSourceToCouponChangePlatform(dataSource),
                ChangePeopleID = 1,
                ChangePeople = "积分换礼",
                IsAllSuccess = true
            });
            if (rollbackRes.Code != Mc.Coupon.API.ClientCode.APIClientCode.Success)
            {
                return new Tuple<bool, string>(false, rollbackRes.Message);
            }
            return new Tuple<bool, string>(true, "");
        }
        /// <summary>
        /// 来源转换
        /// </summary>
        /// <param name="source"></param>
        /// <returns></returns>
        private Mc.CouponCenter.Enum.CouponChangePlatformV2 ConvertDataSourceToCouponChangePlatform(DataSource source)
        {
            switch (source)
            {
                case DataSource.Web:
                    return Mc.CouponCenter.Enum.CouponChangePlatformV2.Web;
                case DataSource.Android:
                    return Mc.CouponCenter.Enum.CouponChangePlatformV2.Android;
                case DataSource.IOS:
                    return Mc.CouponCenter.Enum.CouponChangePlatformV2.IOS;
                case DataSource.Weixin:
                    return Mc.CouponCenter.Enum.CouponChangePlatformV2.WiXin;
                case DataSource.AliPay:
                    return Mc.CouponCenter.Enum.CouponChangePlatformV2.AliPay;
                default:
                    return Mc.CouponCenter.Enum.CouponChangePlatformV2.Other;
            }
        }

        #region 导出

        /// <summary>
        /// 获取礼品兑换记录(不分页)
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<List<GiftRefundOrder>> GetListByExport(RefundOrderPageListRequest request,long minId, long maxId)
        {
            return await giftRefundOrderRepo.GetListByExport(request.MallID, request.StartTime, request.EndTime, request.KeyWord, request.RefundStartTime, request.RefundEndTime, request.RefundNo, request.OrderNo, request.Mobile, request.GiftPayType, request.Status, minId, maxId);
        }

        /// <summary>
        /// 获取导出数据的最大值和最小值
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<Tuple<long, long>> GetExportMinIdAndMaxId(RefundOrderPageListRequest request)
        {
            return await giftRefundOrderRepo.GetExportMinIdAndMaxId(request.MallID, request.StartTime, request.EndTime, request.KeyWord, request.RefundStartTime, request.RefundEndTime, request.RefundNo, request.OrderNo, request.Mobile, request.GiftPayType, request.Status);
        }
        #endregion
    }
}
