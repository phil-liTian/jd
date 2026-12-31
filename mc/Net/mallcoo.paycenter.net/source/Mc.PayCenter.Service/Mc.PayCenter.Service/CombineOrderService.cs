using Mc.PayCenter.Data;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Data.MySqlRepositorys;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Exceptions;
using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.Entity.TaskModel;
using Mc.PayCenter.Enum;
using Mc.PayCenter.IProvider;
using Mc.PayCenter.IService;
using Mc.PayCenter.PaymentProvider;
using Mc.PayCenter.PaymentProvider.PayProvider;
using Mc.PayCenter.Protocol;
using Mc.PayCenter.Protocol.Responses;
using Mc.PayCenter.Util;
using MongoDB.Driver;
using Newtonsoft.Json.Linq;
using StackExchange.Redis;

namespace Mc.PayCenter.Service
{
    /// <summary>
    /// 支付单处理服务实现
    /// </summary>
    [DependencyIoc(typeof(ICombineOrderService))]
    public class CombineOrderService : ICombineOrderService
    {
        private readonly IPaymentOrderRepository _repository;
        private readonly ICombineOrderRepository _CombineRepository;
        private readonly IRefundOrderRepository _refundRepository;

        readonly IOrderQueryTaskRepository _orderQueryTaskRepository;
        //readonly IPaymentProviderFactory _providerFactory;
        readonly IPayOrderExtendRepository _orderExtendRepository;
        readonly IAppAccountRepository _appAccountRepository;
        readonly IMcPayProcess _payProcess;
        readonly IPayAccountService _payAccountService;
        readonly IOrderLogService _orderLogService;
        readonly IAccountRouteConfigRepository _accountRouteConfigRepository;
        readonly IRefundOrderRepository _refundOrderRepository;
        readonly IOrderCloseTaskRepository _orderCloseRep;
        readonly ICacheService _cacheService;
        Log _log = new Log("PaymentOrderService");
        readonly IManualRefundOrderRepository _manualRefundOrderRepository;
        readonly IAppAccountService _accountService;
        readonly IMcPayProcess _process;

        readonly IRefundOrderExtendRepository _refundOrderExtendRepository;
        readonly ICombineOrderCloseTaskRepository _combineOrderCloseRep;

        readonly IPaymentOrderFlowRepository _paymentOrderFlowRep = null;

        readonly PaymentProviderFactory paymentProviderFactory = null;
        readonly IPaymentOrderService _paymentOrderService;

        private Microsoft.Extensions.DependencyInjection.IServiceCollection services = null;
        public CombineOrderService(Microsoft.Extensions.DependencyInjection.IServiceCollection _services)
        {
            services = _services;
            _repository = ObjectFactory.GetInstance<IPaymentOrderRepository>(_services);
            _refundRepository = ObjectFactory.GetInstance<IRefundOrderRepository>(_services);
            _CombineRepository = ObjectFactory.GetInstance<ICombineOrderRepository>(_services);
            _manualRefundOrderRepository = ObjectFactory.GetInstance<IManualRefundOrderRepository>(_services);
            //_providerFactory = ObjectFactory.GetInstance<IPaymentProviderFactory>(_services);
            _orderQueryTaskRepository = ObjectFactory.GetInstance<IOrderQueryTaskRepository>(_services);
            _orderExtendRepository = ObjectFactory.GetInstance<IPayOrderExtendRepository>(_services);
            _appAccountRepository = ObjectFactory.GetInstance<IAppAccountRepository>(_services);
            _payProcess = ObjectFactory.GetInstance<IMcPayProcess>(_services);
            _payAccountService = ObjectFactory.GetInstance<IPayAccountService>(_services);
            _orderLogService = ObjectFactory.GetInstance<IOrderLogService>(_services);
            _accountRouteConfigRepository = ObjectFactory.GetInstance<IAccountRouteConfigRepository>(_services);
            _refundOrderRepository = ObjectFactory.GetInstance<IRefundOrderRepository>(_services);
            _cacheService = ObjectFactory.GetInstance<ICacheService>(_services);
            _orderCloseRep = ObjectFactory.GetInstance<IOrderCloseTaskRepository>(_services);
            _accountService = ObjectFactory.GetInstance<IAppAccountService>(_services);
            _process = ObjectFactory.GetInstance<IMcPayProcess>(_services);
            _refundOrderExtendRepository = ObjectFactory.GetInstance<IRefundOrderExtendRepository>(_services);
            _combineOrderCloseRep = ObjectFactory.GetInstance<ICombineOrderCloseTaskRepository>(_services);
            _paymentOrderFlowRep = ObjectFactory.GetInstance<IPaymentOrderFlowRepository>(_services);

            paymentProviderFactory = ObjectFactory.GetInstance<PaymentProviderFactory>(_services);
            _paymentOrderService = ObjectFactory.GetInstance<IPaymentOrderService>(_services);
        }

