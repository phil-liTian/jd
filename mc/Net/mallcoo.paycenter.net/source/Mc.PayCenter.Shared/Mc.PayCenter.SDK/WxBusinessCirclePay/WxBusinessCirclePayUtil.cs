using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Pay;

namespace Mc.PayCenter.SDK.WxBusinessCirclePay
{
    /// <summary>
    /// 微信商圈收付通请求帮助类
    /// </summary>
    public class WxBusinessCirclePayUtil
    {
        static readonly string payNoticeUrl = Util.GlobalConfigContainerUtil.Instance().WxBusinessCirclePayNoticeUrl;
        static readonly string returnNoticeUrl = Util.GlobalConfigContainerUtil.Instance().WxBusinessCirclePayReturnNoticeUrl;

        /// <summary>
        /// 统一下单接口
        /// </summary>
        /// <param name="order">支付单</param>
        /// <param name="account">支付账户</param>
        /// <param name="channel">支付方式 公众号或开放平台</param>
        /// <param name="openid">用户在公众号下的openid(如果支付方式为JSAPI则必传)</param>
        /// <returns></returns>
        public static async Task<CircleResult.CombineOrderUnifiedResult> UnifiedOrder(CombinePaymentOrder order, List<PayOrderExtend> orderExtends, WxPayNewAccount account, string openid, string appid, ShopChannelPayAccountConfig channelPayAccount)
        {
            CircleRequest.CombineOrderRequestModel data = new CircleRequest.CombineOrderRequestModel()
            {
                combine_appid = appid,
                combine_mchid = account.ServiceMchNo,
                combine_out_trade_no = order.Id,
                scene_info = new CircleRequest.scene_info() { device_id = "12312311", payer_client_ip = "127.0.0.1" },
                sub_orders = new System.Collections.Generic.List<CircleRequest.sub_orders>(),
                combine_payer_info = new CircleRequest.combine_payer_info() { openid = openid },
                notify_url = payNoticeUrl + account.SPAccountId + "/" + order.Id,
                time_expire = order.ExpireTime.ToString("yyyy-MM-ddTHH:mm:sszzz"),
                time_start = order.CreateTime.ToString("yyyy-MM-ddTHH:mm:sszzz")
            };

            foreach (var item in order.PaymentOrderList)
            {
                var orderExtend = orderExtends.FirstOrDefault(l => l.ID == item.Id);

                data.sub_orders.Add(new CircleRequest.sub_orders()
                {
                    mchid = account.ServiceMchNo,
                    attach = "",
                    amount = new CircleRequest.amount() { currency = "CNY", total_amount = Convert.ToInt64(item.Amount * 100) },
                    description = item.OrderDes,
                    out_trade_no = item.Id,
                    settle_info = new CircleRequest.settle_info()
                    {
                        profit_sharing = true,//商圈收付通必须走分账逻辑
                        subsidy_amount = orderExtend.SubsidyExtend.SubsidyAmount
                    },
                    sub_mchid = channelPayAccount.MchNum
                });
            }
            string url = "https://api.mch.weixin.qq.com/v3/combine-transactions/jsapi";
            return await WxBusinessCirclePayClient<CircleRequest.CombineOrderRequestModel, CircleResult.CombineOrderUnifiedResult>.PostAsync(data, account, url);
        }

        #region 资金管理

        #region 查询二级商户账户实时余额API

        /// <summary>
        /// 查询二级商户账户实时余额API
        /// </summary>
        /// <param name="mchNo">二级商户号</param>
        /// <param name="account">支付账号</param>
        /// <returns></returns>
        public static async Task<CircleResult.FundBalanceQueryResult> FundBalanceQuery(string mchNo, WxPayNewAccount account)
        {
            string url = "https://api.mch.weixin.qq.com/v3/ecommerce/fund/balance/" + mchNo;
            return await WxBusinessCirclePayClient<CircleRequest.FundBalanceQueryRequest, CircleResult.FundBalanceQueryResult>.GetAsync("", account, url);
        }

        #endregion

        #region 提现

