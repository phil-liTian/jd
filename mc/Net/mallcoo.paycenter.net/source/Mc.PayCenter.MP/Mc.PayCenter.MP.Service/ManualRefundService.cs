using MallCoo.Framework.MongoDB;
using Mc.PayCenter.Config;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.App;
using Mc.PayCenter.Entity.Logs;
using Mc.PayCenter.Entity.PayChannels;
using Mc.PayCenter.Entity.TaskModel;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Repository;
using Mc.PayCenter.Repository.PayChannels;
using Mc.PayCenter.Repository.Task;
using Mc.PayCenter.Util;
using Mc.PayCenter.Util.Cache;
using Microsoft.Extensions.DependencyInjection;
using System.Data;
using System.Transactions;

namespace Mc.PayCenter.Service
{

    [DependencyIoc(typeof(ManualRefundService))]
    public class ManualRefundService
    {
        static ManualRefundService _instance;
        static ManualRefundRepository _refundRepository = ManualRefundRepository.Instance;
        static BaseRepositoryAsync<AppAccount, int> _appAccountRepository = AppAccountRepositoryAsync.Instance;
        static ManualRefundProcessTaskRepository _taskRepository = ManualRefundProcessTaskRepository.Instance;
        static ManualResultRepository _resultRepository = ManualResultRepository.Instance;
        static BaseRepositoryAsync<OrderLog, long> _orderLogRepository = OrderLogRepository.Instance;
        static RefundOrderRepository _refundOrderRepository = RefundOrderRepository.Instance;
        static BaseRepositoryAsync<RefundTask, string> _refundTaskRepository = RefundTaskRepository.Instance;
        static PaymentOrderRepository _orderRepository = PaymentOrderRepository.Instance;
        static CacheService _cacheService = GlobalAppContext.ServiceProvider.GetRequiredService<CacheService>();
        static PayOrderExtendRepository _orderExtendRepository = PayOrderExtendRepository.Instance;
        static RefundOrderExtendRepository _refundOrderExtendRepository = RefundOrderExtendRepository.Instance;
        static ChannelInfoRepository channelInfoRepository = GlobalAppContext.ServiceProvider.GetRequiredService<ChannelInfoRepository>();

        readonly IDistributedCache distributedCache;

        public ManualRefundService()
        {
            distributedCache = GlobalAppContext.ServiceProvider.GetRequiredService<IDistributedCache>();
        }


        public async Task<Tuple<List<ManualRefundOrder>, long>> GetPage(ManualRefundState state, string id, string orderNo, string transNo, string buyer,
            string channel, long mallId, int pageIndex, int pageSize)
        {

            return await ManualRefundRepository.Instance.GetPage(state, id, orderNo, transNo, buyer, channel, mallId, pageIndex, pageSize );
        }

        public async Task<bool> ProcessManualRefund(List<ManualRefundOrder> list, string remark, bool success, long uid,
            string userName, DateTime processTime, string transactionId, string channel, string sellerId, string reciveAccount)
        {
            return success
                ? await RefundSuccess(list, remark, uid, userName, processTime, transactionId, channel, sellerId, reciveAccount)
                : await RefundCanceled(list, remark, uid, userName, processTime, transactionId, channel, sellerId, reciveAccount);
        }

        public async Task<MemoryStream> UnProcessManualRefund(long mallId, List<PayChannelInfo> payChannelInfoList)
        {
            var list = _refundRepository.GetList_Sync(a => a.State == ManualRefundState.Processing && a.MallID == mallId, a => a.OrderByDescending(c => c.CreateTime), true, 1, 3000);
            var aids = list.Select(a => a.PayTarget).ToList();
            var accounts = await _appAccountRepository.GetListAsync(a => aids.Contains(a.ID));
            var table = GetManualTable(list, payChannelInfoList, accounts);
            //Excel文件名称
            //var fileName = $"{DateTime.Now.ToString("yyyyMMddHHmmss")}.xls";
            //var path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"ManualExport");
            //导出Excel
            return NpoiUtil.Export(table, "");
        }
        public async Task<MemoryStream> ProcessResult(long taskId)
        {
            var list = await _resultRepository.GetListAsync(a => a.TaskId == taskId);
            var table = GetResultTable(list);
            //Excel文件名称
            //var fileName = $"{DateTime.Now.ToString("yyyyMMddHHmmss")}.xls";
            //var path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"ManualExport");
            //导出Excel
            return NpoiUtil.Export(table, "");
        }

