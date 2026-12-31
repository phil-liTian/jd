using Mc.MessageCenter.Protocol.Std;
using Mc.PayCenter.Data;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Data.MongoRepositorys.Sharing;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Exceptions;
using Mc.PayCenter.Entity.FundOversea;
using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.Entity.Sharing;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Enum.Apply;
using Mc.PayCenter.Enum.FundOversea;
using Mc.PayCenter.Enum.Sharing;
using Mc.PayCenter.IProvider;
using Mc.PayCenter.IService;
using Mc.PayCenter.Protocol;
using Mc.PayCenter.Protocol.Sharing.request;
using Mc.PayCenter.Protocol.Sharing.result;
using Mc.PayCenter.Util;
using MongoDB.Bson.Serialization;
using NLog.Filters;
using NPOI.SS.Formula.Functions;
using Org.BouncyCastle.Asn1.Ocsp;
using StackExchange.Redis;

namespace Mc.PayCenter.Service
{
    /// <summary>
    /// 分账相关service
    /// </summary>
    [DependencyIoc(typeof(ISharingService))]
    public class SharingService : ISharingService
    {
        private readonly IPaymentOrderRepository _repository;
        private readonly IFinishSharingOrderRepository _finishSharingOrderRepository;
        readonly ICacheService _cacheService;
        readonly IAppAccountRepository _appAccountRepository;
        private readonly IFinishSharingOrderTaskRepository _finishSharingOrderTaskRepository;
        private readonly IPayOrderExtendRepository _payOrderExtendRepository;

        readonly IShopAccountRepository _ShopAccountRepository;

        readonly ISharingProfitBaseOrderRepository _sharingProfitBaseOrderRep;
        readonly ISharingProfitOrderRepository _sharingProfitOrderRep;
        readonly ISharingProfitOrderTaskRepository _sharingProfitOrderTaskRep;
        readonly ISharingReceiverPayAccountRepository _sharingReceiverPayAccountRep;
        readonly IShopChannelPayAccountConfigRepository _shopChannelPayAccountConfigRep;
        readonly ISharingCombineProfitOrderRepository sharingCombineProfitOrderRepository;
        //商场支付渠道管理配置
        readonly IShopMallPayChannelConfigRepository _shopMallPayChannelConfigRep;
        readonly ISharingCombineCheckOrderTaskRepository sharingCombineCheckOrderTaskRep;

        private Microsoft.Extensions.DependencyInjection.IServiceCollection services = null;
        public SharingService(Microsoft.Extensions.DependencyInjection.IServiceCollection _services)
        {
            services = _services;
            _repository = ObjectFactory.GetInstance<IPaymentOrderRepository>(_services);
            _finishSharingOrderRepository = ObjectFactory.GetInstance<IFinishSharingOrderRepository>(_services);
            _cacheService = ObjectFactory.GetInstance<ICacheService>(_services);
            _appAccountRepository = ObjectFactory.GetInstance<IAppAccountRepository>(_services);
            _finishSharingOrderTaskRepository = ObjectFactory.GetInstance<IFinishSharingOrderTaskRepository>(_services);
            _payOrderExtendRepository = ObjectFactory.GetInstance<IPayOrderExtendRepository>(_services);
            _ShopAccountRepository = ObjectFactory.GetInstance<IShopAccountRepository>(_services);
            _sharingProfitBaseOrderRep = ObjectFactory.GetInstance<ISharingProfitBaseOrderRepository>(_services);
            _sharingProfitOrderRep = ObjectFactory.GetInstance<ISharingProfitOrderRepository>(_services);
            _sharingProfitOrderTaskRep = ObjectFactory.GetInstance<ISharingProfitOrderTaskRepository>(_services);

            _sharingReceiverPayAccountRep = ObjectFactory.GetInstance<ISharingReceiverPayAccountRepository>(_services);
            _shopChannelPayAccountConfigRep = ObjectFactory.GetInstance<IShopChannelPayAccountConfigRepository>(_services);
            sharingCombineProfitOrderRepository = ObjectFactory.GetInstance<ISharingCombineProfitOrderRepository>(_services);
            _shopMallPayChannelConfigRep = ObjectFactory.GetInstance<IShopMallPayChannelConfigRepository>(_services);
            sharingCombineCheckOrderTaskRep = ObjectFactory.GetInstance<ISharingCombineCheckOrderTaskRepository>(_services);
        }

        /// <summary>
        /// 完结分账接口即将分账金额全部解冻，注意这个接口调用之后，在调用请求分账会失败
        /// </summary>
        /// <returns></returns>
        public async Task<PayResponse<SharingFinishOrderResult>> SharingFinishOrder(SharingFinishOrderRequest request)
        {
            PayResponse<SharingFinishOrderResult> result = new PayResponse<SharingFinishOrderResult>
            {
                Code = (int)ResponseCode.Success,
                Message = ResponseCode.Success.Description()
            };
            if (!await _repository.Exists(request.OrderNo, request.PayTarget))
            {
                result.Code = (int)ResponseCode.PayOrderNotFound;
                result.Message = ResponseCode.PayOrderNotFound.Description();
                return result;
            }
            
            PaymentOrder order = await _repository.GetByOrderNoAndAppid(request.OrderNo, request.PayTarget);

            //这边验证订单的状态
            if (order.PayState != PayState.Success)
            {
                result.Code = (int)ResponseCode.PayOrderStateError;
                result.Message = ResponseCode.PayOrderStateError.Description();
                return result;
            }

            if (order.SharingChannel > 0)
            {
                //合单支付分账场景
                var finishShareOrder = await _finishSharingOrderRepository.GetOrderByPayOrderId(order.Id);
                if (finishShareOrder != null)
                {
                    result.Data = new SharingFinishOrderResult() { PayFinishSharingOrderId = finishShareOrder.ID };
                    return result;
                }

                ICombineSharingProfitProvider provider = ObjectFactory.GetInstance<ICombineSharingProfitProvider>(services, (int)order.SharingChannel);
                if (provider == null)
                {
                    result.Code = (int)ResponseCode.ChannelNotSupportFund;
                    result.Message = ResponseCode.ChannelNotSupportFund.Description();
                    return result;
                }
            }
            else
            {
                var finishShareOrder = await _finishSharingOrderRepository.GetOrderByPayOrderId(order.Id);
                if (finishShareOrder != null && finishShareOrder.SharingStatus == SharingStatus.FINISHED)
                {
                    result.Data = new SharingFinishOrderResult() { PayFinishSharingOrderId = finishShareOrder.ID };
                    return result;
                }

                ISharingProfitProvider provider = ObjectFactory.GetInstance<ISharingProfitProvider>(services, order.Channel);
                if (provider == null)
                {
                    result.Code = (int)ResponseCode.ChannelNotSupportFund;
                    result.Message = ResponseCode.ChannelNotSupportFund.Description();
                    return result;
                }
            }

            //取应用系统名称
            var app = await _appAccountRepository.GetAsync(request.PayTarget);
            if (app == null)
                throw new McPayException(ResponseCode.PayAppNotFound);
            var appName = app.IdPre ?? "";

            //取mchId
            var orderExtend = await _payOrderExtendRepository.GetAsync(order.Id);

            //创建完结分账任务
            FinishSharingOrder sharingOrder = new FinishSharingOrder()
            {
                ID = StringUtils.GenerateId(PayCenterConst.ShareOrderPre, appName, _cacheService.IncByKey(PayCenterConst.PayOrderIncKey)),
                PayOrderId = order.Id,
                Description = request.Description,
                //MchId = orderExtend.MchId,
                MallId = order.MallId,
                MchNo = orderExtend.SharingExtend.MchNo,
                SharingNo = "",
                SharingStatus = SharingStatus.None,
                TransacationNo = order.TransactionId,
                Channel = order.Channel,
                FinishDate = DateTime.Now,
                SharingOrderNo = request.SharingOrderNo
            };
            await _finishSharingOrderRepository.Add(sharingOrder);

            // 转换成任务
            FinishSharingOrderTask task = new FinishSharingOrderTask()
            {
                ID = sharingOrder.ID,
                Channel = sharingOrder.Channel,
                SharingChannel = order.SharingChannel,
                Description = sharingOrder.Description,
                MchNo = sharingOrder.MchNo,
                MallId = sharingOrder.MallId,
                PayOrderId = sharingOrder.PayOrderId,
                TransactionId = sharingOrder.TransacationNo,
                //1分钟之后开始进行解冻
                NextExeTime = DateTime.Now.AddSeconds(60)
            };
            await _finishSharingOrderTaskRepository.Add(task);

            result.Data = new SharingFinishOrderResult() { PayFinishSharingOrderId = sharingOrder.ID };
            return result;

        }

