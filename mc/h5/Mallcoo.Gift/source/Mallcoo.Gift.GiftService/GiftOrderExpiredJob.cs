using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Quartz;
using MongoDB.Repository;
using Mc.Gift.MP.Repository;
using Mc.Gift.Entity;
using MongoDB.Driver;
using Mc.Gift.Enum;
using Mc.PayCenter.Protocol;
using Mc.Coupon.API.ContractModel.DTO.V1.PutIn;
using Mc.ClientUser.Service.ContractModel;
using Newtonsoft.Json;
using Mc.Gift.ClientApp.Repository;

namespace Mallcoo.Gift.GiftService
{
    /// <summary>
    /// 支付订单过期服务
    /// </summary>
    [DisallowConcurrentExecutionAttribute]
    public class GiftOrderExpiredJob : IJob
    {
        log4net.ILog log = log4net.LogManager.GetLogger("");

        private MallGiftConfigRepo mallGiftConfigRepo = RepositoryContainer.Resolve<MallGiftConfigRepo>();

        private GiftOrderRepo giftOrderRepo = RepositoryContainer.Resolve<GiftOrderRepo>();

        private GiftOrderLogRepo giftOrderLogRepo = RepositoryContainer.Resolve<GiftOrderLogRepo>();

        private GiftInfoRepo giftInfoRepo = RepositoryContainer.Resolve<GiftInfoRepo>();

        private ExchangeStatisticsRepo exchangeStatisticsRepo = RepositoryContainer.Resolve<ExchangeStatisticsRepo>();

        private AutoIncrementedRepo autoIncrementedRepo = new AutoIncrementedRepo();


        /// <summary>
        /// 执行任务
        /// </summary>
        /// <param name="context"></param>
        public async void Execute(IJobExecutionContext context)
        {
            try
            {
                await DoGiftOrderExpired();
            }
            catch (Exception ex)
            {
                log.Error(ex.Message);
            }
        }