        public async Task<Tuple<List<ManualRefundProcessTask>, long>> GetTask(long mallId, int pageIndex, int pageSize)
        {
            var list = await _taskRepository.GetListAsync(a => a.MallId == mallId, null, a => a.ID, SortType.Descending,
                pageSize, (pageIndex - 1) * pageSize);
            var count = await _taskRepository.CountAsync(a => a.MallId == mallId);
            return new Tuple<List<ManualRefundProcessTask>, long>(list, count);
        }

        public async Task CreateManualTask(Stream fileStream, long userId, string userName, long mallId)
        {
            var table = NpoiUtil.Import(fileStream);
            if (table.Rows.Count == 0)
                return;
            var task = await CreateManualProcessTask(userId, userName, mallId);
            var list = new List<ManualResult>();
            foreach (DataRow row in table.Rows)
            {
                if (string.IsNullOrEmpty(row["退款单号"].ToString()))
                    continue;
                var manualresult = new ManualResult();
                manualresult.RefundNo = row["退款单号"].ToString();
                manualresult.IsSuccess = row["处理成功"].ToString().ToUpper() == "Y";
                manualresult.AccountNo = row["退款账号"].ToString();
                manualresult.TradeNo = row["退款流水号"].ToString();
                manualresult.Channel = row["退款渠道"].ToString();
                manualresult.Remark = row["备注"].ToString();
                if (!string.IsNullOrEmpty(row["买家账号"].ToString()))
                {
                    manualresult.ReciveAccount = row["买家账号"].ToString();
                }
                DateTime time;
                if (!DateTime.TryParse(row["退款单号"].ToString(), out time))
                    time = DateTime.Now;
                manualresult.ProcessTime = time;
                manualresult.TaskId = task.ID;
                list.Add(manualresult);
            }
            await _resultRepository.InsertBatchAsync(list);
        }


        public async Task<string> ReRefund(string id, long uid, string userName)
        {
            var key = $"pay_rerefund_{id}";
            string result = string.Empty;
            RefundOrder refundOrder = null;
            ManualRefundOrder manualOrder = null;
            var refundOrderExtendOld = await _refundOrderExtendRepository.GetAsync(l => l.RefundOrderId == id);
            using (var lockItem = distributedCache.DistributedLock(key, 10000))
            {
                //如果未竞争到锁，跳出本次任务
                if (!lockItem.GetLockResult())
                    return "resource busy";
                refundOrder = await _refundOrderRepository.GetAsync(a => a.Id == id);
                manualOrder = await _refundRepository.GetAsync(a => a.Id == id);
                if (refundOrder == null || manualOrder == null)
                    return "未找到退款单";
                if (refundOrder.State != RefundState.Manual || manualOrder.State != ManualRefundState.Processing)
                    return "退款单状态不正确";
                var app = await _appAccountRepository.GetAsync(refundOrder.PayTarget);
                var appName = app?.IdPre ?? "";

                using (var tran = new System.Transactions.TransactionScope())
                {
                    try
                    {
                        refundOrder.Id = StringUtils.GenerateId(PayCenterConst.RefundOrderPre, appName, _cacheService.IncByKey(PayCenterConst.RefundOrderIncKey));
                        refundOrder.State = RefundState.PreRefund;
                        refundOrder.CreateTime = DateTime.Now;
                        refundOrder.UpdateTime = DateTime.Now;
                        refundOrder.ErrCode = "";
                        refundOrder.ErrMsg = "";
                        if (ManualRefundRepository.Instance.UpdateManualState(manualOrder.Id, userName, uid))
                        {
                            await RefundOrderRepository.Instance.InsertAsync(refundOrder);

                            tran.Complete();
                        }
                        else
                        {
                            result = "更新手动退单失败";
                        }
                    }
                    catch (Exception ex)
                    {
                        result = ex.Message;
                    }
                }
            }

            if (string.IsNullOrEmpty(result))
            {
                PaymentOrder order = await _orderRepository.GetAsync(l => l.Id == refundOrder.PayOrderId);
                var orderExtend = await _orderExtendRepository.GetAsync(order.Id);
                if (order.Channel == (int)PayChannel.WxPayNew || order.Channel== (int)PayChannel.WxBusinessCirclePay)
                {
                    //进行订单扩展表的功能
                    RefundOrderExtend refundOrderExtend = new RefundOrderExtend()
                    {
                        AppId = orderExtend.AppId,
                        MallId = order.MallId,
                        RefundAmount = refundOrder.RefundAmount,
                        RefundOrderId = refundOrder.Id,
                        RefundOrderNo = refundOrder.RefundNo,
                        RefundSharingData = refundOrderExtendOld.RefundSharingData,
                        MchId = orderExtend.SharingExtend.MchNo,
                        SubsidyReturnData = refundOrderExtendOld.SubsidyReturnData
                    };
                    await _refundOrderExtendRepository.InsertAsync(refundOrderExtend);
                }

                await CreateRefundTask(refundOrder.Id);
                //添加订单退款创建日志
                await
                    AddRefundCreateLog(refundOrder.PayOrderId, refundOrder.RefundNo, DateTime.Now, refundOrder.Channel, refundOrder.RefundDes,
                        refundOrder.RefundType);
            }
            return result;
        }

