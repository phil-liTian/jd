using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Exceptions;
using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.SDK.JdAggregate.JdaClient;
using Mc.PayCenter.SDK.JdAggregate.JdaRequest;
using Mc.PayCenter.SDK.JdAggregate.JdaResult;
using Mc.PayCenter.Util;
using MongoDB.Bson.Serialization;

namespace Mc.PayCenter.SDK.JdAggregate
{
    public class JdaWhiteBillPayUtil
    {
        private static readonly string ClientDomain = GlobalConfigContainerUtil.Instance().ClientDomain;
        private static readonly string JavaPayDomain = GlobalConfigContainerUtil.Instance().JavaPayDomain;
        private static readonly string creditFqQueryUrl = $"{JavaPayDomain}PlanCalculate";//支付试算地址

        const string UnifiedOrderUrl = "/v3/order/pay/create";//预下单接口地址
        const string OrderQueryUrl = "/v3/order/query";//订单状态查询接口
        const string DoRefundUrl = "/v3/order/refund/part";//订单发起退款

        /// <summary>
        /// 统一下单接口,目前没有合单支付，所以结构可能有点取舍
        /// </summary>
        /// <returns></returns>
        public static async Task<JdaBaseResult<JdaPayOrderCreateResult>> UnifiedOrder(CombinePaymentOrder order, List<PayOrderExtend> orderExtends, JdaPayAccount account, List<ShopChannelPayAccountConfig> shopChannelAccounts, JdaShopApplyMentsInfo applyInfo, string returnUrl, ApplyAccountConfig config)
        {
            if (order.PaymentOrderList != null && order.PaymentOrderList.Count() > 1)
            {
                throw new McPayException(Enum.ResponseCode.ChannelNotSupportFund);
            }
            var paymentorder = order.PaymentOrderList[0];//这边如果出现异常，就出去
            var orderExtend = orderExtends[0];
            var shopChannelAccount = shopChannelAccounts[0];


            //获取账号扩展信息
             var jdaApplyAccountExtend = BsonSerializer.Deserialize<JdaApplyAccountExtend>(config.ApplyAccountExtend);


            JdaPayOrderCreateRequest request = new JdaPayOrderCreateRequest()
            {
                agentNum = account.AgentNum,
                customerNum = shopChannelAccount.CustomerNum,
                shopNum = shopChannelAccount.ShopNum,
                deviceInfo = new deviceInfo() { type = "DT02" },
                bankType = "JIOU",
                bankProduct = "H5",
                requestNum = order.Id,
                amount = order.TotalAmount.ToString(),
                callbackUrl = $"{ClientDomain}api/pay/JdWhiteBillPay/callback",
                finishPageUrl = $"{ClientDomain}a/liteapp/{order.MallId}/navigateToMiniProgram?redirectUrl=" + System.Web.HttpUtility.UrlEncode(returnUrl),
                subOrderType = "NORMAL",
                //extraInfo = "",//这个字段可能需要放入版本号
                //goodsTag = "",//这个字段接口相关的优惠
                tradeTime = order.CreateTime.ToString("yyyyMMddHHmmss"),
                expireTime = ((int)(order.ExpireTime - order.CreateTime).TotalSeconds).ToString(),
                ip = "127.0.0.1",
                remark = "123123",
                authId = "123123",
                extendParams = new ExtendParams()
                {
                    goodsType = orderExtend.GoodsExtend.GoodsType == Enum.GoodsType.Fictitious ? "1" : "0",
                    lockPlan = orderExtend.PlanExtend?.SelectPlan.ToString(),
                    merchantFee = jdaApplyAccountExtend.MerchantFee == true ? "1" : "0", // "1",
                    orderGoodsNum = "1",
                    reqPlat = "H5",
                    //tradeDesc = "",
                    //split = "0",
                    tradeName = paymentorder.OrderDes,
                    tradeScene = orderExtend.GoodsExtend.TradeScene == Enum.TradeScene.OnLine ? "01" : "02",
                    tradeSource = "MAOKU",
                    riskInfo = new RiskInfo()
                    {
                        agentNo = "660080221096400",
                        agentName = "南京猫酷科技股份有限公司",
                        industryNo = "",
                        industryName = "",
                        shopId = "",
                        shopName = applyInfo.MerchantName,
                        shopProvince = applyInfo.Province,
                        shopCity = applyInfo.City,
                        shopCountry = applyInfo.District,
                        shopAddress = applyInfo.Address,
                        orderIp = "127.0.0.1",
                        subject = "6001",
                        orderLongitude = applyInfo.MapLng,
                        orderLatitude = applyInfo.MapLat,
                        orderEid = "",
                    }
                }
            };
            return await JdaPayClient.PostAsync<JdaPayOrderCreateRequest, JdaBaseResult<JdaPayOrderCreateResult>>(request, account, UnifiedOrderUrl);
        }