        /// <summary>
        /// 分账接口即将分账金额部分解冻，注意这个接口调用之后，在调用请求分账会失败
        /// </summary>
        /// <returns></returns>
        public async Task<PayResponse<UnfreezeSharingOrderResult>> UnfreezeSharingOrder(UnfreezeSharingOrderRequest request)
        {
            PayResponse<UnfreezeSharingOrderResult> result = new PayResponse<UnfreezeSharingOrderResult>
            {
                Code = (int)ResponseCode.Success,
                Message = ResponseCode.Success.Description()
            };
            if (!await _repository.Exists(request.OrderNo, request.PayTarget))
            {
                result.Code = (int)ResponseCode.PayOrderNotFound;
                result.Message = ResponseCode.PayOrderNotFound.Description();
                return result;
            }

            var subOrder = await _repository.GetByOrderNoAndAppid(request.OrderNo, request.PayTarget);
            //这边验证订单的状态
            if (subOrder.PayState != PayState.Success)
            {
                result.Code = (int)ResponseCode.PayOrderStateError;
                result.Message = ResponseCode.PayOrderStateError.Description();
                return result;
            }

            ISharingProfitProvider provider = ObjectFactory.GetInstance<ISharingProfitProvider>(services, (int)subOrder.SharingChannel);
            if (provider == null)
            {
                result.Code = (int)ResponseCode.ChannelNotSupportFund;
                result.Message = ResponseCode.ChannelNotSupportFund.Description();
                return result;
            }

            var orderExtend = await _payOrderExtendRepository.GetAsync(subOrder.Id);
            if (orderExtend == null) 
            {
                result.Code = (int)ResponseCode.PayOrderNotFound;
                result.Message = ResponseCode.PayOrderNotFound.Description();
                return result;
            }
            switch (request.UnfreezeType)
            {
                case UnfreezeType.ALL:
                    await _payOrderExtendRepository.AllSharingUnfreeze(subOrder.Id);
                    break;
                case UnfreezeType.Subsidy:
                    await _payOrderExtendRepository.SubsidyUnfreeze(subOrder.Id);
                    break;
                case UnfreezeType.ShopPayment:
                    await _payOrderExtendRepository.ShopPaymentUnfreeze(subOrder.Id, orderExtend);
                    break;
                case UnfreezeType.Commission:
                    await _payOrderExtendRepository.CommissionUnfreeze(subOrder.Id, orderExtend);
                    break;
                default:
                    throw new McPayException(Enum.ResponseCode.UnfreezeTypeError);
            }

            result.Data = new UnfreezeSharingOrderResult() { OrderId = subOrder.Id };
            return result;
        }

