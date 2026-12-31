using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Exceptions;
using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Enum.FundOversea;
using Mc.PayCenter.IProvider;
using Mc.PayCenter.SDK;
using Mc.PayCenter.SDK.WxPayNew;
using Mc.PayCenter.Util;
using MongoDB.Bson.Serialization;
using Newtonsoft.Json;

namespace Mc.PayCenter.PaymentProvider.FundProvider
{
    [DependencyIoc(typeof(IFundProvider), (int)PayChannel.WxPayNew)]
    public class WxPayNewFundProvider : BaseFundProvider<WxPayNewAccount>
    {

        private readonly IFundOverseaPayOrderRepository _fundOverseaPayOrderRep;


        public WxPayNewFundProvider(Microsoft.Extensions.DependencyInjection.IServiceCollection _services) : base(_services)
        {
            _fundOverseaPayOrderRep = ObjectFactory.GetInstance<IFundOverseaPayOrderRepository>(_services);
        }

        /// <summary>
        /// 查询账户相关信息
        /// </summary>
        /// <param name="mchNo"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public override async Task<FundBalance> FundBalanceQuery(string mchNo, WxPayNewAccount account)
        {
            FundBalance result = new FundBalance();
            var response = await WxPayNewUtil.FundBalanceQuery(mchNo, account);
            if (response.IsSuccess)
            {
                result.available_amount = Convert.ToDecimal(response.available_amount / 100.0);
                result.pending_amount = Convert.ToDecimal(response.pending_amount / 100.0);
                result.CanWithdrawal = true;
                result.CanGetAmount = true;
                result.CanGetFundDetail = true;
                result.Remark = string.Empty;
                result.CanGetPaymentDetail = false;
                result.ReceivedAmount = 0;
                return result;
            }
            throw new McPayException(ResponseCode.FundBalanceQueryFail, response.message);
        }


        /// <summary>
        /// 查询账号资金相关信息
        /// </summary>
        /// <param name="config"></param>
        /// <param name="shopAccount"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public override async Task<FundBalance> ShopFundRelevantInfoQuery(ApplyAccountConfig config, ShopAccount shopAccount, WxPayNewAccount account)
        {
            FundBalance result = new FundBalance();
            var response = await WxPayNewUtil.FundBalanceQuery(config.ChannelMerchantNum, account);
            if (response.IsSuccess)
            {
                //获取微信账号扩展信息
                var wxBusinessAccount = BsonSerializer.Deserialize<WxBusineseAccountExtend>(config.ApplyAccountExtend);
                if (wxBusinessAccount == null || string.IsNullOrEmpty(wxBusinessAccount.BankAccountNum))
                {
                    throw new McPayException(ResponseCode.CurrentShopAccountNotFoundOrComplete);
                }
                result.BankCardNo = wxBusinessAccount.BankAccountNum;
                result.BankType = wxBusinessAccount.AccountBank;
                result.MchNo = config.ChannelMerchantNum;

                result.available_amount = Convert.ToDecimal(response.available_amount / 100.0);
                result.pending_amount = Convert.ToDecimal(response.pending_amount / 100.0);
                //判断是否可出境
                if (shopAccount.MallId > 0 && shopAccount.ShopID > 0)
                {
                    var wxNewPayConfig = await _mallShopPayChannelConfigRep.GetEnabledConfigByMallIdAndCategories(shopAccount.MallId, ApplyCategories.WxBusiness);
                    if (wxNewPayConfig != null && wxNewPayConfig.Extend != null)
                    {
                        WxPayNewBaseExt wxPayNewExt = BsonSerializer.Deserialize<WxPayNewBaseExt>(wxNewPayConfig.Extend);
                        if (wxPayNewExt != null && wxPayNewExt.FundOverSeaEnabled && wxPayNewExt.ShopIds.Contains(shopAccount.ShopID))
                        {
                            result.CanGetFundOverseaDetail = true;
                            result.CanGetAmount = false;
                            result.CanGetFundDetail = true;
                            result.ReceivedAmount = 0;
                            //获取可出境订单
                            var outBoundOrderList = await _fundOverseaPayOrderRep.GetOutboundOrdersByMchId(shopAccount.MallId, shopAccount.ID, (int)PayChannel.WxPayNew, wxPayNewExt.RefundPeriod);
                            //计算可出境金额
                            result.FundOverseaAmount = Convert.ToDecimal((outBoundOrderList.Sum(p => p.OverseaAmount)) / 100.0);

                            return result;
                        }
                    }
                }

                result.CanWithdrawal = true;
                result.CanGetAmount = true;
                result.CanGetFundDetail = true;
                result.Remark = string.Empty;
                result.CanGetPaymentDetail = false;
                result.ReceivedAmount = 0;
                result.CanGetFundOverseaDetail = false;
                //计算可出境金额
                result.FundOverseaAmount = 0;
                return result;
            }
            throw new McPayException(ResponseCode.FundBalanceQueryFail, response.message);
        }


        /// <summary>
        /// 资金提现
        /// </summary>
        /// <param name="withdraw"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public override async Task<Protocol.FundWithdrawResult> FundWithdraw(FundWithdraw withdraw, WxPayNewAccount account)
        {
            Protocol.FundWithdrawResult result = new Protocol.FundWithdrawResult();
            var response = await WxPayNewUtil.FundWithdraw(withdraw, account);
            if (response.IsSuccess)
            {
                result.WithdrawNo = response.withdraw_id;
                result.WithdrawOutNo = response.out_request_no;
                return result;
            }
            throw new McPayException(ResponseCode.FundWithdrawFail, response.message + "(" + response.code + ")");
        }