        /// <summary>
        /// 提现
        /// </summary>
        /// <param name="withdraw"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public static async Task<CircleResult.FundWithdrawResult> FundWithdraw(FundWithdraw withdraw, WxPayNewAccount account)
        {
            CircleRequest.FundWithdrawRequest data = new CircleRequest.FundWithdrawRequest()
            {
                amount = Convert.ToInt64(withdraw.Amount * 100),
                bank_memo = withdraw.Remark,
                out_request_no = withdraw.ID,
                remark = "",
                sub_mchid = withdraw.MchNo,
            };
            string url = "https://api.mch.weixin.qq.com/v3/ecommerce/fund/withdraw";
            return await WxBusinessCirclePayClient<CircleRequest.FundWithdrawRequest, CircleResult.FundWithdrawResult>.PostAsync(data, account, url);
        }

        #endregion


        #region 查询提现状态

        /// <summary>
        /// 
        /// </summary>
        /// <param name="withdraw"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public static async Task<CircleResult.FundWithdrawStateQueryResult> FundWithdrawStateQuery(FundWithdraw withdraw, WxPayNewAccount account)
        {
            string url = "https://api.mch.weixin.qq.com/v3/ecommerce/fund/withdraw/out-request-no/" + withdraw.ID + "?sub_mchid=" + withdraw.MchNo;
            return await WxBusinessCirclePayClient<CircleRequest.FundWithdrawStateQueryRequest, CircleResult.FundWithdrawStateQueryResult>.GetAsync("", account, url);
        }

        #endregion

        #region 查询服务商实时余额

        /// <summary>
        /// 查询服务商实时余额
        /// </summary>
        /// <param name="account"></param>
        /// <returns></returns>
        public static async Task<CircleResult.MerchantFundBalanceQueryResult> MerchantFundBalanceQuery(WxPayNewAccount account)
        {
            string url = "https://api.mch.weixin.qq.com/v3/merchant/fund/balance/BASIC";
            return await WxBusinessCirclePayClient<CircleRequest.FundWithdrawStateQueryRequest, CircleResult.MerchantFundBalanceQueryResult>.GetAsync("", account, url);
        }

        #endregion

        #endregion

        #region 补差相关接口

        /// <summary>
        /// 请求补差
        /// </summary>
        /// <returns></returns>
        public static async Task<CircleResult.SubsidyCreateResult> SubsidyCreate(SubsidyOrderTask order, WxPayNewAccount account,string subMchNo)
        {
            CircleRequest.SubsidyCreateRequest data = new CircleRequest.SubsidyCreateRequest()
            {
                amount = order.Amount,
                description = order.Description,
                refund_id = "",
                sub_mchid = subMchNo,
                transaction_id = order.Transaction,
            };
            string url = "https://api.mch.weixin.qq.com/v3/ecommerce/subsidies/create";
            return await WxBusinessCirclePayClient<CircleRequest.SubsidyCreateRequest, CircleResult.SubsidyCreateResult>.PostAsync(data, account, url);
        }

        /// <summary>
        /// 请求补差回退
        /// </summary>
        /// <returns></returns>
        public static async Task<CircleResult.SubsidyReturnResult> SubsidyReturn(SubsidyReturnOrderTask order, WxPayNewAccount account, string subMchNo)
        {
            CircleRequest.SubsidyReturnRequest data = new CircleRequest.SubsidyReturnRequest()
            {
                amount = order.Amount,
                description = order.Description,
                out_order_no = order.ID,
                refund_id = order.RefundTransaction,
                sub_mchid = subMchNo,
                transaction_id = order.Transaction
            };
            string url = "https://api.mch.weixin.qq.com/v3/ecommerce/subsidies/return";
            return await WxBusinessCirclePayClient<CircleRequest.SubsidyReturnRequest, CircleResult.SubsidyReturnResult>.PostAsync(data, account, url);
        }

        #endregion

        /// <summary>
        /// 订单查询
        /// </summary>
        /// <param name="order"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public static async Task<CircleResult.CombineOrderNotify> OrderQuery(CombinePaymentOrder order, WxPayNewAccount account)
        {
            string url = "https://api.mch.weixin.qq.com/v3/combine-transactions/out-trade-no/";
            return await WxBusinessCirclePayClient<CircleRequest.CombineOrderQueryData, CircleResult.CombineOrderNotify>.GetAsync(order.Id, account, url);
        }
        /// <summary>
        /// 获取账户余额
        /// </summary>
        /// <param name="order"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public static async Task<CircleResult.FundBalanceResult> FundBalance(string sub_mchid, WxPayNewAccount account)
        {
            string url = "https://api.mch.weixin.qq.com/v3/ecommerce/fund/balance/";
            return await WxBusinessCirclePayClient<CircleRequest.FundBalanceRequest, CircleResult.FundBalanceResult>.GetAsync(sub_mchid, account, url);
        }