        /// <summary>
        /// 异步分账
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayResponse<AsyncShareOrderResult>> AsyncCreateShareOrder(AsyncShareOrderRequest request)
        {
            PayResponse<AsyncShareOrderResult> result = new PayResponse<AsyncShareOrderResult>
            {
                Code = (int)ResponseCode.Success,
                Message = ResponseCode.Success.Description(),
                Data = new AsyncShareOrderResult()
                {
                    IsSuccess = false,
                    ShareOrderList = new List<SharePaymentOrderResponse>()
                }
            };
            if (!await _repository.Exists(request.OrderNo, request.PayTarget))
            {
                result.Code = (int)ResponseCode.PayOrderNotFound;
                result.Message = ResponseCode.PayOrderNotFound.Description();
                return result;
            }

            var paymentOrder = await _repository.GetByOrderNoAndAppid(request.OrderNo, request.PayTarget);

            //这边验证订单的状态
            if (paymentOrder.PayState != PayState.Success)
            {
                result.Code = (int)ResponseCode.PayOrderStateError;
                result.Message = ResponseCode.PayOrderStateError.Description();
                return result;
            }

            //取应用系统名称
            var app = await _appAccountRepository.GetAsync(request.PayTarget);
            if (app == null)
                throw new McPayException(ResponseCode.PayAppNotFound);
            var appName = app.IdPre ?? "";
            
            //查询支付单扩展表
            var orderExtend = await _payOrderExtendRepository.GetAsync(paymentOrder.Id);
            if (!orderExtend.SharingExtend.NeedShare)
            {
                result.Code = (int)ResponseCode.ShareBaseDataError;
                result.Message = string.Format(ResponseCode.ShareBaseDataError.Description(), "无需分账");
                return result;
            }

            //获取商户支付账号
            List<Tuple<long, long>> MchIdAndshopId = new List<Tuple<long, long>>();

            //添加分账信息
            if (request.SharingDataExtend.SharingData != null && request.SharingDataExtend.SharingData.Count > 0)
            {
                MchIdAndshopId = request.SharingDataExtend.SharingData.Select(l => new Tuple<long, long>(l.MchId, l.ShopId)).ToList();
            }
            //开启分账
            orderExtend.SharingExtend.CanBeginSharing = true;
            //更新订单扩展表
            await _payOrderExtendRepository.InsertOrUpdateAsync(orderExtend, false);

            if (paymentOrder.SharingChannel > 0)
            {
                //合单支付通联场景
                return await AllInAsyncCreateShareOrder(request, result, paymentOrder, orderExtend, MchIdAndshopId, appName);
            }

            ISharingProfitProvider provider = ObjectFactory.GetInstance<ISharingProfitProvider>(services, paymentOrder.Channel);
            if (provider == null)
            {
                result.Code = (int)ResponseCode.ChannelNotSupportFund;
                result.Message = ResponseCode.ChannelNotSupportFund.Description();
                return result;
            }

            //分账基础订单列表
            List<SharingProfitBaseOrder> sharingBaseOrders = new List<SharingProfitBaseOrder>();
            //分账单列表
            List<SharingProfitOrder> shareProfitOrders = new List<SharingProfitOrder>();
            //分账订单任务列表
            List<SharingProfitOrderTask> sharingOrderTaskList = new List<SharingProfitOrderTask>();


            //已创建分账单列表
            List<SharingProfitOrder> createdShareProfitOrderList = await _sharingProfitOrderRep.GetOrdersByPayOrderId(paymentOrder.Id);

            #region 分账单相关信息
            //添加分帐方猫酷支付账号
            if (orderExtend.SharingExtend != null && orderExtend.SharingExtend.SharingData != null)
            {
                //添加分账出资方支付账号Id
                MchIdAndshopId.Add(new Tuple<long, long>(orderExtend.SharingExtend.MchId, orderExtend.SharingExtend.ShopId));
                //允许分账类型
                var allowShareTypeList = new ProfitShareType[] { ProfitShareType.Commission, ProfitShareType.FundClear,ProfitShareType.ShopPayment };
                //获取商户账号
                List<ShopAccount> shopAccountList = await _ShopAccountRepository.GetAccountListAsyncById(MchIdAndshopId);

                var financedShopAccount = new ShopAccount();
                if (orderExtend.SharingExtend.ShopId != 0)
                {
                    financedShopAccount = shopAccountList.FirstOrDefault(l => l.ShopID == orderExtend.SharingExtend.ShopId);
                }
                else
                {
                    financedShopAccount = shopAccountList.FirstOrDefault(l => l.ID == orderExtend.SharingExtend.MchId);
                }

                //暂定只包含抽佣分账以及资金清分
                foreach (var shareData in request.SharingDataExtend.SharingData.Where(p => allowShareTypeList.Contains(p.Type)))
                {
                    //已创建得分账单
                    var createdShareProfitOrder = createdShareProfitOrderList.Where(p => p.ShareOrderNo == shareData.ShareOrderNo).FirstOrDefault();
                    if (createdShareProfitOrder != null && !string.IsNullOrEmpty(createdShareProfitOrder.ID))
                    {
                        result.Data.ShareOrderList.Add(new SharePaymentOrderResponse()
                        {
                            PayShareOrderId = createdShareProfitOrder.ID,
                            OrderNo = createdShareProfitOrder.ShareOrderNo
                        });
                        continue;
                    }
                    //获取分账接收方商户
                    var shopAccount = new ShopAccount();
                    if (shareData.ShopId > 0)
                    {
                        shopAccount = shopAccountList.FirstOrDefault(l => l.ShopID == shareData.ShopId);
                    }
                    else
                    {
                        shopAccount = shopAccountList.FirstOrDefault(l => l.ID == shareData.MchId);
                    }

                    if (shopAccount != null && shopAccount.ID>0)
                    {
                        //佣金分账单
                        SharingProfitBaseOrder shareBaseOrder = new SharingProfitBaseOrder()
                        {
                            Amount = Convert.ToInt64(shareData.Amount * 100),
                            Channel = paymentOrder.Channel,
                            CreateTime = DateTime.Now,
                            Description = shareData.Description,
                            PayOrderId = paymentOrder.Id,
                            UpdateTime = DateTime.Now,
                            MallId = paymentOrder.MallId,
                            TransactionId = paymentOrder.TransactionId,
                            ShareActionType = ConvertToSharingActionType(shareData.Type),
                            MchId = shopAccount.ID,
                            CombineOrderId = paymentOrder.CombineOrderId,
                            BelongMchId = financedShopAccount.ID,
                        };

                        sharingBaseOrders.Add(shareBaseOrder);

                        //抽佣或者资金清分
                        SharingProfitOrder shareprofitOrder = new SharingProfitOrder()
                        {
                            ID = StringUtils.GenerateId(PayCenterConst.ShareProfitOrderPre, appName, _cacheService.IncByKey(PayCenterConst.PayOrderIncKey)),
                            MallId = paymentOrder.MallId,
                            Channel = paymentOrder.Channel,
                            PayOrderId = paymentOrder.Id,
                            TransactionId = paymentOrder.TransactionId,
                            ShareType = shareData.Type,
                            Amount = Convert.ToInt64(shareData.Amount * 100),
                            RefundableAmonut = Convert.ToInt64(shareData.Amount * 100),
                            CreateTime = DateTime.Now,
                            Description = !string.IsNullOrEmpty(shareData.Description) ? shareData.Description : shareData.Type.Description(),

                            PayTarget = paymentOrder.PayTarget,
                            BelongMchId = financedShopAccount.ID,  //归属商户
                            UpdateTime = DateTime.Now,
                            MchId = shopAccount.ID,
                            MchNo = "",
                            FinancedMchId = financedShopAccount.ID,  //添加分账方商户号（分账出资方）
                            AccountType = shopAccount.AccountType,
                            MerchantName = shopAccount.AccountType == Enum.MerchantAccountType.Shop ? shopAccount.ShopName : shopAccount.AccountType.Description(),
                            CombineOrderId = paymentOrder.CombineOrderId,
                            ShareStatus = SharingProfitStatus.WaitShare,
                            ShareOrderNo = shareData.ShareOrderNo
                        };
                        shareProfitOrders.Add(shareprofitOrder);

                        result.Data.ShareOrderList.Add(new SharePaymentOrderResponse()
                        {
                            PayShareOrderId = shareprofitOrder.ID,
                            OrderNo = shareprofitOrder.ShareOrderNo
                        });
                    }
                }
            }
            #endregion
            //有实际的分账订单的时候
            if (shareProfitOrders.Count > 0)
            {
                await _sharingProfitBaseOrderRep.InsertManyAsync(sharingBaseOrders);
                await _sharingProfitOrderRep.InsertManyAsync(shareProfitOrders);

                foreach (var shareOrder in shareProfitOrders)
                {
                    #region  分账任务
                    SharingProfitOrderTask shareOrderTask = new SharingProfitOrderTask()
                    {
                        ID = Guid.NewGuid().ToString("N"),
                        NextExeTime = DateTime.Now.AddSeconds(60),
                        Channel = shareOrder.Channel,
                        SharingOrderId = shareOrder.ID,
                        PaymentOrderId = shareOrder.PayOrderId,
                        MallId = shareOrder.MallId,
                        Interval = 10,
                        CreateTime = DateTime.Now,
                        UpdateTime=DateTime.Now,
                        ShareProfitFlowId=
                        StringUtils.GenerateId(PayCenterConst.ShareProfitFlowOrderPre, appName, _cacheService.IncByKey(PayCenterConst.PayOrderIncKey)),
                    };
                    sharingOrderTaskList.Add(shareOrderTask);
                    #endregion
                }
                await _sharingProfitOrderTaskRep.InsertManyAsync(sharingOrderTaskList);
            }
            result.Data.IsSuccess = true;
            return result;
        }

