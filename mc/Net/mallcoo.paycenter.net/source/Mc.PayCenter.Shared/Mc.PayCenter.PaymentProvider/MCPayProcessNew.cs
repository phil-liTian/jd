using Mc.PayCenter.BaseRepository.EntityFramework;
using Mc.PayCenter.Data;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Sharing;
using Mc.PayCenter.Entity.TaskModel;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Protocol;
using Mc.PayCenter.Protocol.Responses;
using Mc.PayCenter.SDK.McNotify;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.PaymentProvider
{
    /// <summary>
    /// 猫酷支付处理
    /// </summary>
    [DependencyIoc(typeof(IMcPayNewProcess))]
    public class MCPayProcessNew : McPayProcess, IMcPayNewProcess
    {
        protected readonly ISharingProfitReturnTaskRepository _sharingProfitReturnTaskRep;
        protected readonly ISharingOrderTaskRepository _sharingOrderTaskRepository;
        protected readonly ISharingOrderQueryTaskRepository _sharingOrderQueryTaskRepository;
        protected readonly ICombineOrderRepository _combineOrderRepository;
        protected readonly ISubsidyCombineOrderTaskRepository _subsidyCombineOrderTaskRepository;
        protected readonly IRefundOrderExtendRepository refundOrderExtendRepository;
        protected readonly ISubsidyReturnOrderRepository subsidyReturnOrderRepository;
        protected readonly ISubsidyReturnOrderTaskRepository subsidyReturnOrderTaskRepository;
        protected readonly ISubsidyReturnTempOrderTaskRepository subsidyReturnTempOrderTaskRepository;
        protected readonly IAutoFinishSharingCombineOrderTaskRepository autoFinishSharingCombineOrderTaskRepository;
        protected readonly ISubsidyOrderRepository subsidyOrderRepository;
        protected readonly ICombineOrderCloseTaskRepository combineOrderCloseTaskRepository;
        protected readonly ISharingCombineOrderTaskRepository _sharingCombineOrderTaskRep;
        protected readonly ISharingProfitReturnOrderRepository _sharingProfitReturnOrderRepository;
        protected readonly ISharingProfitOrderRepository _sharingProfitOrderRep;

        public MCPayProcessNew(Microsoft.Extensions.DependencyInjection.IServiceCollection _services) : base(_services)
        {
            _sharingProfitReturnTaskRep = ObjectFactory.GetInstance<ISharingProfitReturnTaskRepository>(_services);
            _sharingOrderTaskRepository = ObjectFactory.GetInstance<ISharingOrderTaskRepository>(_services);
            _sharingOrderQueryTaskRepository = ObjectFactory.GetInstance<ISharingOrderQueryTaskRepository>(_services);
            _combineOrderRepository = ObjectFactory.GetInstance<ICombineOrderRepository>(_services);
            _subsidyCombineOrderTaskRepository = ObjectFactory.GetInstance<ISubsidyCombineOrderTaskRepository>(_services);
            refundOrderExtendRepository = ObjectFactory.GetInstance<IRefundOrderExtendRepository>(_services);
            subsidyReturnOrderRepository = ObjectFactory.GetInstance<ISubsidyReturnOrderRepository>(_services);
            subsidyReturnOrderTaskRepository = ObjectFactory.GetInstance<ISubsidyReturnOrderTaskRepository>(_services);
            subsidyReturnTempOrderTaskRepository = ObjectFactory.GetInstance<ISubsidyReturnTempOrderTaskRepository>(_services);
            autoFinishSharingCombineOrderTaskRepository = ObjectFactory.GetInstance<IAutoFinishSharingCombineOrderTaskRepository>(_services);
            subsidyOrderRepository = ObjectFactory.GetInstance<ISubsidyOrderRepository>(_services);
            combineOrderCloseTaskRepository = ObjectFactory.GetInstance<ICombineOrderCloseTaskRepository>(_services);

            _sharingCombineOrderTaskRep = ObjectFactory.GetInstance<ISharingCombineOrderTaskRepository>(_services);
            _sharingProfitReturnOrderRepository = ObjectFactory.GetInstance<ISharingProfitReturnOrderRepository>(_services);
            _sharingProfitOrderRep = ObjectFactory.GetInstance<ISharingProfitOrderRepository>(_services);
        }

        /// <summary>
        /// 针对于合单支付所使用的回调函数
        /// 目前对于整个合单支付里面，只有合单支付的流程比较特殊
        /// </summary>
        /// <param name="order"></param>
        /// <param name="notify"></param>
        /// <param name="needNotify"></param>
        /// <returns></returns>
        public async Task<bool> PayCompleted(CombinePaymentOrder combineOrder, PaymentNewNotify notify, bool needNotify = true)
        {
            //如果事务开启时支付状态已经是成功，则直接返回
            if (combineOrder.PayState == PayState.Success)
                return true;

            var appAccount = await _appAccountRepository.GetAsync(combineOrder.PayTarget);

            //更改支付合单的支付状态
            var now = DateTime.Now;
            combineOrder.PayState = PayState.Success;
            combineOrder.UpdateTime = now;
            combineOrder.PaymentTime = notify.TimeEnd;
            combineOrder.Channel = notify.Channel;
            combineOrder.Buyer = notify.Buyer;
            combineOrder.SPAccountId = notify.SPAccountId;
            using (var conn = new PayCenterConnection())
            {
                await conn.UpdateAsync(combineOrder);
            }

            //将通知的相关信息写入支付单
            foreach (var order in combineOrder.PaymentOrderList)
            {
                var subNotify = notify.SubOrders.FirstOrDefault(l => l.OutTradeNo == order.Id);
                order.TransactionId = subNotify.TransactionId;
                order.PayState = PayState.Success;
                order.UpdateTime = now;
                order.PaymentTime = notify.TimeEnd;
                order.SellerId = subNotify.SellerId;
                order.RefundableAmonut += order.Amount;
                order.PayAccountVersion = notify.AccountVersion;
                order.Channel = notify.Channel;
                order.Buyer = notify.Buyer;

                //根据支付单和通知，创建交易流水
                notify.TransactionId = subNotify.TransactionId;
                notify.SellerId = subNotify.SellerId;
                var tradeFlow = GenerateTradeFlow(order, notify);
                //取出应用账号信息,事务开启前先查一次mongodb，避免事务提交成功，但连接mongodb失败
                //导致无法正常通知应用系统。  2018-1-22 by minghao

                //这边事务是有问题的，整个订单的回调处理应该是一个事务，这样会导致数据不对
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
                        throw new Exception("更新支付单失败");
                    }
                }
            }

            if (!string.IsNullOrEmpty(notify.AppId))
            {
                //更新订单扩展表的appid字段，用作特殊渠道的退款中
                PayOrderExtend orderExtend = new PayOrderExtend()
                {
                    AppId = notify.AppId,
                    CombineOrderId = combineOrder.Id,
                    SPAccountId = notify.SPAccountId

                };
                await _orderExtendRepository.UpdateMsg(orderExtend.CombineOrderId, orderExtend);
            }

            //创建补差任务,这边使用插入或者更新，如果外面有分布式锁，这边就没有问题
            await _subsidyCombineOrderTaskRepository.InsertOrUpdateAsync(new SubsidyCombineOrderTask()
            {
                ID = combineOrder.Id,
                Channel = combineOrder.Channel,
                MallId = combineOrder.MallId,
                IsCombineOrder = true
            });

            //创建系统自动解冻任务，针对于需要补差，但是自动解冻的订单
            await autoFinishSharingCombineOrderTaskRepository.InsertAsync(new AutoFinishSharingCombineOrderTask()
            {
                ID = combineOrder.Id,
                Channel = combineOrder.Channel,
                MallId = combineOrder.MallId
            });

            //需要通知,这个维度是按照合并订单维度进行数据调用，而非按照订单维度进行通知
            if (needNotify)
            {
                //创建支付成功通知应用系统任务
                var task = CreatePayNotifyTask(combineOrder, appAccount.PayNotifyHost, appAccount.PayNotifyUri, notify.BuyerUid ?? notify.Buyer, notify.AppId);
                //如果是免密支付，则延迟通知
                //即时通知一次，以保证时效，如果本次失败，后续任务会递增时间间隔通知三次
                bool delay = false;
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

            //添加订单支付日志
            var orderLogs = combineOrder.PaymentOrderList.Select(l => new Tuple<string, DateTime, int>(l.Id, l.PaymentTime, l.Channel)).ToList();
            await _orderLogService.AddPaymentLogs(orderLogs);
            var orderUrl = "";
            if (!string.IsNullOrEmpty(appAccount.OrderDetailUrl))
            {
                //这边暂时先增加一个字段cid，表示合并订单号
                orderUrl = appAccount.OrderDetailUrl.Replace("{mid}", combineOrder.MallId.ToString()).Replace("{oid}", combineOrder.CombineOrderNo);
            }

            //插入支付完成处理Task
            await _payCompletedHandleTaskRep.InsertAsync(new PayCompletedHandleTask
            {
                OrderId = combineOrder.Id,
                MallId = combineOrder.MallId,
                UserId = combineOrder.UserId,
                AppType = appAccount.Name,
                Amount = combineOrder.TotalAmount,
                Channel = combineOrder.Channel,
                PaymentContent = string.Join(",", combineOrder.PaymentOrderList.Select(l => l.OrderDes)),
                PaymentTime = combineOrder.PaymentTime,
                RetryCount = 0,
                NextExeTime = DateTime.Now,
                CreateTime = DateTime.Now,
                OrderUrl = orderUrl,
                BankInfo = notify.BankInfo,
                PayBankType = notify.PayBankType,
                AppId = combineOrder.PayTarget,
                OrderNo = combineOrder.CombineOrderNo
            });


            //合并订单检查是否需要分账
            //await this.BeginOrderSharing(combineOrder);

            //创建系统自动分账拆分业务
            await _sharingCombineOrderTaskRep.InsertAsync(new SharingCombineOrderTask()
            {
                ID = combineOrder.Id,
                Channel = combineOrder.Channel,
                MallId = combineOrder.MallId,
                NextExeTime = DateTime.Now.AddSeconds(5)
            });

            return true;
        }

        protected AppNotifyTaskModel CreatePayNotifyTask(CombinePaymentOrder order, string notifyHost, string notifyUrl, string buyer, string appid)
        {
            var task = new AppNotifyTaskModel
            {
                ID = order.Id,
                OrderNo = order.CombineOrderNo,
                Amount = order.TotalAmount,
                Channel = order.Channel,
                CreateTime = DateTime.Now,
                Interval = GlobalConfigContainerUtil.NotifyInterval,
                NotifyUrl = notifyUrl,
                NextNotifyTime = DateTime.Now.AddSeconds(GlobalConfigContainerUtil.NotifyInterval),
                PaymentTime = order.PaymentTime,
                RetryCount = 0,
                State = NotifyState.Watting,
                //TransactionId = order.TransactionId,
                Buyer = buyer,
                SubOrderNotity = new List<SubOrderNotity>(),
                AppId = string.IsNullOrEmpty(appid) ? "" : appid,
                MallId = order.MallId,
            };
            foreach (var item in order.PaymentOrderList)
            {
                task.SubOrderNotity.Add(new SubOrderNotity()
                {
                    OrderNo = item.OrderNo,
                    Amount = item.Amount,
                    Channel = item.Channel,
                    ID = item.Id,
                    TransactionId = item.TransactionId
                });
            }

            task.SetHost(notifyHost, GlobalConfigContainerUtil.Instance().Tracing.Environment);
            return task;
        }

        public async new Task<PayNotifyResponse> PayNotifyApp(AppNotifyTaskModel task)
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
                var notify = new AppPayNewNotify
                {
                    PayOrderId = task.ID,
                    OrderNo = task.OrderNo,
                    Amount = task.Amount,
                    PayChannel = (int)task.Channel,
                    PaymentTime = task.PaymentTime,
                    TransactionId = task.TransactionId,
                    Buyer = task.Buyer,
                    OrderPayNotify = new List<OrderPayNotify>(),
                    AppId = ""
                };
                //添加订单的详细回调数据
                foreach (var item in task.SubOrderNotity)
                {
                    notify.OrderPayNotify.Add(new OrderPayNotify()
                    {
                        Amount = item.Amount,
                        OrderNo = item.OrderNo,
                        PayChannel = (int)item.Channel,
                        PayOrderId = item.ID,
                        TransactionId = item.TransactionId
                    });
                }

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
                    if (task.RetryCount > GlobalConfigContainerUtil.MaxNotifyCount && task.State == NotifyState.Processing)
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

        /// <summary>
        /// 验证查询任务
        /// </summary>
        /// <param name="task"></param>
        /// <param name="order"></param>
        /// <returns></returns>
        public async Task<bool> ValidateQueryTask(OrderQueryTask task, CombinePaymentOrder order)
        {
            //超出最大重试次数，支付单为空或支付单状态为成功或已关闭时，删除本次任务，并返回false, task.RetryCount > GlobalConfigContainerUtil.MaxNotifyCount
            if (order == null || order.PayState == PayState.Success || order.PayState == PayState.Closed)
            {
                await _queryTaskRepository.RemoveTaskByOrderNo(task.OrderId);
                return false;
            }
            return true;
        }

        ///// <summary>
        ///// 创建分账任务
        ///// </summary>
        ///// <param name="order"></param>
        ///// <returns></returns>
        //public async Task<bool> BeginOrderSharing(CombinePaymentOrder combineOrder)
        //{
        //    combineOrder = await _combineOrderRepository.GetByOrderNo(combineOrder.CombineOrderNo);
        //    //如果子订单需要分账，并且传递了分账相关数据，则这边就创建分账任务，否则请按照业务进行创建分账任务
        //    List<SharingOrderTask> sharingTasks = new List<SharingOrderTask>();
        //    foreach (var order in combineOrder.PaymentOrderList)
        //    {
        //        var orderExt = await _orderExtendRepository.GetAsync(order.Id);
        //        var shareOrder = await _profitSharingOrderRepository.GetProfitSharingOrder(combineOrder.MallId, order.Id);

        //        //更新shareorder中的数据
        //        shareOrder.TransactionId = order.TransactionId;
        //        await _profitSharingOrderRepository.completeTransaction(shareOrder);

        //        //需要分账，并且包含分账相关信息
        //        if (orderExt.SharingExtend.NeedShare && shareOrder.SharingData != null && shareOrder.ShareStatus ==  )
        //        {
        //            sharingTasks.Add(new SharingOrderTask()
        //            {
        //                Channel = combineOrder.Channel,
        //                Interval = 30,
        //                NextExeTime = DateTime.Now,
        //                PaymentOrderId = order.Id,
        //                SharingOrderId = shareOrder.ID.ToString()
        //            });
        //        }
        //    }
        //    await _sharingOrderTaskRepository.InsertManyAsync(sharingTasks);
        //    return true;
        //}

        /// <summary>
        /// 自动退款流程
        /// </summary>
        /// <param name="order"></param>
        /// <param name="responseCode"></param>
        /// <param name="appid"></param>
        /// <param name="mchid"></param>
        /// <param name="accountVersion"></param>
        /// <param name="notify"></param>
        /// <returns></returns>
        public async Task<RefundOrder> AutoRefundOrder(CombinePaymentOrder combineOrder, ResponseCode responseCode, string appid, string mchid, int accountVersion, PaymentNotify newNotify)
        {
            var notify = newNotify as PaymentNewNotify;
            foreach (var order in combineOrder.PaymentOrderList)
            {
                //验证是否已存在相同渠道自动退款单
                var origin = await _refundOrderRepository.GetAutoRefundOrder(notify.Channel, order.Id);
                var orderExtend = await _orderExtendRepository.GetAsync(order.Id);
                if (origin?.Any() == true)
                {
                    return new RefundOrder();
                }
                var request = new RefundRequest
                {
                    OperatorUserId = 9999,
                    Amount = order.Amount,
                    OperatorName = "System",
                    OrderNo = order.Id,
                    RefundDes = responseCode.Description(),
                };
                notify.SellerId = appid;
                var refundOrder = await GeneratRefundOrder(order, request, RefundType.Auto, appid, mchid, accountVersion, notify, (int)responseCode);
                var tradeFlow = GenerateTradeFlow(order, notify);
                using (var conn = new PayCenterConnection())
                {
                    var tran = conn.BeginTransaction();
                    await conn.InsertAsync(tradeFlow, tran);
                    await conn.InsertAsync(refundOrder, tran);
                    tran.Commit();
                }
                //新版退款依赖于refundOrderExtend
                RefundOrderExtend refundOrderExtend = new RefundOrderExtend()
                {
                    AppId = notify.AppId,//此处orderExtend还没有appid，所以需要根据notify去取值
                    MallId = order.MallId,
                    RefundAmount = refundOrder.RefundAmount,
                    RefundOrderId = refundOrder.Id,
                    RefundOrderNo = refundOrder.RefundNo,
                    RefundSharingData = null,
                    MchId = orderExtend.SharingExtend.MchNo,
                    SubsidyReturnData = null
                };
                await refundOrderExtendRepository.InsertAsync(refundOrderExtend);

                //创建退款任务
                await CreateRefundTask(refundOrder.Id);
                //添加异常支付退款日志
                await _orderLogService.AddRefundCreateLog(refundOrder.PayOrderId, refundOrder.RefundNo, DateTime.Now, refundOrder.Channel, refundOrder.RefundDes, refundOrder.RefundType);
            }
            return new RefundOrder();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="order"></param>
        /// <param name="request"></param>
        /// <param name="refundType"></param>
        /// <param name="appid"></param>
        /// <param name="mchid"></param>
        /// <param name="accountVersion"></param>
        /// <param name="notify"></param>
        /// <param name="code"></param>
        /// <returns></returns>
        public async Task<RefundOrder> GeneratRefundOrder(PaymentOrder order, RefundRequest request, RefundType refundType, string appid, string mchid, int accountVersion, PaymentNewNotify notify, int code = 0)
        {
            var appName = await _appAccountRepository.GetAccountIdPre(order.PayTarget);
            var id = StringUtils.GenerateId(PayCenterConst.RefundOrderPre, appName, _cacheService.IncByKey(PayCenterConst.RefundOrderIncKey));
            var subNotify = notify.SubOrders.First(l => l.OutTradeNo == order.Id);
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
                TransactionId = subNotify?.TransactionId,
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

        /// <summary>
        /// 生成交易流水,合单支付的流水号相同
        /// </summary>
        /// <param name="order"></param>
        /// <param name="notify"></param>
        /// <returns></returns>
        public TradeFlow GenerateTradeFlow(PaymentOrder order, PaymentNewNotify notify)
        {
            var subNotify = notify.SubOrders.First(l => l.OutTradeNo == order.Id);
            return new TradeFlow
            {
                Id = $"{subNotify?.TransactionId}_{notify.Channel}",
                Amount = order.Amount,
                MallId = order.MallId,
                PayChannel = notify.Channel,
                PayOrderId = order.Id,
                PayTarget = order.PayTarget,
                ProjectId = order.ProjectId,
                TradeState = notify.TradeState,
                TradeTime = notify.TimeEnd,
                TransactionId = subNotify?.TransactionId,
                SellerId = subNotify.SellerId,
                Buyer = notify.Buyer,
                OrderNo = order.OrderNo,
                BankType = notify.PayBankType,
                BankInfo = notify.BankInfo
            };
        }

        /// <summary>
        /// 关闭订单
        /// </summary>
        /// <param name="combineOrder"></param>
        /// <returns></returns>
        public async Task<bool> PayOrderClosed(CombinePaymentOrder combineOrder)
        {
            //throw new NotImplementedException();
            if (combineOrder.PayState == PayState.Closed)
                return true;
            if (combineOrder.ExpireTime >= DateTime.Now)
                return true;
            combineOrder.PayState = PayState.Closed;
            combineOrder.UpdateTime = DateTime.Now;
            await _combineOrderRepository.UpdateAsync(combineOrder);
            foreach (var order in combineOrder.PaymentOrderList)
            {
                order.PayState = PayState.Closed;
                order.UpdateTime = DateTime.Now;
                await _payorOrderRepository.UpdateAsync(order);
            }
            await combineOrderCloseTaskRepository.Remove(combineOrder.Id);
            return true;
        }

        /// <summary>
        /// 验证分账订单查询任务
        /// </summary>
        /// <param name="task"></param>
        /// <param name="order"></param>
        /// <returns></returns>
        public async Task<bool> ValidateShareOrderQueryTask(SharingOrderQueryTask task, SharingProfitOrder order)
        {
            //超出最大重试次数，支付单为空或支付单状态为成功或已关闭时，删除本次任务，并返回false
            if (task.RetryCount > GlobalConfigContainerUtil.MaxNotifyCount || order == null || order.ShareStatus == SharingProfitStatus.Finished)
            {
                await _sharingOrderQueryTaskRepository.Remove(task.ID);
                return false;
            }
            return true;
        }

        /// <summary>
        /// 增长订单查询任务次数
        /// </summary>
        /// <param name="task"></param>
        /// <returns></returns>
        public async Task IncreShareOrderQueryTaskCount(SharingOrderQueryTask task)
        {
            task.NextExeTime = DateTime.Now.AddSeconds(task.Interval);
            task.Interval *= 2;
            task.RetryCount++;
            await _sharingOrderQueryTaskRepository.InsertOrUpdateAsync(task);
        }

        /// <summary>
        /// 退款完成处理
        /// </summary>
        /// <param name="order"></param>
        /// <param name="notify"></param>
        /// <returns></returns>
        public new async Task<bool> RefundCompleted(RefundOrder order, RefundNotify notify)
        {
            if (order.State == RefundState.Refunded)
                return true;
            //修改退款单状态，并写入通知信息
            order.State = RefundState.Refunded;
            order.UpdateTime = DateTime.Now;
            order.RefundTransactionId = notify.RefundNo;//这边应该是bug，后续考虑修正，目前refundno存入的退款流水号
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

                //插入退款补差退回任务
                await subsidyReturnTempOrderTaskRepository.InsertAsync(new SubsidyReturnTempOrderTask()
                {
                    ID = order.Id,
                    MallId = order.MallId,
                    PayTarget = order.PayTarget,
                });

                if (order.SharingChannel == PayChannel.AllInSharing)
                {
                    await _sharingProfitReturnTaskRep.InsertAsync(GeneratShareProfitReturnTask(order));
                }
            }
            //退款通知接口
            var payOrder = (await _payorOrderRepository.GetOrdersByNo(new List<string> { order.PayOrderId })).FirstOrDefault();
            await _refundMessageTaskRepository.InsertAsync(new UserRefundMessageTaskModel
            {
                RefundNo = order.RefundNo,
                MallId = order.MallId,
                UserId = order.ApplyUser,
                AppType = await _appAccountRepository.GetAppAccountName(order.PayTarget),
                Channel = (await payChannelRepository.GetByEnum(order.Channel)).DetailName,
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

    }



}
