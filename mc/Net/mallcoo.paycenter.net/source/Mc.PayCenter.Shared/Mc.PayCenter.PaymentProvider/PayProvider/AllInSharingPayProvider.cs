using Mc.PayCenter.Data;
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
using Mc.PayCenter.SDK.McNotify;
using Mc.PayCenter.Util;
using MongoDB.Bson.Serialization;

namespace Mc.PayCenter.PaymentProvider.PayProvider
{
    /// <summary>
    /// 通联分账（使用其他直连支付渠道的支付能力）
    /// </summary>
    [DependencyIoc(typeof(IPayProvider), (int)PayChannel.AllInSharing)]
    [DependencyIoc(typeof(ICombinePayProvider), (int)PayChannel.AllInSharing)]
    public class AllInSharingPayProvider : ProviderBaseNew<AllInSharingAccount>
    {
        private Log _log = null;
        static IAppAccountRepository _appAccountRepository;
        static IPaymentOrderRepository _paymentOrderRepository;
        static IShopMallPayChannelConfigRepository _mallShopPayChannelConfigRep;

        public AllInSharingPayProvider(Microsoft.Extensions.DependencyInjection.IServiceCollection _services) : base(new Log(nameof(AllInSharingPayProvider)), _services)
        {
            _log = new Log(nameof(AllInSharingPayProvider));
            _appAccountRepository = ObjectFactory.GetInstance<IAppAccountRepository>(_services);
            _mallShopPayChannelConfigRep = ObjectFactory.GetInstance<IShopMallPayChannelConfigRepository>(_services);
            _paymentOrderRepository = ObjectFactory.GetInstance<IPaymentOrderRepository>(_services);
        }

        /// <summary>
        /// 获取支付参数（重写基类的实现）
        /// </summary>
        public override async Task<PayParams> PayParams(CombinePaymentOrder order, string openid = "", string returnUrl = "", string appId = "", int selectPlan = 0)
        {
            /*
            var account = await this.GetAccount(order.MallId, (int)order.SharingChannel);
            //如果未找到支付账户信息，直接报错并返回
            if (account == null)
            {
                throw new McPayException(ResponseCode.PayAccountNotFound);
            }*/
            // 似乎用不到，暂时为空
            AllInSharingAccount account = null;
            order.ReturnUrl = string.IsNullOrEmpty(order.ReturnUrl) ? returnUrl : order.ReturnUrl;

            List<PayOrderExtend> orderExtends = await _OrderExtendRepository.GetOrderExtendByCombineOrderId(order.Id);

            ////将支付账号版本号传出，以便后续创建订单查询任务时使用
            //order.PayAccountVersion = account.Version;
            return await GetPayParams(order, orderExtends, account, openid, returnUrl, appId, selectPlan);
        }