        /// <summary>
        /// 创建支付单
        /// </summary>
        /// <param name="request"></param>
        /// <param name="delay"></param>
        /// <returns></returns>
        public async Task<PayOrderResponse> CreatePayOrder(PayOrderRequest _request, bool delay = false)
        {
            //转成合并订单下单逻辑
            var request = _request as CombineOrderRequest;
            if (request == null) { throw new McPayException(ResponseCode.ParameterError); }

            try
            {
                CombinePaymentOrder combineOrder = null;
                if (await _CombineRepository.Exists(request.CombineOrderNo, request.PayTarget))
                {
                    combineOrder = await _CombineRepository.GetByOrderNoAndAppid(request.OrderNo, request.PayTarget);
                    return new PayOrderResponse { PayOrderId = combineOrder.Id };
                }
                var time = DateTime.Now;
                //取应用系统名称
                var appName = await _appAccountRepository.GetAccountIdPre(request.PayTarget);
                if (appName == null)//只有应用不存在的时候，这边才会返回为true
                {
                    throw new McPayException(ResponseCode.PayAppNotFound);
                }

                combineOrder = new CombinePaymentOrder()
                {
                    Id = StringUtils.GenerateId(PayCenterConst.CombineOrderPre, appName, _cacheService.IncByKey(PayCenterConst.PayOrderIncKey)),
                    CombineOrderNo = request.CombineOrderNo,
                    TotalAmount = Math.Round(request.TotalAmount, 2),
                    CreateTime = request.CreateTime,
                    ExpireTime = request.CreateTime.AddMinutes(request.ExpireMintues),
                    MallId = request.MallId,
                    AccountId = "",
                    PaymentTime = DateTime.Now,
                    PayState = PayState.Watting,
                    PayTarget = request.PayTarget,
                    ProjectId = request.ProjectId,
                    ReturnUrl = request.ReturnUrl,
                    UpdateTime = time,
                    UserId = request.UserId,
                    PaymentOrderList = new List<PaymentOrder>()
                };
                await _CombineRepository.InsertAsync(combineOrder);

                //支付单数据插入
                //这个数据需要通过一个sql和一个mongodb插入语句优化其中的逻辑，提高效率
                foreach (var tempOrder in request.PaymentOrderList)
                {
                    //暂时先给两个方法初始化值，后面迁移到其他的方法中
                    if (tempOrder.SharingDataExtend == null) { tempOrder.SharingDataExtend = new SharingDataExtend(); }
                    if (tempOrder.SubsidyDataExtend == null) { tempOrder.SubsidyDataExtend = new SubsidyDataExtend(); }

                    PaymentOrder order = new PaymentOrder
                    {
                        Id = StringUtils.GenerateId(PayCenterConst.PayOrderPre, appName, _cacheService.IncByKey(PayCenterConst.PayOrderIncKey)),
                        OrderNo = tempOrder.OrderNo,
                        Amount = Math.Round(tempOrder.Amount, 2),
                        CreateTime = request.CreateTime,
                        ExpireTime = request.CreateTime.AddMinutes(request.ExpireMintues),
                        MallId = request.MallId,
                        OrderDes = tempOrder.OrderDes,
                        PayState = PayState.Watting,
                        PayTarget = request.PayTarget,
                        ProjectId = request.ProjectId,
                        RefundableAmonut = 0,
                        ReturnUrl = request.ReturnUrl,
                        UpdateTime = time,
                        UserId = request.UserId,
                        Version = 0,
                        AccountId = string.Empty,//这个值在发起支付的时候写入
                        CombineOrderId = combineOrder.Id
                    };
                    order.Body = StringUtils.SetCommonPayBody(request.Body, appName);//设置猫酷通用Body，便于区分猫酷订单和其他的平台订单
                    await _repository.InsertAsync(order);

                    combineOrder.PaymentOrderList.Add(order);
                    var orderExt = new PayOrderExtend
                    {
                        ID = order.Id,
                        DiscountInfos = request.DiscountList,
                        ExtendString = request.ExtendStr,
                        RouteParams = request.RouteParam,
                        OrderType = request.OrderType,
                        ParkingExtend = new ParkingExtend
                        {
                            AllowNoSecPay = request.ParkingExtend?.AllowNoSecPay == true,
                            AllowWxNosecPay = request.ParkingExtend?.AllowWxNoSecPay == true,
                            CarNumber = request.ParkingExtend?.CarNumber,
                            OutParkingId = request.ParkingExtend?.ParkingId,
                            ParkingId = request.ParkingExtend?.AliParkingId,
                            ChargingTime = request.ParkingExtend?.ChargingTime ?? 0,
                            CanUseWxSecPay = request.ParkingExtend?.CanUseWxSecPay ?? false,
                            AllowCmbNoSecPay = request.ParkingExtend?.AllowCmbNoSecPay == true,
                            AllowJdNoSecPay = request.ParkingExtend?.AllowJdNoSecPay == true,
                            JdNoSecAgrNo = request.ParkingExtend?.JdNoSecAgrNo
                        },
                        SubsidyExtend = new SubsidyExtend()
                        {
                            //补差，需要冻结
                            SubsidyUnFreeze = tempOrder.SubsidyDataExtend.NeedSubsidyFreeze,
                            NeedSubsidy = tempOrder.SubsidyDataExtend.NeedSubsidy,
                            SubsidyAmount = Convert.ToInt64(tempOrder.SubsidyDataExtend.SubsidyAmount * 100),
                            //目前没有异步补差场景，未来有的话，需要额外传参
                            SubsidyDataStatus = SubsidyDataStatus.DataComplete,
                            SubsidyDescription = tempOrder.SubsidyDataExtend.Description,
                            SubsidyReturnableAmonut = Convert.ToInt64(tempOrder.SubsidyDataExtend.SubsidyAmount * 100),
                            SubsidyBusiness = tempOrder.SubsidyDataExtend.SubsidyBusiness,
                        },
                        SharingExtend = new SharingExtend()
                        {
                            //分账，需要冻结
                            NeedFreeze = tempOrder.SharingDataExtend.NeedFreeze,
                            ShopPaymentUnFreeze = tempOrder.SharingDataExtend.NeedShopPaymentFreeze,
                            CommissionUnFreeze = tempOrder.SharingDataExtend.NeedCommissionFreeze,
                            NeedShare = tempOrder.SharingDataExtend.NeedShare,
                            MchId = tempOrder.MchId,
                            //因为补差一定要在解冻之前，所以如果需要分账，则解冻一定要在补差之后
                            CanFinishSharing = !tempOrder.SubsidyDataExtend.NeedSubsidy,//如果不需要分账，直接显示可以进行分账完结
                            ShopId = tempOrder.ShopId,
                            SharingData = new List<SharingProfitData>(),
                            NeedAsyncShare = tempOrder.SharingDataExtend.NeedAsyncShare,
                        },
                        GoodsExtend = new GoodsExtend()
                        {
                            GoodsType = request.GoodsType,
                            TradeScene = request.TradeScene
                        },
                        AllowPaPayOnly = request.AllowPaPayOnly,
                        DelayNotify = delay,
                        CombineOrderId = combineOrder.Id,
                        CreateTime = DateTime.Now,
                        UserAuthExtend = new UserAuthExtend()
                        {
                            CheckUserAuth = request?.UserAuth?.CheckUserAuth == true,
                            UserName = request?.UserAuth?.UserName,
                            IdCardNo = request?.UserAuth?.IdCardNo
                        },
                        FundOverseaExtend = new FundOverseaExtend()
                        {
                            NeedFundOversea = tempOrder.FundOverseaDataExtend != null && tempOrder.FundOverseaDataExtend.NeedFundOversea
                        }
                    };
                    //添加分账信息
                    if (tempOrder.SharingDataExtend.NeedShare && tempOrder.SharingDataExtend.SharingData != null && tempOrder.SharingDataExtend.SharingData.Count > 0)
                    {
                        foreach (var sharingData in tempOrder.SharingDataExtend.SharingData)
                        {
                            orderExt.SharingExtend.SharingData.Add(new SharingProfitData
                            {
                                //分账信息，需要冻结：若不需要全资金冻结，则在这具体细分哪些分账信息需要冻结
                                Amount = Convert.ToInt64(sharingData.Amount * 100),
                                Description = sharingData.Description,
                                Type = sharingData.Type,
                                MchId = sharingData.MchId,
                                ShopId = sharingData.ShopId,
                                ShareOrderNo = sharingData?.ShareOrderNo
                            });
                        }
                    }
                    await _orderExtendRepository.InsertAsync(orderExt);
                    //添加订单创建日志
                    await _orderLogService.AddCreateLog(order.Id, order.CreateTime);
                }

                //关闭整个支付合单和支付单
                await _combineOrderCloseRep.InsertAsync(new CombineOrderCloseTask(combineOrder.Id, combineOrder.ExpireTime));

                //参数传递回去
                CombinePayOrderResponse response = new CombinePayOrderResponse()
                {
                    PayOrderId = combineOrder.Id,
                    PaymentOrderList = new List<SubPaymentOrderResponse>() { }
                };
                combineOrder.PaymentOrderList.ForEach(l =>
                {
                    response.PaymentOrderList.Add(new SubPaymentOrderResponse()
                    {
                        OrderNo = l.OrderNo,
                        PayOrderId = l.Id
                    });
                });
                return response;
            }
            catch (Exception ex)
            {
                _log.Error(ex);
                throw new McPayException(ResponseCode.OrderCreateError);
            }
        }

