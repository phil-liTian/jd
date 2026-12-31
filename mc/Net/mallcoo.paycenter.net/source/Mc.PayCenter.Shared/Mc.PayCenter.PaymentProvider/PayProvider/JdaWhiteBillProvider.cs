using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Exceptions;
using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.Enum;
using Mc.PayCenter.IProvider;
using Mc.PayCenter.PaymentProvider.Providers;
using Mc.PayCenter.Protocol;
using Mc.PayCenter.ProviderEntity;
using Mc.PayCenter.SDK;
using Mc.PayCenter.SDK.JdAggregate;
using Mc.PayCenter.SDK.JdAggregate.JdaResult;
using Mc.PayCenter.SDK.McNotify;
using Mc.PayCenter.Util;
using Newtonsoft.Json;

namespace Mc.PayCenter.PaymentProvider.PayProvider
{
    /// <summary>
    /// 京东白条分期支付
    /// </summary>
    [DependencyIoc(typeof(IPayProvider), (int)PayChannel.JdaWhiteBill)]
    [DependencyIoc(typeof(ICombinePayProvider), (int)PayChannel.JdaWhiteBill)]
    public class JdaWhiteBillProvider : ProviderBaseNew<JdaPayAccount>
    {
        /// <summary>
        /// 京东进件信息
        /// </summary>
        protected readonly IJdaShopApplyMentsInfoRepository jdaApplyMentInfoRep;

        /// <summary>
        /// 商户进件配置关联表仓储
        /// </summary>
        protected readonly IShopApplyConfigRelationRepository _shopApplyConfigRelationRep;

        /// <summary>
        /// 商户进件账号配置仓储
        /// </summary>
        protected readonly IApplyAccountConfigRepository _shopApplyAccountConfigRep;

        private static readonly string ClientDomain = GlobalConfigContainerUtil.Instance().ClientDomain;

        public JdaWhiteBillProvider(Microsoft.Extensions.DependencyInjection.IServiceCollection _services) : base(new Util.Log(nameof(JdaWhiteBillProvider)), _services)
        {
            jdaApplyMentInfoRep = ObjectFactory.GetInstance<IJdaShopApplyMentsInfoRepository>(_services);
            _shopApplyConfigRelationRep = ObjectFactory.GetInstance<IShopApplyConfigRelationRepository>(_services);
            _shopApplyAccountConfigRep = ObjectFactory.GetInstance<IApplyAccountConfigRepository>(_services);
        }

        #region 支付

        /// <summary>
        /// 获取支付参数
        /// </summary>
        /// <param name="order"></param>
        /// <param name="orderExtends"></param>
        /// <param name="account"></param>
        /// <param name="openid"></param>
        /// <param name="returnUrl"></param>
        /// <param name="appid"></param>
        /// <returns></returns>
        protected override async Task<PayParams> GetPayParams(CombinePaymentOrder combineOrder, List<PayOrderExtend> orderExtends, JdaPayAccount account, string openid, string returnUrl, string appid, int selectPlan)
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

            var applyInfo = await jdaApplyMentInfoRep.GetInfoByShopAccountId(orderExtends[0].SharingExtend.MchId);


            //获取商户号关联关系
            string relationId = $"{orderExtends[0].SharingExtend.MchId}_{(int)ApplyCategories.JdAggregate}";
            var relation = await _shopApplyConfigRelationRep.GetAsync(relationId);

            var applyAccountConfig = await _shopApplyAccountConfigRep.GetAsync((long)relation?.ApplyConfigId);

            var response = await JdaWhiteBillPayUtil.UnifiedOrder(combineOrder, orderExtends, account, channelPayAccounts, applyInfo, returnUrl, applyAccountConfig);
            if (!response.IsSuccess())
            {
                _log.Info($"单号：{combineOrder.Id},统一下单，{Newtonsoft.Json.JsonConvert.SerializeObject(response)}");
                throw new McPayException(ResponseCode.UnifiedOrderFaild, response.error?.errorMsg);
            }

            return new PayParams()
            {
                JdaWhiteBillResult = new JdaWhiteBillResult()
                {
                    ReturnUrl = response.data.bankRequest.PAY_URL
                }
            };
        }