        /// <summary>
        /// 获取支付参数
        /// </summary>
        protected override async Task<PayParams> GetPayParams(CombinePaymentOrder combineOrder, List<PayOrderExtend> orderExtends, AllInSharingAccount account, string openid, string returnUrl, string appid, int selectPlan)
        {
            // TODO:AllInSharingAccount 应该是服务商信息

            //取商场收款账号信息
            string mallConfigId = $"{combineOrder.MallId}_{(int)ApplyCategories.AllInSharing}";
            var payConfig = await _mallShopPayChannelConfigRep.GetAsync(mallConfigId);
            if (payConfig == null)
            {
                throw new McPayException(ResponseCode.ConfigNotFound);
            }
            var baseExt = BsonSerializer.Deserialize<AllInBaseExt>(payConfig.Extend);
            if (baseExt == null || string.IsNullOrEmpty(baseExt.PayAccountConfigId))
            {
                throw new McPayException(ResponseCode.ConfigNotFound);
            }

            List<Tuple<long, long>> MchIdAndshopId = orderExtends.Where(x => x.SharingExtend.MchId > 0 || x.SharingExtend.ShopId > 0)
                .Select(l => new Tuple<long, long>(l.SharingExtend.MchId, l.SharingExtend.ShopId)).ToList();
            //开始填入相关信息
            var shopAccount = new ShopAccount();

            var mchList = await _shopAccountRepository.GetAccountListAsyncById(MchIdAndshopId);
            if (mchList == null || mchList.Count() == 0)
            {
                var tuanAppAccount = await _appAccountRepository.GetAppAccountByNameAsync("团购");
                // 团购在创建支付单时，没有传参MchId和shopId，在核销才会确定在哪个商户使用团购券，因此团购不需要检查商户相关账号
                if (combineOrder.PayTarget != tuanAppAccount.ID)
                {
                    throw new McPayException(ResponseCode.PayAccountNotFound);
                }
            }

            // 有商户账号才会执行相关的设置与保存，目前团购在这个环节是没有的
            if (mchList.Any())
            {
                var channelPayAccounts = await _shopChannelPayAccountConfigRep.GetListByMchIdsAndChannel(mchList.Select(p => p.ID).ToList(), (int)PayChannel.AllInSharing);

                var shopChannelPayAccount = new ShopChannelPayAccountConfig();
                // 检查是否为电商的平台型支付
                var shoppingAppAccount = await _appAccountRepository.GetAppAccountByNameAsync("电商");
                var isShopping = (shoppingAppAccount != null && combineOrder.PayTarget == shoppingAppAccount.ID);

                foreach (var orderExtend in orderExtends)
                {
                    shopAccount = mchList.FirstOrDefault(l => l.ShopID == orderExtend.SharingExtend.ShopId);
                    if (shopAccount == null)
                    {
                        throw new McPayException(ResponseCode.ShopAccountIsNotExist);
                    }
                    shopChannelPayAccount = channelPayAccounts.FirstOrDefault(l => l.ShopID == orderExtend.SharingExtend.ShopId);
                    if (shopChannelPayAccount == null)
                    {
                        throw new McPayException(ResponseCode.SharingMchNotFound);
                    }

                    orderExtend.SharingExtend.MchId = shopAccount.ID;
                    //目前的业务，在商户支付环节，目前的要求是除了平台账号之外，只支持一个字段，就是商户号
                    orderExtend.SharingExtend.MchNo = shopChannelPayAccount.MchNum;//这边修改商户号
                    orderExtend.SharingExtend.ShopName = shopAccount.ShopName;
                    orderExtend.SharingExtend.ShopId = shopAccount.ShopID;
                    orderExtend.SPAccountId = shopAccount.PlatformAccountID;
                    //orderExtend.SPMchNo = account.GetMchId();
                    // 暂时不用
                    // orderExtend.SubsidyExtend.SubsidyPlatform = GetSubsidyPlatform(combineOrder.Channel);
                    orderExtend.PlanExtend = new PlanExtend()
                    {
                        SelectPlan = selectPlan
                    };

                    // 如果电商的平台型支付则，则默认为异步分账
                    if (isShopping)
                    {
                        orderExtend.SharingExtend.NeedAsyncShare = true;
                    }

                    // //更新数据
                    // var paymentOrder = combineOrder.PaymentOrderList.FirstOrDefault(l => l.Id == orderExtend.ID);
                    // 通账分账使用直连支付渠道的支付能力，不配置AccountId为ISV
                    //if (paymentOrder != null)
                    //{
                    //    paymentOrder.AccountId = "ISV" + "_" + combineOrder.MallId + "_" + orderExtend.SharingExtend.MchId.ToString();
                    //}
                }
                await _OrderExtendRepository.UpdateManyAsync(orderExtends);
            }

            // 获取通联支付分账的支付账号
            combineOrder.PaymentOrderList.ForEach(t => t.AccountId = baseExt.PayAccountConfigId);

            // 切换通联订单模式
            if (combineOrder.SharingChannel != PayChannel.AllInSharing)
            {
                combineOrder.SharingChannel = PayChannel.AllInSharing;
                await SwitchToMainOrderMode(combineOrder);
            }

            // 复制扩展表，id等于新主订单的id
            if (!orderExtends.Exists(t => t.ID == combineOrder.Id))
            {
                var newOrderExtend = ConvertTo(orderExtends.FirstOrDefault());
                newOrderExtend.ID = combineOrder.Id;
                newOrderExtend.IgnoreSharingForAllIn = true;
                await _OrderExtendRepository.InsertAsync(newOrderExtend);
            }

            // 保存合单
            if (combineOrder.PayState == PayState.Watting)
            {
                combineOrder.PayState = PayState.Paying;
            }
            await _combineOrderRepository.UpdateAsync(combineOrder);
            return null;
        }

        /// <summary>
        /// 切换通联主订单模式
        /// 从普通订单模式切到主订单模式：新增主订单id=合单id的订单
        /// </summary>
        private async Task SwitchToMainOrderMode(CombinePaymentOrder combineOrder)
        {
            // 1. 以前已切换主订单模式，则直接返回。
            var mainPaymentOrder = combineOrder.PaymentOrderList.FirstOrDefault(t => t.Id == combineOrder.Id);
            if (mainPaymentOrder != null)
            {
                return;
            }

            _log.Info($"通联分账：准备切换为主订单模式，合单号：{combineOrder.Id}");

            // 3. 全新已切换通联订单模式
            // 创建新主订单(使用合单的Id、订单号、金额)
            var newPaymentOrder = ConvertTo(combineOrder.PaymentOrderList.First());
            newPaymentOrder.Id = combineOrder.Id;
            var orderNoSuffix = "";
            if (newPaymentOrder.OrderNo == combineOrder.CombineOrderNo)
            {
                // 团购、买单等业务，合单和订单的业务单号是一样的，根据业务单号会查到主单和订单两条数据，另外合单与订单的业务单号一样导致触发唯一索引约束，增加后缀处理这个问题
                orderNoSuffix = $"-{PayChannel.AllInSharing}";
            }
            newPaymentOrder.OrderNo = combineOrder.CombineOrderNo + orderNoSuffix;
            newPaymentOrder.Amount = combineOrder.TotalAmount;
            newPaymentOrder.SharingChannel = combineOrder.SharingChannel;
            // 打上主订单标记
            newPaymentOrder.MainOrderFlag = 1;
            combineOrder.PaymentOrderList.Add(newPaymentOrder);
            combineOrder.PaymentOrderList.ForEach(t => { t.SharingChannel = combineOrder.SharingChannel; });

            // 保存主订单
            var mainOrderSuccess = await _paymentOrderRepository.InsertAsync(newPaymentOrder);
            if (!mainOrderSuccess)
            {
                _log.Error($"通联分账：切换为主订单模式时，创建主单失败，即将回滚，合单号：{combineOrder.Id}");
                throw new McPayException(ResponseCode.OrderUpdateFailed);
            }
            // 保存订单
            foreach (var paymentOrder in combineOrder.PaymentOrderList.Where(t => t.Id != newPaymentOrder.Id))
            {
                var payOrderSuccess = await _paymentOrderRepository.UpdateAsync(paymentOrder);
                if (!payOrderSuccess)
                {
                    _log.Error($"通联分账：切换为主订单模式时，修改订单失败，即将回滚，合单号：{combineOrder.Id}，订单号：{paymentOrder.Id}");
                    throw new McPayException(ResponseCode.OrderUpdateFailed);
                }
            }
        }

