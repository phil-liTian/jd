using Mc.PayCenter.BaseRepository.EntityFramework;
using Mc.PayCenter.Data;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.TaskModel;
using Mc.PayCenter.Enum;
using Mc.PayCenter.IService;
using Mc.PayCenter.Protocol;
using Mc.PayCenter.Protocol.Responses;
using Mc.PayCenter.SDK.McNotify;
using Mc.PayCenter.Util;
using Mc.PayCenter.Util.MQ;
using Raven.Rpc.HttpProtocol;
using System.Collections.Concurrent;
using System.Threading.Tasks;

namespace Mc.PayCenter.PaymentProvider
{
    /// <summary>
    /// 猫酷支付处理
    /// </summary>
    [DependencyIoc(typeof(IMcPayProcess))]
    public class McPayProcess : IMcPayProcess
    {
        protected readonly ICombineOrderRepository _combineOrderRepository;
        protected readonly IPaymentOrderRepository _payorOrderRepository;
        protected readonly IAppNotifyTaskRepository _notifyRepository;
        protected readonly IUserPayMessageTaskRepository _payMessageTaskRepository;
        protected readonly IUserRefundMessageTaskRepository _refundMessageTaskRepository;
        protected readonly IAppRefundNotifyTaskRepository _refundNotifyRepository;
        protected readonly IAppAccountRepository _appAccountRepository;
        protected readonly IOrderQueryTaskRepository _queryTaskRepository;
        protected readonly IManualRefundTaskRepository _maunalRefundTaskRepository;
        protected readonly IRefundOrderRepository _refundOrderRepository;
        protected readonly IUserRepository _userRepository;
        protected readonly IMallService _mallService;
        protected readonly IRefundTaskRepository _refundTaskRepository;
        protected readonly IRefundQueryTaskRepository _refundQueryTaskRepository;
        protected readonly IOrderLogService _orderLogService;
        protected readonly IPayOrderExtendRepository _orderExtendRepository;
        protected readonly IRefundOrderExtendRepository refundOrderExtendRepository;
        protected readonly ICacheService _cacheService;
        protected readonly IPayCompletedHandleTaskRepository _payCompletedHandleTaskRep;

        protected readonly ISharingReturnSplitTaskRepository _sharingReturnSplitTaskRep;
        protected readonly IPayChannelRepository payChannelRepository;

        protected readonly ISubsidyCombineOrderTaskRepository _subsidyCombineOrderTaskRepository;
        protected readonly ISharingCombineOrderTaskRepository _sharingCombineOrderTaskRepository;
        protected readonly IAutoFinishSharingCombineOrderTaskRepository _autoFinishSharingCombineOrderTaskRepository;

        protected readonly ISubsidyOrderRepository subsidyOrderRepository;
        protected readonly ISharingProfitOrderRepository sharingProfitOrderRepository;
        protected readonly ISharingProfitReturnTaskRepository _sharingProfitReturnTaskRep;
        protected readonly ISharingProfitReturnOrderRepository _sharingProfitReturnOrderRepository;

        protected readonly Log _log;
        public McPayProcess(Microsoft.Extensions.DependencyInjection.IServiceCollection _services)
        {
            _combineOrderRepository = ObjectFactory.GetInstance<ICombineOrderRepository>(_services);
            _payorOrderRepository = ObjectFactory.GetInstance<IPaymentOrderRepository>(_services);
            _notifyRepository = ObjectFactory.GetInstance<IAppNotifyTaskRepository>(_services);
            _payMessageTaskRepository = ObjectFactory.GetInstance<IUserPayMessageTaskRepository>(_services);
            _refundMessageTaskRepository = ObjectFactory.GetInstance<IUserRefundMessageTaskRepository>(_services);
            _refundNotifyRepository = ObjectFactory.GetInstance<IAppRefundNotifyTaskRepository>(_services);
            _appAccountRepository = ObjectFactory.GetInstance<IAppAccountRepository>(_services);
            _queryTaskRepository = ObjectFactory.GetInstance<IOrderQueryTaskRepository>(_services);
            _maunalRefundTaskRepository = ObjectFactory.GetInstance<IManualRefundTaskRepository>(_services);
            _refundOrderRepository = ObjectFactory.GetInstance<IRefundOrderRepository>(_services);
            _mallService = ObjectFactory.GetInstance<IMallService>(_services);
            _userRepository = ObjectFactory.GetInstance<IUserRepository>(_services);
            _refundQueryTaskRepository = ObjectFactory.GetInstance<IRefundQueryTaskRepository>(_services);
            _refundTaskRepository = ObjectFactory.GetInstance<IRefundTaskRepository>(_services);
            _orderLogService = ObjectFactory.GetInstance<IOrderLogService>(_services);
            _orderExtendRepository = ObjectFactory.GetInstance<IPayOrderExtendRepository>(_services);
            _cacheService = ObjectFactory.GetInstance<ICacheService>(_services);
            refundOrderExtendRepository = ObjectFactory.GetInstance<IRefundOrderExtendRepository>(_services);
            //RocketDefaultClient.InitTranProducer<PaySuccessTask>(MqConfig.TranProducer,PaySuccessChecker,PaySuccessExecutor);
            _log = new Log(nameof(McPayProcess));
            _payCompletedHandleTaskRep = ObjectFactory.GetInstance<IPayCompletedHandleTaskRepository>(_services);

            _sharingReturnSplitTaskRep = ObjectFactory.GetInstance<ISharingReturnSplitTaskRepository>(_services);
            payChannelRepository = ObjectFactory.GetInstance<IPayChannelRepository>(_services);

            _subsidyCombineOrderTaskRepository = ObjectFactory.GetInstance<ISubsidyCombineOrderTaskRepository>(_services);
            _sharingCombineOrderTaskRepository = ObjectFactory.GetInstance<ISharingCombineOrderTaskRepository>(_services);
            _autoFinishSharingCombineOrderTaskRepository = ObjectFactory.GetInstance<IAutoFinishSharingCombineOrderTaskRepository>(_services);
            subsidyOrderRepository = ObjectFactory.GetInstance<ISubsidyOrderRepository>(_services);
            sharingProfitOrderRepository = ObjectFactory.GetInstance<ISharingProfitOrderRepository>(_services);
            _sharingProfitReturnTaskRep = ObjectFactory.GetInstance<ISharingProfitReturnTaskRepository>(_services);
            _sharingProfitReturnOrderRepository = ObjectFactory.GetInstance<ISharingProfitReturnOrderRepository>(_services);
        }