        /// <summary>
        /// 查询订单结果
        /// </summary>
        /// <param name="order"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        protected override async Task<PaymentNewNotify> GetOrderQueryNotify(CombinePaymentOrder combineOrder, List<PayOrderExtend> orderExtends, JdaPayAccount account, List<ShopChannelPayAccountConfig> channelPayAccounts)
        {
            if (combineOrder.PaymentOrderList != null && combineOrder.PaymentOrderList.Count() > 1)
            {
                throw new McPayException(Enum.ResponseCode.ChannelNotSupportFund);
            }
            var paymentorder = combineOrder.PaymentOrderList[0];//这边如果出现异常，就出去
            var orderExtend = orderExtends[0];
            var response = await JdaWhiteBillPayUtil.OrderQuery(combineOrder, orderExtends, account, channelPayAccounts);
            if (response.IsSuccess() && response.data.status == "SUCCESS")
            {
                PaymentNewNotify notify = new PaymentNewNotify()
                {
                    SellerId = orderExtend.SharingExtend.MchNo,
                    AccountVersion = 0,
                    AppId = orderExtend.AppId,
                    Buyer = response.data.openID,
                    BuyerUid = combineOrder.UserId.ToString(),
                    Channel = (int)PayChannel.JdaWhiteBill,
                    OutTradeNo = combineOrder.Id,
                    SPAccountId = orderExtend.SPAccountId,
                    SubOrders = new List<SubOrderNotify>(),
                    TimeEnd = DateTime.Parse(response.data.completeTime),
                    TradeState = response.data.status,
                    TransactionId = response.data.orderNum
                };
                notify.SubOrders.Add(new SubOrderNotify()
                {
                    Amount = decimal.Parse(response.data.orderAmount),
                    Buyer = response.data.openID,
                    BuyerUid = combineOrder.UserId.ToString(),
                    OutTradeNo = paymentorder.Id,
                    SellerId = orderExtend.SharingExtend.MchNo,
                    TransactionId = response.data.orderNum
                });
                return notify;
            }
            return null;
        }

        /// <summary>
        /// 将通知报文转换成可以被解析的对象
        /// </summary>
        /// <param name="notify"></param>
        /// <returns></returns>
        protected override async Task<IPayNewNotify> GetPayNotify(string notify)
        {
            if (string.IsNullOrEmpty(notify))
            {
                throw new McPayException(ResponseCode.Fail);
            }

            //目前写的方法不好，后续可能会调整
            // $"{token}##secretKey={accessKey}&timestamp={timestamp}&path=/v3/order/query&body=${str}";
            var splits = System.Text.RegularExpressions.Regex.Split(notify, "##");
            string content = splits[1].Split('&')[3].Split('=')[1];
            var callback = JsonConvert.DeserializeObject<JdaPayCallbackResult>(content);
            var orderextends = await _OrderExtendRepository.GetOrderExtendByCombineOrderId(callback.requestNum);
            //判断订单是否已经支付
            if (callback.status != "SUCCESS")
            {
                throw new McPayException(ResponseCode.Fail);
            }
            PaymentNewNotify newNotify = new PaymentNewNotify()
            {
                AccountVersion = 0,
                Buyer = callback.openID,
                Channel = (int)PayChannel.JdaWhiteBill,
                OutTradeNo = callback.requestNum,
                SubOrders = new List<SubOrderNotify>(),
                TimeEnd = DateTime.Parse(callback.completeTime),
                TradeState = callback.status,
                TransactionId = callback.orderNum
            };
            newNotify.SubOrders.Add(new SubOrderNotify()
            {
                Amount = decimal.Parse(callback.orderAmount),
                Buyer = callback.openID,
                OutTradeNo = orderextends[0].ID,
                TransactionId = callback.orderNum,
            });
            return newNotify;

        }

        /// <summary>
        /// 成功需要回复的内容
        /// </summary>
        /// <param name="account"></param>
        /// <returns></returns>
        protected override string Succuess(JdaPayAccount account)
        {
            return "suceess";
        }

        #endregion

        #region 退款