        private async Task<PayResponse<AsyncShareOrderResult>> AllInAsyncCreateShareOrder(AsyncShareOrderRequest request, PayResponse<AsyncShareOrderResult> result, PaymentOrder subPaymentOrder, PayOrderExtend orderExtend, List<Tuple<long, long>> MchIdAndshopId, string appName)
        {
            ICombineSharingProfitProvider provider = ObjectFactory.GetInstance<ICombineSharingProfitProvider>(services, (int)subPaymentOrder.SharingChannel);
            if (provider == null)
            {
                result.Code = (int)ResponseCode.ChannelNotSupportFund;
                result.Message = ResponseCode.ChannelNotSupportFund.Description();
                return result;
            }

            //分账基础订单列表
            List<SharingProfitBaseOrder> sharingBaseOrders = new List<SharingProfitBaseOrder>();
            //分账单列表
            List<SharingProfitOrder> shareProfitOrders = new List<SharingProfitOrder>();
            //分账订单任务列表
            List<SharingCombineCheckOrderTask> sharingOrderTaskList = new List<SharingCombineCheckOrderTask>();
            //已创建分账单列表
            List<SharingProfitOrder> createdShareProfitOrderList = await _sharingProfitOrderRep.GetOrdersByPayOrderId(subPaymentOrder.Id);
            Dictionary<string, long> marchIdMap = new Dictionary<string, long>();
            try
            {
                //分账账户（付款方）
                string allinConfigId = $"{subPaymentOrder.MallId}_{(int)ApplyCategories.AllInSharing}";
                //获取通联支付账号
                var allinPayAccount = await _shopMallPayChannelConfigRep.GetAsync(allinConfigId);
                //通联支付账号
                AllInBaseExt allinMallChannelConfig = BsonSerializer.Deserialize<AllInBaseExt>(allinPayAccount.Extend);
                //手续费
                long charge = 0;
                //获取手续费费率
                double chargeRate = GetChargeRate(allinMallChannelConfig);
                int commissionPeriod = GetShortestCommissionPeriod(allinMallChannelConfig);
                int sharingPeriod = GetShortestSharingPeriod(allinMallChannelConfig);

                //暂定只包含抽佣和收款分账
                DateTime now = DateTime.Now;
                if (orderExtend.SharingExtend != null)
                {
                    //获取商户账号
                    List<ShopAccount> shopAccountList = await _ShopAccountRepository.GetAccountListAsyncById(MchIdAndshopId);

                    #region 抽佣分账单相关信息
                    //允许分账类型
                    var allowShareTypeList = new ProfitShareType[] { ProfitShareType.Commission, ProfitShareType.FundClear, ProfitShareType.ShopPayment };
                    //处理抽佣分账
                    foreach (var shareData in request.SharingDataExtend.SharingData.Where(p => allowShareTypeList.Contains(p.Type)))
                    {
                        //已创建得分账单
                        var createdShareProfitOrder = createdShareProfitOrderList.Where(p => p.ShareOrderNo == shareData.ShareOrderNo).FirstOrDefault();
                        if (createdShareProfitOrder != null && !string.IsNullOrEmpty(createdShareProfitOrder.ID))
                        {
                            result.Data.ShareOrderList.Add(new SharePaymentOrderResponse()
                            {
                                PayShareOrderId = createdShareProfitOrder.ID,
                                OrderNo = createdShareProfitOrder.ShareOrderNo
                            });
                            continue;
                        }
                        //获取分账接收方商户
                        var shopAccount = new ShopAccount();
                        if (shareData.ShopId > 0)
                        {
                            shopAccount = shopAccountList.FirstOrDefault(l => l.ShopID == shareData.ShopId);
                        }
                        else
                        {
                            shopAccount = shopAccountList.FirstOrDefault(l => l.ID == shareData.MchId);
                        }
                        //未找到对应商户直接过滤
                        if (shopAccount == null || shopAccount.ID <= 0)
                        {
                            continue;
                        }

                        if (shareData.Type == ProfitShareType.ShopPayment)
                        {
                            //计算手续费，手续费向上取整，取分 
                            if (chargeRate > 0)
                            {
                                // 计算出带小数的手续费（单位：分）
                                decimal rawCharge = subPaymentOrder.Amount * Convert.ToDecimal(chargeRate) * Convert.ToDecimal("0.1");
                                // 向上保留两位小数（即：只要第三位有值就进位），结果是以“分”为单位的整数
                                charge = (long)Math.Ceiling(rawCharge);
                            }

                            //处理收款分账
                            var shareprofitOrder = AttachShopPaymentSharingOrder(sharingPeriod, now, appName,ref charge, shopAccount, subPaymentOrder, orderExtend, shareData, createdShareProfitOrderList, sharingBaseOrders, shareProfitOrders, sharingOrderTaskList);
                            result.Data.ShareOrderList.Add(new SharePaymentOrderResponse()
                            {
                                PayShareOrderId = shareprofitOrder.ID,
                                OrderNo = shareprofitOrder.ShareOrderNo
                            });

                            //处理手续费分账
                            GetChargeSharingOrder(now, appName, charge, shopAccount, subPaymentOrder, orderExtend, sharingBaseOrders, shareProfitOrders, sharingOrderTaskList);
                        }
                        else 
                        {
                            //处理抽佣分账及资金清分
                            var shareprofitOrder = AttachCommissionSharingOrder(commissionPeriod, now, appName, shopAccount, subPaymentOrder, orderExtend, shareData, sharingBaseOrders, shareProfitOrders, sharingOrderTaskList);
                            result.Data.ShareOrderList.Add(new SharePaymentOrderResponse()
                            {
                                PayShareOrderId = shareprofitOrder.ID,
                                OrderNo = shareprofitOrder.ShareOrderNo
                            });
                        }
                    }
                    #endregion


                    // 检查是否为电商的平台型支付
                    var shoppingAppAccount = await _appAccountRepository.GetAppAccountByNameAsync("电商");
                    var isShopping = (shoppingAppAccount != null && subPaymentOrder.PayTarget == shoppingAppAccount.ID);

                    if (isShopping) 
                    {
                        #region 只发起收款分账单相关信息

                        //添加分账出资方支付账号Id
                        List<Tuple<long, long>> ShopMchIdAndshopId = new List<Tuple<long, long>>() {new Tuple<long, long>(orderExtend.SharingExtend.MchId, orderExtend.SharingExtend.ShopId)};
                        //获取商户账号
                        List<ShopAccount> shopPaymentAccountList = await _ShopAccountRepository.GetAccountListAsyncById(ShopMchIdAndshopId);

                        //计算手续费，手续费向上取整，取分 
                        if (chargeRate > 0)
                        {
                            // 计算出带小数的手续费（单位：分）
                            decimal rawCharge = subPaymentOrder.Amount * Convert.ToDecimal(chargeRate) * Convert.ToDecimal("0.1");
                            // 向上保留两位小数（即：只要第三位有值就进位），结果是以“分”为单位的整数
                            charge = (long)Math.Ceiling(rawCharge);
                        }

                        //获取收款商户账号
                        var paymentShopAccount = shopPaymentAccountList.Where(p => p.ID == orderExtend.SharingExtend.MchId).FirstOrDefault();
                        //处理收款分账
                        GetShopPaymentSharingOrder(sharingPeriod, now, appName,ref charge, paymentShopAccount, subPaymentOrder, orderExtend, createdShareProfitOrderList, sharingBaseOrders, shareProfitOrders, sharingOrderTaskList);
                        //处理手续费分账
                        GetChargeSharingOrder(now, appName, charge, paymentShopAccount, subPaymentOrder, orderExtend, sharingBaseOrders, shareProfitOrders, sharingOrderTaskList);
                        #endregion
                    }
                }

                //有实际的分账订单的时候
                if (shareProfitOrders.Count > 0)
                {
                    long totalShareAmont = (shareProfitOrders?.Sum(a => a.Amount) ?? 0) + (createdShareProfitOrderList?.Sum(a => a.Amount) ?? 0);
                    long subsidyAmount = orderExtend?.SubsidyExtend?.SubsidyAmount ?? 0;
                    if (totalShareAmont > Convert.ToInt64(subPaymentOrder.Amount * 100))
                    {
                        result.Message = "分账金额不得超过原订单总金额（含补差金额）";
                        return result;
                    }
                    await _sharingProfitBaseOrderRep.InsertManyAsync(sharingBaseOrders);
                    await _sharingProfitOrderRep.InsertManyAsync(shareProfitOrders);
                    await sharingCombineCheckOrderTaskRep.InsertManyAsync(sharingOrderTaskList);
                }
            }
            catch (McPayException ex)
            {
                result.Code = ex.Code;
                result.Message = ex.Msg;
                return result;
            }
            catch (Exception ex)
            {
                result.Message = "通联支付异步创建分账异常：" + ex.Message;
                return result;
            }
            result.Data.IsSuccess = true;
            return result;
        }

