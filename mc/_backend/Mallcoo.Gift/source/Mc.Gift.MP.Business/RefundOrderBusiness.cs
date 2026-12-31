using Mc.ClientUser.Enum;
using Mc.ClientUser.Service.ContractModel;
using Mc.Coupon.API.ClientCode;
using Mc.Gift.ClientApp.Repository;
using Mc.Gift.Entity;
using Mc.Gift.Enum;
using Mc.Gift.MP.Repository;
using Mc.Mall.Enum;
using Mc.Park.Enum.QualificationDiscount;
using Mc.PayCenter.Protocol;
using MongoDB.Driver;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace Mc.Gift.MP.Business
{
    public class RefundOrderBusiness
    {
        #region
        /// <summary>
        //退单
        /// </summary>
        private static GiftRefundOrderRepo giftRefundOrderRepo
        {
            get
            {
                return RepositoryContainer.Resolve<GiftRefundOrderRepo>();
            }
        }
        /// <summary>
        /// 退单日志
        /// </summary>
        public static GiftRefundOrderLogRepo giftRefundOrderLogRepo
        {
            get
            {
                return RepositoryContainer.Resolve<GiftRefundOrderLogRepo>();
            }
        }
        /// <summary>
        /// 订单项
        /// </summary>
        public static GiftOrderItemRepo giftOrderItemRepo
        {
            get
            {
                return RepositoryContainer.Resolve<GiftOrderItemRepo>();
            }

        }

        /// <summary>
        /// 订单项
        /// </summary>
        public static GiftOrderRepo giftOrderRepo
        {
            get
            {
                return RepositoryContainer.Resolve<GiftOrderRepo>();
            }

        }

        /// <summary>
        /// 限购
        /// </summary>
        public static ExchangeStatisticsRepo exchangeStatisticsRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ExchangeStatisticsRepo>();
            }
        }
        public static GiftInfoRepo giftInfoRepo
        {
            get
            {
                return RepositoryContainer.Resolve<GiftInfoRepo>();
            }
        }

        public static AutoIncrementedRepo autoIncrementedRepo
        {
            get
            {
                return RepositoryContainer.Resolve<AutoIncrementedRepo>();
            }
        }
        #endregion

        /// <summary>
        /// 获取退单项
        /// </summary>
        /// <returns></returns>
        public static async Task<List<GiftOrderItem>> getGiftOrderItemList(long mallId,long refundId) {
            var orderItemList= await giftOrderItemRepo.GetGiftOrderItemByRefundId(mallId, refundId);
            if (orderItemList != null && orderItemList.Count() > 0)
            {
                var order = await giftOrderRepo.GetAsync(x => x.ID == orderItemList[0].OrderId && x.MallID == mallId);
                if (order.ExpressType == ExpressType.SelfPickUp)
                {
                    #region 获取状态
                    var couponRes = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetMyCouponListAsync(new Coupon.API.ContractModel.DTO.V1.QueryCoupon.GetMyCouponListParam
                    {
                        MallID = mallId,
                        MinID = 0,
                        PageSize = 100,
                        UserID = order.UID,
                        BusinessIDList = new List<string> { order.OrderNo }
                    });
                    if (couponRes.Code == Coupon.API.ClientCode.APIClientCode.Success)
                    {
                        var couponList = couponRes.Data;
                        if (couponList != null && couponList.Count > 0)
                        {
                            foreach (var orderItem in orderItemList)
                            {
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
            }
            return orderItemList;
        }
        /// <summary>
        /// 获取礼品兑换记录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<Tuple<long, List<GiftRefundOrder>>> GetRefundOrderList(long mallID, DateTime? startTime, DateTime? endTime, string keyWord, DateTime? refundStartTime, DateTime? refundEndTime, string refundNo, string orderNo, string mobile, GiftPayType? giftPayType, RefundOrderStatus? status, int pageIndex , int pageSize )
        {
            return await giftRefundOrderRepo.GetList(mallID, startTime, endTime, keyWord, refundStartTime, refundEndTime, refundNo, orderNo, mobile, giftPayType, status, pageIndex,pageSize);
        }

        /// <summary>
        /// 获取礼品兑换记录(不分页)
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<List<GiftRefundOrder>> GetRefundOrderListNoPage(long mallID, DateTime? startTime, DateTime? endTime, string keyWord, DateTime? refundStartTime, DateTime? refundEndTime, string refundNo, string orderNo, string mobile, GiftPayType? giftPayType, RefundOrderStatus? status)
        {
            return await giftRefundOrderRepo.GetListNoPage(mallID, startTime, endTime, keyWord, refundStartTime, refundEndTime, refundNo, orderNo, mobile, giftPayType, status);
        }

        /// <summary>
        /// 获取退单日志
        /// </summary>
        /// <param name="oid"></param>
        /// <returns></returns>
        public static async Task<List<GiftRefundOrderLog>> GetLogListByOID(long rId)
        {
            return await giftRefundOrderLogRepo.GetListAsync(GiftRefundOrderLogRepo.Filter.Where(e => e.RefundID == rId), sort: GiftRefundOrderLogRepo.Sort.Ascending(e => e.ID));
        }

        /// <summary>
        /// 添加退单日志
        /// </summary>
        /// <param name="log"></param>
        /// <returns></returns>
        public static async Task InsertAsync(GiftRefundOrderLog log)
        {
            await giftRefundOrderLogRepo.InsertAsync(log);
        }

        /// <summary>
        /// 查询订单
        /// </summary>
        /// <param name="oid"></param>
        /// <returns></returns>
        public static async Task<GiftRefundOrder> GetRefundOrder(long mallId,long rId)
        {
            return await giftRefundOrderRepo.GetAsync(x=>x.MallID== mallId&&x.ID==rId, readPreference: ReadPreference.Primary);
        }
        /// <summary>
        /// 变更退单状态
        /// </summary>
        /// <param name="rId">退单ID</param>
        /// <param name="optype">操作类型</param>
        /// 1:标记退积分
        /// 2:标记退金额
        /// 3:标记退资格
        /// 4:标记退金额优惠
        /// 5:标记退券
        /// 6:重新发起退款
        /// <returns></returns>
        public static async Task<Tuple<bool,string>> UpdateRefundOrder(long mallId,long rId, int optype)
        {
            var refundOrder = await GetRefundOrder(mallId,rId);
            if (refundOrder == null)
            {
                return new Tuple<bool, string>(false, "当前操作的礼品退单不存在!");
            }
            switch (optype)
            {
                case 1:
                    if (refundOrder.ReturnBonusStatus!=ReturnStatus.ReturnedFail) {
                        return new Tuple<bool, string>(false, "该退单的退积分状态不允许标记！");
                    }
                    refundOrder=await giftRefundOrderRepo.FindOneAndUpdateAsync(Builders<GiftRefundOrder>.Filter.Where(x => x.ID == rId), Builders<GiftRefundOrder>.Update.Set(x => x.ReturnBonusStatus, ReturnStatus.Returned));
                    break;
                case 2:
                    if (refundOrder.ReturnAmountStatus != ReturnStatus.ReturnedFail)
                    {
                        return new Tuple<bool, string>(false, "该退单的退金额状态不允许标记！");
                    }
                    refundOrder=await giftRefundOrderRepo.FindOneAndUpdateAsync(Builders<GiftRefundOrder>.Filter.Where(x => x.ID == rId), Builders<GiftRefundOrder>.Update.Set(x => x.ReturnAmountStatus, ReturnStatus.Returned));
                    break;
                case 3:
                    if (refundOrder.ReturnDiscountCoreStatus != ReturnStatus.ReturnedFail)
                    {
                        return new Tuple<bool, string>(false, "该退单的退参与次数状态不允许标记！");
                    }
                    refundOrder=await giftRefundOrderRepo.FindOneAndUpdateAsync(Builders<GiftRefundOrder>.Filter.Where(x => x.ID == rId), Builders<GiftRefundOrder>.Update.Set(x => x.ReturnDiscountCoreStatus, ReturnStatus.Returned));
                    break;
                case 4:
                    if (refundOrder.ReturnDiscountStatus != ReturnStatus.ReturnedFail)
                    {
                        return new Tuple<bool, string>(false, "该退单的退金额优惠状态不允许标记！");
                    }
                    refundOrder=await giftRefundOrderRepo.FindOneAndUpdateAsync(Builders<GiftRefundOrder>.Filter.Where(x => x.ID == rId), Builders<GiftRefundOrder>.Update.Set(x => x.ReturnDiscountStatus, ReturnStatus.Returned));
                    break;
                case 5:
                    if (refundOrder.ReturnCouponStatus != ReturnStatus.ReturnedFail)
                    {
                        return new Tuple<bool, string>(false, "该退单的退券状态不允许标记！");
                    }
                    refundOrder=await giftRefundOrderRepo.FindOneAndUpdateAsync(Builders<GiftRefundOrder>.Filter.Where(x => x.ID == rId), Builders<GiftRefundOrder>.Update.Set(x => x.ReturnCouponStatus, ReturnStatus.Returned));
                    break;
                case 6:
                    if (refundOrder.ReturnAmountStatus != ReturnStatus.CreateRefundOrderFail)
                    {
                        return new Tuple<bool, string>(false, "该退单不支持重新发起退款！");
                    }
                    var giftOrder =await  GiftOrderBussiness.GetGiftOrder(refundOrder.OrderId);
                    // 退款
                    var format = "退还金额:{0},创建退款单结果:{1}";
                    var refundAmountStatus = ReturnStatus.CreateRefundOrder;
                    var refundRes = await Mc.PayCenter.Client.PayService.Instance.RefundAsync(new Mc.PayCenter.Protocol.RefundRequest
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
                    refundOrder=await giftRefundOrderRepo.FindOneAndUpdateAsync(Builders<GiftRefundOrder>.Filter.Where(x => x.ID == rId), Builders<GiftRefundOrder>.Update.Set(x => x.ReturnAmountStatus, refundAmountStatus));
                    if (refundOrder.ReturnAmountStatus == ReturnStatus.CreateRefundOrderFail)
                    {
                        return new Tuple<bool, string>(false, "创建退款单失败");
                    }
                    else 
                    {
                        return new Tuple<bool, string>(false, "创建退款单成功");
                    }
                default:
                    return new Tuple<bool, string>(false, "参数异常!");
            }
            if (refundOrder.ReturnBonusStatus == ReturnStatus.ReturnedFail || refundOrder.ReturnAmountStatus == ReturnStatus.ReturnedFail || refundOrder.ReturnDiscountStatus == ReturnStatus.ReturnedFail || refundOrder.ReturnDiscountCoreStatus == ReturnStatus.ReturnedFail)
            {
                refundOrder = await giftRefundOrderRepo.FindOneAndUpdateAsync(Builders<GiftRefundOrder>.Filter.Where(x => x.ID == refundOrder.ID), Builders<GiftRefundOrder>.Update.Set(x => x.Status, RefundOrderStatus.RefundFailed));
            }
            else
            {
                refundOrder = await giftRefundOrderRepo.FindOneAndUpdateAsync(Builders<GiftRefundOrder>.Filter.Where(x => x.ID == refundOrder.ID), Builders<GiftRefundOrder>.Update.Set(x => x.Status, RefundOrderStatus.Refunded));
            }
            return new Tuple<bool, string>(true, "");
        }

        /// <summary>
        /// 标记状态
        /// </summary>
        /// <returns></returns>
        public static async Task<Tuple<bool, string>> MarkStatus(long mallId, long refundId, long operatorId, string Operator, string operationDesc, DateTime refundTime) {
            var refundOrder = await giftRefundOrderRepo.GetAsync(x => x.ID == refundId && x.MallID == mallId);
            if (refundOrder.Status != RefundOrderStatus.RefundFailed&& refundOrder.Status != RefundOrderStatus.WaitRefund)
            {
                return new Tuple<bool, string>(false, "当前退单不支持标记!");
            }
            refundOrder = await giftRefundOrderRepo.UpdateStatus(refundOrder.MallID, refundOrder.ID, RefundOrderStatus.Refunded, "",operateInfo: new OperateInfo()
            {
                OperateTime = DateTime.Now,
                Operator = Operator,
                OperatorId = operatorId,
                Remarks = operationDesc,
            }, refundTime:refundTime);
            if (refundOrder==null) {
                return new Tuple<bool, string>(false, "标记失败!");
            }
            var desc = string.Format("标记已退款，标记方式：{0}", operationDesc);
            await giftRefundOrderLogRepo.AddLog(refundOrder, desc, Operator: Operator, operatorId: operatorId);
            return new Tuple<bool, string>(true,"");
        }
        #region
        /// <summary>
        /// 审核退款
        /// </summary>
        /// <returns></returns>
        public static async Task<Tuple<bool, string>> AuditRefund(long mallId,long refundId,int status,long operatorId,string Operator,string operationDesc)
        {
            var auditRefundRes = await Mc.Gift.Client.APIClient.GetInstance.AuditRefund(new Mc.Gift.ClientApp.Service.ContractModel.AuditRefundRequest()
            {
                RefundId = refundId,
                MallID = mallId,
                Status = status,
                OperationDesc = operationDesc,
                Operator = Operator,
                OperatorId = operatorId,
            });
            if (auditRefundRes.Code==1) {
                return new Tuple<bool, string>(true,"");
            }
            return new Tuple<bool, string>(false, auditRefundRes.Message);
            //   var refundOrder = await giftRefundOrderRepo.GetAsync(x => x.ID == refundId && x.MallID == mallId);
            //   if (refundOrder.Status != RefundOrderStatus.Auditing)
            //   {//不等于审核中
            //       return new Tuple<bool, string>(false, "当前退单不支持审核!");
            //   }
            //   var order = await giftOrderRepo.GetAsync(x => x.ID == refundOrder.OrderId && x.UID == refundOrder.UID && x.MallID == mallId);
            //   if (order == null)
            //   {
            //       return new Tuple<bool, string>(false, "未查询到订单!");
            //   }
            //   if (status == 1)
            //   {
            //       refundOrder.Status = RefundOrderStatus.WaitRefund;
            //       refundOrder.ReturnCouponStatus = ReturnStatus.NoReturn;
            //       #region  券作废
            //       if (order.CouponSendList != null && order.CouponSendList.Count > 0)
            //       {
            //           var cancelByBusinessIDRes = await CancelByBusinessID(refundOrder.MallID, refundOrder.UID, refundOrder.OrderNo, (DataSource)refundOrder.DataSource, 1, Operator);
            //           if (!cancelByBusinessIDRes.Item1)
            //           {
            //               await giftRefundOrderLogRepo.AddLog(refundOrder,
            //$"审核通过,作废券失败:{cancelByBusinessIDRes.Item2}", operatorId: operatorId, Operator: Operator);
            //               return new Tuple<bool, string>(false, cancelByBusinessIDRes.Item2);
            //           }
            //           refundOrder.ReturnCouponStatus = ReturnStatus.Returned;
            //       }
            //       await giftRefundOrderRepo.FindOneAndUpdateAsync(GiftRefundOrderRepo.Filter.Where(e => e.MallID == mallId && e.ID == refundId), GiftRefundOrderRepo.Update.Set(x => x.ReturnCouponStatus, refundOrder.ReturnCouponStatus));
            //       #endregion
            //   }
            //   else if (status == -1)
            //   {
            //       #region  券解冻
            //       if (order.CouponSendList != null && order.CouponSendList.Count > 0)
            //       {
            //           var freezeAndThawRes = await FreezeAndThaw(refundOrder.MallID, refundOrder.UID, refundOrder.OrderNo, (DataSource)refundOrder.DataSource, false, 1, Operator);
            //           if (!freezeAndThawRes.Item1)
            //           {
            //               await giftRefundOrderLogRepo.AddLog(refundOrder,
            //$"审核驳回,解冻券失败:{freezeAndThawRes.Item2}", operatorId: operatorId, Operator: Operator);
            //               return new Tuple<bool, string>(false, freezeAndThawRes.Item2);
            //           }
            //       }
            //       #endregion
            //       refundOrder.Status = RefundOrderStatus.AuditReject;
            //   }
            //   else
            //   {
            //       return new Tuple<bool, string>(false, "参数异常");
            //   }
            //   refundOrder = await giftRefundOrderRepo.UpdateStatus(refundOrder.MallID, refundOrder.ID, refundOrder.Status, "", new OperateInfo()
            //   {
            //       OperateTime = DateTime.Now,
            //       Operator = Operator,
            //       OperatorId = operatorId,
            //       Remarks = operationDesc,
            //   });
            //   await giftRefundOrderLogRepo.AddLog(refundOrder,
            //       $"审核{(status == 1 ? "通过" : "驳回")},审核人：{Operator},{(status == 1 ? "" : $"驳回原因：{operationDesc}")}", "", operatorId, Operator);
            //   await giftOrderItemRepo.UpdateStatus(refundOrder.MallID, refundOrder.OrderId, refundOrder.ID, refundOrder.Status == RefundOrderStatus.WaitRefund ? GiftOrderItemStatus.Refunded : GiftOrderItemStatus.Normal);
            //   if (refundOrder.Status == RefundOrderStatus.WaitRefund)
            //   {
            //       #region 回滚限购
            //       if (!string.IsNullOrEmpty(order.StaticsID))
            //       {
            //           // 还原高级限购
            //           await exchangeStatisticsRepo.UpdateExchangedCountByID(order.StaticsID, -refundOrder.Count);
            //           await giftRefundOrderLogRepo.AddLog(refundOrder, $"还原高级限购：{refundOrder.Count}", "", operatorId, Operator);
            //       }
            //       #endregion
            //       #region 更新订单退款金额
            //       await giftOrderRepo.UpdateRefundAmountAndBonus(order.MallID, order.ID, refundOrder);
            //       #endregion
            //       ExecuteRefund(refundOrder, order);
            //   }
            //   return new Tuple<bool, string>(true, "");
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
        public static Tuple<bool, string> BatchAuditRefund(long mallId, List<long> refundIds, int status, long operatorId, string Operator, string operationDesc)
        {
            //异步运行
            var _ = Task.Run(async () =>
            {
                foreach (var item in refundIds)
                {
                    await AuditRefund(mallId, item, status, operatorId, Operator, operationDesc);
                }
            });
            return new Tuple<bool, string>(true, "提交成功");
        }

        /// <summary>
        ///冻结或解冻已发送的券
        /// </summary>
        /// <returns></returns>
        public static async Task<Tuple<bool, string>> FreezeAndThaw(long mallId, long userId, string businessId, DataSource dataSource, bool isFreeze, long changePeopleId, string changePeople)
        {
            var freezeRes = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.FreezeAndThawV2Async(new Coupon.API.ContractModel.DTO.V2.OperatingCoupon.FreezeAndThawV2Param()
            {
                IsAllSuccess = true,
                MallID = mallId,
               // UserID = userId,
                BussinessID = businessId,
                IsFreeze = isFreeze,
                ChangeChannel = Mc.CouponCenter.Enum.CouponChangeChannelV2.PointsForGift,
                ChangePlatform = ConvertDataSourceToCouponChangePlatform((DataSource)dataSource),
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
        public static async Task<Tuple<bool, string>> CancelByBusinessID(long mallId, long userId, string businessId, DataSource dataSource, long changePeopleId, string changePeople)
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
        private static Mc.CouponCenter.Enum.CouponChangePlatformV2 ConvertDataSourceToCouponChangePlatform(DataSource source)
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
        #endregion

        #region 
        /// <summary>
        /// 执行退款
        /// </summary>
        /// <returns></returns>
        public static void ExecuteRefund(GiftRefundOrder giftRefundOrder, GiftOrder order)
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
                if (giftRefundOrder.ReturnAmountStatus == ReturnStatus.CreateRefundOrder||giftRefundOrder.ReturnAmountStatus== ReturnStatus.CreateRefundOrderFail)
                {
                    return;
                }
                if (giftRefundOrder.ReturnBonusStatus == ReturnStatus.ReturnedFail || giftRefundOrder.ReturnAmountStatus == ReturnStatus.ReturnedFail || giftRefundOrder.ReturnDiscountStatus == ReturnStatus.ReturnedFail || giftRefundOrder.ReturnDiscountCoreStatus == ReturnStatus.ReturnedFail)
                {
                    giftRefundOrder = await giftRefundOrderRepo.FindOneAndUpdateAsync(Builders<GiftRefundOrder>.Filter.Where(x => x.ID == giftRefundOrder.ID), Builders<GiftRefundOrder>.Update.Set(x => x.Status, RefundOrderStatus.RefundFailed));
                }
                else
                {
                    giftRefundOrder = await giftRefundOrderRepo.FindOneAndUpdateAsync(Builders<GiftRefundOrder>.Filter.Where(x => x.ID == giftRefundOrder.ID), Builders<GiftRefundOrder>.Update.Set(x => x.Status, RefundOrderStatus.Refunded).Set(x=>x.RefundTime,DateTime.Now));
                }
            });

        }
        #region 退积分，金额，资格优惠，金额优惠，券
        /// <summary>
        ///退积分
        /// </summary>
        public static async Task ReturnBonus(GiftRefundOrder refundOrder, GiftOrder giftOrder)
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
                        BonusAction =BonusAction.Gift_Redu,
                        RollBackRefID = "gift-new-refund" + refundOrder.ID.ToString(),
                        Bonus = refundOrder.RefundBonus,
                        Reason = refundOrder.GiftName,
                        Other= other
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
        public static async Task ReturnAmount(GiftRefundOrder refundOrder, GiftOrder giftOrder)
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
        public static async Task ReturnDiscountCore(GiftRefundOrder refundOrder, GiftOrder giftOrder)
        {
            var format = "返还参与次数,返还参与次数结果：{0}";
            var desc = "";
            var returnDiscountCoreStatus = ReturnStatus.NoReturn;
            try
            {
                if (refundOrder.DiscountCoreDeduct != null && !string.IsNullOrEmpty(refundOrder.DiscountCoreDeduct.RightsID))
                {
                    returnDiscountCoreStatus = ReturnStatus.Returned;
                    var DiscountRollBackRes = await Mc.Park.DiscountService.Client.ServiceClient.GetInstance.DiscountRollBack(new Park.DiscountService.ContractModel.DiscountCore.RollbackRequest()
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
        public static async Task ReturnDiscount(GiftRefundOrder refundOrder, GiftOrder giftOrder)
        {
            var format = "回滚优惠,回滚优惠结果：{0}";
            var desc = "";
            var returnDiscountStatus = ReturnStatus.NoReturn;
            try
            {
                if (refundOrder.RightsList != null && refundOrder.RightsList.Count > 0)
                {
                    returnDiscountStatus = ReturnStatus.Returned;
                    Park.DiscountCore.ContractModel.RollBackDiscountResponse rollbackRes = await Mc.Park.DiscountCore.Client.ServiceClient.GetInstance.RollBackDiscounts(new Park.DiscountCore.ContractModel.RollBackDiscountRequest()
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
                        desc = string.Format(format, "失败："+rollbackRes.Message);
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

    }
}