        /// <summary>
        /// 支付完成处理
        /// </summary>
        /// <param name="order"></param>
        /// <param name="notify"></param>
        /// <param name="needNotify"></param>
        /// <returns></returns>
        public async Task<bool> PayCompleted(PaymentOrder order, PaymentNotify notify, bool needNotify = true)
        {
            //如果事务开启时支付状态已经是成功，则直接返回
            if (order.PayState == PayState.Success)
                return true;
            //将通知的相关信息写入支付单
            order.TransactionId = notify.TransactionId;
            order.PayState = PayState.Success;
            order.UpdateTime = DateTime.Now;
            order.PaymentTime = notify.TimeEnd;
            order.SellerId = notify.SellerId;
            order.RefundableAmonut += order.Amount;
            order.PayAccountVersion = notify.AccountVersion;
            order.Channel = notify.Channel;
            order.Buyer = !string.IsNullOrEmpty(notify.BuyerUid) ? notify.BuyerUid : notify.Buyer;
            //根据支付单和通知，创建交易流水
            var tradeFlow = GenerateTradeFlow(order, notify);
            //取出应用账号信息,事务开启前先查一次mongodb，避免事务提交成功，但连接mongodb失败
            //导致无法正常通知应用系统。  2018-1-22 by minghao
            var appAccount = await _appAccountRepository.GetAsync(order.PayTarget);

            //开启事务，保证支付单状态更改及支付流水写入的一致性
            using (var conn = new PayCenterConnection())
            {
                var tran = conn.BeginTransaction();
                if (await conn.UpdateAsync(order, tran))
                {
                    await conn.InsertAsync(tradeFlow, tran);
                    tran.Commit();
                }
                else
                {
                    tran.Rollback();
                    //这边增加日志，当异常的时候，显示具体原因，一般来看都是订单变成了已支付，当前的version已经变化了，所以这边会失败
                    //先输出日志，后续我们考虑不throw异常
                    _log.Info(Newtonsoft.Json.JsonConvert.SerializeObject(order));
                    throw new Exception("更新支付单失败");
                }
            }

            //更新订单扩展表的appid字段，用作特殊渠道的退款中
            if (!string.IsNullOrEmpty(notify.AppId))
            {
                await _orderExtendRepository.FillInAppId(order.Id, notify.AppId);
            }

            if (!string.IsNullOrEmpty(notify.FlowId))
            {
                await _orderExtendRepository.FillInFlowId(order.Id, notify.FlowId);
            }

            try
            {
                if (notify.UsedFavourStatus > 0)
                {
                    await _orderExtendRepository.UpdateGoodsTagUsedStatus(order.Id, (UsedFavourStatus)notify.UsedFavourStatus);
                }
            }
            catch { }

            var orderNo = order.OrderNo;
            // 通联分账模式下，更新订单和合单状态，以及创建分账相关任务
            if (order.SharingChannel == PayChannel.AllInSharing)
            {
                // 移除通联特殊后缀，用于支付完成之后的通知及后续任务处理
                if (order.OrderNo.EndsWith($"-{PayChannel.AllInSharing}"))
                {
                    orderNo = orderNo.Replace($"-{PayChannel.AllInSharing}", "");
                }
                await UpdateOrderStateAndBuildSharingTask(order, notify.AppId, notify.FlowId, notify.UsedFavourStatus);
            }

            //需要通知
            if (needNotify)
            {
                var orderExt = await _orderExtendRepository.GetAsync(order.Id);
                //创建支付成功通知应用系统任务
                var task = CreatePayNotifyTask(order, appAccount.PayNotifyHost, appAccount.PayNotifyUri, notify.BuyerUid ?? notify.Buyer, notify.AppId, orderNo);
                //为了兼容微信代扣
                if (!string.IsNullOrEmpty(orderExt?.ReferOrderId))
                    task.OrderNo = orderExt.ReferOrderId;
                //如果是免密支付，则延迟通知
                //即时通知一次，以保证时效，如果本次失败，后续任务会递增时间间隔通知三次
                bool delay = false;
                if (notify.Channel == (int)PayChannel.AliNoSec || notify.Channel == (int)PayChannel.JdNoSecPay || notify.Channel == (int)PayChannel.CmbNoSecPay)
                {
                    delay = orderExt?.DelayNotify == true;
                }
                if (delay)
                {
                    task.NextNotifyTime = DateTime.Now.AddSeconds(5);
                    await _notifyRepository.InsertOrUpdateAsync(task);
                }
                else
                {
                    //这里一定要先开线程去通知，再去存，避免db错误，导致通知无法正常完成
                    Task.Factory.StartNew(async () => { await PayNotifyApp(task); });
                    await _notifyRepository.InsertOrUpdateAsync(task);
                }
            }
            //完成支付状态修改后，删除订单查询任务2018-4-17 不再主动删除订单查询任务，由后台任务删除，并写入历史记录
            //await RemoveQueryTask(order.Id);
            //添加订单支付日志
            await _orderLogService.AddPaymentLog(order.Id, order.PaymentTime, order.Channel);
            var orderUrl = "";
            if (!string.IsNullOrEmpty(appAccount.OrderDetailUrl))
                orderUrl = appAccount.OrderDetailUrl.Replace("{mid}", order.MallId.ToString())
                    .Replace("{oid}", orderNo);

            //插入支付完成处理Task
            await _payCompletedHandleTaskRep.InsertAsync(new PayCompletedHandleTask
            {
                OrderId = order.Id,
                MallId = order.MallId,
                UserId = order.UserId,
                AppType = appAccount.Name,
                Amount = order.Amount,
                Channel = order.Channel,
                PaymentContent = order.OrderDes,
                PaymentTime = order.PaymentTime,
                RetryCount = 0,
                NextExeTime = DateTime.Now.AddSeconds(2),
                CreateTime = DateTime.Now,
                OrderUrl = orderUrl,
                BankInfo = notify.BankInfo,
                PayBankType = notify.PayBankType,
                AppId = order.PayTarget,
                OrderNo = orderNo
            });
            return true;
        }