        /// <summary>
        /// 分期试算接口
        /// </summary>
        /// <returns></returns>
        public static async Task<JddOpenBaseResult<JdaPayCreditFqQueryResult>> CreditFqQuery(CombinePaymentOrder order, List<PayOrderExtend> orderExtends, JdaPayAccount account, List<ShopChannelPayAccountConfig> shopChannelAccounts)
        {
            var shopChannelAccount = shopChannelAccounts[0];
            JdaPayCreditFqQueryRequest request = new JdaPayCreditFqQueryRequest()
            {
                merchantCode = "200034",
                subMerchantCode = shopChannelAccount.MchNum,
                sourceType = "MAOKU",
                appCode = "44",
                payAmount = order.TotalAmount.ToString(),
                version = "3.0",
                IsMarketing = "1",
                appId = "2d0e7358ff3a4441a4230ac92aa75bfe",//开放平台
            };
            return await JdaPayClient.PostOpenAsync<JdaPayCreditFqQueryRequest, JddOpenBaseResult<JdaPayCreditFqQueryResult>>(request, creditFqQueryUrl);
        }

        /// <summary>
        /// 订单查询接口
        /// </summary>
        /// <param name="combineOrder"></param>
        /// <param name="payOrderExtends"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public static async Task<JdaBaseResult<JdaPayOrderQueryResult>> OrderQuery(CombinePaymentOrder order, List<PayOrderExtend> orderExtends, JdaPayAccount account, List<ShopChannelPayAccountConfig> shopChannelAccounts)
        {
            if (order.PaymentOrderList != null && order.PaymentOrderList.Count() > 1)
            {
                throw new McPayException(Enum.ResponseCode.ChannelNotSupportFund);
            }
            var paymentorder = order.PaymentOrderList[0];//这边如果出现异常，就出去
            var orderExtend = orderExtends[0];
            var shopChannelAccount = shopChannelAccounts[0];

            JdaPayOrderQueryRequest request = new JdaPayOrderQueryRequest()
            {
                agentNum = account.AgentNum,
                customerNum = shopChannelAccount.CustomerNum,
                requestNum = order.Id,
                shopNum = shopChannelAccount.ShopNum
            };
            return await JdaPayClient.PostAsync<JdaPayOrderQueryRequest, JdaBaseResult<JdaPayOrderQueryResult>>(request, account, OrderQueryUrl);
        }


        /// <summary>
        /// 退款订单查询
        /// </summary>
        /// <param name="combineOrder"></param>
        /// <param name="payOrderExtends"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public static async Task<JdaBaseResult<JdaPayOrderQueryResult>> refundOrderQuery(CombinePaymentOrder combinePaymentOrder, RefundOrder refundOrder, RefundOrderExtend refundOrderExtend, JdaPayAccount account, ShopChannelPayAccountConfig shopChannelAccount)
        {
            JdaPayOrderQueryRequest request = new JdaPayOrderQueryRequest()
            {
                agentNum = account.AgentNum,
                customerNum = shopChannelAccount.CustomerNum,
                refundRequestNum = refundOrder.Id,
                requestNum = combinePaymentOrder.Id,
                shopNum = shopChannelAccount.ShopNum,
            };
            return await JdaPayClient.PostAsync<JdaPayOrderQueryRequest, JdaBaseResult<JdaPayOrderQueryResult>>(request, account, OrderQueryUrl);
        }

        /// <summary>
        /// 退款接口
        /// </summary>
        /// <returns></returns>
        public static async Task<JdaBaseResult<JdaPayDoRefundResult>> DoRefund(CombinePaymentOrder combinePaymentOrder, RefundOrder order, RefundOrderExtend extend, JdaPayAccount account, ShopChannelPayAccountConfig shopChannelAccount)
        {
            JdaPayDoRefundRequest request = new JdaPayDoRefundRequest()
            {
                agentNum = account.AgentNum,
                customerNum = shopChannelAccount.CustomerNum,
                refundPartAmount = order.RefundAmount.ToString(),
                refundRequestNum = order.Id,
                requestNum = combinePaymentOrder.Id,
                shopNum = shopChannelAccount.ShopNum,
            };
            return await JdaPayClient.PostAsync<JdaPayDoRefundRequest, JdaBaseResult<JdaPayDoRefundResult>>(request, account, DoRefundUrl);
        }
    }
}
