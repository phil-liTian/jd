using Mc.PayCenter.BaseRepository.EntityFramework;
using Mc.PayCenter.Data;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Data.MySqlRepositorys;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Exceptions;
using Mc.PayCenter.Enum;
using Mc.PayCenter.IProvider;
using Mc.PayCenter.IService;
using Mc.PayCenter.PaymentProvider;
using Mc.PayCenter.Protocol;
using Mc.PayCenter.Protocol.Responses;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.Service
{
    [DependencyIoc(typeof(IRefundOrderService))]
    public class RefundOrderService : IRefundOrderService
    {
        private readonly IRefundOrderRepository _repository;
        private readonly IPaymentOrderRepository _orderRepository;
        private readonly ICombineOrderRepository _CombineRepository;
        //readonly IPaymentProviderFactory _providerFactory;
        readonly IManualRefundOrderRepository _manualRefundOrderRepository;
        readonly IMcPayProcess _process;
        readonly IOrderLogService _orderLogService;
        readonly IMallService _mallService;
        readonly IAppAccountService _accountService;
        readonly ICacheService _cacheService;
        readonly IPayOrderExtendRepository _orderExtendRepository;
        readonly IRefundOrderExtendRepository _refundOrderExtendRepository;
        readonly IPayChannelRepository payChannelRepository;
        readonly PaymentProviderFactory paymentProviderFactory = null;

        public RefundOrderService(Microsoft.Extensions.DependencyInjection.IServiceCollection _services)
        {
            _repository = ObjectFactory.GetInstance<IRefundOrderRepository>(_services);
            _orderRepository = ObjectFactory.GetInstance<IPaymentOrderRepository>(_services);
            _CombineRepository = ObjectFactory.GetInstance<ICombineOrderRepository>(_services);
            //_providerFactory = ObjectFactory.GetInstance<IPaymentProviderFactory>(_services);
            _manualRefundOrderRepository = ObjectFactory.GetInstance<IManualRefundOrderRepository>(_services);
            _process = ObjectFactory.GetInstance<IMcPayProcess>(_services);
            _orderLogService = ObjectFactory.GetInstance<IOrderLogService>(_services);
            _mallService = ObjectFactory.GetInstance<IMallService>(_services);
            _accountService = ObjectFactory.GetInstance<IAppAccountService>(_services);
            _cacheService = ObjectFactory.GetInstance<ICacheService>(_services);
            //new RedisLock(ConfigContainer.PayCenter_Redis,ConfigContainer.PayCenter_Redis_DB);
            _orderExtendRepository = ObjectFactory.GetInstance<IPayOrderExtendRepository>(_services);
            _refundOrderExtendRepository = ObjectFactory.GetInstance<IRefundOrderExtendRepository>(_services);
            payChannelRepository = ObjectFactory.GetInstance<IPayChannelRepository>(_services);
            paymentProviderFactory = ObjectFactory.GetInstance<PaymentProviderFactory>(_services);
        }
        #region 对外接口
        /// <summary>
        /// 创建退款单
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<RefundResponse> RefundCreate(RefundRequest request)
        {
            //如果未竞争到锁，跳出本次任务
            string distributedLockKey = $"pay_refundcreate_{request.RefundNo}";
            TimeSpan distributedLockTime = new TimeSpan(0, 0, 10);
            using (var lockResult = _cacheService.DistributedLock(distributedLockKey, distributedLockTime))
            {
                //如果未竞争到锁，跳出本次任务
                if (!lockResult.GetLockResult())
                {
                    throw new McPayException(ResponseCode.Fail);
                }
                //var id=request.RefundNo+ "_" + request.AppId;
                var order = await _orderRepository.GetByOrderNo(request.OrderNo) ??
                            await _orderRepository.GetAsync(request.OrderNo);
                // 兼容通联分账：如果查到是通联分账的通联主单，则改查非通联主单
                if (order != null && order.SharingChannel == PayChannel.AllInSharing && order.MainOrderFlag == 1)
                {
                    order = await _orderRepository.GetByOrderNo(request.OrderNo, 0) ??
                            await _orderRepository.GetAsync(request.OrderNo);
                }

                if (order == null)
                    throw new McPayException(ResponseCode.PayOrderNotFound);
                //如果已有退款单号
                var refundOrder = await _repository.GetByRefundNo(request.RefundNo, order.MallId, order.Id) ??
                                  await _repository.GetAsync(request.RefundNo);
                if (refundOrder != null)
                {
                    return await FromRefundOrder(refundOrder);
                }
                //if (order.PayTarget != request.AppId)
                //    throw new McPayException(ResponseCode.OrderAppIdCompareFailed);
                if (order.PayState != PayState.Success)
                    throw new McPayException(ResponseCode.PayOrderStateError);
                if (order.RefundableAmonut < request.Amount)
                    throw new McPayException(ResponseCode.OutOfRefundableAmount);
                if (order.Channel == (int)PayChannel.AliNoSec && order.Amount != request.Amount)
                    throw new McPayException(ResponseCode.NoSecRefundAmountFailed);
                //获取订单扩展表
                var orderExtend = await _orderExtendRepository.GetAsync(order.Id);

                refundOrder = await GeneratRefundOrder(order, request);
                //退款账号AppId赋值
                refundOrder.AppId = !string.IsNullOrEmpty(orderExtend.AppId) ? orderExtend.AppId : "";

                // 通联分账的退款单标记为通联分账渠道
                if (order.SharingChannel == PayChannel.AllInSharing)
                {
                    await FillRefundMainPayOrderId(refundOrder, order.CombineOrderId);
                }

                await ProcessRefundOrder(refundOrder, order);
                //这边代码写的不好，后期优化掉，改到渠道对应的方法中，由对应的方法提供方法
                if (order.Channel == (int)PayChannel.WxPayNew || order.Channel == (int)PayChannel.WxBusinessCirclePay || order.SharingChannel == PayChannel.AllInSharing)
                {
                    //进行订单扩展表的功能
                    RefundOrderExtend refundOrderExtend = new RefundOrderExtend()
                    {
                        AppId = orderExtend.AppId,
                        MallId = order.MallId,
                        RefundAmount = refundOrder.RefundAmount,
                        RefundOrderId = refundOrder.Id,
                        RefundOrderNo = refundOrder.RefundNo,
                        RefundSharingData = new List<RefundSharing>(),
                        MchId = orderExtend.SharingExtend.MchNo
                    };
                    await _refundOrderExtendRepository.InsertAsync(refundOrderExtend);
                }

                //添加订单退款创建日志
                await _orderLogService.AddRefundCreateLog(order.Id, refundOrder.RefundNo, DateTime.Now, refundOrder.Channel, refundOrder.RefundDes, refundOrder.RefundType);
                if (order.SharingChannel == PayChannel.AllInSharing)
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
        /// 查询退款单 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<RefundResponse> RefundQuery(OrderQueryRequest request)
        {
            var refundOrder = await _repository.GetAsync(request.OrderNo) ??
                              await _repository.GetByRefundNo(request.OrderNo, request.MallId);
            if (refundOrder == null)
                throw new McPayException(ResponseCode.RefundOrderNotFound);
            if (refundOrder.State == RefundState.Refunding)
            {
                IPayProvider provider = await paymentProviderFactory.GetPayProvider(refundOrder.Channel);
                await provider.RefundQuery(refundOrder);
            }
            return await FromRefundOrder(refundOrder);
        }
        /// <summary>
        /// 查询退款单日志
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<RefundLogResponse> GetRefundLog(OrderLogRequest request)
        {
            var refundOrder = await _repository.GetAsync(request.OrderId) ??
                              await _repository.GetByRefundNo(request.OrderId, request.MallId);
            if (refundOrder == null)
                throw new McPayException(ResponseCode.RefundOrderNotFound);
            //#if DEBUG
            //#else
            //            if (refundOrder.ApplyUser != request.UserId)
            //                throw new McPayException(ResponseCode.NotRefundUser);
            //#endif



            var response = new RefundLogResponse
            {
                RefundId = refundOrder.Id,
                Amount = refundOrder.RefundAmount,
                Channel = (await payChannelRepository.GetByEnum(refundOrder.Channel)).DetailName,
                RefundReson = refundOrder.RefundDes,
                UserId = refundOrder.ApplyUser,
                Logs = new List<OrderLogResponse>(),
            };
            response.MallTel = await _mallService.GetMallTelById(refundOrder.MallId);
            var logs = await _orderLogService.GetRefundLogsByNo(refundOrder.RefundNo);
            logs.ForEach(l =>
            {
                var log = new OrderLogResponse
                {
                    EventTime = l.OrderTime,
                    Remark = l.Remark,
                };
                if (l.OrderEvent == OrderEvent.RefundManual)
                    log.Remark += response.MallTel;
                response.Logs.Add(log);
            });

            return response;
        }



        //private async Task<RefundResponse> CreateAliRefund(PaymentOrder order, RefundRequest request)
        //{
        //    var account = await _payAccountService.GetAliRefundAccount(order.MallId, order.PayTarget,order.PayAccountVersion);
        //    var refundOrder = GeneratRefundOrder(order, request, account?.AppId, account?.SellerId);
        //    await ProcessRefundOrder(refundOrder, order);
        //    if (account == null)
        //    {
        //        //退款失败
        //        await _payProcess.RefundFailed(refundOrder, "9999", "未找到退款账户");
        //    }
        //    return await FromRefundOrder(refundOrder);
        //}
        //private async Task<RefundResponse> CreateWxRefund(PaymentOrder order, RefundRequest request)
        //{
        //    var account = await _payAccountService.GetWxPayAccount(order.MallId, order.PayTarget, order.Channel,order.PayAccountVersion);
        //    var refundOrder = GeneratRefundOrder(order, request, account?.AppId, account?.MchId);
        //    await ProcessRefundOrder(refundOrder, order);
        //    if (account == null)
        //    {
        //        //退款失败
        //        await _payProcess.RefundFailed(refundOrder, "9999", "未找到退款账户");
        //    }
        //    return await FromRefundOrder(refundOrder);
        //}

        private async Task ProcessRefundOrder(RefundOrder refundOrder, PaymentOrder order)
        {
            using (var conn = new PayCenterConnection())
            {
                var tran = conn.BeginTransaction();
                order.RefundableAmonut -= refundOrder.RefundAmount;
                if (await conn.UpdateAsync(order, tran))
                {
                    await conn.InsertAsync(refundOrder, tran);
                    tran.Commit();
                }
                else
                {
                    tran.Rollback();
                    throw new McPayException(ResponseCode.RefundOrderCreateFailed);
                }
            }
        }


        private async Task<RefundOrder> GeneratRefundOrder(PaymentOrder order, RefundRequest request)
        {
            var appName = await _accountService.GetIdPre(order.PayTarget);
            return new RefundOrder
            {
                Id = StringUtils.GenerateId(PayCenterConst.RefundOrderPre, appName, _cacheService.IncByKey(PayCenterConst.RefundOrderIncKey)),
                RefundNo = request.RefundNo,//+"_"+request.AppId,
                //AppId = appid,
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

        #endregion 对外接口

        #region 

        /// <summary>
        /// 待手动退款订单数量查询，提供给mp后台
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayResponse<ManualRefundOrderResponse>> GetManualRefundOrder(ManualRefundOrderRequest request)
        {
            PayResponse<ManualRefundOrderResponse> result = new PayResponse<ManualRefundOrderResponse>()
            {
                Code = 1,
                Data = new ManualRefundOrderResponse()
                {
                    ManualRefundOrderCount = 0,
                    RedirectUrl = string.Empty
                }
            };
            if (request.MallId < 1)
            {
                result.Code = (int)Code.ParameterError;
                result.Message = Code.ParameterError.ToString();
                return result;
            }
            ManualRefundOrder search = new ManualRefundOrder() { MallID = request.MallId, State = ManualRefundState.Processing };
            long count = await _manualRefundOrderRepository.CountAsync(search);
            result.Data.ManualRefundOrderCount = count;
            return result;
        }
        #endregion

    }
}