        /// <summary>
        /// 支付完成后，在通联分账模式下，更新订单和合单状态，以及创建分账相关任务
        /// </summary>
        private async Task UpdateOrderStateAndBuildSharingTask(PaymentOrder mainOrder, string appId, string flowId, int usedFavourStatus)
        {
            // 更新订单扩展信息
            var orderExtends = await _orderExtendRepository.GetOrderExtendByCombineOrderId(mainOrder.CombineOrderId);
            var mainOrderExtend = orderExtends.FirstOrDefault(t => t.ID == mainOrder.Id);
            foreach (var orderExtend in orderExtends.Where(t => t.ID != mainOrder.Id))
            {
                if (!string.IsNullOrEmpty(appId))
                {
                    await _orderExtendRepository.FillInAppId(orderExtend.ID, appId);
                }
                // 通联主支付订单扩展信息的交易流水在GetPayParams时已赋值，支付回调没有回传此项，则用主订单扩展中的信息
                var newFlowId = !string.IsNullOrEmpty(flowId) ? flowId : mainOrderExtend.FlowId;
                if (!string.IsNullOrEmpty(newFlowId))
                {
                    await _orderExtendRepository.FillInFlowId(orderExtend.ID, newFlowId);
                }

                try
                {
                    if (usedFavourStatus > 0)
                    {
                        await _orderExtendRepository.UpdateGoodsTagUsedStatus(orderExtend.ID, (UsedFavourStatus)usedFavourStatus);
                    }
                }
                catch { }
            }

            // 更新订单信息
            var combineOrder = await _combineOrderRepository.GetByOrderNo(mainOrder.CombineOrderId);
            foreach (var subOrder in combineOrder.PaymentOrderList.Where(t => t.MainOrderFlag == 0 && t.Id != mainOrder.Id))
            {
                subOrder.TransactionId = mainOrder.TransactionId;
                subOrder.PayState = mainOrder.PayState;
                subOrder.UpdateTime = mainOrder.UpdateTime;
                subOrder.PaymentTime = mainOrder.PaymentTime;
                subOrder.SellerId = mainOrder.SellerId;
                subOrder.RefundableAmonut = subOrder.Amount;
                subOrder.PayAccountVersion = mainOrder.PayAccountVersion;
                subOrder.Channel = mainOrder.Channel;
                subOrder.Buyer = mainOrder.Buyer;
                await _payorOrderRepository.UpdateAsync(subOrder);
            }
            // 更新合单
            combineOrder.PayState = PayState.Success;
            await _combineOrderRepository.UpdateAsync(combineOrder);

            _log.Info("before InsertOrUpdate SubsidyCombineOrderTask");
            //创建补差任务,这边使用插入或者更新，如果外面有分布式锁，这边就没有问题
            await _subsidyCombineOrderTaskRepository.InsertOrUpdateAsync(new SubsidyCombineOrderTask()
            {
                ID = combineOrder.Id,
                Channel = (int)combineOrder.SharingChannel,
                MallId = combineOrder.MallId,
                IsCombineOrder = true
            });

            _log.Info("before insert SharingCombineOrderTask");
            //创建系统自动分账拆分业务
            await _sharingCombineOrderTaskRepository.InsertAsync(new SharingCombineOrderTask()
            {
                ID = combineOrder.Id,
                Channel = (int)combineOrder.SharingChannel,
                MallId = combineOrder.MallId,
                NextExeTime = DateTime.Now.AddSeconds(5)
            });

            await _autoFinishSharingCombineOrderTaskRepository.InsertAsync(new AutoFinishSharingCombineOrderTask()
            {
                ID = combineOrder.Id,
                SharingChannel = combineOrder.SharingChannel,
                MallId = combineOrder.MallId,
                NextExeTime = DateTime.Now.AddSeconds(10)
            });
        }

        /// <summary>
        /// 验证查询任务
        /// </summary>
        /// <param name="task"></param>
        /// <param name="order"></param>
        /// <returns></returns>
        public async Task<bool> ValidateQueryTask(OrderQueryTask task, PaymentOrder order)
        {
            //超出最大重试次数，支付单为空或支付单状态为成功或已关闭时，删除本次任务，并返回false task.RetryCount > GlobalConfigContainerUtil.MaxNotifyCount ||
            if (order == null || order.PayState == PayState.Success || order.PayState == PayState.Closed)
            {
                await _queryTaskRepository.RemoveTaskByOrderNo(task.OrderId);
                return false;
            }
            return true;
        }
        /// <summary>
        /// 增长订单查询任务次数
        /// </summary>
        /// <param name="task"></param>
        /// <returns></returns>
        public async Task IncreQueryTaskCount(OrderQueryTask task)
        {
            task.NextExeTime = DateTime.Now.AddSeconds(task.Interval);
            task.Interval *= 2;
            task.RetryCount++;
            await _queryTaskRepository.InsertOrUpdateAsync(task);
        }
        /// <summary>
        /// 创建退款任务
        /// </summary>
        /// <param name="refundNo"></param>
        /// <returns></returns>
        public async Task CreateRefundTask(string refundNo)
        {
            var task = new RefundTask
            {
                ID = refundNo,
                Interval = 15,
                NextExeTime = DateTime.Now.AddSeconds(15),
                RetryCount = 0,
            };
            await _refundTaskRepository.InsertAsync(task);
            //RocketDefaultClient.Enqueue(task, MqConfig.PushTopic, MqConfig.RefundTags);
        }