        /// <summary>
        /// 生成抽佣分账订单
        /// </summary>
        /// <param name="sharingBaseOrders"></param>
        /// <param name="shareProfitOrders"></param>
        /// <param name="sharingOrderTaskList"></param>
        /// <returns></returns>
        private SharingProfitOrder AttachCommissionSharingOrder(int commissionPeriod, DateTime now, string appName, ShopAccount shopAccount, PaymentOrder subPaymentOrder, PayOrderExtend orderExtend, Protocol.SharingData shareData, List<SharingProfitBaseOrder> sharingBaseOrders, List<SharingProfitOrder> shareProfitOrders, List<SharingCombineCheckOrderTask> sharingOrderTaskList)
        {
            //抽佣分账基础单
            SharingProfitBaseOrder shareBaseOrder = new SharingProfitBaseOrder()
            {
                Amount = Convert.ToInt64(shareData.Amount * 100),
                Channel = subPaymentOrder.Channel,
                CreateTime = DateTime.Now,
                Description = shareData.Description,
                PayOrderId = subPaymentOrder.Id,
                UpdateTime = DateTime.Now,
                MallId = subPaymentOrder.MallId,
                TransactionId = subPaymentOrder.TransactionId,
                ShareActionType = ConvertToSharingActionType(shareData.Type),
                MchId = shopAccount.ID,
                CombineOrderId = subPaymentOrder.CombineOrderId,
                BelongMchId = orderExtend.SharingExtend.MchId,
            };
            sharingBaseOrders.Add(shareBaseOrder);

            //抽佣分账单
            SharingProfitOrder shareprofitOrder = new SharingProfitOrder()
            {
                ID = StringUtils.GenerateId(PayCenterConst.ShareProfitOrderPre, appName, _cacheService.IncByKey(PayCenterConst.PayOrderIncKey)),
                MallId = subPaymentOrder.MallId,
                Channel = subPaymentOrder.Channel,
                SharingChannel = subPaymentOrder.SharingChannel,
                PayOrderId = subPaymentOrder.Id,
                TransactionId = subPaymentOrder.TransactionId,
                ShareType = shareData.Type,
                Amount = Convert.ToInt64(shareData.Amount * 100),
                RefundableAmonut = Convert.ToInt64(shareData.Amount * 100),
                Description = !string.IsNullOrEmpty(shareData.Description) ? shareData.Description : shareData.Type.Description(),

                PayTarget = subPaymentOrder.PayTarget,
                BelongMchId = orderExtend.SharingExtend.MchId,  //归属商户
                CreateTime = now,
                UpdateTime = now,
                MchId = shopAccount.ID,
                MchNo = "",
                FinancedMchId = orderExtend.SharingExtend.MchId,  //添加分账方商户号（分账出资方）
                FinancedMchNo = "",
                AccountType = shopAccount.AccountType,
                MerchantName = shopAccount.AccountType == Enum.MerchantAccountType.Shop ? shopAccount.ShopName : shopAccount.AccountType.Description(),
                CombineOrderId = subPaymentOrder.CombineOrderId,
                ShareStatus = SharingProfitStatus.WaitShare,
                ShareCheckStatus = SharingCheckStatus.Wait,
                ShareOrderNo = shareData.ShareOrderNo,
                AsyncCreate = true,
            };
            shareProfitOrders.Add(shareprofitOrder);

            //新增任务
            SharingCombineCheckOrderTask shareOrderTask = new SharingCombineCheckOrderTask()
            {
                ID = Guid.NewGuid().ToString("N"),
                Channel = shareprofitOrder.Channel,
                MallId = shareprofitOrder.MallId,
                SharingOrderId = shareprofitOrder.ID,
                PaymentOrderId = subPaymentOrder.Id,
                SharingChannel = subPaymentOrder.SharingChannel,
                Interval = 10,
                CreateTime = DateTime.Now,
                UpdateTime = DateTime.Now,
                NextExeTime = subPaymentOrder.PaymentTime.AddDays(commissionPeriod),
            };
            sharingOrderTaskList.Add(shareOrderTask);
            return shareprofitOrder;
        }

