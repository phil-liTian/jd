using Mc.PayCenter.Data;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.Entity.TaskModel;
using Mc.PayCenter.Enum;
using Mc.PayCenter.IService;
using Mc.PayCenter.PaymentProvider;
using Mc.PayCenter.SDK.AliPay;
using Mc.PayCenter.SDK.McNotify;
using Mc.PayCenter.Util;
using Newtonsoft.Json;
using Quartz;

namespace Mc.PayCenter.JobService.NewJob
{

    [DisallowConcurrentExecution]
    [DependencyIoc(typeof(AliNoSecPayJob))]
    public class AliNoSecPayJob :  JobBase<AliNoSecPayTask>
    {
        readonly IAliNoSecPayTaskRepository _aliNoSecPayTaskRepository;
        readonly IMcPayProcess _payProcess;
        readonly IPayAccountService _payAccountService;
        readonly IPaymentOrderRepository _orderRepository;
        readonly IAliNoSecPayHistoryRepository _aliNoSecPayHistoryRepository;

        public AliNoSecPayJob(Microsoft.Extensions.DependencyInjection.IServiceCollection _services) : base(_services, waitMills: 1000, timeOfLock: 50)
        {
            _aliNoSecPayTaskRepository = ObjectFactory.GetInstance<IAliNoSecPayTaskRepository>(_services);
            _payProcess = ObjectFactory.GetInstance<IMcPayProcess>(_services);
            _payAccountService = ObjectFactory.GetInstance<IPayAccountService>(_services);
            _orderRepository = ObjectFactory.GetInstance<IPaymentOrderRepository>(_services);
            _aliNoSecPayHistoryRepository = ObjectFactory.GetInstance<IAliNoSecPayHistoryRepository>(_services);
        }

        protected override Task<AliNoSecPayTask> GetJobTask(int secons)
        {
            var result = _aliNoSecPayTaskRepository.GetOneJob(secons);
            return result;
        }
        protected override Task UnLockTask(AliNoSecPayTask task)
        {
            task.Locked = false;
            return _aliNoSecPayTaskRepository.InsertOrUpdateAsync(task, false);
        }
        protected override async Task<bool> RunTask(AliNoSecPayTask task, CancellationTokenSource token)
        {
            var requestInfo = "";
            var responseInfo = "";
            var spendMilliseconds = -1d;
            try
            {
                var order = await _orderRepository.GetAsync(task.OrderNo);
                if (order == null)
                {
                    order = await _orderRepository.GetByOrderNo(task.OrderNo);
                }
                var account = await _payAccountService.GetPayAccount<AliPayAccount>(task.OrderAccountId, task.OrderChannel, task.OrderAppId);

                order.PayAccountVersion = account.Version;
                order.ReturnUrl = task.OrderReturnUrl;
                var beginTime = DateTime.Now;
                var result = await AliNoSecPayUtil.Pay(order, account, task.CarNumber, task.OutParkingId, task.ParkingId);
                var endTime = DateTime.Now;
                var ts = endTime.Subtract(beginTime);
                spendMilliseconds = ts.TotalMilliseconds;
                var response = result.Item1;
                requestInfo = result.Item2;
                responseInfo = JsonConvert.SerializeObject(response);
                if (response.Code == "10000")
                {
                    PaymentNotify notify  = response.ToPaymentNotify((int)PayChannel.AliNoSec);
                    notify.AccountVersion = account.Version;
                    notify.Buyer = response.UserId;
                    notify.SellerId = account.SellerId;
                    await _payProcess.PayCompleted(order, notify);
                    await LogPayHistory(task, requestInfo, responseInfo, response.Msg, true, spendMilliseconds);
                    return true;
                }
                else
                {
                    await LogPayHistory(task, requestInfo, responseInfo, response.Msg, false, spendMilliseconds);
                    return await IncremTaskCount(task);
                }
            }
            catch (Exception ex)
            {
                await LogPayHistory(task, requestInfo, responseInfo, ex.ToString(), false, spendMilliseconds);
                return await IncremTaskCount(task);
            }
        }
        protected override Task RemoveTask(AliNoSecPayTask task)
        {
            return _aliNoSecPayTaskRepository.Remove(task.ID);
        }

        async Task LogPayHistory(AliNoSecPayTask task, string requestInfo, string responseInfo, string errorMsg, bool isSuccess, double spendMilliseconds)
        {
            Func<string, string, string, bool, double, RequestData> newHistoryFunc = (requestInfoParam, responseInfoParam, errorMsgParam, isSuccessParam, spendMillisecondsParam) => new RequestData()
            {
                OperateTime = DateTime.Now,
                RequestInfo = requestInfoParam,
                ResponseInfo = responseInfoParam,
                ErrorMsg = errorMsgParam, 
                IsSuccess = isSuccessParam,
                SpendMilliseconds = spendMillisecondsParam
            };
            var existHistory = await _aliNoSecPayHistoryRepository.GetByMallIdOrderId(task.MallId, task.OrderId);
            if (existHistory == null)
            {
                var record = new AliNoSecPayHistory()
                {
                    MallId = task.MallId,
                    OrderId = task.OrderId,
                    OrderNo = task.OrderNo,
                    Amount = task.Amount,
                    CarNumber = task.CarNumber,
                    IsSuccessPay = isSuccess
                };
                record.PayRequestData.Add(newHistoryFunc(requestInfo, responseInfo, errorMsg, isSuccess, spendMilliseconds));
               await _aliNoSecPayHistoryRepository.InsertAsync(record);
            }
            else
            {
                existHistory.IsSuccessPay = isSuccess;
                existHistory.PayRequestData.Add(newHistoryFunc(requestInfo, responseInfo, errorMsg, isSuccess, spendMilliseconds));
                await _aliNoSecPayHistoryRepository.InsertOrUpdateAsync(existHistory);
            }
        }

        async Task<bool> IncremTaskCount(AliNoSecPayTask task)
        {
            if (task.RetryCount > 2)
            {
                return true;
            }
            task.RetryCount++;
            task.Interval *= 2;
            task.NextExeTime = DateTime.Now.AddSeconds(task.Interval);
            try
            {
                await _aliNoSecPayTaskRepository.InsertOrUpdateAsync(task);
                return false;
            }
            catch (Exception ex)
            {
                _log.Error(ex);
                return false;
            }

        }
    }
}