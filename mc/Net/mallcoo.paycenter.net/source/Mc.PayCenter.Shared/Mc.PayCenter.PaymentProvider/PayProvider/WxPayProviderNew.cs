using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Exceptions;
using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.Enum;
using Mc.PayCenter.IProvider;
using Mc.PayCenter.Protocol;
using Mc.PayCenter.ProviderEntity;
using Mc.PayCenter.SDK;
using Mc.PayCenter.SDK.McNotify;
using Mc.PayCenter.SDK.WxPayNew;
using Mc.PayCenter.SDK.WxPayNew.WxResult;
using Mc.PayCenter.Util;
using MongoDB.Bson.Serialization;
using StackExchange.Redis;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace Mc.PayCenter.PaymentProvider.Providers
{
    [DependencyIoc(typeof(IPayProvider), (int)PayChannel.WxPayNew)]
    [DependencyIoc(typeof(ICombinePayProvider), (int)PayChannel.WxPayNew)]
    public class WxPayProviderNew : ProviderBaseNew<WxPayNewAccount>
    {
        public WxPayProviderNew(Microsoft.Extensions.DependencyInjection.IServiceCollection _services) : base(new Log(nameof(WxPayProviderNew)), _services)
        {
        }

        #region 支付相关方法

        /// <summary>
        /// 查询订单支付结果
        /// </summary>
        /// <param name="order"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        protected override async Task<PaymentNewNotify> GetOrderQueryNotify(CombinePaymentOrder combineOrder, List<PayOrderExtend> payOrderExtends, WxPayNewAccount account, List<ShopChannelPayAccountConfig> channelPayAccounts)
        {
            var result = await WxPayNewUtil.OrderQuery(combineOrder, account);
            if (string.IsNullOrEmpty(result.code) && result.sub_orders.All(p => p.trade_state == "SUCCESS"))
            {
                PaymentNewNotify notify = new PaymentNewNotify()
                {
                    SellerId = result.combine_mchid,
                    Buyer = combineOrder.Buyer,
                    AppId = result.combine_appid,
                    OutTradeNo = combineOrder.Id,
                    TimeEnd = DateTime.Parse(result.sub_orders.FirstOrDefault().success_time),
                    //TransactionId = result.rspData.bankSerialNo,
                    TradeState = result.sub_orders.FirstOrDefault().trade_state,
                    Channel = (int)PayChannel.WxPayNew,
                    SPAccountId = account.SPAccountId,
                    SubOrders = new List<SubOrderNotify>()
                };
                foreach (var item in result.sub_orders)
                {
                    notify.SubOrders.Add(new SubOrderNotify()
                    {
                        OutTradeNo = item.out_trade_no,
                        TransactionId = item.transaction_id,
                        SellerId = item.sub_mchid,
                        Amount = Convert.ToDecimal(item.amount.payer_amount / 100.0)
                    });
                }
                return notify;
            }
            return null;
        }

        /// <summary>
        /// 转换回调内容
        /// </summary>
        /// <param name="notify"></param>
        /// <returns></returns>
        protected override async Task<IPayNewNotify> GetPayNotify(string notify)
        {
            long spAccountId = Convert.ToInt64(System.Text.RegularExpressions.Regex.Split(notify, "##")[0]);
            string orderId = System.Text.RegularExpressions.Regex.Split(notify, "##")[1];
            string payNotify = System.Text.RegularExpressions.Regex.Split(notify, "##")[2];
            var account = await _platformAccountService.GetPlatfromAccountByAccountId<WxPayNewAccount>(spAccountId, (int)PayChannel.WxPayNew);
            CombinePayCallbackResult response;
            try
            {
                response = Newtonsoft.Json.JsonConvert.DeserializeObject<CombinePayCallbackResult>(payNotify);
                string orderNotify = WxAesGcmUtil.AesGcmDecrypt(response.resource.associated_data, response.resource.nonce, response.resource.ciphertext, account.ApiV3SecretKey);
                var notifyResult = Newtonsoft.Json.JsonConvert.DeserializeObject<CombineOrderNotify>(orderNotify);
                PaymentNewNotify _notify = new PaymentNewNotify()
                {
                    SellerId = notifyResult.combine_mchid,
                    Buyer = notifyResult.combine_payer_info.openid,
                    AppId = notifyResult.combine_appid,
                    OutTradeNo = orderId,
                    TimeEnd = DateTime.Parse(notifyResult.sub_orders.FirstOrDefault().success_time),
                    //TransactionId = result.rspData.bankSerialNo,
                    TradeState = notifyResult.sub_orders.FirstOrDefault().trade_state,
                    Channel = (int)PayChannel.WxPayNew,
                    SubOrders = new List<SubOrderNotify>()
                };
                foreach (var item in notifyResult.sub_orders)
                {
                    _notify.SubOrders.Add(new SubOrderNotify()
                    {
                        OutTradeNo = item.out_trade_no,
                        TransactionId = item.transaction_id,
                        SellerId = item.sub_mchid,
                        Amount = Convert.ToDecimal(item.amount.payer_amount / 100.0)
                    });
                }
                return _notify as IPayNewNotify;
            }
            catch (Exception)
            {
                throw new McPayException(ResponseCode.Fail);
            }
        }

        /// <summary>
        /// 获取支付参数
        /// </summary>
        /// <param name="order"></param>
        /// <param name="account"></param>
        /// <param name="openid"></param>
        /// <param name="returnUrl"></param>
        /// <returns></returns>
        protected override async Task<PayParams> GetPayParams(CombinePaymentOrder combineOrder, List<PayOrderExtend> orderExtends, WxPayNewAccount account, string openid, string returnUrl, string appid, int selectPlan)
        {
            List<Tuple<long, long>> MchIdAndshopId = orderExtends.Select(l => new Tuple<long, long>(l.SharingExtend.MchId, l.SharingExtend.ShopId)).ToList();

            var mchList = await _shopAccountRepository.GetAccountListAsyncById(MchIdAndshopId);
            if (mchList == null || mchList.Count() == 0)
            {
                throw new McPayException(ResponseCode.PayAccountNotFound);
            }
            var channelPayAccounts = await _shopChannelPayAccountConfigRep.GetListByMchIdsAndChannel(mchList.Select(p => p.ID).ToList(), combineOrder.Channel);
            //开始填入相关信息
            var shopAccount = new ShopAccount();

            var shopChannelPayAccount = new ShopChannelPayAccountConfig();
            foreach (var orderExtend in orderExtends)
            {
                if (orderExtend.SharingExtend.ShopId != 0)
                {
                    //这边的代码有问题，后续需要将参数加入到getparams里面，目前只有一个合单支付渠道，暂时这样写死
                    shopAccount = mchList.FirstOrDefault(l => l.ShopID == orderExtend.SharingExtend.ShopId);

                    shopChannelPayAccount = channelPayAccounts.FirstOrDefault(l => l.ShopID == orderExtend.SharingExtend.ShopId);
                }
                else
                {
                    shopAccount = mchList.FirstOrDefault(l => l.ID == orderExtend.SharingExtend.MchId);
                    shopChannelPayAccount = channelPayAccounts.FirstOrDefault(l => l.ShopAccountId == orderExtend.SharingExtend.MchId);
                }
                orderExtend.SharingExtend.MchId = shopAccount.ID;
                //目前的业务，在商户支付环节，目前的要求是除了平台账号之外，只支持一个字段，就是商户号
                orderExtend.SharingExtend.MchNo = shopChannelPayAccount.MchNum;//这边修改商户号
                orderExtend.SharingExtend.ShopName = shopAccount.ShopName;
                orderExtend.SharingExtend.ShopId = shopAccount.ShopID;
                orderExtend.SPAccountId = shopAccount.PlatformAccountID;
                orderExtend.SPMchNo = account.GetMchId();
                orderExtend.SubsidyExtend.SubsidyPlatform = GetSubsidyPlatform(combineOrder.Channel);
                orderExtend.PlanExtend = new PlanExtend()
                {
                    SelectPlan = selectPlan
                };
                //更新数据
                var paymentOrder = combineOrder.PaymentOrderList.FirstOrDefault(l => l.Id == orderExtend.ID);
                if (paymentOrder != null)
                {
                    paymentOrder.AccountId = "ISV" + "_" + combineOrder.MallId + "_" + orderExtend.SharingExtend.MchId.ToString();
                }
            }
            await _OrderExtendRepository.UpdateManyAsync(orderExtends);

            var response = await WxPayNewUtil.UnifiedOrder(combineOrder, orderExtends, account, openid, appid);
            if (!response.IsSuccess)
            {
                _log.Info($"单号：{combineOrder.Id},统一下单，{Newtonsoft.Json.JsonConvert.SerializeObject(response)}");
                throw new McPayException(ResponseCode.UnifiedOrderFaild, response.code);
            }

            WxParamsNew wxParams = new WxParamsNew()
            {
                appId = account.AppId,
                nonceStr = Guid.NewGuid().ToString("n"),
                package = "prepay_id=" + response.prepay_id,
                signType = "RSA",
                timeStamp = Util.Common.ConvertDateTimeInt(DateTime.Now).ToString(),
            };
            string message = $"{appid}\n{wxParams.timeStamp}\n{wxParams.nonceStr}\n{wxParams.package}\n";

            wxParams.paySign = MakeSign(message, account);
            return new Protocol.PayParams()
            {
                WxParamsNew = wxParams
            };
        }

        #endregion

        #region 退款相关方法

        /// <summary>
        /// 开始退款，这边注意到涉及到分账退回
        /// </summary>
        /// <param name="order"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        protected override async Task<RefundCreateResult> DoRefund(RefundOrder order, WxPayNewAccount account, ShopAccount shopAccount)
        {
            var extend = await _refundOrderExtendRepository.GetRefundOrderExtend(order.Id, order.MallId);
            var response = await WxPayNewUtil.Refund(order, extend, account);
            RefundCreateResult result = new RefundCreateResult();
            if (response.IsSuccess)
            {
                result.State = ResultState.Success;
                result.TransactionId = response.refund_id;
            }
            else
            {
                result.ErrCode = response.code;
                result.ErrMsg = response.message;
                result.State = ResultState.Failed;
            }
            return result;
        }

        /// <summary>
        /// 退款查询任务
        /// </summary>
        /// <param name="order"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        protected override async Task DoRefundQuery(RefundOrder order, RefundOrderExtend orderExtend, WxPayNewAccount account, ShopAccount shopAccount)
        {
            var response = await WxPayNewUtil.RefundQuery(order, orderExtend, account);
            if (response.status == "SUCCESS")
            {
                RefundNotify notify = new RefundNotify()
                {
                    AppId = order.AppId,
                    //Buyer = account.SubMchNo,
                    RefundAmount = response.amount.refund,
                    RefundNo = response.refund_id,
                    TimeEnd = DateTime.Parse(response.success_time),
                    TransactionId = response.transaction_id

                };
                //退款完成处理
                await _payNewProcess.RefundCompleted(order, notify);
                //退款完成，插入一条异步分账拆分任务，本次调整不会有分账回退，后续再增加
                return;
            }
            return;
        }



        /// <summary>
        /// 是否可以退款
        /// </summary>
        /// <param name="order"></param>
        /// <param name="code"></param>
        /// <returns></returns>
        protected override async Task<RefundVerificateResult> CanRefund(RefundOrder order, PaymentOrder payOrder, PayOrderExtend payOrderExtend, ShopAccount shopAccount)
        {
            RefundVerificateResult result = new RefundVerificateResult()
            {
                CanRefund = true,
                Code = ResponseCode.Success
            };

            //验证退款期限
            string wxPayNewConfigId = $"{order.MallId}_{(int)ApplyCategories.WxBusiness}";
            //获取电商收付通支付账号
            var wxPayNewConfig = await _shopMallPayChannelConfigRep.GetAsync(wxPayNewConfigId);
            WxPayNewBaseExt wxPayNewExt = BsonSerializer.Deserialize<WxPayNewBaseExt>(wxPayNewConfig.Extend);
            var finishShareOrder = await _finishSharingOrderRepository.GetOrderByPayOrderId(order.PayOrderId);
            //验证退款期限
            if (wxPayNewExt != null && wxPayNewExt.FundOverSeaEnabled && wxPayNewExt.RefundPeriod > 0 && shopAccount.ShopID > 0 && wxPayNewExt.ShopIds.Contains(shopAccount.ShopID))
            {
                //如果需要冻结，则以资金解冻时间为准，否则以支付时间为准
                if (payOrderExtend.SharingExtend.NeedFreeze)
                {
                    if (finishShareOrder != null && finishShareOrder.SharingStatus == SharingStatus.FINISHED && finishShareOrder.FinishSharingTime.AddDays(wxPayNewExt.RefundPeriod) < DateTime.Now)
                    {
                        result.Code = ResponseCode.RefundPeriodOverConfig;
                        result.CanRefund = false;
                        return result;
                    }
                }
                else
                {
                    if (payOrder.PaymentTime.AddDays(wxPayNewExt.RefundPeriod) < DateTime.Now)
                    {
                        result.Code = ResponseCode.RefundPeriodOverConfig;
                        result.CanRefund = false;
                        return result;
                    }
                }
            }
            return result;
        }



        #endregion

        #region 通用工具方法

        private string MakeSign(string message, WxPayNewAccount account)
        {
            //签名字符串私钥加密
            string signature = Convert.ToBase64String(account.Certificate.GetRSAPrivateKey().SignData(Encoding.UTF8.GetBytes(message), HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1));
            return signature;
        }

        protected override string Succuess(WxPayNewAccount account)
        {
            return "success";
        }

        protected override bool ValidateRefundAccount(WxPayNewAccount account, WxPayNewAccount currentAccount, out ResponseCode code)
        {

            throw new NotImplementedException();
        }

        protected override bool ValidateSign(string notify, WxPayNewAccount account)
        {
            bool isVerify = true;
            string orderId = "";
            try
            {
                var signData = System.Text.RegularExpressions.Regex.Split(notify, "##");
                orderId = signData[1];
                string payNotify = signData[2];
                var signatureStr = signData[3];
                var nonceStr = signData[4];
                var timestampStr = signData[5];
                var serialNo = signData[6];
                if (!string.IsNullOrEmpty(signatureStr) && !string.IsNullOrEmpty(nonceStr) && !string.IsNullOrEmpty(timestampStr))
                {
                    string message = $"{timestampStr}\n{nonceStr}\n{payNotify}\n";
                    if (!string.IsNullOrEmpty(serialNo) && serialNo.StartsWith("PUB_KEY_ID_"))
                    {
                        isVerify = WxRsaEncryptUtil.RSA256PayPubVerifySign(signatureStr, account.PlatformPayPublicKey, "", message);
                    }
                    else
                    {
                        isVerify = WxRsaEncryptUtil.RSA256VerifySign(signatureStr, account.PlatformCert, "", message);
                    }
                }
                return isVerify;
            }
            catch (Exception ex)
            {
                _log.Error("订单号{0}验签失败：{1}", orderId, ex);
                throw new McPayException(ResponseCode.VerifySignFaild);
            }
        }

        protected override bool ValidateTradeStatus(IPayNotify notify, out string code, out string msg)
        {
            msg = string.Empty;
            code = "1";
            return true;
        }

        #endregion
    }
}