        /// <summary>
        /// 获取支付参数
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayParams> GetPayParams(PayRequest request)
        {
            if (request.SharingChannel == PayChannel.AllInSharing)
            {
                return await GetPayParamsForAllInSharingWrap(request);
            }

            var payOrder = await _CombineRepository.GetByOrderNo(request.OrderNo);
            if (payOrder == null)
            {
                throw new McPayException(ResponseCode.PayOrderNotFound);
            }
            //已支付的订单，不能再次获取支付参数
            if (payOrder.PayState != PayState.Watting && payOrder.PayState != PayState.Paying)
            {
                throw new McPayException(ResponseCode.PayOrderStateError);
            }

            // 分账方式从通联分账切为非通联分账
            if (payOrder.SharingChannel == PayChannel.AllInSharing)
            {
                // 通联主订单模式切回到普通订单模式
                var allInSharingProvider = (AllInSharingPayProvider)ObjectFactory.GetInstance<ICombinePayProvider>(services, (int)PayChannel.AllInSharing);
                await allInSharingProvider.SwitchToOrderMode(payOrder);
                // 回到普通订单模式后，重新读取合单
                payOrder = await _CombineRepository.GetByOrderNo(request.OrderNo);
            }

            payOrder.Channel = request.Channel;
            ICombinePayProvider provider = ObjectFactory.GetInstance<ICombinePayProvider>(services, payOrder.Channel);
            if (provider == null)//支付渠道不支持合单支付
            {
                throw new McPayException(ResponseCode.ChannelNotSupportFund);
            }
            ///生成支付单流水
            var payOrderFlowId = StringUtils.GenerateId(PayCenterConst.PayOrderFlowPre, "", _cacheService.IncByKey(PayCenterConst.PayOrderIncKey));
            PayParams result;
            //构建支付单流水
            var flow = FormPaymentOrderFlow(payOrder, request, payOrderFlowId);
            try
            {
                result = await provider.PayParams(payOrder, request.OpenId, request.ReturnUrl, request.LiteAppId, request.PlanSelect);
            }
            catch (Exception ex)
            {
                flow.ErrorMsg = ex.Message;
                flow.Status = PlaceOrderStatus.FAIL;
                throw ex;
            }
            finally
            {
                await _paymentOrderFlowRep.InsertOrUpdateAsync(flow, true);
            }

            //记录支付单流水
            result.PayOrderFlowId = payOrderFlowId;
            result.OrderResultUrl = payOrder.ReturnUrl;

            //只有第一次请求支付参数才修改支付单状态
            if (payOrder.PayState == PayState.Watting)
            {
                payOrder.PayState = PayState.Paying;
            }
            try
            {
                //创建分账数据,目前只支持单顶一个一个分账订单号，后续可能会改
                await _CombineRepository.UpdateAsync(payOrder);
                foreach (var paymentOrder in payOrder.PaymentOrderList)//更新accountid
                {
                    await _repository.UpdateAsync(paymentOrder);
                }

                var queryTask = new OrderQueryTask
                {
                    ID = $"{payOrder.Id}_{request.Channel}_{1}",
                    AccountVersion = 1,
                    Channel = payOrder.Channel,
                    Interval = 3,
                    NextExeTime = DateTime.Now.AddSeconds(3),
                    StopExecTime = payOrder.ExpireTime,
                    OrderId = payOrder.Id,
                    OrderState = payOrder.PayState,
                };
                await _orderQueryTaskRepository.InsertAsync(queryTask);
            }
            catch (Exception ex)
            {
                _log.Error("预下单中更新支付单数据失败:" + ex.Message);
            }
            return result;
        }