        /// <summary>
        /// 退款完成处理
        /// </summary>
        /// <param name="order"></param>
        /// <param name="notify"></param>
        /// <returns></returns>
        public async Task<bool> RefundCompleted(RefundOrder order, RefundNotify notify)
        {
            if (order.State == RefundState.Refunded)
                return true;
            //修改退款单状态，并写入通知信息
            order.State = RefundState.Refunded;
            order.UpdateTime = DateTime.Now;
            order.RefundTransactionId = notify.RefundNo;
            //创建退款流水
            var refundFlow = GenerateRefundFlow(order, notify);
            //开启事务
            using (var conn = new PayCenterConnection())
            {
                var tran = conn.BeginTransaction();
                await conn.InsertAsync(refundFlow, tran);
                if (await conn.UpdateAsync(order, tran))
                    tran.Commit();
                else
                {
                    tran.Rollback();
                    throw new Exception("更新退款单失败");
                }
            }
            //删除退款查询任务
            await _refundQueryTaskRepository.Remove(order.Id);
            //添加退款成功日志
            await _orderLogService.AddRefundSucessLog(order.PayOrderId, order.RefundNo, order.Channel, order.UpdateTime, order.RefundType);
            var account = await _appAccountRepository.GetAsync(order.PayTarget);
            //20170330改为只通知申请的退款单，异常支付自动退款的结果不再通知
            if (order.RefundType == RefundType.Reply)
            {
                var task = await CreateRefundNotifyTask(order, true, account.RefundNotifyHost, account.RefundNotifyUri);
                await RefundNotifyApp(task);

                if (order.SharingChannel == PayChannel.AllInSharing)
                {
                    await _sharingProfitReturnTaskRep.InsertAsync(GeneratShareProfitReturnTask(order));
                }
            }
            var payOrder = (await _payorOrderRepository.GetOrdersByNo(new List<string> { order.PayOrderId })).FirstOrDefault();
            var channelInfo = await payChannelRepository.GetByEnum(order.Channel);
            await _refundMessageTaskRepository.InsertAsync(new UserRefundMessageTaskModel
            {
                RefundNo = order.RefundNo,
                MallId = order.MallId,
                UserId = order.ApplyUser,
                AppType = await _appAccountRepository.GetAppAccountName(order.PayTarget),
                Channel = channelInfo.DetailName,
                RefundReason = order.RefundDes,
                RetryCount = 0,
                Amount = order.RefundAmount,
                RefundApplyTime = order.CreateTime,
                RefundContent = payOrder?.OrderDes,
                RefundTime = refundFlow.RefundTime,
                State = NotifyState.Watting,
                Interval = GlobalConfigContainerUtil.NotifyInterval,
                NextRemindTime = DateTime.Now,
                CreateTime = DateTime.Now
            });

            return true;
        }

        /// <summary>
        /// 生成分账回退任务
        /// </summary>
        /// <param name="refundOrder"></param>
        /// <returns></returns>
        private SharingProfitReturnTask GeneratShareProfitReturnTask(RefundOrder order)
        {
            return new SharingProfitReturnTask()
            {
                MallId = order.MallId,
                NextExeTime = DateTime.Now.AddSeconds(15),
                Channel = order.Channel,
                SharingChannel = order.SharingChannel,
                Interval = 15,
                RetryCount = 0,
                ID = order.Id
            };
        }

        /// <summary>
        /// 支付单关闭处理
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        public async Task<bool> PayOrderClosed(PaymentOrder order)
        {
            if (order.PayState == PayState.Closed)
                return true;
            if (order.ExpireTime >= DateTime.Now)
                return true;
            order.PayState = PayState.Closed;
            order.UpdateTime = DateTime.Now;
            await _payorOrderRepository.UpdateAsync(order);
            await RemoveQueryTask(order.Id);
            return true;
        }

        /// <summary>
        /// 退款失败处理
        /// </summary>
        /// <param name="order"></param>
        /// <param name="code">错误代码</param>
        /// <param name="msg">错误内容</param>
        /// <returns></returns>
        public async Task<bool> RefundFailed(RefundOrder order, string code, string msg)
        {
            if (order.State != RefundState.Refunding && order.State != RefundState.PreRefund)
            {
                return true;
            }

            //add by jiangzhiwei 20200806
            //退款的时候根据配置来判断是否进入自动退款单
            var account = await _appAccountRepository.GetAsync(order.PayTarget);
            order.ErrCode = code;
            order.ErrMsg = msg;
            order.UpdateTime = DateTime.Now;
            ManualRefundOrder manualRefundOrder = null;
            if (account.PayCenterRoolbackFund && order.RefundType == RefundType.Reply)//如果回滚，就标记退款失败,并且是申请退款
            {
                order.State = RefundState.RefundFailed;
                using (var conn = new PayCenterConnection())
                {
                    var tran = conn.BeginTransaction();
                    await conn.UpdateAsync(order, tran);
                    //要进行两步操作，一步进行支付单可回退金额增加，一步进行补差订单可回退补差金额增加
                    string rollbackCanfundAmountSql = "update paymentorder set RefundableAmonut = RefundableAmonut+" + order.RefundAmount + " where Id='" + order.PayOrderId + "'";
                    _log.Info("退款执行脚本:{0}", rollbackCanfundAmountSql);
                    var rollResult = await conn.ExcuteAsync(rollbackCanfundAmountSql, tran);
                    _log.Info("退款执行脚本结果:{0}", rollResult);
                    tran.Commit();
                }
                //回滚补差金额
                var refundOrderExtend = await refundOrderExtendRepository.GetRefundOrderExtend(order.Id, order.MallId);
                if (refundOrderExtend != null && refundOrderExtend.SubsidyReturnData != null && refundOrderExtend.SubsidyReturnData.SubsidyReturnAmount > 0)
                {
                    await _orderExtendRepository.RollbackSubsidyAmount(order.PayOrderId, refundOrderExtend.SubsidyReturnData.SubsidyReturnAmount);
                }
                if (order.SharingChannel == PayChannel.AllInSharing)
                {
                    //解锁分账表
                    await sharingProfitOrderRepository.LockSharingOrder(order.PayOrderId, false);
                }
            }
            else
            {
                order.State = RefundState.Manual;
                manualRefundOrder = await GeneratorManualRefundOrder(order);
                using (var conn = new PayCenterConnection())
                {
                    var tran = conn.BeginTransaction();
                    await conn.InsertAsync(manualRefundOrder, tran);
                    await conn.UpdateAsync(order, tran);
                    tran.Commit();
                }
                //添加手动退款创建日志
                await _orderLogService.AddManualCreateLog(order.PayOrderId, order.RefundNo, DateTime.Now, order.Channel, order.RefundType, msg);
                // 添加手动退款任务,通知配置的联系人
                await _maunalRefundTaskRepository.InsertAsync(await GeneratorManualRefundTask(manualRefundOrder));
            }

            //删除退款任务及退款查询任务
            await _refundTaskRepository.Remove(order.Id);
            await _refundQueryTaskRepository.Remove(order.Id);

            //如果开启了异常支付通知,并且是申请退款
            if (account.NotifyExceptionPay && order.RefundType == RefundType.Reply)
            {
                //通知应用系统 转入手动退款
                await CreateRefundNotifyTask(order, false, account.RefundNotifyHost, account.RefundNotifyUri, manualRefundOrder);
            }
            return true;
        }

