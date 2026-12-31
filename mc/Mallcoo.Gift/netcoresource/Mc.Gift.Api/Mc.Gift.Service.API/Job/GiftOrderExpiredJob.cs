using Mc.ClientUser.Service.ContractModel;
using Mc.Coupon.API.ContractModel.DTO.V1.PutIn;
using Mc.CouponCenter.Enum;
using Mc.Gift.ClientApp.Repository;
using Mc.Gift.Entity;
using Mc.Gift.Enum;
using Mc.Gift.Repository;
using Mc.PayCenter.Protocol.Std;
using MongoDB.Driver;
using Newtonsoft.Json;
using NLog;

namespace Mc.Gift.Service.API.Job
{
    public class GiftOrderExpiredJob
    {
        private Logger _log;
        private MallGiftConfigRepo _mallGiftConfigRepo;

        private GiftOrderRepo _giftOrderRepo;

        private GiftOrderLogRepo _giftOrderLogRepo;

        private GiftInfoRepo _giftInfoRepo;

        private ExchangeStatisticsRepo _exchangeStatisticsRepo;

        private AutoIncrementedRepo _autoIncrementedRepo;
        private CommonService _commonService;

        public GiftOrderExpiredJob(MallGiftConfigRepo mallGiftConfigRepo, GiftOrderRepo giftOrderRepo, GiftOrderLogRepo giftOrderLogRepo, GiftInfoRepo giftInfoRepo, ExchangeStatisticsRepo exchangeStatisticsRepo, AutoIncrementedRepo autoIncrementedRepo, CommonService commonService)
        {
            this._log = Mallcoo.Extensions.NLogFactory.Instance; 
            this._mallGiftConfigRepo = mallGiftConfigRepo;
            this._giftOrderRepo = giftOrderRepo;
            this._giftOrderLogRepo = giftOrderLogRepo;
            this._giftInfoRepo = giftInfoRepo;
            this._exchangeStatisticsRepo = exchangeStatisticsRepo;
            this._autoIncrementedRepo = autoIncrementedRepo;
           this. _commonService = commonService;
        }

        /// <summary>
        /// 执行任务
        /// </summary>
        /// <param name="context"></param>
        public async Task Execute()
        {
            try
            {
                await DoGiftOrderExpired();
            }
            catch (Exception ex)
            {
                _log.Error(ex.Message);
            }
        }