        /// <summary>
        /// 获取支付参数（通联支付分账）
        /// 通联支付分账有两个环节provider，一个是Combine的分账信息准备provider，另一个是直连支付渠道provoder；支付使用的是直连支付能力，分账用的是通联分账能力。
        /// 通联支付分账使用通联主订单模式：在保留一条或多条支付订单的同时，将一条或多条支付订单合并成一条新支付订单。
        /// 使用直连渠道体系的支付单流水。
        /// </summary>
        /// <returns>返回直连支付渠道的支付参数</returns>
        private async Task<PayParams> GetPayParamsForAllInSharingWrap(PayRequest request)
        {
            // 通联分账信息准备环节
            var allInCombineParamers = await GetPayParamsForAllInSharing(request);

            // 直联支付渠道
            // 由于前面可能经过主订单模式切换，因此重取合单实体
            var payOrder = await _CombineRepository.GetByOrderNo(request.OrderNo);
            if (payOrder == null)
            {
                throw new McPayException(ResponseCode.PayOrderNotFound);
            }
            var mainOrder = payOrder.PaymentOrderList.FirstOrDefault(t => t.MainOrderFlag == 1);
            if (mainOrder == null)
            {
                // 未找到通联主订单
                throw new McPayException(ResponseCode.PayOrderNotFound);
            }
            // 使用通联主订单号向直连支付渠道下单
            request.OrderNo = mainOrder.OrderNo;
            return await _paymentOrderService.GetPayParams(request);
        }