        public async Task<bool> RefundFailed(RefundOrder order, ResponseCode code)
        {
            return await RefundFailed(order, ((int)code).ToString(), code.Description());
        }

        public async Task<RefundOrder> GeneratRefundOrder(PaymentOrder order, RefundRequest request, RefundType refundType, string appid,
            string mchid, int accountVersion, PaymentNotify notify, int code = 0)
        {
            var appName = await _appAccountRepository.GetAccountIdPre(order.PayTarget);
            var id = StringUtils.GenerateId(PayCenterConst.RefundOrderPre, appName, _cacheService.IncByKey(PayCenterConst.RefundOrderIncKey));
            return new RefundOrder
            {
                Id = id,
                ApplyUser = order.UserId,
                Channel = notify.Channel,
                CreateTime = DateTime.Now,
                MallId = order.MallId,
                OperatorId = request.OperatorUserId,
                OperatorName = request.OperatorName,
                OrderAmount = order.Amount,
                PayOrderId = order.Id,
                ProjectId = order.ProjectId,
                RefundAmount = request.Amount,
                RefundDes = request.RefundDes,
                RefundTransactionId = "",
                RefundType = refundType,
                State = RefundState.PreRefund,
                TransactionId = notify.TransactionId,
                UpdateTime = DateTime.Now,
                AppId = appid,
                ErrCode = "",
                ErrMsg = "",
                MchId = mchid,
                PayTarget = order.PayTarget,
                AccountVersion = accountVersion,
                Buyer = notify.Buyer,
                ExceptionCode = code,
                RefundNo = id,
                AccountId = order.AccountId,
                OrderNo = order.OrderNo,
            };
        }

        public async Task<RefundOrder> AutoRefundOrder(PaymentOrder order, ResponseCode responseCode, string appid, string mchid, int accountVersion, PaymentNotify notify)
        {
            //验证是否已存在相同渠道自动退款单
            var origin = await _refundOrderRepository.GetAutoRefundOrder(notify.Channel, order.Id);
            if (origin?.Any() == true)
                return new RefundOrder();
            var request = new RefundRequest
            {
                OperatorUserId = 9999,
                Amount = order.Amount,
                OperatorName = "System",
                OrderNo = order.Id,
                RefundDes = responseCode.Description(),
            };
            notify.SellerId = mchid;
            var refundOrder = await GeneratRefundOrder(order, request, RefundType.Auto, appid, mchid, accountVersion, notify, (int)responseCode);
            var tradeFlow = GenerateTradeFlow(order, notify);
            using (var conn = new PayCenterConnection())
            {
                var tran = conn.BeginTransaction();
                await conn.InsertAsync(tradeFlow, tran);
                await conn.InsertAsync(refundOrder, tran);
                tran.Commit();
            }
            //创建退款任务
            await CreateRefundTask(refundOrder.Id);
            //添加异常支付退款日志
            await
                _orderLogService.AddRefundCreateLog(refundOrder.PayOrderId, refundOrder.RefundNo, DateTime.Now, refundOrder.Channel, refundOrder.RefundDes,
                    refundOrder.RefundType);

            EnqueuePayExpireOrder(notify, refundOrder);

            //20170330 所有异常支付自动退款均不通知应用系统
            //自动退款发起通知
            //var appAccount = await _appAccountRepository.GetAsync(order.PayTarget);
            ////如果开启了异常支付通知
            //if (appAccount.NotifyExceptionPay&&!string.IsNullOrEmpty(appAccount?.ExceptionNotifyHost) &&
            //    !string.IsNullOrEmpty(appAccount.ExceptionNotifyUri))
            //{
            //    //添加异常支付退款通知任务
            //    await
            //        CreateRefundNotifyTask(refundOrder, false, appAccount.ExceptionNotifyHost,
            //            appAccount.ExceptionNotifyUri);
            //}
            return refundOrder;
        }

        /// <summary>
        /// 写入超时订单队列
        /// </summary>
        private void EnqueuePayExpireOrder(PaymentNotify notify, RefundOrder refundOrder)
        {
            try
            {
                string exchange = "pay.payExpireOrder";
                PayExpireOrder payExpireOrder = new PayExpireOrder()
                {
                    PayTarget = refundOrder.PayTarget,
                    SellerId = notify.SellerId,
                    TradeState = notify.TradeState,
                    TimeEnd = notify.TimeEnd,
                    TransactionId = notify.TransactionId,
                    Buyer = notify.Buyer,
                    BuyerUid = notify.BuyerUid,
                    FlowId = notify.FlowId,
                    OutTradeNo = refundOrder.PayOrderId,
                    Channel = refundOrder.Channel,
                    AccountVersion = refundOrder.AccountVersion,
                    AppId = refundOrder.AppId,
                    MallId = refundOrder.MallId,
                    OrderNo = refundOrder.OrderNo
                };
                PayMQClient.Instance.MqClient.Publish(payExpireOrder, refundOrder.PayTarget.ToString(), exchange);
            }
            catch (Exception ex)
            {
                _log.Error(ex, "发布超时订单异常");
            }
        }

        public class PayExpireOrder
        {
            /// <summary>
            /// 卖家账号
            /// </summary>
            public string SellerId { get; set; }
            /// <summary>
            /// 交易状态
            /// </summary>
            public string TradeState { get; set; }
            /// <summary>
            /// 交易完成时间
            /// </summary>
            public DateTime TimeEnd { get; set; }
            /// <summary>
            /// 第三方交易单号
            /// </summary>
            public string TransactionId { get; set; }
            /// <summary>
            /// 购买者ID
            /// </summary>
            public string Buyer { get; set; }

            /// <summary>
            /// 
            /// </summary>
            public string BuyerUid { get; set; }
            /// <summary>
            /// 支付中心交易流水号
            /// </summary>
            public string FlowId;
            /// <summary>
            /// 商家订单号
            /// </summary>
            public string OutTradeNo { get; set; }
            /// <summary>
            /// 支付渠道
            /// </summary>
            public int Channel { get; set; }
            /// <summary>
            /// 支付账号版本号
            /// </summary>
            public int AccountVersion { get; set; }
            /// <summary>
            /// 小程序的appid
            /// </summary>
            public string AppId { get; set; }