        /// <summary>
        /// 查询提现数据的状态
        /// </summary>
        /// <returns></returns>
        public async override Task<SDK.FundWithdrawStateQueryResult> FundWithdrawStateQuery(FundWithdraw withdraw, WxPayNewAccount account)
        {
            SDK.FundWithdrawStateQueryResult result = new SDK.FundWithdrawStateQueryResult();
            var response = await WxPayNewUtil.FundWithdrawStateQuery(withdraw, account);
            if (response.IsSuccess)
            {
                //装换状态
                FundWithdrawStatus status = (FundWithdrawStatus)System.Enum.Parse(typeof(FundWithdrawStatus), response.status);
                result.Status = status;
                result.FailReason = response.reason;
                result.UpdateTime = DateTime.Parse(response.update_time);
                return result;
            }
            return result;
        }

        /// <summary>
        /// 查询服务商实时余额
        /// </summary>
        /// <param name="account"></param>
        /// <returns></returns>
        public override async Task<string> MerchantFundBalanceQuery(WxPayNewAccount account)
        {
            var response = await WxPayNewUtil.MerchantFundBalanceQuery(account);
            return JsonConvert.SerializeObject(response);
        }

        /// <summary>
        /// 获取商户账号资金余额
        /// </summary>
        /// <param name="mchNo"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public override async Task<ShopAccountFundBalance> GetShopAccountFundBalance(ApplyAccountConfig config, ShopAccount shopAccount, WxPayNewAccount account)
        {
            ShopAccountFundBalance result = new ShopAccountFundBalance();
            var response = await WxPayNewUtil.FundBalanceQuery(config.ChannelMerchantNum, account);
            if (response.IsSuccess)
            {
                result.AvailableAmount = Convert.ToDecimal(response.available_amount / 100.0);
                result.PendingAmount = Convert.ToDecimal(response.pending_amount / 100.0);

                //判断是否可出境
                if (shopAccount.MallId > 0 && shopAccount.ShopID > 0)
                {
                    var wxNewPayConfig = await _mallShopPayChannelConfigRep.GetEnabledConfigByMallIdAndCategories(shopAccount.MallId, ApplyCategories.WxBusiness);
                    if (wxNewPayConfig != null && wxNewPayConfig.Extend != null)
                    {
                        WxPayNewBaseExt wxPayNewExt = BsonSerializer.Deserialize<WxPayNewBaseExt>(wxNewPayConfig.Extend);

                        if (wxPayNewExt != null && wxPayNewExt.FundOverSeaEnabled)
                        {
                            //获取商户出境订单
                            var fundOverseaOrderList = await _fundOverseaPayOrderRep.GetOrdersByMchIdAndPayTime(shopAccount.MallId, shopAccount.ID, (int)PayChannel.WxPayNew, "", "",
                                new List<FundOverseaOrderState>() { FundOverseaOrderState.NotApply, FundOverseaOrderState.Fail });

                            //获取可出境订单
                            var outBoundOrderList = fundOverseaOrderList.Where(p => p.FinishSharingStatus == SharingStatus.FINISHED
                            && p.FinishSharingTime != null && p.RefundExpireTime < DateTime.Now);

                            var payOrderIds = outBoundOrderList.Select(p => p.PaymentOrderId).Distinct().ToList();
                            //获取订单分账单
                            var shareOrderlist = await _sharingProfitOrderRep.GetOrdersByPayOrderIds(payOrderIds);
                            //计算可出境金额
                            result.FundOverseaAmount = Convert.ToDecimal((outBoundOrderList.Sum(p => p.OverseaAmount) - shareOrderlist.Where(p => p.ShareStatus == SharingProfitStatus.Finished).Sum(l => l.Amount)) / 100.0);

                            //退款期限内金额
                            var refundPeriodOrderList = fundOverseaOrderList.Where(p => p.FinishSharingStatus == SharingStatus.FINISHED
                             && p.FinishSharingTime != null && p.RefundExpireTime > DateTime.Now && p.Status == FundOverseaOrderState.NotApply).ToList();

                            var refundPeriodPayOrderIds = refundPeriodOrderList.Select(p => p.PaymentOrderId).Distinct().ToList();

                            //获取退款期限内订单分账单
                            var refundPeriodShareOrderlist = await _sharingProfitOrderRep.GetOrdersByPayOrderIds(refundPeriodPayOrderIds);

                            //退款期限内订单金额
                            var refundPeriodOrderAmount = refundPeriodOrderList != null && refundPeriodOrderList.Count > 0 ?
                                refundPeriodOrderList.Sum(p => p.OverseaAmount) : 0;
                            //退款期限内分账金额
                            var refundPeriodShareAmount = refundPeriodShareOrderlist != null && refundPeriodShareOrderlist.Count > 0 ?
                               refundPeriodShareOrderlist.Where(p => p.ShareStatus == SharingProfitStatus.Finished).Sum(l => l.Amount) : 0;
                            result.RefundPeriodAmount = Convert.ToDecimal((refundPeriodOrderAmount - refundPeriodShareAmount) / 100.0);

                        }
                    }
                }
                return result;
            }
            throw new McPayException(ResponseCode.FundBalanceQueryFail, response.message);
        }
    }
}