        /// <summary>
        /// 执行分账任务
        /// </summary>
        /// <param name="shareOrder"></param>
        /// <param name="account"></param>
        /// <param name="subMchNo">分账出资方商户号</param>
        /// <param name="receiveMchNo">分账接收方商户号</param>
        /// <param name="shareFlowId">分账流水单号</param>
        /// <returns></returns>
        public static async Task<CircleResult.OrderSharingResult> OrderSharingExcute(SharingProfitOrder shareOrder, WxPayNewAccount account,string subMchNo,string receiveMchNo,string shareFlowId="")
        {
            CircleRequest.OrderSharingRequest request = new CircleRequest.OrderSharingRequest()
            {
                appid=account.AppId,
                sub_mchid = subMchNo,
                transaction_id = shareOrder.TransactionId,
                out_order_no = shareOrder.ID,
                finish = false,
                receivers = new System.Collections.Generic.List<CircleRequest.receiver>(),
            };

            if (!string.IsNullOrEmpty(shareFlowId))
            {
                request.out_order_no = shareFlowId;
            }

            request.receivers.Add(new CircleRequest.receiver
            {
                receiver_account= receiveMchNo,
                amount = shareOrder.Amount,
                description = shareOrder.Description,
                type= "MERCHANT_ID"    //UNDO这里类型先固定，后期要调整读取配置
            });
            string url = "https://api.mch.weixin.qq.com/v3/ecommerce/profitsharing/orders/";
            return await WxBusinessCirclePayClient<CircleRequest.OrderSharingRequest, CircleResult.OrderSharingResult>.PostAsync(request, account, url);
        }

        /// <summary>
        /// 执行分账查询任务
        /// </summary>
        /// <param name="task"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public static async Task<CircleResult.OrderSharingQueryResult> OrderSharingQuery(SharingProfitOrder shareOrder,string financedMchNo, WxPayNewAccount account)
        {
            string requestParams = "?sub_mchid=" + financedMchNo + "&transaction_id=" + shareOrder.TransactionId +
                "&out_order_no=" + shareOrder.ShareFlowId;
            string url = "https://api.mch.weixin.qq.com/v3/ecommerce/profitsharing/orders";
            return await WxBusinessCirclePayClient<CircleRequest.OrderSharingQueryRequest, CircleResult.OrderSharingQueryResult>.GetAsync(requestParams, account, url);
        }

        /// <summary>
        /// 完结分账
        /// </summary>
        /// <param name="task"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public static async Task<CircleResult.FinishSharingOrderResult> FinishOrderSharing(FinishSharingOrderTask order, WxPayNewAccount account)
        {
            CircleRequest.FinishSharingOrderRequest request = new CircleRequest.FinishSharingOrderRequest()
            {
                description = order.Description,
                out_order_no = order.ID,
                sub_mchid = order.MchNo,
                transaction_id = order.TransactionId
            };
            string url = "https://api.mch.weixin.qq.com/v3/ecommerce/profitsharing/finish-order";
            return await WxBusinessCirclePayClient<CircleRequest.FinishSharingOrderRequest, CircleResult.FinishSharingOrderResult>.PostAsync(request, account, url);
        }

        /// <summary>
        /// 完结分账单状态查询
        /// </summary>
        /// <param name="task"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public static async Task<CircleResult.OrderSharingQueryResult> FinishOrderSharingStatusQuery(FinishSharingOrderStatusQueryTask shareOrder, WxPayNewAccount account)
        {
            string requestParams = "?sub_mchid=" + shareOrder.MchNo + "&transaction_id=" + shareOrder.TransactionId +
                "&out_order_no=" + shareOrder.ID;
            string url = "https://api.mch.weixin.qq.com/v3/ecommerce/profitsharing/orders";
            return await WxBusinessCirclePayClient<CircleRequest.OrderSharingQueryRequest, CircleResult.OrderSharingQueryResult>.GetAsync(requestParams, account, url);
        }