        /// <summary>
        /// 分账信息准备（通联支付分账）
        /// </summary>
        private async Task<PayParams> GetPayParamsForAllInSharing(PayRequest request)
        {
            var payOrder = await _CombineRepository.GetByOrderNo(request.OrderNo);
            if (payOrder == null)
            {
                throw new McPayException(ResponseCode.PayOrderNotFound);
            }
            //已支付的订单，不能再次获取支付参数
            if (payOrder.PayState != PayState.Watting && payOrder.PayState != PayState.Paying)
            {
                throw new McPayException(ResponseCode.PayOrderStateError);
            }

            payOrder.Channel = request.Channel;

            // 获取通联支付分账 provider
            ICombinePayProvider provider = ObjectFactory.GetInstance<ICombinePayProvider>(services, (int)request.SharingChannel);
            if (provider == null)//支付渠道不支持合单支付
            {
                throw new McPayException(ResponseCode.ChannelNotSupportFund);
            }

            PayParams result;
            try
            {
                // 通联分账信息准备环节，还包括主订单模式处理：新增隐藏主订单
                result = await provider.PayParams(payOrder, request.OpenId, request.ReturnUrl, request.LiteAppId, request.PlanSelect);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return result;
        }

        /// <summary>
        /// 创建退款单
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<RefundResponse> RefundCreate(NewRefundRequest request)
        {
            //如果未竞争到锁，跳出本次任务
            TimeSpan distributedLockTime = new TimeSpan(0, 0, 10);
            using (var lockResult = _cacheService.DistributedLock($"pay_refundcreate_{request.RefundNo}", distributedLockTime))
            {
                if (!lockResult.GetLockResult())
                {
                    throw new McPayException(ResponseCode.Fail);
                }
                var order = await _repository.GetByOrderNo(request.OrderNo) ?? await _repository.GetAsync(request.OrderNo);
                if (order == null)
                {
                    throw new McPayException(ResponseCode.PayOrderNotFound);
                }
                //如果已有退款单号
                var refundOrder = await _refundOrderRepository.GetByRefundNo(request.RefundNo, order.MallId, order.Id) ?? await _refundOrderRepository.GetAsync(request.RefundNo);
                if (refundOrder != null)
                {
                    return await FromRefundOrder(refundOrder);
                }
                if (order.PayState != PayState.Success)
                {
                    throw new McPayException(ResponseCode.PayOrderStateError);
                }

                if (order.RefundableAmonut < request.Amount)
                {
                    throw new McPayException(ResponseCode.OutOfRefundableAmount);
                }

                if (order.Channel == (int)PayChannel.AliNoSec && order.Amount != request.Amount)
                {
                    throw new McPayException(ResponseCode.NoSecRefundAmountFailed);
                }

                var orderExtend = await _orderExtendRepository.GetAsync(order.Id);

                refundOrder = await GeneratRefundOrder(order, request);
                // 通联分账，则在退款单中设置通联主支付订单id，并标记为通联分账模式
                if (order.SharingChannel == PayChannel.AllInSharing)
                {
                    await FillRefundMainPayOrderId(refundOrder, order.CombineOrderId);
                }

                refundOrder.AppId = orderExtend?.AppId;

                await ProcessRefundOrder(refundOrder, order, request);
                //兼容旧的数据，这边加入兼容性代码
                if (request.SubsidyReturnEntity == null)
                {
                    request.SubsidyReturnEntity = new SubsidyReturnEntity();
                }

                //进行订单扩展表的功能
                RefundOrderExtend refundOrderExtend = new RefundOrderExtend()
                {
                    AppId = orderExtend.AppId,
                    MallId = order.MallId,
                    RefundAmount = refundOrder.RefundAmount,
                    RefundOrderId = refundOrder.Id,
                    RefundOrderNo = refundOrder.RefundNo,
                    RefundSharingData = new List<RefundSharing>(),
                    MchId = orderExtend.SharingExtend?.MchNo,
                    SubsidyReturnData = new SubsidyReturnData()
                    {
                        ReturnAmountFromProportion = request.SubsidyReturnEntity.ReturnAmountFromProportion,
                        SubsidyReturnAmount = Convert.ToInt64(request.SubsidyReturnEntity.SubsidyReturnAmount * 100),
                        SubsidyReturnDescription = request.SubsidyReturnEntity.SubsidyReturnDescription,
                        SubsidyReturnNo = request.SubsidyReturnEntity.SubsidyReturnNo,
                        SubsidyBusiness = orderExtend.SubsidyExtend != null ? orderExtend.SubsidyExtend.SubsidyBusiness : SubsidyBusiness.None,
                        SubsidyPlatform = orderExtend.SubsidyExtend != null ? orderExtend.SubsidyExtend.SubsidyPlatform : SubsidyPlatform.None,
                        SubsidyMchNo = orderExtend.SharingExtend != null ? orderExtend.SharingExtend.MchNo : "",
                        SPMchNo = orderExtend.SPMchNo
                    }
                };

                #region 添加分账回退，商圈收付通

                if (request.SharingReturnData != null)
                {
                    foreach (var item in request.SharingReturnData)
                    {
                        RefundSharing returnShareData = new RefundSharing()
                        {
                            Amount = item.ReturnAmount,
                            Description = item.Description,
                            ReturnMchId = item.MchId
                        };
                        refundOrderExtend.RefundSharingData.Add(returnShareData);
                    }
                }
                #endregion

                await _refundOrderExtendRepository.InsertAsync(refundOrderExtend);

                //添加订单退款创建日志
                await _orderLogService.AddRefundCreateLog(order.Id, refundOrder.RefundNo, DateTime.Now, refundOrder.Channel, refundOrder.RefundDes, refundOrder.RefundType);

                //需要分账退回,商圈收付通有退款并且不支持异步分账，则必有分账回退
                if (refundOrder.Channel == (int)PayChannel.WxBusinessCirclePay && orderExtend.SharingExtend?.NeedAsyncShare == false)
                {
                    //添加聚合分账退回拆分业务任务
                    await _process.CreateSharingReturnSplitTask(refundOrder.Id);
                } 
                else if (order.SharingChannel == PayChannel.AllInSharing) 
                {
                    //添加聚合分账退回拆分业务任务
                    await _process.CreateSharingReturnSplitTask(refundOrder.Id);
                }
                else
                {
                    await _process.CreateRefundTask(refundOrder.Id);
                }
                return await FromRefundOrder(refundOrder);
            }
        }

        private async Task FillRefundMainPayOrderId(RefundOrder refundOrder, string combineOrderId)
        {
            var combineOrder = await _CombineRepository.GetByOrderNo(combineOrderId);
            var mainOrder = combineOrder.PaymentOrderList.FirstOrDefault(t => t.MainOrderFlag == 1);
            if (mainOrder == null)
            {
                throw new McPayException(ResponseCode.PayOrderNotFound, "主支付单不存在");
            }
            refundOrder.SharingChannel = PayChannel.AllInSharing;
            refundOrder.MainPayOrderId = mainOrder.Id;
        }

        /// <summary>
        /// 进行退款退款的核心操作
        /// </summary>
        /// <param name="refundOrder"></param>
        /// <param name="order"></param>
        /// <param name="request"></param>
        /// <returns></returns>
        private async Task ProcessRefundOrder(RefundOrder refundOrder, PaymentOrder order, NewRefundRequest request)
        {
            //进行补差订单金额减除,这边没有形成一个事务，会有问题
            if (request.SubsidyReturnEntity != null && request.SubsidyReturnEntity.SubsidyReturnAmount > 0)
            {
                var subsidyReturnOperate = await _orderExtendRepository.ReduceSubsidyAmount(order.Id, request.SubsidyReturnEntity.SubsidyReturnAmount);
                if (!subsidyReturnOperate)
                {
                    throw new McPayException(ResponseCode.OutOfSubsidyRefundableAmount);
                }
            }
            bool executeResult = false;//当前插入数据库的操作是否成功，包括更新库存的操作
            using (var conn = new BaseRepository.EntityFramework.PayCenterConnection())
            {
                var tran = conn.BeginTransaction();
                order.RefundableAmonut -= refundOrder.RefundAmount;
                if (await conn.UpdateAsync(order, tran))
                {
                    await conn.InsertAsync(refundOrder, tran);
                    tran.Commit();
                    executeResult = true;
                }
                else
                {
                    tran.Rollback();
                }
            }
            //如果执行失败的时候，进行库存的回滚，本回滚认为成功
            if (!executeResult)
            {
                //这边回滚的时候也需要回滚补差金额
                if (request.SubsidyReturnEntity != null && request.SubsidyReturnEntity.SubsidyReturnAmount > 0)
                {
                    await _orderExtendRepository.RollbackSubsidyAmount(order.Id, Convert.ToInt64(request.SubsidyReturnEntity.SubsidyReturnAmount * 100));
                }
                throw new McPayException(ResponseCode.RefundOrderCreateFailed);
            }
        }

        private async Task<RefundOrder> GeneratRefundOrder(PaymentOrder order, RefundRequest request)
        {
            var appName = await _accountService.GetIdPre(order.PayTarget);
            return new RefundOrder
            {
                Id = StringUtils.GenerateId(PayCenterConst.RefundOrderPre, appName, _cacheService.IncByKey(PayCenterConst.RefundOrderIncKey)),
                RefundNo = request.RefundNo,//+"_"+request.AppId,
                //AppId =,
                ApplyUser = order.UserId,
                Channel = order.Channel,
                CreateTime = DateTime.Now,
                MallId = order.MallId,
                MchId = order.SellerId,
                OperatorId = request.OperatorUserId,
                OperatorName = request.OperatorName,
                OrderAmount = order.Amount,
                PayOrderId = order.Id,
                OrderNo = order.OrderNo,
                ProjectId = order.ProjectId,
                RefundAmount = Math.Round(request.Amount, 2),
                RefundDes = request.RefundDes,
                RefundTransactionId = "",
                RefundType = RefundType.Reply,
                State = RefundState.PreRefund,
                TransactionId = order.TransactionId,
                UpdateTime = DateTime.Now,
                PayTarget = order.PayTarget,
                ErrCode = "",
                ErrMsg = "",
                AccountVersion = order.PayAccountVersion,
                Buyer = order.Buyer,
                AccountId = order.AccountId,
            };
        }

        private async Task<RefundResponse> FromRefundOrder(RefundOrder order)
        {
            ManualRefundOrder manualRefund = null;
            RefundState state = RefundState.Refunding;
            if (order.State == RefundState.Manual)
            {
                manualRefund = await _manualRefundOrderRepository.GetAsync(order.Id);
            }
            switch (order.State)
            {
                case RefundState.PreRefund:
                case RefundState.Refunding:
                    state = RefundState.Refunding;
                    break;
                case RefundState.Refunded:
                    state = RefundState.PreRefund;
                    break;
                case RefundState.Manual:
                    if (manualRefund == null)
                        break;
                    if (manualRefund.State == ManualRefundState.Processing)
                    {
                        state = RefundState.Refunding;
                        break;
                    }
                    if (manualRefund.State == ManualRefundState.Canceled)
                    {
                        state = RefundState.RefundFailed;
                        break;
                    }
                    state = RefundState.Refunded;
                    break;
                default:
                    break;
            }
            var response = new RefundResponse
            {
                RefundId = order.Id,
                RefundNo = order.RefundNo,
                PayOrderId = order.PayOrderId,
                PayOrderAmount = order.OrderAmount,
                RefundAmount = order.RefundAmount,
                ApplyTime = order.CreateTime,
                RefundState = state.ToString(),
                //RefundReson = order.RefundDes,
                RefundTime = order.UpdateTime,
                ErrMsg = order.ErrMsg,
            };
            if (manualRefund == null)
                return response;
            response.ErrMsg = manualRefund.Remark;
            //response.ManualRemark = manualRefund.Remark;
            //response.ManualReson = order.ErrMsg;
            //response.ManualState = manualRefund.State;
            //response.ProcessDate = manualRefund.RefundTime;
            //response.RefundType = order.RefundType;
            return response;
        }

        /// <summary>
        /// 订单查询 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayOrderResponse> QueryOrder(OrderQueryRequest request)
        {
            var order = await _repository.GetAsync(request.OrderNo);
            if (order == null)
            {
                order = await _repository.GetByOrderNo(request.OrderNo);
                if (order == null)
                    throw new McPayException(ResponseCode.PayOrderNotFound);
            }
            var orderExt = await _orderExtendRepository.GetAsync(order.Id);
            return FromPaymentOrder(order, orderExt);
        }

        /// <summary>
        /// 支付单状态查询 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<NewPayOrderStatus> OrderStateQuery(OrderQueryRequest request)
        {
            var order = await _CombineRepository.GetByOrderNo(request.OrderNo);
            if (order == null)
            {
                order = await _CombineRepository.GetCombineOrderByOrderNo(request.OrderNo);
                if (order == null)
                    throw new McPayException(ResponseCode.PayOrderNotFound);
            }
            //应用系统查询支付状态时，如果订单未完成，则向第三方发起查询  2018/1/19 by minghao
            if (order.PayState != PayState.Success)
            {
                try
                {
                    var task = await _orderQueryTaskRepository.GetAsync($"{order.Id}_{order.Channel}_{1}");
                    if (task != null)
                    {
                        await (await paymentProviderFactory.GetPayProvider(task.Channel)).OrderQuery(task);
                        order = await _CombineRepository.GetByOrderNo(order.Id);
                    }
                }
                catch (Exception ex)
                {
                    _log.Error(ex);
                }
            }
            var orderStatus = new NewPayOrderStatus
            {
                CombinePayOrderId = order.Id,
                SubPayOrderStatus = new List<PayOrderStatus>()
            };
            //获取订单流水列表
            var payOrderFlowList = await _paymentOrderFlowRep.GetListByPayOrderIds(order.PaymentOrderList.Select(p => p.Id).ToList());
            foreach (var item in order.PaymentOrderList)
            {
                var orderFlow = payOrderFlowList.Where(p => p.ID == item.Id).FirstOrDefault();
                orderStatus.SubPayOrderStatus.Add(new PayOrderStatus()
                {
                    PayOrderId = item.Id,
                    Channel = item.Channel,
                    ExpireTime = item.ExpireTime,
                    PayOrderAmount = item.Amount,
                    PayOrderState = item.PayState,
                    TransactionId = item.TransactionId,
                    PaymentTime = item.PaymentTime,
                    Buyer = item.Buyer,
                    ComponentPayStatus = orderFlow != null ? orderFlow.ComponentPayStatus : ComponentPayStatus.None,
                    ComponentErrorMsg = orderFlow != null && string.IsNullOrEmpty(orderFlow.ComponentErrorMsg) ? orderFlow.ComponentErrorMsg : "",
                    PlaceOrderStatus = orderFlow != null ? orderFlow.Status : PlaceOrderStatus.None,
                    PlaceOrderErrorMsg = orderFlow != null && string.IsNullOrEmpty(orderFlow.ErrorMsg) ? orderFlow.ErrorMsg : ""
                });
            }

            return orderStatus;
        }

        /// <summary>
        /// 支付单信息查询 
        /// 未支付的订单会包含支付渠道
        /// 本接口扩展显示的支付渠道不能包含不可用的支付渠道
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayOrderLogResponse> PayOrderInfoQuery(OrderLogRequest request)
        {
            var order = await _CombineRepository.GetByOrderNo(request.OrderId);
            if (order == null)
            {
                throw new McPayException(ResponseCode.PayOrderNotFound);
            }
            var nowTime = DateTime.Now;
            var orderStatus = new PayOrderLogResponse
            {
                PayOrderId = order.Id,
                OrderNo = order.CombineOrderNo,
                ExpireSeconds = (int)(order.ExpireTime - nowTime).TotalSeconds,
                Amount = order.TotalAmount,
                State = order.PayState,
                OrderTitle = "",
                OrderType = "",
                RefundList = new List<string>(),
                PaymentTime = order.PaymentTime,
                PayChannels = new List<ChannelInfo>(),
                ReturnUrl = order.ReturnUrl,
                UserId = order.UserId,
                ServiceTime = nowTime,
                ExpireTime = order.ExpireTime,
            };
            var orderExts = await _orderExtendRepository.GetOrderExtendByCombineOrderId(order.Id);
            if (orderExts != null && orderExts.Count > 0)
            {
                orderStatus.OrderInfo = GetOrderInfoDic(orderExts[0].ExtendString);
                orderStatus.OrderType = orderExts[0]?.OrderType;
            }

            if (string.IsNullOrEmpty(orderStatus.OrderType))
            {
                var app = await _appAccountRepository.GetAsync(order.PayTarget);
                orderStatus.OrderType = app?.Name;
            }
            //未支付显示可以支付的支付渠道
            if (order.PayState == PayState.Paying || order.PayState == PayState.Watting)
            {
                orderStatus.PayChannels = await _payAccountService.GetAllowChannelsByCombineOrderNo(order, orderExts, request.DataSource);
                orderStatus.SupportPayChannels = await _payAccountService.GetSupportChannelsByCombineOrderNoExt(order, orderExts, request.DataSource);
                return orderStatus;
            }
            //支付成功显示使用的支付渠道
            if (order.PayState == PayState.Success)
            {
                orderStatus.PayChannel = await _payAccountService.GetChannelDisplayName(order.MallId, order.Channel);
            }

            var refundOrders = await _refundOrderRepository.GetRefundOrderByOrderNo(order.Id, order.MallId);
            orderStatus.RefundList = refundOrders.Select(a => a.RefundNo).Distinct().ToList();
            return orderStatus;
        }

        /// <summary>
        /// 关闭支付单
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<bool> CloseOrder(OrderQueryRequest request)
        {
            var order = await _repository.GetAsync(request.OrderNo);
            if (order == null)
            {
                order = await _repository.GetByOrderNo(request.OrderNo);
                if (order == null)
                    throw new McPayException(ResponseCode.PayOrderNotFound);
            }
            return await _payProcess.PayOrderClosed(order);
        }

        public async Task<PayAccountResponse> GetMpAccount(string orderNo, int channel = (int)PayChannel.WxMpPay)
        {
            var order = await _repository.GetAsync(orderNo);
            if (order == null)
            {
                order = await _repository.GetByOrderNo(orderNo);
                if (order == null)
                    throw new McPayException(ResponseCode.PayOrderNotFound);
            }
            var account = await _payAccountService.GetPayAccount<BasePayAccount>(order?.AccountId, channel);
            if (account == null)
                throw new McPayException(ResponseCode.PayAccountNotFound);
            return new PayAccountResponse { AppId = account.GetAppId(), Secret = account.GetAppSecret() };
        }

        /// <summary>
        /// 通过商场应用获取商场账号
        /// 这个方法暂时放这边
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayAccountWxMpResponse> GetPayAccountWxMp(PayAccountWxMpRequest request)
        {
            string accountId = await _payAccountService.GetAccountId(request.MallId, request.PayTarget, request.RouteParam);
            var account = await _payAccountService.GetPayAccount<WxPayAccount>(accountId, (int)PayChannel.WxMpPay);
            if (account == null)
            {
                throw new McPayException(ResponseCode.PayAccountNotFound);
            }
            return new PayAccountWxMpResponse
            {
                AppId = account.AppId,
                MchId = account.MchId,
                ParentAppId = account.ParentAppId,
                ParentMchId = account.ParentMchId,
                IsSubAccount = account.IsSubAccount
            };
        }

        public async Task<AliPayAccount> GetAliPayAccount(string orderNo)
        {
            var order = await _repository.GetAsync(orderNo);
            if (order == null)
            {
                order = await _repository.GetByOrderNo(orderNo);
                if (order == null)
                    throw new McPayException(ResponseCode.PayOrderNotFound);
            }
            var account = await _payAccountService.GetPayAccount<AliPayAccount>(order.AccountId, (int)PayChannel.AliJsPay);
            if (account == null)
            {
                throw new McPayException(ResponseCode.PayAccountNotFound);
            }
            return account;
        }

        /// <summary>
        /// 支付单响应信息构建
        /// </summary>
        /// <param name="order"></param>
        /// <param name="extend">订单扩展字段</param>
        /// <returns></returns>
        private PayOrderResponse FromPaymentOrder(PaymentOrder order, PayOrderExtend extend)
        {
            return new PayOrderResponse
            {
                PayOrderId = order.Id,
                OrderNo = order.OrderNo,
                PayOrderState = order.PayState,
                PayOrderAmount = order.Amount,
                StartTime = order.CreateTime,
                ExpireTime = order.ExpireTime,
                Channel = order.Channel,
                MallId = order.MallId,
                OrderDes = order.OrderDes,
                PayTarget = order.PayTarget,
                ProjectId = order.ProjectId,
                RefundableAmonut = order.RefundableAmonut,
                ReturnUrl = order.ReturnUrl,
                TransactionId = order.TransactionId,
                UserId = order.UserId,
                PaymentTime = order.PaymentTime,
                DiscountList = extend?.DiscountInfos,
                ExtendStr = extend?.ExtendString,
            };
        }

        /// <summary>
        /// json字符串转为字典
        /// </summary>
        /// <param name="orderExtString"></param>
        /// <returns></returns>
        Dictionary<string, string> GetOrderInfoDic(string orderExtString)
        {
            var dic = new Dictionary<string, string>();
            if (string.IsNullOrEmpty(orderExtString))
                return dic;
            try
            {
                var ary = JObject.Parse(orderExtString);
                foreach (var item in ary)
                {
                    if (item.Value != null)
                    {
                        var key = item.Key;
                        var value = item.Value.ToString();
                        if (item.Key == "count")
                        {
                            key = "数量";
                            value = "X" + value;
                        }
                        else if (item.Key == "unitprice")
                        {
                            key = "单价";
                            value = "￥" + value;
                        }
                        dic.Add(key, value);
                    }
                }
            }
            catch (Exception ex)
            {
                _log.Error(ex);
            }
            return dic;
        }

        /// <summary>
        /// 获取通用支付账号
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayAccountCommonResponse> GetPayAccountCommon(PayAccountCommonRequest request)
        {
            string accountId = await _payAccountService.GetAccountId(request.MallId, request.PayTarget, request.RouteParam);
            var account = await _payAccountService.GetPayAccount<BasePayAccount>(accountId, request.Channel);
            if (account == null)
                throw new McPayException(ResponseCode.PayAccountNotFound);
            PayAccountCommonResponse response = new PayAccountCommonResponse();
            switch (request.Channel)
            {
                case (int)PayChannel.WxMin:
                case (int)PayChannel.WxMpPay:
                case (int)PayChannel.WxOpenPay:
                case (int)PayChannel.WxNoSec:
                    var payAccount = account as WxPayAccount;
                    response.WxPayAccount = new PayAccountWxResponse()
                    {
                        AppId = payAccount.AppId,
                        Channel = request.Channel,
                        AppSecret = payAccount.AppSecret,
                        MchId = payAccount.MchId,
                        PayKey = payAccount.PayKey,
                        IsSubAccount = payAccount.IsSubAccount,
                        ParentAppId = payAccount.ParentAppId,
                        ParentPayKey = payAccount.ParentPayKey,
                        ParentMchId = payAccount.ParentMchId,
                        Authed = payAccount.Authed,
                        SubMpAppId = payAccount.SubMpAppId,
                        IsUsePayPub = payAccount.IsUsePayPub,
                        PlatformPayPublicKey = payAccount.PlatformPayPublicKey,
                        PlatformPayPubKeyId = payAccount.PlatformPayPubKeyId
                    };
                    break;
                case (int)PayChannel.AliWapPayV1:
                case (int)PayChannel.AliAppPayV1:
                case (int)PayChannel.AliNoSec:
                case (int)PayChannel.AliWapPay:
                case (int)PayChannel.AliAppPay:
                case (int)PayChannel.AliJsPay:
                    var aliPayAccount = account as AliPayAccount;
                    response.AliPayAccount = new PayAccountAliResponse()
                    {
                        AppId = aliPayAccount.AppId,
                        Channel = request.Channel,
                        PrivateKey = aliPayAccount.PrivateKey,
                        PublicKey = aliPayAccount.PublicKey,
                        SellerId = aliPayAccount.SellerId,
                        IsRsa2 = aliPayAccount.IsRsa2,
                    };
                    break;
                case (int)PayChannel.UnionPay:
                    var unionPayAccount = account as UnionPayAccount;
                    response.UnionPayAccount = new PayAccountUnionResponse()
                    {
                        Channel = request.Channel,
                        MerId = unionPayAccount.MerId,
                        PublicKey = unionPayAccount.PublicKey
                    };
                    break;
                case (int)PayChannel.PaPay:
                    var paPayAccount = account as PaPayAccount;
                    response.PafPayAccount = new PayAccountPafResponse()
                    {
                        Channel = request.Channel,
                        MerId = paPayAccount.MerId,
                        PayKey = paPayAccount.PayKey
                    };
                    break;
                case (int)PayChannel.UmsWxPay:
                case (int)PayChannel.UmsAliPay:
                    var umsWxPayAccount = account as UmsWxPayAccount;
                    response.UmsWxPayAccount = new PayAccountUmsWxResponse()
                    {
                        Channel = request.Channel,
                        MerId = umsWxPayAccount.MerId,
                        PayKey = umsWxPayAccount.PayKey,
                        Tid = umsWxPayAccount.Tid,
                        MsgSrc = umsWxPayAccount.MsgSrc,
                        InstMid = umsWxPayAccount.InstMid,
                        MsgSrcId = umsWxPayAccount.MsgSrcId
                    };

                    break;
                case (int)PayChannel.WftWx:
                    var wftPayAccount = account as WftWxAccount;
                    response.WftWxPayAccount = new PayAccountWftWxResponse()
                    {
                        Channel = request.Channel,
                        AppId = wftPayAccount.AppId,
                        PayKey = wftPayAccount.PayKey,
                        AppSecret = wftPayAccount.AppSecret,
                        MchId = wftPayAccount.MchId,
                    };
                    break;
                case (int)PayChannel.CmbPay:
                case (int)PayChannel.CmbNoSecPay:
                    var cmbPayAccount = account as CmbPayAccount;
                    response.CmbPayAccount = new PayAccountCmbResponse()
                    {
                        BranchNo = cmbPayAccount.BranchNo,
                        MerchantNo = cmbPayAccount.MerchantNo,
                        PrivateKey = cmbPayAccount.PrivateKey,
                        PublicKey = cmbPayAccount.PublicKey,
                        OperatorNo = cmbPayAccount.OperatorNo,
                        Pwd = cmbPayAccount.Pwd,
                        Channel = request.Channel
                    };
                    break;
                default:
                    break;
            }
            return response;
        }


        /// <summary>
        /// 获取微信商圈支付账号
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayAccountWxMpResponse> GetWxMchPayAccount(WxMchIdRequest request)
        {
            var appAccount = await _appAccountRepository.GetAppAccountByNameAsync("微信商圈");

            if (appAccount == null || appAccount.ID <= 0)
            {
                throw new McPayException(ResponseCode.PayAccountNotFound);
            }

            string accountId = await _payAccountService.GetAccountId(request.MallID, appAccount.ID, null);
            var account = await _payAccountService.GetPayAccount<WxPayAccount>(accountId, (int)PayChannel.WxMpPay);
            if (account == null)
            {
                throw new McPayException(ResponseCode.PayAccountNotFound);
            }
            return new PayAccountWxMpResponse
            {
                MchId = account.MchId,
                IsSubAccount = false
            };
        }

        Task<PayOrderStatus> IPaymentOrderService.OrderStateQuery(OrderQueryRequest request)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="notify"></param>
        /// <param name="channel"></param>
        /// <returns></returns>
        public async Task<string> CallBack(string notify, int channel)
        {
            var provider = await paymentProviderFactory.GetPayProvider(channel);
            return await provider.CallBack(notify, channel);
        }

        /// <summary>
        /// 构建支付单流水
        /// </summary>
        /// <param name="payOrder"></param>
        /// <param name="request"></param>
        /// <param name="payOrderFlowId"></param>
        /// <returns></returns>
        private PaymentOrderFlow FormPaymentOrderFlow(CombinePaymentOrder payOrder, PayRequest request, string payOrderFlowId)
        {
            return new PaymentOrderFlow()
            {
                PayOrderId = payOrder.Id,
                ID = payOrderFlowId,
                Channel = request.Channel,
                CreateTime = DateTime.Now,
                MallId = payOrder.MallId,
                ErrorMsg = PlaceOrderStatus.SUCCESS.Description(),
                AppId = request?.LiteAppId,
                Status = PlaceOrderStatus.SUCCESS,
                UpdateTime = DateTime.Now
            };
        }

        public Task<PayResponse<UploadPayParamsResultResponse>> UploadPayParamsResult(UploadPayParamsResultRequest request)
        {
            throw new NotImplementedException();
        }



        /// <summary>
        /// 订单统一关闭
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<bool> UnifiedClosedOrder(OrderUnifiedClosedRequest request)
        {
            var combineOrder = await _CombineRepository.GetByOrderNo(request.OrderId);
            if (combineOrder == null || combineOrder.MallId != request.MallId)
            {
                throw new McPayException(ResponseCode.PayOrderNotFound);
            }

            if (combineOrder.PayState == PayState.Closed)
                return true;
            //变更订单过期时间
            combineOrder.ExpireTime = DateTime.Now;
            combineOrder.UpdateTime = DateTime.Now;
            await _CombineRepository.UpdateAsync(combineOrder);
            //变更订单关闭任务执行时间
            await _combineOrderCloseRep.UpdateTaskRunTime(combineOrder.Id);
            return true;
        }
    }
}