        /// <summary>
        /// 发起退款
        /// </summary>
        /// <param name="order"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        protected override async Task<RefundCreateResult> DoRefund(RefundOrder order, JdaPayAccount account, ShopAccount shopAccount)
        {
            var refundExtend = await _refundOrderExtendRepository.GetRefundOrderExtend(order.Id, order.MallId);
            var orderExtend = await _OrderExtendRepository.GetAsync(order.PayOrderId);
            var combineOrder = await _combineOrderRepository.GetByOrderNo(orderExtend.CombineOrderId);

            //获取渠道支付账号配置
            string channeConfigId = $"{shopAccount.ID}_{(int)PayChannel.JdaWhiteBill}";
            var channelPayAccount = await _shopChannelPayAccountConfigRep.GetAsync(channeConfigId);

            var response = await JdaWhiteBillPayUtil.DoRefund(combineOrder, order, refundExtend, account, channelPayAccount);
            RefundCreateResult result = new RefundCreateResult();
            if (response.IsSuccess())
            {
                result.State = ResultState.Success;
                result.TransactionId = response.data.bankRequestNum;
            }
            else
            {
                result.ErrCode = response.error?.errorMsg;
                result.ErrMsg = response.error?.errorMsg;
                result.State = ResultState.Failed;
            }
            return result;
        }

        /// <summary>
        /// 退款查询
        /// </summary>
        /// <param name="order"></param>
        /// <param name="orderExtend"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        protected override async Task DoRefundQuery(RefundOrder order, RefundOrderExtend refundOrderExtend, JdaPayAccount account, ShopAccount shopAccount)
        {
            var orderExtend = await _OrderExtendRepository.GetAsync(order.PayOrderId);
            var combineOrder = await _combineOrderRepository.GetByOrderNo(orderExtend.CombineOrderId);

            //获取渠道支付账号配置
            string channeConfigId = $"{shopAccount.ID}_{(int)PayChannel.JdaWhiteBill}";
            var channelPayAccount = await _shopChannelPayAccountConfigRep.GetAsync(channeConfigId);

            var response = await JdaWhiteBillPayUtil.refundOrderQuery(combineOrder, order, refundOrderExtend, account, channelPayAccount);
            if (response != null && response.IsSuccess() && response.data != null && response.data.PayRecordList != null &&
                response.data.PayRecordList.Any(l => l.refundRequestNum == order.Id))
            {
                var refundData = response.data.PayRecordList.First(l => l.refundRequestNum == order.Id);
                if (refundData.payStatus == "SUCCESS")
                {
                    RefundNotify notify = new RefundNotify()
                    {
                        AppId = order.AppId,
                        RefundAmount = decimal.Parse(refundData.amount),
                        RefundNo = refundData.bankRequestNum,
                        TimeEnd = DateTime.Parse(refundData.refundTime),
                        TransactionId = refundData.refundRequestNum

                    };
                    await _payNewProcess.RefundCompleted(order, notify);
                }
            }
        }

        protected override bool ValidateRefundAccount(JdaPayAccount account, JdaPayAccount currentAccount, out ResponseCode code)
        {
            throw new NotImplementedException();
        }

        #endregion


        /// <summary>
        /// 验证签名，目前没有完成，需要后续处理 TODO...
        /// </summary>
        /// <param name="notify"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        protected override bool ValidateSign(string notify, JdaPayAccount account)
        {
            //var splits = System.Text.RegularExpressions.Regex.Split(notify, "##");
            //var token = splits[0];
            //var content = splits[1];
            //return JdaPayClient.MakeSign(content, Encoding.UTF8) == token;
            return true;
        }

        /// <summary>
        /// 验证交易状态
        /// </summary>
        /// <param name="notify"></param>
        /// <param name="code"></param>
        /// <param name="msg"></param>
        /// <returns></returns>
        protected override bool ValidateTradeStatus(IPayNotify notify, out string code, out string msg)
        {
            msg = string.Empty;
            code = "1";
            return true;
        }

        /// <summary>
        /// 判断是否可以退款
        /// </summary>
        /// <param name="order"></param>
        /// <param name="payOrder"></param>
        /// <param name="payOrderExtend"></param>
        /// <param name="shopAccount"></param>
        /// <returns></returns>
        protected override async Task<RefundVerificateResult> CanRefund(RefundOrder order, PaymentOrder payOrder, PayOrderExtend payOrderExtend, ShopAccount shopAccount)
        {
            return new RefundVerificateResult() { CanRefund = true, Code = ResponseCode.Success };
        }
    }
}