        private async Task<bool> RefundSuccess(List<ManualRefundOrder> list, string remark, long uid,
            string userName, DateTime processTime, string transactionId, string channel, string sellerId, string reciveAccount)
        {
            await SaveManualList(list, remark, uid, userName, processTime, true, transactionId, channel, sellerId, reciveAccount);
            await SaveNotifyTask(list, true);
            await SaveUserRefundMessageTask(list, true);
            return true;
        }

        private async Task<bool> RefundCanceled(List<ManualRefundOrder> list, string remark, long uid,
            string userName, DateTime processTime, string transactionId, string channel, string sellerId, string reciveAccount)
        {
            //自动退款的，不需要修改支付单可退金额
            var saveList = list.Where(a => a.RefundType == RefundType.Auto);
            if (saveList.Any())
                await SaveManualList(list, remark, uid, userName, processTime, false, transactionId, channel, sellerId, reciveAccount);
            var nlist = list.Where(a => a.RefundType == RefundType.Reply).ToList();
            var oids = list.Select(a => a.OrderNo);
            var rids = list.Select(a => a.Id).ToList();
            var payOrderList = await PaymentOrderRepository.Instance.GetListAsync(a => oids.Contains(a.Id));
            List<OrderLog> logs = new List<OrderLog>();
            var refundList = await _refundOrderRepository.GetListAsync(a => rids.Contains(a.Id));
            foreach (var order in nlist)
            {
                if (order.State != ManualRefundState.Processing)
                    continue;
                var refundOrder = refundList.FirstOrDefault(a => a.Id == order.Id);
                order.Remark = remark;
                order.ProcessTime = DateTime.Now;
                order.ProcesserName = userName;
                order.ProcessUserId = uid;
                order.RefundTime = processTime;
                order.State = ManualRefundState.Canceled;
                var payOrder = payOrderList.FirstOrDefault(a => a.Id == order.OrderNo);
                if (payOrder == null)
                    continue;
                payOrder.RefundableAmonut += order.RefundAmount;
                using (var tran = new System.Transactions.TransactionScope())
                {
                    await PaymentOrderRepository.Instance.UpdateAsync(payOrder);
                    await ManualRefundRepository.Instance.UpdateAsync(order);
                    tran.Complete();
                }
                logs.Add(CreateOrderLog(order, false, refundOrder?.RefundNo));
            }
            if (logs.Count > 0)
                await _orderLogRepository.InsertBatchAsync(logs);
            await SaveNotifyTask(list, false);
            return true;
        }

