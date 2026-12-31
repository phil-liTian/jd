using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.Enum;
using Mc.PayCenter.SDK.WxPayNew.WxClient;
using Mc.PayCenter.SDK.WxPayNew.WxRequest;
using Mc.PayCenter.SDK.WxPayNew.WxResult;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.SDK.WxPayNew
{
    /// <summary>
    /// 微信支付相关请求帮助类
    /// </summary>
    public static class WxPayNewUtil
    {
        static readonly string payNoticeUrl = Util.GlobalConfigContainerUtil.Instance().WxPayNewPayNoticeUrl;
        static readonly string returnNoticeUrl = Util.GlobalConfigContainerUtil.Instance().WxPayNewReturnNoticeUrl;

        static readonly string bindAppId = Util.GlobalConfigContainerUtil.Instance().WxPayNewMallAppId;

        /// <summary>
        /// 统一下单接口
        /// </summary>
        /// <param name="order">支付单</param>
        /// <param name="account">支付账户</param>
        /// <param name="channel">支付方式 公众号或开放平台</param>
        /// <param name="openid">用户在公众号下的openid(如果支付方式为JSAPI则必传)</param>
        /// <returns></returns>
        public static async Task<CombineOrderUnifiedResult> UnifiedOrder(CombinePaymentOrder order, List<PayOrderExtend> orderExtends, WxPayNewAccount account, string openid, string appid)
        {

            //是否需要加密
            bool _isNeedEncrypt = false;
            CombineOrderRequestModel data = new CombineOrderRequestModel()
            {
                combine_appid = appid,
                combine_mchid = account.ServiceMchNo,
                combine_out_trade_no = order.Id,
                scene_info = new WxRequest.scene_info() { device_id = "12312311", payer_client_ip = "127.0.0.1" },
                sub_orders = new System.Collections.Generic.List<WxRequest.sub_orders>(),
                combine_payer_info = new WxRequest.combine_payer_info()
                {
                    openid = openid
                },
                notify_url = payNoticeUrl + account.SPAccountId + "/" + order.Id,
                time_expire = order.ExpireTime.ToString("yyyy-MM-ddTHH:mm:sszzz"),
                time_start = order.CreateTime.ToString("yyyy-MM-ddTHH:mm:sszzz")
            };

            var unifiedOrderExtend = orderExtends.FirstOrDefault();
            //添加实名支付信息
            if (unifiedOrderExtend != null && unifiedOrderExtend.UserAuthExtend != null && unifiedOrderExtend.UserAuthExtend.CheckUserAuth)
            {
                string payPubliceKey = "";
                if (account.IsUsePayPub && !string.IsNullOrEmpty(account.PlatformPayPublicKey))
                {
                    payPubliceKey = account.PlatformPayPublicKey;
                }

                data.combine_payer_info.identity = new combine_identity_payer_info();
                data.combine_payer_info.identity.type = "IDCARD";
                data.combine_payer_info.identity.number = !string.IsNullOrEmpty(unifiedOrderExtend.UserAuthExtend.IdCardNo) ?
                    WxRsaEncryptUtil.RSAEncryptByType(unifiedOrderExtend.UserAuthExtend.IdCardNo, account.PlatformCert, payPubliceKey, account.IsUsePayPub) : "";
                data.combine_payer_info.identity.name = !string.IsNullOrEmpty(unifiedOrderExtend.UserAuthExtend.UserName) ?
                    WxRsaEncryptUtil.RSAEncryptByType(unifiedOrderExtend.UserAuthExtend.UserName, account.PlatformCert, payPubliceKey, account.IsUsePayPub) : "";
                _isNeedEncrypt = true;
            }


            foreach (var item in order.PaymentOrderList)
            {
                var orderExtend = orderExtends.FirstOrDefault(l => l.ID == item.Id);
                bool isNeedSharing = orderExtend.SubsidyExtend.SubsidyAmount > 0 ? true : (orderExtend.SharingExtend.NeedFreeze|| orderExtend.SharingExtend.NeedShare || orderExtend.FundOverseaExtend.NeedFundOversea);
                data.sub_orders.Add(new WxRequest.sub_orders()
                {
                    mchid = account.ServiceMchNo,
                    attach = "",
                    amount = new WxRequest.amount() { currency = "CNY", total_amount = Convert.ToInt64(item.Amount * 100) },
                    description = item.OrderDes,
                    detail = item.OrderDes,
                    out_trade_no = item.Id,
                    profit_sharing = isNeedSharing,//需要补差，就需要分账，支付成功之后需要进行解冻
                    settle_info = new settle_info()
                    {
                        profit_sharing = isNeedSharing,// orderExtend.SharingExtend.NeedShare,
                        subsidy_amount = orderExtend.SubsidyExtend.SubsidyAmount
                    },
                    sub_mchid = orderExtend.SharingExtend.MchNo

                }); ;
            }
            string url = "https://api.mch.weixin.qq.com/v3/combine-transactions/jsapi";
            return await WxPayNewClient<CombineOrderRequestModel, CombineOrderUnifiedResult>.PostAsync(data, account, url, _isNeedEncrypt);
        }

        #region 资金管理

        #region 查询二级商户账户实时余额API

        /// <summary>
        /// 查询二级商户账户实时余额API
        /// </summary>
        /// <param name="mchNo">二级商户号</param>
        /// <param name="account">支付账号</param>
        /// <returns></returns>
        public static async Task<WxResult.FundBalanceQueryResult> FundBalanceQuery(string mchNo, WxPayNewAccount account)
        {
            string url = "https://api.mch.weixin.qq.com/v3/ecommerce/fund/balance/" + mchNo;
            return await WxPayNewClient<WxRequest.FundBalanceQueryRequest, WxResult.FundBalanceQueryResult>.GetAsync("", account, url);
        }

        #endregion

        #region 提现

        /// <summary>
        /// 提现
        /// </summary>
        /// <param name="withdraw"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public static async Task<WxResult.FundWithdrawResult> FundWithdraw(FundWithdraw withdraw, WxPayNewAccount account)
        {
            WxRequest.FundWithdrawRequest data = new WxRequest.FundWithdrawRequest()
            {
                amount = Convert.ToInt64(withdraw.Amount * 100),
                bank_memo = withdraw.Remark,
                out_request_no = withdraw.ID,
                remark = "",
                sub_mchid = withdraw.MchNo,
            };
            string url = "https://api.mch.weixin.qq.com/v3/ecommerce/fund/withdraw";
            return await WxPayNewClient<WxRequest.FundWithdrawRequest, WxResult.FundWithdrawResult>.PostAsync(data, account, url);
        }

        #endregion


        #region 查询提现状态

        /// <summary>
        /// 
        /// </summary>
        /// <param name="withdraw"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public static async Task<WxResult.FundWithdrawStateQueryResult> FundWithdrawStateQuery(FundWithdraw withdraw, WxPayNewAccount account)
        {
            string url = "https://api.mch.weixin.qq.com/v3/ecommerce/fund/withdraw/out-request-no/" + withdraw.ID + "?sub_mchid=" + withdraw.MchNo;
            return await WxPayNewClient<WxRequest.FundWithdrawStateQueryRequest, WxResult.FundWithdrawStateQueryResult>.GetAsync("", account, url);
        }

        #endregion

        #region 查询服务商实时余额

        /// <summary>
        /// 查询服务商实时余额
        /// </summary>
        /// <param name="account"></param>
        /// <returns></returns>
        public static async Task<MerchantFundBalanceQueryResult> MerchantFundBalanceQuery(WxPayNewAccount account)
        {
            string url = "https://api.mch.weixin.qq.com/v3/merchant/fund/balance/BASIC";
            return await WxPayNewClient<WxRequest.FundWithdrawStateQueryRequest, MerchantFundBalanceQueryResult>.GetAsync("", account, url);
        }

        #endregion

        #endregion

        #region 补差相关接口

        /// <summary>
        /// 请求补差
        /// </summary>
        /// <returns></returns>
        public static async Task<SubsidyCreateResult> SubsidyCreate(SubsidyOrderTask order, WxPayNewAccount account)
        {
            SubsidyCreateRequest data = new SubsidyCreateRequest()
            {
                amount = order.Amount,
                description = order.Description,
                refund_id = "",
                sub_mchid = order.MchNo,
                transaction_id = order.Transaction,
            };
            string url = "https://api.mch.weixin.qq.com/v3/ecommerce/subsidies/create";
            return await WxPayNewClient<SubsidyCreateRequest, SubsidyCreateResult>.PostAsync(data, account, url);
        }

        /// <summary>
        /// 请求补差回退
        /// </summary>
        /// <returns></returns>
        public static async Task<SubsidyReturnResult> SubsidyReturn(SubsidyReturnOrderTask order, WxPayNewAccount account)
        {
            SubsidyReturnRequest data = new SubsidyReturnRequest()
            {
                amount = order.Amount,
                description = order.Description,
                out_order_no = order.ID,
                refund_id = order.RefundTransaction,
                sub_mchid = order.MchNo,
                transaction_id = order.Transaction
            };
            string url = "https://api.mch.weixin.qq.com/v3/ecommerce/subsidies/return";
            return await WxPayNewClient<SubsidyReturnRequest, SubsidyReturnResult>.PostAsync(data, account, url);
        }

        #endregion

        /// <summary>
        /// 订单查询
        /// </summary>
        /// <param name="order"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public static async Task<CombineOrderNotify> OrderQuery(CombinePaymentOrder order, WxPayNewAccount account)
        {
            string url = "https://api.mch.weixin.qq.com/v3/combine-transactions/out-trade-no/";
            return await WxPayNewClient<CombineOrderQueryData, CombineOrderNotify>.GetAsync(order.Id, account, url);
        }

        /// <summary>
        /// 添加分账方
        /// </summary>
        /// <param name="subMchId"></param>
        /// <param name="mchName"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public static async Task<ReceiversAddResult> ReceiversAdd(SDK.WxPayNew.WxRequest.ReceiversAddRequest request, WxPayNewAccount account)
        {
            string url = "https://api.mch.weixin.qq.com/v3/ecommerce/profitsharing/receivers/add";
            return await WxPayNewClient<ReceiversAddRequest, ReceiversAddResult>.PostAsync(request, account, url);
        }

        /// <summary>
        /// 删除分账接收方
        /// </summary>
        /// <param name="request"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public static async Task<ReceiversAddResult> ReceiversDelete(ReceiversDeleteRequest request, WxPayNewAccount account)
        {
            string url = "https://api.mch.weixin.qq.com/v3/ecommerce/profitsharing/receivers/delete";
            return await WxPayNewClient<ReceiversDeleteRequest, ReceiversAddResult>.PostAsync(request, account, url);
        }

        /// <summary>
        /// 获取账户余额
        /// </summary>
        /// <param name="order"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public static async Task<FundBalanceResult> FundBalance(string sub_mchid, WxPayNewAccount account)
        {
            string url = "https://api.mch.weixin.qq.com/v3/ecommerce/fund/balance/";
            return await WxPayNewClient<FundBalanceRequest, FundBalanceResult>.GetAsync(sub_mchid, account, url);
        }



        #region  分账相关

        /// <summary>
        /// 执行分账任务
        /// </summary>
        /// <param name="sub_mchid"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public static async Task<OrderSharingResult> OrderSharingExcute(ShopAccount shopAccount, SharingProfitOrder shareOrder, WxPayNewAccount account, string subMchNo, string receiveMchNo,string shareFlowId="")
        {
            WxRequest.OrderSharingRequest request = new WxRequest.OrderSharingRequest()
            {

                appid = account.AppId,
                sub_mchid = subMchNo,
                transaction_id = shareOrder.TransactionId,
                out_order_no = shareOrder.ID,
                finish = false,
                receivers = new System.Collections.Generic.List<receiver>(),
            };
            if (!string.IsNullOrEmpty(shareFlowId))
            {
                request.out_order_no = shareFlowId;
            }
            request.appid = bindAppId;
            request.receivers.Add(new receiver
            {
                receiver_account = receiveMchNo,
                amount = shareOrder.Amount,
                description = shareOrder.Description,
                type = shopAccount.AccountType == MerchantAccountType.Personal ? "PERSONAL_OPENID" : "MERCHANT_ID"    //UNDO这里类型先固定，后期要调整读取配置
            });
            string url = "https://api.mch.weixin.qq.com/v3/ecommerce/profitsharing/orders/";
            return await WxPayNewClient<WxRequest.OrderSharingRequest, OrderSharingResult>.PostAsync(request, account, url);
        }

        /// <summary>
        /// 执行分账查询任务
        /// </summary>
        /// <param name="task"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public static async Task<OrderSharingQueryResult> OrderSharingQuery(SharingProfitOrder shareOrder, string financedMchNo, WxPayNewAccount account)
        {
            string requestParams = "?sub_mchid=" + financedMchNo + "&transaction_id=" + shareOrder.TransactionId +
                    "&out_order_no=" + shareOrder.ShareFlowId;
            string url = "https://api.mch.weixin.qq.com/v3/ecommerce/profitsharing/orders";
            return await WxPayNewClient<WxRequest.OrderSharingQueryRequest, OrderSharingQueryResult>.GetAsync(requestParams, account, url);
        }

        #endregion

        /// <summary>
        /// 完结分账
        /// </summary>
        /// <param name="task"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public static async Task<WxResult.FinishSharingOrderResult> FinishOrderSharing(FinishSharingOrderTask order, WxPayNewAccount account)
        {
            WxRequest.FinishSharingOrderRequest request = new WxRequest.FinishSharingOrderRequest()
            {
                description = order.Description,
                out_order_no = order.ID,
                sub_mchid = order.MchNo,
                transaction_id = order.TransactionId
            };
            string url = "https://api.mch.weixin.qq.com/v3/ecommerce/profitsharing/finish-order";
            return await WxPayNewClient<WxRequest.FinishSharingOrderRequest, WxResult.FinishSharingOrderResult>.PostAsync(request, account, url);
        }

        /// <summary>
        /// 完结分账单状态查询
        /// </summary>
        /// <param name="task"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public static async Task<OrderSharingQueryResult> FinishOrderSharingStatusQuery(FinishSharingOrderStatusQueryTask shareOrder, WxPayNewAccount account)
        {
            string requestParams = "?sub_mchid=" + shareOrder.MchNo + "&transaction_id=" + shareOrder.TransactionId +
                "&out_order_no=" + shareOrder.ID;
            string url = "https://api.mch.weixin.qq.com/v3/ecommerce/profitsharing/orders";
            return await WxPayNewClient<WxRequest.OrderSharingQueryRequest, OrderSharingQueryResult>.GetAsync(requestParams, account, url);
        }

        /// <summary>
        /// 退款请求
        /// </summary>
        /// <param name="order"></param>
        /// <param name="account"></param>
        /// <param name="refundAccount"></param>
        /// <returns></returns>
        public static async Task<DoRefundResult> Refund(RefundOrder order, RefundOrderExtend extend, WxPayNewAccount account)
        {
            DoRefundRequest request = new DoRefundRequest()
            {
                sub_mchid = extend.MchId,
                sp_appid = extend.AppId,
                transaction_id = order.TransactionId,
                out_trade_no = order.PayOrderId,
                out_refund_no = order.Id,
                reason = order.RefundDes,
                amount = new RefundAmount() { currency = "CNY", refund = Convert.ToInt64(order.RefundAmount * 100), total = Convert.ToInt64(order.OrderAmount * 100) },
                notify_url = returnNoticeUrl
            };
            string url = "https://api.mch.weixin.qq.com/v3/ecommerce/refunds/apply";
            return await WxPayNewClient<DoRefundRequest, DoRefundResult>.PostAsync(request, account, url);
        }

        /// <summary>
        /// 退款查询
        /// </summary>
        /// <param name="order"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public static async Task<RefundQueryResult> RefundQuery(RefundOrder order, RefundOrderExtend orderExtend, WxPayNewAccount account)
        {

            string url = "https://api.mch.weixin.qq.com/v3/ecommerce/refunds/out-refund-no/" + order.Id + "?sub_mchid=" + orderExtend.MchId;
            return await WxPayNewClient<RefundQueryRequest, RefundQueryResult>.GetAsync("", account, url);
        }

        /// <summary>
        /// 分账退回
        /// </summary>
        /// <param name="returnOrder"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public static async Task<SharingOrderReturnResult> SharingOrderReturn(SharingProfitReturnOrder returnOrder, WxPayNewAccount account)
        {
            SharingOrderReturnRequest request = new SharingOrderReturnRequest()
            {
                sub_mchid = returnOrder.FinancedMchNo,
                out_order_no = returnOrder.ShareOrderFlowId ?? "",
                out_return_no = returnOrder.ID,
                return_mchid = returnOrder.ReturnMchNo,
                amount = Convert.ToInt32(returnOrder.ReturnAmount),
                description = returnOrder.Decription ?? "分账回退"
            };

            if (string.IsNullOrEmpty(request.out_order_no))
            {
                request.out_order_no = returnOrder.ShareOrderId;
            }

            string url = "https://api.mch.weixin.qq.com/v3/ecommerce/profitsharing/returnorders";
            return await WxPayNewClient<SharingOrderReturnRequest, SharingOrderReturnResult>.PostAsync(request, account, url);
        }

        /// <summary>
        /// 分账退回查询
        /// </summary>
        /// <param name="returnOrder"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public static async Task<SharingOrderReturnQueryResult> SharingOrderReturnQuery(SharingProfitReturnOrder returnOrder, WxPayNewAccount account)
        {
            //设置分账流水单号
            string shareOrderFlowId = returnOrder.ShareOrderFlowId;
            if (string.IsNullOrEmpty(shareOrderFlowId))
            {
                shareOrderFlowId = returnOrder.ShareOrderId;
            }
            string requestParams = "?sub_mchid=" + returnOrder.FinancedMchNo + "&out_order_no=" + shareOrderFlowId +
               "&ut_return_no=" + returnOrder.ID;
            string url = "https://api.mch.weixin.qq.com/v3/ecommerce/profitsharing/returnorders";
            return await WxPayNewClient<SharingOrderReturnQueryRequest, SharingOrderReturnQueryResult>.GetAsync(requestParams, account, url);
        }


        /// <summary>
        /// 验证通知签名
        /// </summary>
        /// <param name="notify"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public static bool ValidateSign(CombineOrderNotify notify, WxPayNewAccount account)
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

        #region 电商资金账单相关方法

        /// <summary>
        /// 交易账单
        /// </summary>
        /// <param name="billDate"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public static async Task<FundBillResult> FundTradeBill(string billDate, WxPayNewAccount account)
        {
            string requestParams = "?bill_date=" + billDate + "&bill_type=ALL";
            string url = "https://api.mch.weixin.qq.com/v3/bill/tradebill";
            return await WxPayNewClient<TradeBillRequest, FundBillResult>.GetAsync(requestParams, account, url);
        }

        /// <summary>
        /// 资金账单
        /// </summary>
        /// <param name="billDate"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public static async Task<FundBillResult> FundFlowBill(string billDate, WxPayNewAccount account)
        {
            string requestParams = "?bill_date=" + billDate + "&account_type=BASIC";
            string url = "https://api.mch.weixin.qq.com/v3/bill/fundflowbill";
            return await WxPayNewClient<FundFlowBillRequest, FundBillResult>.GetAsync(requestParams, account, url);
        }
        /// <summary>
        /// 申请二级商户资金账单API
        /// </summary>
        /// <param name="billDate"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public static async Task<MerchantFundFlowBillDownLoadResult> MerchantFundFlowBill(string billDate, WxPayNewAccount account)
        {
            string requestParams = "?bill_date=" + billDate + "&account_type=ALL&algorithm=AEAD_AES_256_GCM";
            string url = "https://api.mch.weixin.qq.com/v3/ecommerce/bill/fundflowbill";
            return await WxPayNewClient<MerchantFundFlowBillDownLoadRequest, MerchantFundFlowBillDownLoadResult>.GetAsync(requestParams, account, url);
        }
        /// <summary>
        ///路径下载获取二进制内容
        /// </summary>
        /// <param name="downloadUrl"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public static async Task<byte[]> GetByteUrlDownLoad(string downloadUrl, WxPayNewAccount account)
        {
            return await WxPayNewClient<FundFlowBillRequest, string>.GetDownLoadByteAsync("", account, downloadUrl);
        }
        /// <summary>
        /// 路径下载获取字符串内容
        /// </summary>
        /// <param name="downloadUrl"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public static async Task<string> GetStringUrlDownLoad(string downloadUrl, WxPayNewAccount account)
        {
            return await WxPayNewClient<FundFlowBillRequest, string>.GetDownLoadStringAsync("", account, downloadUrl);
        }

        #endregion

    }
}