        /// <summary>
        /// 切换订单模式(非通联支付分账)
        /// 从通联订单模式切到普通订单模式：删除通联主订单
        /// </summary>
        public async Task SwitchToOrderMode(CombinePaymentOrder combineOrder)
        {
            var mainPaymentOrder = combineOrder.PaymentOrderList.FirstOrDefault(t => t.Id == combineOrder.Id && t.MainOrderFlag == 1);
            if (mainPaymentOrder == null)
            {
                // 没有通联主订单就是普通订单模式，直接返回即可
                return;
            }

            _log.Info($"通联分账：准备切换为普通订单模式，合单号：{combineOrder.Id}");
            // 恢复合单为普通模式
            combineOrder.SharingChannel = PayChannel.None;
            await _combineOrderRepository.UpdateAsync(combineOrder);

            // 删除通联主订单
            mainPaymentOrder.SharingChannel = PayChannel.None;
            await _paymentOrderRepository.DeleteMainOrder(mainPaymentOrder.OrderNo);

            // 恢复为普通订单模式
            combineOrder.PaymentOrderList.Where(t => t.Id != mainPaymentOrder.Id).ToList().ForEach(t => t.SharingChannel = PayChannel.None);
            foreach (var paymentOrder in combineOrder.PaymentOrderList)
            {
                await _paymentOrderRepository.UpdateAsync(paymentOrder);
            }

            // 移除通联支付分账特有的数据，以免影响原有平台型支付的分账
            var orderExtends = await _OrderExtendRepository.GetOrderExtendByCombineOrderId(combineOrder.Id);
            var orderExtendForAllInSharing = orderExtends.FirstOrDefault(t => t.ID == combineOrder.Id && t.IgnoreSharingForAllIn);
            if (orderExtendForAllInSharing != null)
            {
                await _OrderExtendRepository.DeleteAllInShringExtend(combineOrder.Id);
            }
            return;
        }

        private TIn ConvertTo<TIn>(TIn model)
        {
            return Newtonsoft.Json.JsonConvert.DeserializeObject<TIn>(Newtonsoft.Json.JsonConvert.SerializeObject(model));
        }

        private TOut ConvertTo<TIn, TOut>(TIn model)
        {
            return Newtonsoft.Json.JsonConvert.DeserializeObject<TOut>(Newtonsoft.Json.JsonConvert.SerializeObject(model));
        }

        protected override Task DoRefundQuery(Entity.RefundOrder order, RefundOrderExtend orderExtend, AllInSharingAccount account, ShopAccount shopAccount)
        {
            throw new NotImplementedException();
        }

        protected override Task<RefundCreateResult> DoRefund(Entity.RefundOrder order, AllInSharingAccount account, ShopAccount shopAccount)
        {
            throw new NotImplementedException();
        }

        protected override Task<RefundVerificateResult> CanRefund(Entity.RefundOrder order, PaymentOrder payOrder, PayOrderExtend payOrderExtend, ShopAccount shopAccount)
        {
            throw new NotImplementedException();
        }

        protected override Task<PaymentNewNotify> GetOrderQueryNotify(CombinePaymentOrder order, List<PayOrderExtend> payOrderExtends, AllInSharingAccount account, List<ShopChannelPayAccountConfig> channelPayAccounts)
        {
            throw new NotImplementedException();
        }

        protected override Task<IPayNewNotify> GetPayNotify(string notify)
        {
            throw new NotImplementedException();
        }


        protected override string Succuess(AllInSharingAccount account)
        {
            throw new NotImplementedException();
        }

        protected override bool ValidateRefundAccount(AllInSharingAccount account, AllInSharingAccount currentAccount, out ResponseCode code)
        {
            throw new NotImplementedException();
        }

        protected override bool ValidateSign(string notify, AllInSharingAccount account)
        {
            throw new NotImplementedException();
        }

        protected override bool ValidateTradeStatus(IPayNotify notify, out string code, out string msg)
        {
            throw new NotImplementedException();
        }
    }
}