        private async Task<bool> SaveManualList(IEnumerable<ManualRefundOrder> list, string remark, long uid,
            string userName, DateTime processTime, bool success, string transactionId, string channel, string sellerId, string reciveAccount)
        {
            var ids = list.Select(a => a.Id).ToList();
            var refundList = await _refundOrderRepository.GetListAsync(a => ids.Contains(a.Id));
            List<OrderLog> logs = new List<OrderLog>();
            foreach (var order in list)
            {
                if (order.State != ManualRefundState.Processing)
                    continue;
                var refundOrder = refundList.FirstOrDefault(a => a.Id == order.Id);
                order.Remark = remark;
                order.ProcessTime = DateTime.Now;
                order.ProcesserName = userName;
                order.ProcessUserId = uid;
                order.RefundTime = processTime;
                order.RefundTransactionId = transactionId;
                order.RefundChannel = channel;
                order.RefundSellerId = sellerId;
                order.State = success ? ManualRefundState.Processed : ManualRefundState.Canceled;
                if (!string.IsNullOrEmpty(reciveAccount))
                    order.ReciveThirdId = reciveAccount;
                logs.Add(CreateOrderLog(order, true, refundOrder?.RefundNo));
            }
            using (var tran = new TransactionScope())
            {
                if (success)
                {
                    var flows = list.Select(CreateRefundFlow);
                    await ManualRefundFlowRepository.Instance.InsertManyAsync(flows);
                }
                await ManualRefundRepository.Instance.UpdateManyAsync(list);
                tran.Complete();
            }
            if (logs.Count > 0)
                await _orderLogRepository.InsertBatchAsync(logs);
            return true;
        }

        private async Task<bool> SaveUserRefundMessageTask(IEnumerable<ManualRefundOrder> list, bool success)
        {
            var oids = list.Select(a => a.Id);
            var refundOrders = await RefundOrderRepository.Instance.GetListAsync(a => oids.Contains(a.Id));
            var payTargets = refundOrders.Select(a => a.PayTarget);
            var appAccounts = await AppAccountRepositoryAsync.Instance.GetListAsync(a => payTargets.Contains(a.ID));
            var model = new List<UserRefundMessageTaskModel>();
            var channelInfoList = await channelInfoRepository.GetListAsync();
            foreach (var order in refundOrders)
            {
                var payOrder = await PaymentOrderRepository.Instance.GetAsync(x => x.OrderNo == order.OrderNo);
                var account = appAccounts.FirstOrDefault(a => a.ID == order.PayTarget);
                if (account != null && (order.RefundType == RefundType.Reply))
                {
                    model.Add(new UserRefundMessageTaskModel
                    {
                        RefundNo = order.RefundNo,
                        MallId = order.MallId,
                        UserId = order.ApplyUser,
                        Amount = order.RefundAmount,
                        AppType = account.Name,
                        Channel = channelInfoList.First(l => l.EnumValue == (int)order.Channel).DisplayName,
                        RefundReason = order.RefundDes,
                        RetryCount = 0,
                        RefundApplyTime = order.CreateTime,
                        RefundContent = payOrder?.OrderDes,
                        RefundTime = DateTime.Now,
                        State = NotifyState.Watting,
                        Interval = ConfigContainer.NotifyInterval,
                        NextRemindTime = DateTime.Now,
                        CreateTime = DateTime.Now,
                    }); ;
                }
            }
            await UserRefundMessageTaskRepository.Instance.InsertBatchAsync(model);
            return true;
        }
        private async Task<bool> SaveNotifyTask(IEnumerable<ManualRefundOrder> list, bool success)
        {
            var oids = list.Select(a => a.Id);
            var refundOrders = await RefundOrderRepository.Instance.GetListAsync(a => oids.Contains(a.Id));
            var payTargets = refundOrders.Select(a => a.PayTarget);
            var appAccounts = await AppAccountRepositoryAsync.Instance.GetListAsync(a => payTargets.Contains(a.ID));
            List<AppRefundNotifyTaskModel> tasks = new List<AppRefundNotifyTaskModel>();
            foreach (var order in refundOrders)
            {
                var manualOrder = list.FirstOrDefault(a => a.Id == order.Id);
                var account = appAccounts.FirstOrDefault(a => a.ID == order.PayTarget);
                if (account != null && (order.RefundType == RefundType.Reply))
                    tasks.Add(CreateRefundNotifyTask(order, success, account.RefundNotifyHost, account.RefundNotifyUri, manualOrder));
            }
            await RefundNoitfyTaskRepository.Instance.InsertBatchAsync(tasks);
            return true;
        }