            /// <summary>
            /// 应用类型（交易中心）
            /// </summary>
            public int PayTarget { get; set; }

            /// <summary>
            /// 商场ID
            /// </summary>
            public long MallId { get; set; }

            /// <summary>
            /// 业务订单号
            /// </summary>
            public String OrderNo { get; set; }
        }

        public async Task CreateRefundQueryTask(string refundNo)
        {
            var task = new RefundQueryTask
            {
                ID = refundNo,
                Interval = 15,
                NextExeTime = DateTime.Now,
                RetryCount = 0,
            };
            await _refundQueryTaskRepository.InsertAsync(task);
            //RocketDefaultClient.Enqueue(task, MqConfig.PushTopic, MqConfig.RefundQueryTags);
        }
        public async Task<PayNotifyResponse> PayNotifyApp(AppNotifyTaskModel task)
        {
            var response = new PayNotifyResponse
            {
                Code = (int)ResponseCode.Success,
                Message = ResponseCode.Success.Description()
            };

            if (task.State != NotifyState.Watting && task.State != NotifyState.Processing && task.State != NotifyState.OutOfRetryCount)
                return response;
            try
            {
                //var host = task.NotifyHost.Replace("{env}", GetEnv(ConfigContainer.Instance.Enviroment));
                var client = GetClient(task.NotifyHost);
                var notify = new AppPayNotify
                {
                    PayOrderId = task.ID,
                    OrderNo = task.OrderNo,
                    Amount = task.Amount,
                    PayChannel = (int)task.Channel,
                    PaymentTime = task.PaymentTime,
                    TransactionId = task.TransactionId,
                    Buyer = task.Buyer,
                    AppId = task.AppId ?? ""
                };
                var result = await client.PostAsync<AppPayNotify, NotifyResponse>(task.NotifyUrl, notify).ConfigureAwait(false);
                if (result.Code == 1)
                {
                    //通知成功处理
                    task.State = NotifyState.Success;
                    task.ErrMsg = result.Message ?? "";
                }
                else
                {
                    //记录错误日志
                    task.ErrMsg = result.Message ?? "";
                    //超出最大重试次数,并且状态在执行中，设置为3小时以后执行
                    if (task.RetryCount >= GlobalConfigContainerUtil.MaxNotifyCount && task.State == NotifyState.Processing)
                    {
                        task.State = NotifyState.OutOfRetryCount;
                        task.NextNotifyTime = DateTime.Now.AddHours(3);
                        task.Interval = 3600;
                        task.LockedTime = DateTime.Now;
                        await _notifyRepository.InsertOrUpdateAsync(task);
                        response.Code = (int)ResponseCode.PayNotifyAppOutOfRetryCount;
                        response.Message = ResponseCode.PayNotifyAppOutOfRetryCount.Description();
                        return response;
                    }
                    else
                    {
                        //通知失败处理 
                        task.NextNotifyTime = DateTime.Now.AddSeconds(task.Interval);
                        task.Interval *= 2;
                        if (task.Interval > 3600)
                        {
                            task.Interval = 3600;
                            task.NextNotifyTime = DateTime.Now.AddHours(1);
                        }
                        if (task.RetryCount >= 1)
                        {
                            task.State = NotifyState.Processing;
                        }

                        response.Code = (int)ResponseCode.PayNotifyAppFail;
                        response.Message = task.ErrMsg;
                    }
                }
            }
            catch (Exception ex)
            {
                _log.Error("通知失败地址:" + task.NotifyHost + task.NotifyUrl + ",订单号为:" + task.OrderNo);
                //超出最大重试次数,并且状态在执行中，设置为3小时以后执行
                if (task.RetryCount >= GlobalConfigContainerUtil.MaxNotifyCount && task.State == NotifyState.Processing)
                {
                    task.State = NotifyState.OutOfRetryCount;
                    task.NextNotifyTime = DateTime.Now.AddHours(3);
                    task.Interval = 3600;
                    task.LockedTime = DateTime.Now;
                    response.Code = (int)ResponseCode.PayNotifyAppOutOfRetryCount;
                    response.Message = ResponseCode.PayNotifyAppOutOfRetryCount.Description();
                }
                else
                {
                    //通知失败处理 
                    task.NextNotifyTime = DateTime.Now.AddSeconds(task.Interval);
                    if (task.RetryCount >= 1)
                    {
                        task.State = NotifyState.Processing;
                    }
                    task.Interval *= 2;
                    if (task.Interval > 3600)
                    {
                        task.Interval = 3600;
                        task.NextNotifyTime = DateTime.Now.AddHours(1);
                    }
                    response.Code = (int)ResponseCode.PayNotifyAppFail;
                    response.Message = ex.Message;
                }
                _log.Error(ex);
                task.ErrMsg = ex.Message;
            }
            await _notifyRepository.InsertOrUpdateAsync(task);
            return response;
        }
        public async Task<bool> UserPayMessage(UserPayMessageTaskModel task)
        {
            var success = false;
            if (task.State != NotifyState.Watting)
                return true;
            //超出最大重试次数
            if (task.RetryCount > GlobalConfigContainerUtil.MaxNotifyCount)
            {
                task.State = NotifyState.OutOfRetryCount;
                await _payMessageTaskRepository.InsertOrUpdateAsync(task);
                return true;
            }
            try
            {
                //var orderUrl = "";
                //if (!string.IsNullOrEmpty(task.OrderUrl))
                //{
                //    orderUrl = task.OrderUrl.Replace("{mid}", task.MallId.ToString()) + task.OrderNo;
                //}
                var parameters = new Dictionary<string, string>
                {
                    { "paytime", task.PaymentTime.ToString("yyyy-MM-dd HH:mm:ss") },
                    { "channel", task.Channel },
                    { "orderdes", task.PaymentContent },
                    { "appid", task.AppType },
                    { "amount", task.Amount.ToString() },
                    { "payorderid", task.PaymentId },
                    { "orderdetailurl", task.OrderUrl }
                };
                //消息服务已下线，直接视为发送成功
                //var result = TemplateMessageService.Instance.Send(new TemplateMessage
                //{
                //    MallId = (int)task.MallId,
                //    BusinessModuleId = "pay",
                //    BusinessNodeId = "paysuccess",
                //    UserId = task.UserId,
                //    Parameters = parameters
                //});
                var result = new { Success = true };
                if (result.Success)
                {
                    //通知成功处理
                    task.State = NotifyState.Success;
                    success = true;
                    // _log.Info($"支付成功消息发送成功,taskid:{task.ID}");
                }
                else
                {
                    //通知失败处理
                    task.NextRemindTime = DateTime.Now.AddSeconds(task.Interval);
                    task.Interval *= 2;
                    if (task.Interval > 3600)
                    {
                        task.Interval = 3600;
                        task.NextRemindTime = DateTime.Now.AddHours(1);
                    }
                    //_log.Info($"支付成功消息发送失败:{result.Des},taskid:{task.ID}");
                }
            }
            catch (Exception ex)
            {
                //通知失败处理
                task.NextRemindTime = DateTime.Now.AddSeconds(task.Interval);
                task.Interval *= 2;
                if (task.Interval > 3600)
                {
                    task.Interval = 3600;
                    task.NextRemindTime = DateTime.Now.AddHours(1);
                }
                _log.Error(ex);
            }
            task.RetryCount++;
            await _payMessageTaskRepository.InsertOrUpdateAsync(task);
            return success;
        }