        /// <summary>
        /// 生成手续费分账订单
        /// </summary>
        /// <param name="sharingBaseOrders"></param>
        /// <param name="shareProfitOrders"></param>
        /// <param name="sharingOrderTaskList"></param>
        /// <returns></returns>
        private void GetChargeSharingOrder(DateTime now, string appName, long charge, ShopAccount paymentShopAccount, PaymentOrder subPaymentOrder, PayOrderExtend orderExtend, List<SharingProfitBaseOrder> sharingBaseOrders, List<SharingProfitOrder> shareProfitOrders, List<SharingCombineCheckOrderTask> sharingOrderTaskList)
        {
            #region 生成手续费分账订单
            //分账商户手续费
            SharingProfitBaseOrder baseChargeOrder = new SharingProfitBaseOrder()
            {
                Amount = charge,
                Channel = subPaymentOrder.Channel,
                CreateTime = DateTime.Now,
                Description = subPaymentOrder.OrderDes,
                PayOrderId = subPaymentOrder.Id,
                UpdateTime = DateTime.Now,
                MallId = subPaymentOrder.MallId,
                TransactionId = subPaymentOrder.TransactionId,
                ShareActionType = Enum.SharingActionType.MerchantCharge,
                MchId = paymentShopAccount.ID,
                CombineOrderId = subPaymentOrder.CombineOrderId,
                BelongMchId = orderExtend.SharingExtend.MchId,
            };
            sharingBaseOrders.Add(baseChargeOrder);

            //分账：平台手续费订单
            SharingProfitBaseOrder basePlatChargeOrder = new SharingProfitBaseOrder()
            {
                Amount = charge,
                Channel = subPaymentOrder.Channel,
                CreateTime = DateTime.Now,
                Description = subPaymentOrder.OrderDes,
                PayOrderId = subPaymentOrder.Id,
                UpdateTime = DateTime.Now,
                MallId = subPaymentOrder.MallId,
                TransactionId = subPaymentOrder.TransactionId,
                ShareActionType = Enum.SharingActionType.PlatformCharge,
                MchId = paymentShopAccount.ID,
                CombineOrderId = subPaymentOrder.CombineOrderId,
                BelongMchId = orderExtend.SharingExtend.MchId,
            };
            //添加平台手续费
            sharingBaseOrders.Add(basePlatChargeOrder);

            if (charge >= 1)
            {
                //手续费
                SharingProfitOrder profitChargeMentOrder = new SharingProfitOrder()
                {
                    ID = StringUtils.GenerateId(PayCenterConst.ShareProfitOrderPre, appName, _cacheService.IncByKey(PayCenterConst.PayOrderIncKey)),
                    MallId = subPaymentOrder.MallId,
                    Channel = subPaymentOrder.Channel,
                    SharingChannel = subPaymentOrder.SharingChannel,
                    PayOrderId = subPaymentOrder.Id,
                    TransactionId = subPaymentOrder.TransactionId,
                    ShareType = ProfitShareType.TradeCharge,
                    Amount = charge,
                    RefundableAmonut = charge,
                    CreateTime = now,
                    Description = "平台手续费",

                    PayTarget = subPaymentOrder.PayTarget,
                    BelongMchId = orderExtend.SharingExtend.MchId,
                    UpdateTime = now,
                    MchId = paymentShopAccount.ID,
                    MchNo = "",
                    FinancedMchId = orderExtend.SharingExtend.MchId,  //添加分账方商户号（分账出资方）
                    AccountType = paymentShopAccount.AccountType,
                    MerchantName = "",
                    CombineOrderId = subPaymentOrder.CombineOrderId,
                    ShareStatus = SharingProfitStatus.WaitShare,
                    ShareCheckStatus = SharingCheckStatus.Wait,
                    PayTime = subPaymentOrder.PaymentTime,
                    AsyncCreate = true,
                };
                shareProfitOrders.Add(profitChargeMentOrder);
                #endregion
            }
        }

        /// <summary>
        /// 生成收款分账订单
        /// </summary>
        /// <param name="sharingBaseOrders"></param>
        /// <param name="shareProfitOrders"></param>
        /// <param name="sharingOrderTaskList"></param>
        /// <returns></returns>
        private SharingProfitOrder AttachShopPaymentSharingOrder(int sharingPeriod, DateTime now, string appName,ref long charge, ShopAccount paymentShopAccount, PaymentOrder subPaymentOrder, PayOrderExtend orderExtend, Protocol.SharingData shareData, List<SharingProfitOrder> createdShareProfitOrderList, List<SharingProfitBaseOrder> sharingBaseOrders, List<SharingProfitOrder> shareProfitOrders, List<SharingCombineCheckOrderTask> sharingOrderTaskList)
        {
            #region 生成收款分账订单
            //收款账号收款记录
            SharingProfitBaseOrder basePaymentOrder = new SharingProfitBaseOrder()
            {
                Amount = Convert.ToInt64(shareData.Amount * 100),
                Channel = subPaymentOrder.Channel,
                CreateTime = DateTime.Now,
                Description = shareData.Description,
                PayOrderId = subPaymentOrder.Id,
                UpdateTime = DateTime.Now,
                MallId = subPaymentOrder.MallId,
                TransactionId = subPaymentOrder.TransactionId,
                ShareActionType = Enum.SharingActionType.ShopPayment,
                MchId = paymentShopAccount.ID,
                CombineOrderId = subPaymentOrder.CombineOrderId,
                BelongMchId = orderExtend.SharingExtend.MchId,
            };
            sharingBaseOrders.Add(basePaymentOrder);

            //补差分账基础订单
            SharingProfitBaseOrder baseSubsidyOrder = new SharingProfitBaseOrder()
            {
                Amount = 0,
                Channel = subPaymentOrder.Channel,
                CreateTime = DateTime.Now,
                Description = shareData.Description,
                PayOrderId = subPaymentOrder.Id,
                UpdateTime = DateTime.Now,
                MallId = subPaymentOrder.MallId,
                TransactionId = subPaymentOrder.TransactionId,
                ShareActionType = Enum.SharingActionType.Subsidy,
                MchId = paymentShopAccount.ID,
                CombineOrderId = subPaymentOrder.CombineOrderId,
                BelongMchId = orderExtend.SharingExtend.MchId,
            };
            //补差金额
            if (orderExtend.SubsidyExtend != null && orderExtend.SubsidyExtend.NeedSubsidy && orderExtend.SubsidyExtend.SubsidyAmount > 0)
            {
                baseSubsidyOrder.Amount = (orderExtend.SubsidyExtend.SubsidyAmount * basePaymentOrder.Amount) / Convert.ToInt64(subPaymentOrder.RefundableAmonut * 100);
            }
            sharingBaseOrders.Add(baseSubsidyOrder);

            //商户收款分账单
            SharingProfitOrder profitShopPayMentOrder = new SharingProfitOrder()
            {
                ID = StringUtils.GenerateId(PayCenterConst.ShareProfitOrderPre, appName, _cacheService.IncByKey(PayCenterConst.PayOrderIncKey)),
                MallId = subPaymentOrder.MallId,
                Channel = subPaymentOrder.Channel,
                SharingChannel = subPaymentOrder.SharingChannel,
                PayOrderId = subPaymentOrder.Id,
                TransactionId = subPaymentOrder.TransactionId,
                ShareType = ProfitShareType.ShopPayment,
                Description = !string.IsNullOrEmpty(shareData.Description) ? shareData.Description : shareData.Type.Description(),

                PayTarget = subPaymentOrder.PayTarget,
                BelongMchId = orderExtend.SharingExtend.MchId,
                CreateTime = now,
                UpdateTime = now,
                MchId = paymentShopAccount.ID,
                MchNo = "",
                FinancedMchId = orderExtend.SharingExtend.MchId,
                FinancedMchNo = "",
                //FinancedMchId = allinMallChannelConfig.MchId,  //添加分账方商户号（分账出资方）
                AccountType = paymentShopAccount.AccountType,
                MerchantName = paymentShopAccount.AccountType == Enum.MerchantAccountType.Shop ? paymentShopAccount.ShopName : paymentShopAccount.AccountType.Description(),
                CombineOrderId = subPaymentOrder.CombineOrderId,
                ShareStatus = SharingProfitStatus.WaitShare,
                ShareCheckStatus = SharingCheckStatus.Wait,
                PayTime = subPaymentOrder.PaymentTime,
                ShareOrderNo = shareData.ShareOrderNo,
                AsyncCreate = true,
            };

            //该笔订单总收款
            var mallTotalPaymentAmount = basePaymentOrder.Amount;
            if (mallTotalPaymentAmount - charge == 0)
            {
                //收款金额 等于 手续费时，去除手续费
                profitShopPayMentOrder.Amount = mallTotalPaymentAmount;
                charge = 0;
            }
            else if (mallTotalPaymentAmount - charge > 0)
            {
                profitShopPayMentOrder.Amount = mallTotalPaymentAmount - charge;
            }
            else
            {
                throw new McPayException(ResponseCode.OutOfShareAmount);
            }

            profitShopPayMentOrder.RefundableAmonut = profitShopPayMentOrder.Amount;
            shareProfitOrders.Add(profitShopPayMentOrder);

            //新增任务
            SharingCombineCheckOrderTask ShopPayShareOrderTask = new SharingCombineCheckOrderTask()
            {
                ID = Guid.NewGuid().ToString("N"),
                Channel = profitShopPayMentOrder.Channel,
                MallId = profitShopPayMentOrder.MallId,
                SharingOrderId = profitShopPayMentOrder.ID,
                PaymentOrderId = subPaymentOrder.Id,
                SharingChannel = subPaymentOrder.SharingChannel,
                Interval = 10,
                CreateTime = DateTime.Now,
                UpdateTime = DateTime.Now,
                NextExeTime = subPaymentOrder.PaymentTime.AddDays(sharingPeriod),
            };
            sharingOrderTaskList.Add(ShopPayShareOrderTask);
            return profitShopPayMentOrder;

            #endregion
        }