        private AppRefundNotifyTaskModel CreateRefundNotifyTask(RefundOrder order, bool isSuccess, string notifyHost,
          string notifyUrl, ManualRefundOrder manualOrder = null)
        {
            var task = new AppRefundNotifyTaskModel
            {
                ID = Guid.NewGuid().ToString("N"),
                RefundId = order.Id,
                RefundNo = order.RefundNo,
                CreateTime = DateTime.Now,
                Interval = ConfigContainer.NotifyInterval,
                IsSuccess = isSuccess,
                NextNotifyTime = DateTime.Now,
                NotifyHost = notifyHost,
                NotifyUrl = notifyUrl,
                RefundTime = order.UpdateTime,
                RetryCount = 0,
                State = NotifyState.Watting,
                TransactionId = order.TransactionId,
                ErrMsg = order.ErrMsg,
                Channel = order.Channel.ToString(),
            };
            task.SetHost(notifyHost, ConfigContainer.Instance.Enviroment);
            if (manualOrder != null)
            {
                task.TransactionId = manualOrder.TransactionId;
                task.ErrMsg = manualOrder.Remark;
                task.Channel = manualOrder.RefundChannel;
            }
            return task;
        }
        /// <summary>
        /// 创建退款任务
        /// </summary>
        /// <param name="refundNo"></param>
        /// <returns></returns>
        async Task CreateRefundTask(string refundNo)
        {
            var task = new RefundTask
            {
                ID = refundNo,
                Interval = 15,
                NextExeTime = DateTime.Now.AddSeconds(15),
                RetryCount = 0,
            };
            await _refundTaskRepository.InsertAsync(task);
            // RocketDefaultClient.Enqueue(task, MqConfig.PushTopic, MqConfig.RefundTags);
        }
        private ManualRefundFlow CreateRefundFlow(ManualRefundOrder order)
        {
            return new ManualRefundFlow
            {
                Id = order.Id,
                AppId = order.PayTarget,
                Channel = order.RefundChannel,
                MallId = order.MallID,
                OrderAmount = order.OrderAmount,
                OrderNo = order.OrderNo,
                RefundAmount = order.RefundAmount,
                RefundFailDes = order.RefundFailDes,
                RefundReson = order.RefundReson,
                RefundSeller = order.RefundSellerId,
                RefundTime = order.ProcessTime,
                RefundTransactionId = order.RefundTransactionId,
                TransactionId = order.TransactionId,
                Buyer = order.ReciveThirdId,
                //Processer=order.ProcesserName,
                //ProcessId=order.ProcessUserId
            };
        }
        private DataTable GetManualTable(List<ManualRefundOrder> list, List<PayChannelInfo> payChannelInfoList, List<AppAccount> accounts)
        {
            var table = new DataTable();
            table.Columns.Add("支付单号", typeof(string));
            table.Columns.Add("第三方支付单号", typeof(string));
            table.Columns.Add("支付账号", typeof(string));
            table.Columns.Add("支付渠道", typeof(string));
            table.Columns.Add("支付金额", typeof(string));
            table.Columns.Add("退款单号", typeof(string));
            table.Columns.Add("退款金额", typeof(string));
            table.Columns.Add("退款原因", typeof(string));
            table.Columns.Add("退款失败原因", typeof(string));
            table.Columns.Add("商家账号", typeof(string));
            table.Columns.Add("应用类型", typeof(string));
            table.Columns.Add("付款人手机号", typeof(string));
            table.Columns.Add("处理成功", typeof(string));
            table.Columns.Add("买家账号", typeof(string));
            table.Columns.Add("退款流水号", typeof(string));
            table.Columns.Add("退款渠道", typeof(string));
            table.Columns.Add("退款账号", typeof(string));
            table.Columns.Add("处理时间", typeof(string));
            table.Columns.Add("备注", typeof(string));
            foreach (var order in list)
            {
                var account = accounts.FirstOrDefault(a => a.ID == order.PayTarget);
                var row = table.NewRow();
                row["退款单号"] = order.Id;
                row["第三方支付单号"] = order.TransactionId;
                row["退款金额"] = $"{order.RefundAmount}元";
                row["支付单号"] = order.OrderNo;
                row["支付金额"] = $"{order.OrderAmount}元";
                row["支付渠道"] = payChannelInfoList.First(l => l.EnumValue == order.Channel)?.Description; ;
                row["商家账号"] = order.SellerId;
                row["应用类型"] = account?.Name ?? "";
                row["付款人手机号"] = order.UserPhone;
                row["退款原因"] = order.RefundReson;
                row["退款失败原因"] = order.RefundFailDes;
                row["处理成功"] = "Y";
                row["退款流水号"] = "";
                row["退款渠道"] = "";
                row["退款账号"] = "";
                row["处理时间"] = "";
                row["备注"] = "";
                row["支付账号"] = order.ReciveThirdId;
                row["买家账号"] = "";
                table.Rows.Add(row);
            }
            return table;
        }