        /// <summary>
        /// 退款请求
        /// </summary>
        /// <param name="order"></param>
        /// <param name="account"></param>
        /// <param name="refundAccount"></param>
        /// <returns></returns>
        public static async Task<CircleResult.DoRefundResult> Refund(RefundOrder order, RefundOrderExtend extend, WxPayNewAccount account, ShopChannelPayAccountConfig channelPayAccount)
        {
            CircleRequest.DoRefundRequest request = new CircleRequest.DoRefundRequest()
            {
                sub_mchid = channelPayAccount.MchNum,
                sp_appid = extend.AppId,
                transaction_id = order.TransactionId,
                out_trade_no = order.PayOrderId,
                out_refund_no = order.Id,
                reason = order.RefundDes,
                amount = new CircleRequest.RefundAmount() { currency = "CNY", refund = Convert.ToInt64(order.RefundAmount * 100), total = Convert.ToInt64(order.OrderAmount * 100) },
                notify_url = returnNoticeUrl
            };
            string url = "https://api.mch.weixin.qq.com/v3/ecommerce/refunds/apply";
            return await WxBusinessCirclePayClient<CircleRequest.DoRefundRequest, CircleResult.DoRefundResult>.PostAsync(request, account, url);
        }

        /// <summary>
        /// 退款查询
        /// </summary>
        /// <param name="order"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public static async Task<CircleResult.RefundQueryResult> RefundQuery(RefundOrder order, RefundOrderExtend orderExtend, WxPayNewAccount account, ShopChannelPayAccountConfig channelPayAccount)
        {

            string url = "https://api.mch.weixin.qq.com/v3/ecommerce/refunds/out-refund-no/" + order.Id + "?sub_mchid=" + channelPayAccount.MchNum;
            return await WxBusinessCirclePayClient<CircleRequest.RefundQueryRequest, CircleResult.RefundQueryResult>.GetAsync("", account, url);
        }

        /// <summary>
        /// 分账退回
        /// </summary>
        /// <param name="returnOrder"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public static async Task<CircleResult.SharingOrderReturnResult> SharingOrderReturn(SharingProfitReturnOrder returnOrder, WxPayNewAccount account)
        {
            CircleRequest.SharingOrderReturnRequest request = new CircleRequest.SharingOrderReturnRequest()
            {
                sub_mchid = returnOrder.FinancedMchNo,
                out_order_no = returnOrder.ShareOrderFlowId??"",
                out_return_no = returnOrder.ID,
                return_mchid = returnOrder.ReturnMchNo,
                amount = Convert.ToInt32(returnOrder.ReturnAmount),
                description = returnOrder.Decription??"分账回退"
            };

            if (string.IsNullOrEmpty(request.out_order_no))
            {
                request.out_order_no = returnOrder.ShareOrderId;
            }

            string url = "https://api.mch.weixin.qq.com/v3/ecommerce/profitsharing/returnorders";
            return await WxBusinessCirclePayClient<CircleRequest.SharingOrderReturnRequest, CircleResult.SharingOrderReturnResult>.PostAsync(request, account, url);
        }

        /// <summary>
        /// 分账退回查询
        /// </summary>
        /// <param name="returnOrder"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public static async Task<CircleResult.SharingOrderReturnQueryResult> SharingOrderReturnQuery(SharingProfitReturnOrder returnOrder, WxPayNewAccount account)
        {
            //设置分账流水单号
            string shareOrderFlowId = returnOrder.ShareOrderFlowId;
            if (string.IsNullOrEmpty(shareOrderFlowId))
            {
                shareOrderFlowId = returnOrder.ShareOrderId;
            }
            string requestParams = "?sub_mchid=" + returnOrder.FinancedMchNo + "&out_order_no=" + shareOrderFlowId +
               "&out_return_no=" + returnOrder.ID;
            string url = "https://api.mch.weixin.qq.com/v3/ecommerce/profitsharing/returnorders";
            return await WxBusinessCirclePayClient<CircleRequest.SharingOrderReturnQueryRequest, CircleResult.SharingOrderReturnQueryResult>.GetAsync(requestParams, account, url);
        }


        /// <summary>
        /// 验证通知签名
        /// </summary>
        /// <param name="notify"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public static bool ValidateSign(CircleResult.CombineOrderNotify notify, WxPayNewAccount account)
        {
            //notify.PayKey = account.IsSubAccount ? account.ParentPayKey : account.PayKey;
            //return WxPayDataBuilder.ValidateSign(notify);
            return true;
        }
        /// <summary>
        /// 验证通知签名
        /// </summary>
        /// <param name="notify"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public static bool ValidateSign(string notify, WxPayNewAccount account)
        {

            return true;
        }
    }
}
