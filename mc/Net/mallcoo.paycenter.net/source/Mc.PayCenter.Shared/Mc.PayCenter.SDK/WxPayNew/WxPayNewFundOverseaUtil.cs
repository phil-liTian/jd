using Mc.PayCenter.Entity.FundOversea;
using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.SDK.WxPayNew.WxClient;

namespace Mc.PayCenter.SDK.WxPayNew
{
    public class WxPayNewFundOverseaUtil
    {
        /// <summary>
        /// 订单剩余可出境余额
        /// </summary>
        private const string fundOverseaAvailableAbroadAmountUrl = "https://api.mch.weixin.qq.com/v3/funds-to-oversea/transactions/{transaction_id}/available_abroad_amounts";
        /// <summary>
        /// 申请资金出境接口
        /// </summary>
        private const string fundOverseaOrderUrl = "https://api.mch.weixin.qq.com/v3/funds-to-oversea/orders";

        /// <summary>
        /// 查询出境结果
        /// </summary>
        private const string fundOverseaOrderQueryUrl = "https://api.mch.weixin.qq.com/v3/funds-to-oversea/orders/{out_order_id}";


        /// <summary>
        /// 申请资金出境
        /// </summary>
        /// <returns></returns>
        public static async Task<ApplyFundOverseaResult> ApplyFundOversea(FundOverseaPayOrder fundOverseaOrder, FundOverseaRecord record, OverseaShopConfig overseaConfig, WxPayNewAccount account)
        {
            ApplyFundOverseaRequest request = new ApplyFundOverseaRequest()
            {
                out_order_id = record.ID,
                sub_mchid = record.MchNo,
                transaction_id = fundOverseaOrder.TransactionId,
                amount = record.Amount,
                foreign_currency = record.ForeignCurrency.ToString(),
                goods_info = new List<WxFundOverseaGoodsInfo>() { },
                seller_info = new WxFundOverseaSellerInfo()
                {
                    oversea_business_name = fundOverseaOrder?.SellerInfo?.OverseaBusinessName,
                    oversea_shop_name = fundOverseaOrder?.SellerInfo?.OverseaShopName,
                    seller_id = fundOverseaOrder.MchId.ToString(),
                },
                express_info = new WxFundOverseaExpressInfo()
                {
                    courier_number = fundOverseaOrder?.ExpressInfo?.CourierNumber,
                    express_company_name = fundOverseaOrder?.ExpressInfo?.ExpressCompanyName
                },

                payee_info = new WxFundOverseaPayeeInfo()
                {
                    payee_id = fundOverseaOrder?.PayeeInfo?.PayeeId
                }
            };

            fundOverseaOrder.GoodsInfoList.ForEach(l =>
            {
                request.goods_info.Add(new WxFundOverseaGoodsInfo()
                {
                    goods_name = l?.GoodsName,
                    goods_category = l?.GoodsCategory,
                    goods_unit_price = l?.GoodsUnitPrice > 0 ? l.GoodsUnitPrice : 0,
                    goods_quantity = l?.GoodsQuanity > 0 ? l.GoodsQuanity : 0
                });
            });
            return await WxPayNewClient<ApplyFundOverseaRequest, ApplyFundOverseaResult>.PostAsync(request, account, fundOverseaOrderUrl);
        }

        /// <summary>
        /// 资金出境查询
        /// </summary>
        /// <returns></returns>
        public static async Task<WxFundOverseaOrderQueryResult> FundOverseaOrderQuery(FundOverseaPayOrder fundOverseaPayOrder, FundOverseaRecord record, WxPayNewAccount account)
        {
            string url = string.Format("https://api.mch.weixin.qq.com/v3/funds-to-oversea/orders/{0}?sub_mchid={1}&transaction_id={2}", record.ID, record.MchNo, fundOverseaPayOrder.TransactionId);
            return await WxPayNewClient<FundOverseaOrderQueryRequest, WxFundOverseaOrderQueryResult>.GetAsync("", account, url);
        }

        /// <summary>
        ///订单剩余可出境余额查询
        /// </summary>
        /// <returns></returns>
        public static async Task<AvailableAbroadAmountResult> AvailableAbroadAmountQuery(string transactionId, string mchNo, WxPayNewAccount account)
        {
            string url = string.Format("https://api.mch.weixin.qq.com/v3/funds-to-oversea/transactions/{0}/available_abroad_amounts?sub_mchid={1}", transactionId, mchNo);
            return await WxPayNewClient<AvailableAbroadAmountRequest, AvailableAbroadAmountResult>.GetAsync("", account, url);
        }
    }
}