        public async Task<bool> UserRefundMessage(UserRefundMessageTaskModel task)
        {
            var success = false;
            if (task.State != NotifyState.Watting)
                return true;
            //超出最大重试次数
            if (task.RetryCount > GlobalConfigContainerUtil.MaxNotifyCount)
            {
                task.State = NotifyState.OutOfRetryCount;
                await _refundMessageTaskRepository.InsertOrUpdateAsync(task);
                return true;
            }
            try
            {
                var parameters = new Dictionary<string, string>
                {
                    { "refundtime", task.RefundTime.ToString("yyyy-MM-dd HH:mm:ss") },
                    { "replytime", task.RefundApplyTime.ToString("yyyy-MM-dd HH:mm:ss") },
                    { "channel", task.Channel },
                    { "amount", task.Amount.ToString() },
                    { "refunddes", task.RefundContent },
                    { "appid", task.AppType },
                    { "refundreason", task.RefundReason },
                    { "refundid", task.RefundNo }
                };
                //消息服务已下线，直接视为发送成功
                //var result = TemplateMessageService.Instance.Send(new TemplateMessage
                //{
                //    MallId = (int)task.MallId,
                //    BusinessModuleId = "pay",
                //    BusinessNodeId = "refunded",
                //    UserId = task.UserId,
                //    Parameters = parameters
                //});
                var result = new { Success = true };

                if (result.Success)
                {
                    //通知成功处理
                    task.State = NotifyState.Success;
                    success = true;
                    //_log.Info($"退款消息发送成功,taskid:{task.ID}");
                }
                else
                {
                    //通知失败处理
                    task.NextRemindTime = DateTime.Now.AddSeconds(task.Interval);
                    task.Interval *= 2;
                    if (task.Interval > 3600)
                    {
                        task.Interval = 3600;
                        task.NextRemindTime = DateTime.Now.AddHours(1);
                    }
                    // _log.Info($"退款消息发送失败:{result.Des},taskid:{task.ID}");
                }
            }
            catch (Exception ex)
            {
                //通知失败处理
                task.NextRemindTime = DateTime.Now.AddSeconds(task.Interval);
                task.Interval *= 2;
                if (task.Interval > 3600)
                {
                    task.Interval = 3600;
                    task.NextRemindTime = DateTime.Now.AddHours(1);
                }
                _log.Error(ex);
            }
            task.RetryCount++; ;
            await _refundMessageTaskRepository.InsertOrUpdateAsync(task);
            return success;
        }

        public async Task<bool> RefundNotifyApp(AppRefundNotifyTaskModel task)
        {
            var success = false;
            if (task.State != NotifyState.Watting)
                return true;
            //超出最大重试次数
            if (task.RetryCount > GlobalConfigContainerUtil.MaxNotifyCount)
            {
                task.State = NotifyState.OutOfRetryCount;
                await _refundNotifyRepository.InsertOrUpdateAsync(task);
                return true;
            }
            try
            {
                var client = GetClient(task.NotifyHost);
                var notify = new AppRefundNotify
                {
                    RefundId = task.RefundId,
                    Success = task.IsSuccess,
                    RefundNo = task.RefundNo,
                    RefundTime = task.RefundTime,
                    TransactionId = task.TransactionId,
                    ErrMsg = task.ErrMsg,
                };
                // 返回ReponseModel
                var result = await client.PostAsync<AppRefundNotify, NotifyResponse>(task.NotifyUrl, notify);
                if (result.Code == 1)
                {
                    //通知成功处理
                    task.State = NotifyState.Success;
                    success = true;
                }
                else
                {
                    //通知失败处理
                    task.NextNotifyTime = DateTime.Now.AddSeconds(task.Interval);
                    task.Interval *= 2;
                    if (task.Interval > 3600)
                    {
                        task.Interval = 3600;
                        task.NextNotifyTime = DateTime.Now.AddHours(1);
                    }
                }
            }
            catch (Exception ex)
            {
                //通知失败处理
                task.NextNotifyTime = DateTime.Now.AddSeconds(task.Interval);
                task.Interval *= 2;
                if (task.Interval > 3600)
                {
                    task.Interval = 3600;
                    task.NextNotifyTime = DateTime.Now.AddHours(1);
                }
                _log.Error(ex);
            }
            task.RetryCount++;
            await _refundNotifyRepository.InsertOrUpdateAsync(task);
            return success;
        }

        protected AppNotifyTaskModel CreatePayNotifyTask(PaymentOrder order, string notifyHost, string notifyUrl, string buyer, string appid, string orderNo)
        {
            var task = new AppNotifyTaskModel
            {
                ID = order.Id,
                OrderNo = orderNo,
                Amount = order.Amount,
                Channel = order.Channel,
                CreateTime = DateTime.Now,
                Interval = GlobalConfigContainerUtil.NotifyInterval,
                NotifyUrl = notifyUrl,
                NextNotifyTime = DateTime.Now.AddSeconds(GlobalConfigContainerUtil.NotifyInterval),
                PaymentTime = order.PaymentTime,
                RetryCount = 0,
                State = NotifyState.Watting,
                TransactionId = order.TransactionId,
                Buyer = buyer,
                AppId = string.IsNullOrEmpty(appid) ? "" : appid,
                MallId = order.MallId,
            };
            task.SetHost(notifyHost, GlobalConfigContainerUtil.Instance().Tracing.Environment);
            return task;
        }