        private async Task<ManualRefundProcessTask> CreateManualProcessTask(long userId, string userName, long mallId)
        {
            var task = new ManualRefundProcessTask
            {
                CreateTime = DateTime.Now,
                CreateUserId = userId,
                MallId = mallId,
                State = ManualRefundState.Processing,
                UserName = userName,
            };

            await _taskRepository.InsertAsync(task);
            return task;
        }
        private DataTable GetResultTable(List<ManualResult> list)
        {
            var table = new DataTable();
            table.Columns.Add("退款单号", typeof(string));
            table.Columns.Add("第三方流水号", typeof(string));
            table.Columns.Add("退款账号", typeof(string));
            table.Columns.Add("退款渠道", typeof(string));
            table.Columns.Add("备注", typeof(string));
            table.Columns.Add("处理结果", typeof(string));
            table.Columns.Add("错误信息", typeof(string));
            foreach (var order in list)
            {
                var row = table.NewRow();
                row["退款单号"] = order.RefundNo;
                row["第三方流水号"] = order.TradeNo;
                row["退款账号"] = order.AccountNo;
                row["退款渠道"] = order.Channel;
                row["备注"] = order.Remark;
                row["处理结果"] = order.Result;
                row["错误信息"] = order.ErrorMsg;
                table.Rows.Add(row);
            }
            return table;
        }

        OrderLog CreateOrderLog(ManualRefundOrder order, bool success, string refundNo)
        {
            return new OrderLog
            {
                OrderNo = order.OrderNo,
                Channel = order.Channel,
                FlowType = order.RefundType == RefundType.Reply ? OrderFlowType.Normal : OrderFlowType.Exception,
                LogTime = DateTime.Now,
                OrderEvent = success ? OrderEvent.ManualSuccess : OrderEvent.ManualCanceled,
                OrderTime = order.ProcessTime,
                RefundNo = refundNo,
                Remark = success ? "退款成功" : order.Remark + ",退款取消",
            };
        }
        async Task<OrderLog> AddRefundCreateLog(string orderNo, string refundNo, DateTime createTime, int channel, string remark, RefundType refundType)
        {
            var log = CreateLog(orderNo, createTime, OrderEvent.Refund, refundType, channel, refundNo, "重新发起退款申请");
            await _orderLogRepository.InsertAsync(log);
            return log;
        }
        private OrderLog CreateLog(string orderNo, DateTime orderTime, OrderEvent orderEvent,
           RefundType refundType, int channel = (int)PayChannel.None, string refundNo = "", string remark = "")
        {
            var flowType = refundType == RefundType.Reply ? OrderFlowType.Normal : OrderFlowType.Exception;
            return new OrderLog
            {
                OrderNo = orderNo,
                RefundNo = refundNo,
                LogTime = DateTime.Now,
                OrderEvent = orderEvent,
                OrderTime = orderTime,
                Remark = remark,
                Channel = channel,
                FlowType = flowType,
            };
        }

        /// <summary>
        /// 根据Ids获取手动退款单列表
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        public async Task<List<ManualRefundOrder>> GetManualRefundOrderListByIds(IEnumerable<string> ids)
        {
            var list = await ManualRefundRepository.Instance.GetListAsync(a => ids.Contains(a.Id));
            return list;
        }
    }
}
