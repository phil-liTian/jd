using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity.Exceptions;
using Mc.PayCenter.Entity.FundOversea;
using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.Enum;
using Mc.PayCenter.IProvider;
using Mc.PayCenter.SDK.McNotify;
using Mc.PayCenter.SDK.WxPayNew;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.PaymentProvider.FundOverseaProvider
{
    /// <summary>
    /// 电商收付通资金出境相关能力
    /// </summary>
    [DependencyIoc(typeof(IFundOverseaProvider), (int)PayChannel.WxPayNew)]
    public class WxPayNewFundOverseaProvider : BaseFundOverseaProvider<WxPayNewAccount>
    {
        private readonly IOverseaShopConfigRepository _overseaShopConfigRepository;
        public WxPayNewFundOverseaProvider(Microsoft.Extensions.DependencyInjection.IServiceCollection _services) : base(_services)
        {
            _overseaShopConfigRepository = ObjectFactory.GetInstance<IOverseaShopConfigRepository>(_services);
        }

        /// <summary>
        /// 申请资金出境
        /// </summary>
        /// <param name="fundOverseaOrder"></param>
        /// <param name="record"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public override async Task<ApplyFundOverseaOrderResult> OrderApplyFundOversea(FundOverseaPayOrder fundOverseaOrder, FundOverseaRecord record, WxPayNewAccount account)
        {
            ApplyFundOverseaOrderResult result = new ApplyFundOverseaOrderResult()
            {
                Status = CommonResultState.Waiting,
            };
            //获取进件账号配置表
            var shopOverseaConfig = await _overseaShopConfigRepository.GetConfigByMchId(fundOverseaOrder.MchId);
            if (shopOverseaConfig != null)
            {
                //外币币种
                result.ForeignCurrency = shopOverseaConfig.Currency;
                //获取
                var response = await WxPayNewFundOverseaUtil.ApplyFundOversea(fundOverseaOrder, record, shopOverseaConfig, account);
                if (response.IsSuccess)
                {
                    result.Result = response.result;
                    if (response.result.ToUpper() == "ACCEPT" || response.result.ToUpper() == "SUCCESS")
                    {
                        result.Status = CommonResultState.Success;
                    }
                    else if (response.result.ToUpper() == "FAIL")
                    {
                        result.Status = CommonResultState.Failed;
                        result.ErrMsg = response.fail_reason;
                    }
                }
                else
                {
                    if (response.code == "PARAM_ERROR" || response.code == "NO_AUTH" || response.code == "INVALID_REQUEST")
                    {
                        result.Status = CommonResultState.Failed;
                    }
                    result.ErrCode = response.code;
                    result.ErrMsg = response.message;
                }
            }
            return result;
        }

        /// <summary>
        /// 获取订单可出境金额
        /// </summary>
        /// <param name="fundOverseaOrder"></param>
        /// <param name="record"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public override async Task<long> QueryAvailableAbroadAmount(string transactionId, string mchNo, WxPayNewAccount account)
        {
            var response = await WxPayNewFundOverseaUtil.AvailableAbroadAmountQuery(transactionId, mchNo, account);
            if (response.IsSuccess)
            {
                return response.available_abroad_amount;
            }
            else
            {
                throw new McPayException(ResponseCode.FundOverseaError, response.message);
            }
        }

        /// <summary>
        /// 资金出境订单查询
        /// </summary>
        /// <param name="fundOverseaOrder"></param>
        /// <param name="record"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public override async Task<FundOverseaOrderQueryResult> FundOverseaOrderQuery(FundOverseaPayOrder fundOverseaOrder, FundOverseaRecord record, WxPayNewAccount account)
        {
            FundOverseaOrderQueryResult result = new FundOverseaOrderQueryResult()
            {
                Status = CommonResultState.Waiting,
            };
            var response = await WxPayNewFundOverseaUtil.FundOverseaOrderQuery(fundOverseaOrder, record, account);
            if (response.IsSuccess)
            {
                result.Result = response.result;

                if (response.result.ToUpper() == "SUCCESS")
                {
                    result.Status = CommonResultState.Success;
                    result.ChannelOrderId = response.order_id;
                    result.ExchangeRateTime = DateTime.Parse(response.exchange_rate_time);
                    result.Rate = response.rate;
                    result.Fee = response.fee;
                    result.ChargeMchNo = response.charge_mchid;
                    result.ForeignAmount = response.foreign_amount;
                    result.ForeignCurrency = response.foreign_currency;
                    result.ChargeAccountType = response.charge_account_type ?? "";
                    result.DepartureAmount = response.departure_amount;
                }
                else if (response.result.ToUpper() == "FAIL")
                {
                    result.Status = CommonResultState.Failed;
                    result.ErrMsg = response.fail_reason;
                    result.ChargeMchNo = response.charge_mchid;
                    result.ForeignCurrency = response.foreign_currency;
                    result.ChargeAccountType = response.charge_account_type ?? "";
                    result.ChargeMchNo = response.charge_mchid ?? "";
                    result.ChannelOrderId = response.order_id;
                    result.DepartureAmount = response.departure_amount;
                    result.Fee = response.fee;
                }
                else if (response.result.ToUpper() == "ACCEPT")
                {
                    result.Status = CommonResultState.ACCEPT;
                    if (!string.IsNullOrEmpty(response.estimate_exchange_rate_time))
                    {
                        result.EstimateExchangeRateTime = DateTime.Parse(response.estimate_exchange_rate_time);
                    }
                }
            }
            else
            {
                result.ErrCode = response.code;
                result.ErrMsg = response.message;

            }
            return result;
        }
    }
}