        protected async Task<AppRefundNotifyTaskModel> CreateRefundNotifyTask(RefundOrder order, bool isSuccess, string notifyHost,
            string notifyUrl, ManualRefundOrder manualOrder = null)
        {
            var task = new AppRefundNotifyTaskModel
            {
                ID = Guid.NewGuid().ToString("N"),
                RefundId = order.Id,
                RefundNo = order.RefundNo,
                CreateTime = DateTime.Now,
                Interval = GlobalConfigContainerUtil.NotifyInterval,
                IsSuccess = isSuccess,
                NextNotifyTime = DateTime.Now.AddSeconds(GlobalConfigContainerUtil.NotifyInterval),
                //NotifyHost = notifyHost,
                NotifyUrl = notifyUrl,
                RefundTime = order.UpdateTime,
                RetryCount = 0,
                State = NotifyState.Watting,
                TransactionId = order.TransactionId,
                ErrMsg = order.ErrMsg,
                Channel = order.Channel.ToString(),
            };
            task.SetHost(notifyHost, GlobalConfigContainerUtil.Instance().Tracing.Environment);
            if (manualOrder != null)
            {
                task.TransactionId = manualOrder.TransactionId;
                task.ErrMsg = manualOrder.Remark;
                task.Channel = manualOrder.RefundChannel;
            }
            await _refundNotifyRepository.InsertAsync(task);
            return task;
        }

        /// <summary>
        /// 生成交易流水
        /// </summary>
        /// <param name="order"></param>
        /// <param name="notify"></param>
        /// <returns></returns>
        public TradeFlow GenerateTradeFlow(PaymentOrder order, PaymentNotify notify)
        {
            return new TradeFlow
            {
#if DEBUG
                Id = Guid.NewGuid().ToString("N"),
#else
                Id = $"{notify.TransactionId}_{notify.Channel}",
#endif
                Amount = order.Amount,
                MallId = order.MallId,
                PayChannel = notify.Channel,
                PayOrderId = order.Id,
                PayTarget = order.PayTarget,
                ProjectId = order.ProjectId,
                TradeState = notify.TradeState,
                TradeTime = notify.TimeEnd,
                TransactionId = notify.TransactionId,
                SellerId = notify.SellerId,
                Buyer = !string.IsNullOrEmpty(notify.BuyerUid) ? notify.BuyerUid : notify.Buyer,
                OrderNo = order.OrderNo,
                BankType = notify.PayBankType,
                BankInfo = notify.BankInfo
            };
        }

        protected RefundFlow GenerateRefundFlow(RefundOrder order, RefundNotify notify)
        {
            return new RefundFlow
            {
                Id = order.Id,
                SellerId = order.MchId,
                Buyer = order.Buyer,
                MallId = order.MallId,
                PayChannel = order.Channel,
                PayTarget = order.PayTarget,
                ProjectId = order.ProjectId,
                RefundAmount = order.RefundAmount,
                RefundOrderId = order.Id,
                RefundTime = notify.TimeEnd,
                RefundTradeNo = notify.RefundNo,
                ReplyAmount = order.RefundAmount,
                TradeState = "SUCCESS",
                TransactionId = order.TransactionId,
            };
        }

        private async Task RemoveQueryTask(string orderNo)
        {
            await _queryTaskRepository.RemoveTaskByOrderNo(orderNo);
        }
        /// <summary>
        /// 生成手动退款单
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        protected async Task<ManualRefundOrder> GeneratorManualRefundOrder(RefundOrder order)
        {
            //调用会员接口查询手机号码
            var request = new ClientUser.Service.ContractModel.UserGetRequest()
            {
                MallID = order.MallId,
                UID = order.ApplyUser
            };
            var user = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(request);
            string mobile = string.Empty;
            if (user.Code == 1 && user.Data != null)
            {
                mobile = user.Data.Mobile;
            }
            return new ManualRefundOrder
            {
                Id = order.Id,
                PayTarget = order.PayTarget,
                CreateTime = DateTime.Now,
                MallID = order.MallId,
                OrderNo = order.PayOrderId,
                OrderAmount = order.OrderAmount,
                RefundAmount = order.RefundAmount,
                RefundFailDes = order.ErrMsg,
                RefundReson = order.RefundDes,
                State = ManualRefundState.Processing,
                TransactionId = order.TransactionId,
                ReciveUserId = order.ApplyUser,
                RefundType = order.RefundType,
                Channel = order.Channel,
                SharingChannel = order.SharingChannel,
                ReciveThirdId = order.Buyer,
                SellerId = order.MchId,
                UserPhone = mobile,
            };
        }

        protected async Task<ManualRefundTask> GeneratorManualRefundTask(ManualRefundOrder order)
        {
            // 取商场名称
            var mallName = await _mallService.GetMallNameById(order.MallID);
            return new ManualRefundTask
            {
                ID = order.Id,
                MallId = order.MallID,
                NextNotifyTime = DateTime.Now,
                OrderNo = order.OrderNo,
                RefundAmount = order.RefundAmount,
                State = NotifyState.Watting,
                MallName = mallName

            };
        }
        static ConcurrentDictionary<string, RpcHttpClient> _clients = new ConcurrentDictionary<string, RpcHttpClient>();

        protected RpcHttpClient GetClient(string host)
        {
            RpcHttpClient client;
            if (!_clients.TryGetValue(host, out client))
            {
                client = new RpcHttpClient(host, timeout: 3000);
                _clients[host] = client;
            }
            return client;
        }

        /// <summary>
        /// 创建分账退回拆分任务
        /// </summary>
        /// <param name="refundNo"></param>
        /// <returns></returns>
        public async Task CreateSharingReturnSplitTask(string refundNo)
        {
            var task = new SharingReturnSplitTask
            {
                ID = refundNo,
                Interval = 15,
                NextExeTime = DateTime.Now.AddSeconds(15),
                RetryCount = 0,
            };
            await _sharingReturnSplitTaskRep.InsertAsync(task);
            //RocketDefaultClient.Enqueue(task, MqConfig.PushTopic, MqConfig.RefundTags);
        }

    }


}