        public async Task DoGiftOrderExpired()
        {
            // 查询支付状态 为未支付 已超时的礼品订单(正序排列 一次取20条,超时时间暂定15分钟)
            var orderList = await _giftOrderRepo.GetListAsync(GiftOrderRepo.Filter.Where(e => e.GiftPayType == Mc.Gift.Enum.GiftPayType.MixedPayment
                                    && e.ReTryTimes < 3 && e.PayStatus == Mc.Gift.Enum.OrderPayStatus.UnPay && e.CreateTime >= DateTime.Now.AddDays(-10) && e.CreateTime <= DateTime.Now.AddMinutes(-20)
                                    && e.ReduceFeeStatus == Mc.Gift.Enum.ReduceFeeStatus.Reduced && e.Status != OrderStatus.Failed && e.GiftType == GiftType.MallCooGift),
                                        sort: GiftOrderRepo.Sort.Ascending(e => e.ReTryTimes), limit: 20);
            // 设置支付状态 为 已超时 库存还原  积分退还  参与次数归还  优惠
            _log.Info("混合支付过期数量-" + orderList.Count);
            #region 积分增减接口参数
            foreach (var order in orderList)
            {
                var gift = await _giftInfoRepo.GetAsync(e => e.MallID == order.MallID && e.ID == order.GiftID);
                try
                {
                    order.PayStatus = OrderPayStatus.Timeout;
                    if (order.RealFee > 0)
                    {
                       
                        var other = "";
                        if (gift != null && (!string.IsNullOrEmpty(gift.Remark) || !string.IsNullOrEmpty(gift.ItemNo)))
                        {
                            other = JsonConvert.SerializeObject(new
                            {
                                Name = gift.Name,
                                PromotionID = gift.Remark,
                                Worth = gift.MarketPrice.HasValue ? gift.MarketPrice.Value : 0,
                                IncrementedNo = string.Format("{0:0000}", _autoIncrementedRepo.GetIncrementedNo(order.MallID)),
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
                            Other = other,
                        });
                        if (addRet.Code == 1)
                        {
                            await _commonService.InsertLog(order, GiftOrderLogStatus.ReturnFeeSuccess, Newtonsoft.Json.JsonConvert.SerializeObject(addRet), "积分返还成功", "订单超时退积分服务-tsp");
                            order.ReduceFeeStatus = ReduceFeeStatus.Returned;
                        }
                        else if (addRet.Code == 3)
                        {
                            await _commonService.InsertLog(order, GiftOrderLogStatus.ReturnFeeSuccess, Newtonsoft.Json.JsonConvert.SerializeObject(addRet), "积分已返还,无需重复返还", "订单超时退积分服务-tsp");
                            order.ReduceFeeStatus = ReduceFeeStatus.Returned;
                        }
                        else
                        {
                            await _commonService.InsertLog(order, GiftOrderLogStatus.ReturnFeeFail, Newtonsoft.Json.JsonConvert.SerializeObject(addRet), "积分返还失败", "订单超时退积分服务-tsp");
                        }
                    }
                    //退还参与次数
                    if (order.DiscountCoreDeductStatus == DiscountCoreDeductStatus.Deducted && order.DiscountCoreDeduct != null)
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
                            if (DiscountRollBackRes.Code == 1 && DiscountRollBackRes.Data != null)
                            {
                                if (!DiscountRollBackRes.Data.IsSuc)
                                {
                                    await _commonService.InsertLog(order, GiftOrderLogStatus.ReturnFeeSuccess, Newtonsoft.Json.JsonConvert.SerializeObject(DiscountRollBackRes), "参与次数返还失败-" + DiscountRollBackRes.Data.Msg, "订单超时退积分服务-tsp");
                                    order.DiscountCoreDeductStatus = DiscountCoreDeductStatus.ReturnFail;
                                }
                                else
                                {
                                    await _commonService.InsertLog(order, GiftOrderLogStatus.ReturnFeeSuccess, Newtonsoft.Json.JsonConvert.SerializeObject(DiscountRollBackRes), "参与次数返还成功", "订单超时退积分服务-tsp");
                                    order.DiscountCoreDeductStatus = DiscountCoreDeductStatus.Return;
                                    order.DiscountCoreDeduct.OrderRecord = DiscountRollBackRes.Data.OrderRecord;
                                }
                            }
                            else
                            {
                                await _commonService.InsertLog(order, GiftOrderLogStatus.ReturnFeeSuccess, Newtonsoft.Json.JsonConvert.SerializeObject(DiscountRollBackRes), "参与次数返还失败-" + DiscountRollBackRes.Message ?? "无", "订单超时退积分服务-tsp");
                                order.DiscountCoreDeductStatus = DiscountCoreDeductStatus.ReturnFail;
                            }

                        }
                        catch (Exception ex)
                        {
                            await _commonService.InsertLog(order, GiftOrderLogStatus.ReturnFeeSuccess, Newtonsoft.Json.JsonConvert.SerializeObject(ex.Message), "参与次数返还出现异常", "订单超时退积分服务-tsp");
                            order.DiscountCoreDeductStatus = DiscountCoreDeductStatus.ReturnTimeout;
                        }
                    }
                    //返回优惠金额
                    if (order.RightsList != null && order.RightsList.Count > 0 && order.DiscountDeductStatus == DiscountDeductStatus.Deducted) //没有发券且扣除成功，则退还次数
                    {
                        try
                        {
                            Mc.Park.DiscountService.ContractModel.RollBackDiscountResponse rollbackRes = await Mc.DiscountCore.Client.ServiceClient.GetInstance.RollBackDiscounts(new Mc.Park.DiscountService.ContractModel.RollBackDiscountRequest()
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
                                    await _commonService.InsertLog(order, GiftOrderLogStatus.DiscountReturnFail, Newtonsoft.Json.JsonConvert.SerializeObject(rollbackRes), "优惠返还失败", "订单超时服务-tsp");
                                    order.DiscountDeductStatus = DiscountDeductStatus.ReturnFail;
                                }
                                else
                                {
                                    await _commonService.InsertLog(order, GiftOrderLogStatus.DiscountReturnSuccess, Newtonsoft.Json.JsonConvert.SerializeObject(rollbackRes), "优惠返还成功", "订单超时服务-tsp");
                                    order.DiscountDeductStatus = DiscountDeductStatus.Return;
                                }
                            }
                            else
                            {
                                await _commonService.InsertLog(order, GiftOrderLogStatus.DiscountReturnFail, Newtonsoft.Json.JsonConvert.SerializeObject(rollbackRes), "优惠返还失败" + rollbackRes.Message ?? "无", "订单超时服务-tsp");
                                order.DiscountDeductStatus = DiscountDeductStatus.DeductFail;
                            }

                        }
                        catch (Exception ex)
                        {
                            await _commonService.InsertLog(order, GiftOrderLogStatus.DiscountReturnTimeout, Newtonsoft.Json.JsonConvert.SerializeObject(ex.Message), "优惠返还出现异常", "订单超时服务-tsp");
                            order.DiscountDeductStatus = DiscountDeductStatus.ReturnTimeout;
                        }
                    }
                    // 如果订单支付成功,就发起退款
                    if (!string.IsNullOrEmpty(order.PayOrderId))
                    {
                        // 支付单信息
                        var payOrderRes = await Mc.PayCenter.Client.PayService.Instance.OrderQueryAsync(new Mc.PayCenter.Protocol.Std.OrderQueryRequest
                        {
                            MallId = order.MallID,
                            OrderNo = order.PayOrderId
                        });
                        if (payOrderRes.Code == 1 && payOrderRes.Data.PayOrderState == Mc.PayCenter.Enum.Std.PayState.Success)
                        {
                            // 发起退款
                            var refundOrderTradeNo = "tde_refund_" + order.OrderTradeNo;
                            var refundRes = await Mc.PayCenter.Client.PayService.Instance.RefundAsync(new RefundRequest
                            {
                                Amount = (decimal)payOrderRes.Data.PayOrderAmount,
                                OperatorName = "礼品系统-tsp",
                                OperatorUserId = 18140,
                                OrderNo = order.PayOrderId,
                                RefundDes = "订单超时关闭,自动退款",
                                RefundNo = refundOrderTradeNo
                            });
                            if (refundRes.Code == 1)
                            {
                                // 更新退款状态 及 退款单号
                                await _giftOrderRepo.FindOneAndUpdateAsync(GiftOrderRepo.Filter.Where(e => e.ID == order.ID), GiftOrderRepo.Update
                                    .Set(e => e.PayStatus, OrderPayStatus.Refunding).Set(e => e.RefundOrderTradeNo, refundOrderTradeNo));
                                await _commonService.InsertLog(order, GiftOrderLogStatus.PayRefund,
                                    Newtonsoft.Json.JsonConvert.SerializeObject(refundRes.Data),
                                    $"订单{order.OrderNo}退款单创建成功", "订单超时退积分服务-tsp");
                                order.PayStatus = OrderPayStatus.Refunding;
                            }
                            else
                            {
                                await _giftOrderRepo.FindOneAndUpdateAsync(GiftOrderRepo.Filter.Where(e => e.ID == order.ID), GiftOrderRepo.Update
                                    .Set(e => e.PayStatus, OrderPayStatus.RefundFail).Set(e => e.RefundOrderTradeNo, refundOrderTradeNo));
                                await _commonService.InsertLog(order, GiftOrderLogStatus.PayRefund,
                                    Newtonsoft.Json.JsonConvert.SerializeObject(refundRes.Data),
                                    $"订单{order.OrderNo}退款单创建失败", "订单超时退积分服务-tsp");
                                order.PayStatus = OrderPayStatus.RefundFail;
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    _log.Error($"礼品兑礼增减积分超时,退积分服务异常({order.ID})：{ex.ToString()}");
                    await _commonService.InsertLog(order, GiftOrderLogStatus.ReturnFeeFail, ex.ToString(), "积分返还出现异常", "订单超时退积分服务-tsp");
                }
                finally
                {
                    // 2 状态
                    var updator = Builders<GiftOrder>.Update.Set(e => e.UpdateTime, DateTime.Now)
                                 .Set(e => e.ReduceFeeStatus, order.ReduceFeeStatus)
                                 .Set(e => e.PayStatus, order.PayStatus)
                                 .Set(e => e.Status, OrderStatus.Failed)
                                 .Set(e => e.DiscountCoreDeductStatus, order.DiscountCoreDeductStatus)
                                  .Set(e => e.DiscountDeductStatus, order.DiscountDeductStatus)
                                 .Set(e => e.DiscountCoreDeduct, order.DiscountCoreDeduct)
                                .Inc(e => e.ReTryTimes, 1);
                    await _giftOrderRepo.FindOneAndUpdateAsync(GiftOrderRepo.Filter.Where(e => e.ID == order.ID), updator);
                    // 还原礼品库存
                    if ((order.ReduceFeeStatus == ReduceFeeStatus.Returned || order.RealFee == 0) && (order.DiscountCoreDeductStatus == DiscountCoreDeductStatus.Return || order.DiscountCoreDeductStatus == DiscountCoreDeductStatus.Un) && (order.DiscountDeductStatus == DiscountDeductStatus.Return || order.DiscountDeductStatus == DiscountDeductStatus.Un))
                    {
                        if (gift.LimitStockType == LimitStockType.None)
                        {
                            gift = await _giftInfoRepo.UpdateCouponCount(order.GiftID, -order.RealCount);
                        }
                        else
                        {
                            gift = await _giftInfoRepo.UpdateCouponCount(order.GiftID, -order.RealCount, GiftUtil.GenerateDateTime(order.CreateTime, gift.LimitStockType));
                        }
                        if (DateTime.Now <= new DateTime(2020, 9, 28))
                        {
                            _log.Error($"礼品限购还原-{order.GiftID}-{order.ID}-{order.StaticsID}");
                        }
                        if (!string.IsNullOrEmpty(order.StaticsID))
                        {
                            // 还原限购信息
                            try
                            {
                                var statistics = await _exchangeStatisticsRepo.UpdateExchangedCountByID(order.StaticsID, -order.RealCount);
                                if (DateTime.Now <= new DateTime(2020, 9, 28))
                                {
                                    _log.Error($"礼品限购还原结果-{order.GiftID}-{order.ID}-{order.StaticsID}-{statistics?.Count}");
                                }
                            }
                            catch (Exception ex)
                            {
                                _log.Error($"礼品限购还原异常-{order.GiftID}-{order.ID}-{order.StaticsID}-{ex.ToString()}");
                            }
                        }
                        if (gift != null && gift.Status == GiftStatus.Deleted && !string.IsNullOrEmpty(gift.CardVoucherRealID))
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
                                    Type =CardVoucherType.ExchangeVoucher,
                                });
                            }
                            else
                            {
                                foreach (var coupon in gift.VoucherCoupons)
                                {
                                    pubInCoupons.Add(new PutInCouponEntity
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
                                        Type = CardVoucherType.ExchangeVoucher,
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
                                await _commonService.InsertLog(order, GiftOrderLogStatus.SendCouponFail, voucherRes.Message,
                                    $"还原投放券投放库存失败", "订单超时退积分服务-tsp");
                            }
                            else
                            {
                                await _commonService.InsertLog(order, GiftOrderLogStatus.SendCouponFail, voucherRes.Message,
                                    $"还原投放券投放库存成功", "订单超时退积分服务-tsp");
                            }
                        }
                        await _commonService.InsertLog(order, GiftOrderLogStatus.SendCouponFail, "",
                                    $"还原礼品库存成功", "订单超时退积分服务-tsp");
                    }
                }
            }
            #endregion
        }
    }
}