        /// <summary>
        /// 生成收款分账订单
        /// </summary>
        /// <param name="sharingBaseOrders"></param>
        /// <param name="shareProfitOrders"></param>
        /// <param name="sharingOrderTaskList"></param>
        /// <returns></returns>
        private void GetShopPaymentSharingOrder(int sharingPeriod, DateTime now, string appName,ref long charge, ShopAccount paymentShopAccount, PaymentOrder subPaymentOrder, PayOrderExtend orderExtend, List<SharingProfitOrder> createdShareProfitOrderList, List<SharingProfitBaseOrder> sharingBaseOrders, List<SharingProfitOrder> shareProfitOrders, List<SharingCombineCheckOrderTask> sharingOrderTaskList)
        {
            #region 生成收款分账订单
            //收款账号收款记录
            SharingProfitBaseOrder basePaymentOrder = new SharingProfitBaseOrder()
            {
                Amount = Convert.ToInt64(subPaymentOrder.RefundableAmonut * 100),
                Channel = subPaymentOrder.Channel,
                CreateTime = DateTime.Now,
                Description = subPaymentOrder.OrderDes,
                PayOrderId = subPaymentOrder.Id,
                UpdateTime = DateTime.Now,
                MallId = subPaymentOrder.MallId,
                TransactionId = subPaymentOrder.TransactionId,
                ShareActionType = Enum.SharingActionType.ShopPayment,
                MchId = orderExtend.SharingExtend.MchId,
                CombineOrderId = subPaymentOrder.CombineOrderId,
                BelongMchId = orderExtend.SharingExtend.MchId,
            };
            sharingBaseOrders.Add(basePaymentOrder);

            //补差分账基础订单
            SharingProfitBaseOrder baseSubsidyOrder = new SharingProfitBaseOrder()
            {
                Amount = 0,
                Channel = subPaymentOrder.Channel,
                CreateTime = DateTime.Now,
                Description = subPaymentOrder.OrderDes,
                PayOrderId = subPaymentOrder.Id,
                UpdateTime = DateTime.Now,
                MallId = subPaymentOrder.MallId,
                TransactionId = subPaymentOrder.TransactionId,
                ShareActionType = Enum.SharingActionType.Subsidy,
                MchId = orderExtend.SharingExtend.MchId,
                CombineOrderId = subPaymentOrder.CombineOrderId,
                BelongMchId = orderExtend.SharingExtend.MchId,
            };
            //补差金额
            if (orderExtend.SubsidyExtend != null && orderExtend.SubsidyExtend.NeedSubsidy && orderExtend.SubsidyExtend.SubsidyAmount > 0)
            {
                baseSubsidyOrder.Amount = orderExtend.SubsidyExtend.SubsidyAmount;
            }
            sharingBaseOrders.Add(baseSubsidyOrder);

            //商户收款分账单
            SharingProfitOrder profitShopPayMentOrder = new SharingProfitOrder()
            {
                ID = StringUtils.GenerateId(PayCenterConst.ShareProfitOrderPre, appName, _cacheService.IncByKey(PayCenterConst.PayOrderIncKey)),
                MallId = subPaymentOrder.MallId,
                Channel = subPaymentOrder.Channel,
                SharingChannel = subPaymentOrder.SharingChannel,
                PayOrderId = subPaymentOrder.Id,
                TransactionId = subPaymentOrder.TransactionId,
                ShareType = ProfitShareType.ShopPayment,
                Description = "商户收款",

                PayTarget = subPaymentOrder.PayTarget,
                BelongMchId = orderExtend.SharingExtend.MchId,
                CreateTime = now,
                UpdateTime = now,
                MchId = orderExtend.SharingExtend.MchId,
                MchNo = "",
                FinancedMchId = orderExtend.SharingExtend.MchId,
                FinancedMchNo = "",
                //FinancedMchId = allinMallChannelConfig.MchId,  //添加分账方商户号（分账出资方）
                AccountType = paymentShopAccount.AccountType,
                MerchantName = paymentShopAccount.AccountType == Enum.MerchantAccountType.Shop ? paymentShopAccount.ShopName : paymentShopAccount.AccountType.Description(),
                CombineOrderId = subPaymentOrder.CombineOrderId,
                ShareStatus = SharingProfitStatus.WaitShare,
                ShareCheckStatus = SharingCheckStatus.Wait,
                PayTime = subPaymentOrder.PaymentTime,
                AsyncCreate = true,
            };

            //该笔订单总收款
            var mallTotalPaymentAmount = basePaymentOrder.Amount;
            //抽佣总价
            var commissionAmount = shareProfitOrders.Where(p => p.ShareType == ProfitShareType.Commission).Select(t => t.Amount).Sum();
            long existCommissionAmount = createdShareProfitOrderList.Where(p => p.ShareType == ProfitShareType.Commission).Select(t => t.Amount).Sum();
            if (mallTotalPaymentAmount - commissionAmount - existCommissionAmount - charge == 0)
            {
                //收款金额 等于 手续费时，去除手续费
                profitShopPayMentOrder.Amount = mallTotalPaymentAmount - commissionAmount - existCommissionAmount;
                charge = 0;
            }
            else if (mallTotalPaymentAmount - commissionAmount - existCommissionAmount - charge > 0)
            {
                profitShopPayMentOrder.Amount = mallTotalPaymentAmount - commissionAmount - existCommissionAmount - charge;
            }
            else 
            {
                throw new McPayException(ResponseCode.OutOfShareAmount);
            }

            profitShopPayMentOrder.RefundableAmonut = profitShopPayMentOrder.Amount;
            shareProfitOrders.Add(profitShopPayMentOrder);

            //新增任务
            SharingCombineCheckOrderTask ShopPayShareOrderTask = new SharingCombineCheckOrderTask()
            {
                ID = Guid.NewGuid().ToString("N"),
                Channel = profitShopPayMentOrder.Channel,
                MallId = profitShopPayMentOrder.MallId,
                SharingOrderId = profitShopPayMentOrder.ID,
                PaymentOrderId = subPaymentOrder.Id,
                SharingChannel = subPaymentOrder.SharingChannel,
                Interval = 10,
                CreateTime = DateTime.Now,
                UpdateTime = DateTime.Now,
                NextExeTime = subPaymentOrder.PaymentTime.AddDays(sharingPeriod),
            };
            sharingOrderTaskList.Add(ShopPayShareOrderTask);
            #endregion
        }