        public async Task DoGiftOrderExpired()
        {
            // 查询支付状态 为未支付 已超时的礼品订单(正序排列 一次取20条,超时时间暂定15分钟)
            var orderList = await giftOrderRepo.GetListAsync(GiftOrderRepo.Filter.Where(e => e.GiftPayType == Mc.Gift.Enum.GiftPayType.MixedPayment
                                    && e.ReTryTimes < 3 && e.PayStatus == Mc.Gift.Enum.OrderPayStatus.UnPay && e.CreateTime >= DateTime.Now.AddDays(-10) && e.CreateTime <= DateTime.Now.AddMinutes(-20)
                                    && e.ReduceFeeStatus == Mc.Gift.Enum.ReduceFeeStatus.Reduced && e.Status != OrderStatus.Failed && e.GiftType == GiftType.MallCooGift),
                                        sort: GiftOrderRepo.Sort.Ascending(e => e.ReTryTimes), limit: 20);
            // 设置支付状态 为 已超时 库存还原  积分退还  参与次数归还  优惠
            log.Error("混合支付过期数量-"+ orderList.Count);
            #region 积分增减接口参数
            foreach (var order in orderList)
            {
                
                try
                {
                    order.PayStatus = OrderPayStatus.Timeout;
                    if (order.RealFee > 0)
                    {
                        var gift = await giftInfoRepo.GetAsync(e => e.MallID == order.MallID && e.ID == order.GiftID);
                        var other = "";
                        if (gift != null && (!string.IsNullOrEmpty(gift.Remark) || !string.IsNullOrEmpty(gift.ItemNo)))
                        {
                            other = JsonConvert.SerializeObject(new
                            {
                                Name = gift.Name,
                                PromotionID = gift.Remark,
                                Worth = gift.MarketPrice.HasValue ? gift.MarketPrice.Value : 0,
                                IncrementedNo = string.Format("{0:0000}", autoIncrementedRepo.GetIncrementedNo(order.MallID)),
                                ItemNo = gift.ItemNo,
                                Count = order.RealCount//数量
                            });
                        }
                        // 1 退换积分
                        //var modifyBonusParam = new Mc.ClientUser.Service.ContractModel.BonusPostRequest
                        //{
                        //    Bonus = order.RealFee,
                        //    BonusAction = Mc.ClientUser.Enum.BonusAction.GiftReturn,
                        //    BonusTime = DateTime.Now,
                        //    CreatorID = order.UID,
                        //    Creator = order.UserName,
                        //    MallID = order.MallID,
                        //    Reason = order.GiftName,
                        //    UserID = order.UID,
                        //    Cost = 0,
                        //    Pwd = "",
                        //    RefID = "gift-new-" + order.ID.ToString() + "-r"
                        //};
                        //var addRet = await Mc.ClientUser.Service.Client.APIClient.GetInstance.ModifyVipBonusAsync(modifyBonusParam);
                        var addRet = await Mc.ClientUser.Service.Client.APIClient.GetInstance.ModifyVipBonusRevokeAsync(new ModifyVipBonusRevokeRequest()
                        {
                            AppChannelID = "",
                            AppChannelName = "",
                            BusinessSourceID = 2,
                            MallID = order.MallID,
                            UserID = order.UID,
                            RefID = "gift-new-" + order.ID.ToString(),
                            BonusAction = Mc.ClientUser.Enum.BonusAction.Gift_Redu,
                            RollBackRefID = "gift-new-" + order.ID.ToString() + "-r",
                            Bonus = order.RealFee,
                            Reason = order.GiftName,
                            Other= other,
                        });
                        if (addRet.Code == 1)
                        {
                            await CommonService.InsertLog(order, GiftOrderLogStatus.ReturnFeeSuccess, Newtonsoft.Json.JsonConvert.SerializeObject(addRet), "积分返还成功", "订单超时退积分服务");
                            order.ReduceFeeStatus = ReduceFeeStatus.Returned;
                        }
                        else if (addRet.Code == 3)
                        {
                            await CommonService.InsertLog(order, GiftOrderLogStatus.ReturnFeeSuccess, Newtonsoft.Json.JsonConvert.SerializeObject(addRet), "积分已返还,无需重复返还", "订单超时退积分服务");
                            order.ReduceFeeStatus = ReduceFeeStatus.Returned;
                        }
                        else
                        {
                            await CommonService.InsertLog(order, GiftOrderLogStatus.ReturnFeeFail, Newtonsoft.Json.JsonConvert.SerializeObject(addRet), "积分返还失败", "订单超时退积分服务");
                        }
                    }
                    //退还参与次数
                    if (order.DiscountCoreDeductStatus == DiscountCoreDeductStatus.Deducted && order.DiscountCoreDeduct != null)
                    {
                        try
                        {
                            var DiscountRollBackRes = await Mc.Park.DiscountService.Client.ServiceClient.GetInstance.DiscountRollBack(new Mc.Park.DiscountService.ContractModel.DiscountCore.RollbackRequest()
                            {
                                BusinessID = order.GiftID.ToString(),
                                MallID = order.MallID,
                                BusiType = Mc.Park.Enum.QualificationDiscount.BusiType.ExchangeGift,
                                SceneID = Mc.Park.Enum.QualificationDiscount.SceneType.PointExchange,
                                SerialNo = order.DiscountCoreDeduct.SerialNo,
                                UID = order.UID,
                                CardNo = order.CardNo,
                                Mobile = order.Mobile,
                                RightsID=order.DiscountCoreDeduct.RightsID
                            });
                            if (DiscountRollBackRes.Code == 1 && DiscountRollBackRes.Data != null)
                            {
                                if (!DiscountRollBackRes.Data.IsSuc)
                                {
                                    await CommonService.InsertLog(order, GiftOrderLogStatus.ReturnFeeSuccess, Newtonsoft.Json.JsonConvert.SerializeObject(DiscountRollBackRes), "参与次数返还失败-" + DiscountRollBackRes.Data.Msg, "订单超时退积分服务");
                                    order.DiscountCoreDeductStatus = DiscountCoreDeductStatus.ReturnFail;
                                }
                                else
                                {
                                    await CommonService.InsertLog(order, GiftOrderLogStatus.ReturnFeeSuccess, Newtonsoft.Json.JsonConvert.SerializeObject(DiscountRollBackRes), "参与次数返还成功", "订单超时退积分服务");
                                    order.DiscountCoreDeductStatus = DiscountCoreDeductStatus.Return;
                                    order.DiscountCoreDeduct.OrderRecord = DiscountRollBackRes.Data.OrderRecord;
                                }
                            }
                            else
                            {
                                await CommonService.InsertLog(order, GiftOrderLogStatus.ReturnFeeSuccess, Newtonsoft.Json.JsonConvert.SerializeObject(DiscountRollBackRes), "参与次数返还失败-" + DiscountRollBackRes.Message??"无", "订单超时退积分服务");
                                order.DiscountCoreDeductStatus = DiscountCoreDeductStatus.ReturnFail;
                            }

                        }
                        catch (Exception ex)
                        {
                            await CommonService.InsertLog(order, GiftOrderLogStatus.ReturnFeeSuccess, Newtonsoft.Json.JsonConvert.SerializeObject(ex.Message), "参与次数返还出现异常", "订单超时退积分服务");
                            order.DiscountCoreDeductStatus = DiscountCoreDeductStatus.ReturnTimeout;
                        }
                    }
                    //返回优惠金额
                    if (order.RightsList != null && order.RightsList.Count > 0 && order.DiscountDeductStatus == DiscountDeductStatus.Deducted) //没有发券且扣除成功，则退还次数
                    {
                        try
                        {
                            Mc.Park.DiscountCore.ContractModel.RollBackDiscountResponse rollbackRes = await Mc.Park.DiscountCore.Client.ServiceClient.GetInstance.RollBackDiscounts(new Mc.Park.DiscountCore.ContractModel.RollBackDiscountRequest()
                            {
                                MallID = order.MallID,//商场ID，必填
                                BusiType = 4,//业务在优惠核心唯一标识字段（车场为0,电商为1），必填
                                BusinessID = order.ID.ToString(),// 业务订单唯一标识 (车场)，必填
                                UID = order.UID//用户ID，必填
                            });
                            if (rollbackRes.Code == 1 && rollbackRes.Data != null)
                            {
                                if (!rollbackRes.Data.IsSuc)
                                {
                                    await CommonService.InsertLog(order, GiftOrderLogStatus.DiscountReturnFail, Newtonsoft.Json.JsonConvert.SerializeObject(rollbackRes), "优惠返还失败", "订单超时服务");
                                    order.DiscountDeductStatus = DiscountDeductStatus.ReturnFail;
                                }
                                else
                                {
                                    await CommonService.InsertLog(order, GiftOrderLogStatus.DiscountReturnSuccess, Newtonsoft.Json.JsonConvert.SerializeObject(rollbackRes), "优惠返还成功", "订单超时服务");
                                    order.DiscountDeductStatus = DiscountDeductStatus.Return;
                                }
                            }
                            else
                            {
                                await CommonService.InsertLog(order, GiftOrderLogStatus.DiscountReturnFail, Newtonsoft.Json.JsonConvert.SerializeObject(rollbackRes), "优惠返还失败" + rollbackRes.Message ?? "无", "订单超时服务");
                                order.DiscountDeductStatus = DiscountDeductStatus.DeductFail;
                            }

                        }
                        catch (Exception ex)
                        {
                            await CommonService.InsertLog(order, GiftOrderLogStatus.DiscountReturnTimeout, Newtonsoft.Json.JsonConvert.SerializeObject(ex.Message), "优惠返还出现异常", "订单超时服务");
                            order.DiscountDeductStatus = DiscountDeductStatus.ReturnTimeout;
                        }
                    }
                    // 如果订单支付成功,就发起退款
                    if (!string.IsNullOrEmpty(order.PayOrderId))
                    {
                        // 支付单信息
                        var payOrderRes = await Mc.PayCenter.Client.PayService.Instance.OrderQueryAsync(new Mc.PayCenter.Protocol.OrderQueryRequest
                        {
                            MallId = order.MallID,
                            OrderNo = order.PayOrderId
                        });
                        if (payOrderRes.Code == 1 && payOrderRes.Data.PayOrderState == Mc.PayCenter.Enum.PayState.Success)
                        {
                            // 发起退款
                            var refundOrderTradeNo = "tde_refund_" + order.OrderTradeNo;
                            var refundRes = await Mc.PayCenter.Client.PayService.Instance.RefundAsync(new RefundRequest
                            {
                                Amount = (decimal)payOrderRes.Data.PayOrderAmount,
                                OperatorName = "mc_phq10083",
                                OperatorUserId = 18140,
                                OrderNo = order.PayOrderId,
                                RefundDes = "订单超时关闭,自动退款",
                                RefundNo = refundOrderTradeNo
                            });
                            if (refundRes.Code == 1)
                            {
                                // 更新退款状态 及 退款单号
                                await giftOrderRepo.FindOneAndUpdateAsync(GiftOrderRepo.Filter.Where(e => e.ID == order.ID), GiftOrderRepo.Update
                                    .Set(e => e.PayStatus, OrderPayStatus.Refunding).Set(e => e.RefundOrderTradeNo, refundOrderTradeNo));
                                await CommonService.InsertLog(order, GiftOrderLogStatus.PayRefund, 
                                    Newtonsoft.Json.JsonConvert.SerializeObject(refundRes.Data), 
                                    $"订单{order.OrderNo}退款单创建成功", "订单超时退积分服务");
                                order.PayStatus = OrderPayStatus.Refunding;
                            }
                            else
                            {
                                await giftOrderRepo.FindOneAndUpdateAsync(GiftOrderRepo.Filter.Where(e => e.ID == order.ID), GiftOrderRepo.Update
                                    .Set(e => e.PayStatus, OrderPayStatus.RefundFail).Set(e => e.RefundOrderTradeNo, refundOrderTradeNo));
                                await CommonService.InsertLog(order, GiftOrderLogStatus.PayRefund,
                                    Newtonsoft.Json.JsonConvert.SerializeObject(refundRes.Data),
                                    $"订单{order.OrderNo}退款单创建失败", "订单超时退积分服务");
                                order.PayStatus = OrderPayStatus.RefundFail;
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    log.Error($"礼品兑礼增减积分超时,退积分服务异常({order.ID})：{ex.ToString()}");
                    await CommonService.InsertLog(order, GiftOrderLogStatus.ReturnFeeFail, ex.ToString(), "积分返还出现异常", "订单超时退积分服务");
                }
                finally
                {
                    // 2 状态
                    var updator = Builders<GiftOrder>.Update.Set(e => e.UpdateTime, DateTime.Now)
                                 .Set(e => e.ReduceFeeStatus, order.ReduceFeeStatus)
                                 .Set(e => e.PayStatus, order.PayStatus)
                                 .Set(e => e.Status, OrderStatus.Failed)
                                 .Set(e=>e.DiscountCoreDeductStatus, order.DiscountCoreDeductStatus)
                                  .Set(e => e.DiscountDeductStatus, order.DiscountDeductStatus)
                                 .Set(e=>e.DiscountCoreDeduct, order.DiscountCoreDeduct)
                                .Inc(e => e.ReTryTimes, 1);
                    await giftOrderRepo.FindOneAndUpdateAsync(GiftOrderRepo.Filter.Where(e => e.ID == order.ID), updator);
                    // 还原礼品库存
                    if((order.ReduceFeeStatus == ReduceFeeStatus.Returned || order.RealFee == 0)&&(order.DiscountCoreDeductStatus== DiscountCoreDeductStatus.Return|| order.DiscountCoreDeductStatus == DiscountCoreDeductStatus.Un) && (order.DiscountDeductStatus == DiscountDeductStatus.Return || order.DiscountDeductStatus == DiscountDeductStatus.Un))
                    {
                        var gift = await giftInfoRepo.GetAsync(order.GiftID);
                        if (gift.LimitStockType == LimitStockType.None)
                        {
                            gift = await giftInfoRepo.UpdateCouponCount(order.GiftID, -order.RealCount);
                        }
                        else
                        {
                            gift = await giftInfoRepo.UpdateCouponCount(order.GiftID, -order.RealCount, GenerateDateTime(order.CreateTime, gift.LimitStockType));
                        }
                        if (DateTime.Now <= new DateTime(2020, 9, 28))
                        {
                            log.Error($"礼品限购还原-{order.GiftID}-{order.ID}-{order.StaticsID}");
                        }
                        if (!string.IsNullOrEmpty(order.StaticsID))
                        {
                            // 还原限购信息
                            try
                            {
                                var statistics = await exchangeStatisticsRepo.UpdateExchangedCountByID(order.StaticsID, -order.RealCount);
                                if (DateTime.Now <= new DateTime(2020, 9, 28))
                                {
                                    log.Error($"礼品限购还原结果-{order.GiftID}-{order.ID}-{order.StaticsID}-{statistics?.Count}");
                                }
                            }
                            catch (Exception ex)
                            {
                                log.Error($"礼品限购还原异常-{order.GiftID}-{order.ID}-{order.StaticsID}-{ex.ToString()}");
                            }
                        }
                        if(gift!=null&& gift.Status == GiftStatus.Deleted && !string.IsNullOrEmpty(gift.CardVoucherRealID))
                        {
                            // 退还投放库存
                            // 多券处理
                            var pubInCoupons = new List<PutInCouponEntity>();
                            if (gift.VoucherCoupons == null)
                            {
                                pubInCoupons.Add(new PutInCouponEntity
                                {
                                    CardVoucherRuleID = gift.CardVoucherRuleID,
                                    IsEDMaxGetInfinite = true,
                                    IsEPMaxGetInfinite = true,
                                    ID = long.Parse(gift.CardVoucherRealID),
                                    StoreCount = -order.RealCount,
                                    EDMaxGet = 1,
                                    EPMaxGet = 1,
                                    PutInChannelID = 10,
                                    ThirdPartyID = gift.ID,
                                    ThirdPartyItemID = gift.ItemNo,
                                    ThirdPartyName = gift.Name,
                                    Type = Mc.CardVoucher.Enum.CardVoucherType.ExchangeVoucher,
                                });
                            }
                            else
                            {
                                foreach (var coupon in gift.VoucherCoupons)
                                {
                                    pubInCoupons.Add(new  PutInCouponEntity
                                    {
                                        CardVoucherRuleID = long.Parse(coupon.ID),
                                        IsEDMaxGetInfinite = true,
                                        IsEPMaxGetInfinite = true,
                                        ID = long.Parse(coupon.CardVoucherRealID),
                                        StoreCount = (-order.RealCount * coupon.Count),
                                        EDMaxGet = 1,
                                        EPMaxGet = 1,
                                        PutInChannelID = 10,
                                        ThirdPartyID = gift.ID,
                                        ThirdPartyItemID = coupon.ID + gift.ItemNo,
                                        ThirdPartyName = gift.Name,
                                        Type = Mc.CardVoucher.Enum.CardVoucherType.ExchangeVoucher,
                                    });
                                    coupon.LockCount -= order.RealCount * coupon.Count;
                                }
                            }


                            var voucherRes = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.PutInCouponBatch(new Mc.Coupon.API.ContractModel.DTO.V1.PutIn.PutInCouponsParam
                            {
                                UpdatePutInCoupon = pubInCoupons,
                                MallID = gift.MallID.Value,
                                UserID = gift.CreatorID,
                                UserName = gift.Creator,
                            });
                            if (voucherRes.Code != Mc.Coupon.API.ClientCode.APIClientCode.Success)
                            {
                                await CommonService.InsertLog(order, GiftOrderLogStatus.SendCouponFail, voucherRes.Message,
                                    $"还原投放券投放库存失败", "订单超时退积分服务");
                            }
                            else
                            {
                                await CommonService.InsertLog(order, GiftOrderLogStatus.SendCouponFail, voucherRes.Message,
                                    $"还原投放券投放库存成功", "订单超时退积分服务");
                            }
                        }
                        await CommonService.InsertLog(order, GiftOrderLogStatus.SendCouponFail, "",
                                    $"还原礼品库存成功", "订单超时退积分服务");
                    }
                }
            }
            #endregion
        }
        /// <summary>
        /// 生成高级限购日期区间
        /// </summary>
        /// <param name="giftInfo"></param>
        /// <returns></returns>
        private Tuple<DateTime, DateTime> GenerateDateTime(DateTime datetime,LimitStockType limitStockType)
        {
            DateTime? startTime = null;// 00:00:00
            DateTime? endTime = null;// 23:59:59
            startTime = datetime.Date;// 00:00:00
            endTime = startTime.Value.AddDays(1);// 23:59:59
            if (limitStockType == LimitStockType.Weekly)
            {
                int weekNow = getWeekNow(startTime.Value.DayOfWeek);//从周日始至周六止[0-6]) 
                endTime = startTime.Value.AddDays(8 - weekNow);
                startTime = endTime.Value.AddDays(-7);
            }
            else if (limitStockType == LimitStockType.Monthly)
            {
                startTime = startTime.Value.AddDays(1 - startTime.Value.Day);
                endTime = startTime.Value.AddMonths(1);
            }
            // 已领取数量
            return new Tuple<DateTime, DateTime>(startTime.Value, endTime.Value);
        }

        private int getWeekNow(DayOfWeek DayOfWeek)
        {
            switch (DayOfWeek)
            {
                case DayOfWeek.Sunday:
                    return 7;
                case DayOfWeek.Monday:
                    return 1;
                case DayOfWeek.Tuesday:
                    return 2;
                case DayOfWeek.Wednesday:
                    return 3;
                case DayOfWeek.Thursday:
                    return 4;
                case DayOfWeek.Friday:
                    return 5;
                case DayOfWeek.Saturday:
                    return 6;
                default:
                    return 0;
            }

        }

    }
}