        /// <summary>
        /// 获取手续费率
        /// </summary>
        /// <param name="allinMallChannelConfig"></param>
        /// <returns></returns>
        private double GetChargeRate(AllInBaseExt allinMallChannelConfig)
        {
            if (allinMallChannelConfig.ChargeRate < 0)
            {
                throw new McPayException(ResponseCode.SharingChargeRateIsError);
            }
            return allinMallChannelConfig.ChargeRate;
        }

        /// <summary>
        /// 获取抽佣最短时间
        /// </summary>
        /// <param name="allinMallChannelConfig"></param>
        /// <returns></returns>
        private int GetShortestCommissionPeriod(AllInBaseExt allinMallChannelConfig)
        {
            //验证最短抽佣分账期限， 期限不能为0
            if (allinMallChannelConfig.ShortestCommissionPeriod <= 0)
            {
                throw new McPayException(ResponseCode.ExceedShortestCommissionSharingPeriod);
            }
            return allinMallChannelConfig.ShortestCommissionPeriod;
        }

        /// <summary>
        /// 获取收款最短时间
        /// </summary>
        /// <param name="allinMallChannelConfig"></param>
        /// <returns></returns>
        private int GetShortestSharingPeriod(AllInBaseExt allinMallChannelConfig)
        {
            //验证最短收款分账期限， 期限不能为0
            if (allinMallChannelConfig.ShortestSharingPeriod <= 0)
            {
                throw new McPayException(ResponseCode.ExceedShortestShopPaymentSharingPeriod);
            }
            return allinMallChannelConfig.ShortestSharingPeriod;
        }

        /// <summary>
        /// 创建分账支付账号
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayResponse<AddShopPayAccountResult>> AddSharePayAccount(AddShopPayAccountRequest request)
        {
            PayResponse<AddShopPayAccountResult> result = new PayResponse<AddShopPayAccountResult>()
            {
                Code = (int)ResponseCode.PayAccountNotFound,
                Data = new AddShopPayAccountResult
                {
                    MchId = 0
                },
                Message = "添加分账支付账号失败"
            };
            ISharingProfitProvider provider = ObjectFactory.GetInstance<ISharingProfitProvider>(services,(int)request.Channel);
            if (provider == null)
            {
                throw new McPayException(ResponseCode.ChannelNotSupportFund);
            }
            var response = await provider.AddSharePayAccount(request);

            if (!response.IsSuccess)
            {
                throw new McPayException(ResponseCode.AddShareReceiverAccountFaild, response.Message);
            }

            result.Data.MchId = long.Parse(response.ChannelRspData);
            result.Code = (int)ResponseCode.Success;
            result.Message = ResponseCode.Success.Description();
            return result;
        }

        /// <summary>
        /// 激活分账接收方
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayResponse<ActiveShareReceiverResult>> ActiveShareReceiver(ActiveShareReceiverRequest request)
        {
            PayResponse<ActiveShareReceiverResult> payResponse = new PayResponse<ActiveShareReceiverResult>()
            {
                Code = (int)ResponseCode.ActiveShareReceiverFaild,
                Data = new ActiveShareReceiverResult()
                {
                    IsSuccess = false
                }
            };
            try
            {
                ISharingProfitProvider provider = ObjectFactory.GetInstance<ISharingProfitProvider>(services, (int)request.Channel);
                if (provider == null)
                {
                    throw new McPayException(ResponseCode.ChannelNotSupportFund);
                }
                var response = await provider.ActiveShareReceiver(request);

                if (!response.IsSuccess)
                {
                    throw new McPayException(ResponseCode.ActiveShareReceiverFaild, response.Message);
                }
                payResponse.Data.IsSuccess = true;
                payResponse.Message = "激活成功";
                payResponse.Code = (int)ResponseCode.Success;

                return payResponse;
            }
            catch (McPayException mcEx)
            {
                payResponse.Message = mcEx.Msg;
                payResponse.Code = (int)ResponseCode.ActiveShareReceiverFaild;
            }
            catch (Exception ex)
            {
                payResponse.Code = (int)ResponseCode.ActiveShareReceiverFaild;
                payResponse.Message = ex.Message;
            }
            return payResponse;
        }



        /// <summary>
        /// 转换分账回退类型
        /// </summary>
        /// <param name="shareType"></param>
        /// <returns></returns>
        private SharingActionType ConvertToSharingActionType(ProfitShareType shareType)
        {
            SharingActionType sharingActionType = SharingActionType.None;
            switch (shareType)
            {
                case ProfitShareType.ShopPayment:
                    sharingActionType = SharingActionType.ShopPayment;
                    break;
                case ProfitShareType.Commission:
                    sharingActionType = SharingActionType.Commission;
                    break;
                case ProfitShareType.FundClear:
                    sharingActionType = SharingActionType.FundClear;
                    break;
            }
            return sharingActionType;
        }
    }
}
