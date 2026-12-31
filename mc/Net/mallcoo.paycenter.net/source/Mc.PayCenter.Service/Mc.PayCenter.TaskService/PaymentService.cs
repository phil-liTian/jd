using Mc.HF.Staging;
using Mc.HF.Staging.Client.Services;
using Mc.Mall.Code;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Enum;
using Mc.PayCenter.IProvider;
using Mc.PayCenter.ITaskService;
using Mc.PayCenter.PaymentProvider;
using Mc.PayCenter.Protocol;
using Mc.PayCenter.Util;
using MongoDB.Driver;

namespace Mc.PayCenter.TaskService
{
    [DependencyIoc(typeof(IPaymentService))]
    public class PaymentService : IPaymentService
    {

        readonly IAppNotifyTaskRepository _appNotifyTaskRep;
        readonly IMcPayProcess _payProcess;
        readonly Log _log;

        readonly IStagingService _stagingService;

        private PaymentProviderFactory paymentProviderFactory;

        /// <summary>
        /// 支付通知路由地址
        /// </summary>
        private readonly string _payNotifyRouteUrl = "/Payment/PayNotifyDequeue";

        public PaymentService(Microsoft.Extensions.DependencyInjection.IServiceCollection _services)
        {
            _appNotifyTaskRep = ObjectFactory.GetInstance<IAppNotifyTaskRepository>(_services);
            _log = new Log(nameof(PaymentService));
            _payProcess = ObjectFactory.GetInstance<IMcPayProcess>(_services);
            _stagingService = ObjectFactory.GetInstance<IStagingService>(_services);
            paymentProviderFactory = ObjectFactory.GetInstance<PaymentProviderFactory>(_services);
        }

        /// <summary>
        /// 支付通知任务批量推送TSP
        /// </summary>
        /// <param name="batchLimit"></param>
        /// <returns></returns>
        public async Task<PayResponse<string>> PayNotifyEnqueue(int batchLimit = 1000)
        {
            var list = await _appNotifyTaskRep.GetBatchListAsync(batchLimit);
            if (list == null || list.Count == 0)
            {
                return PayResponse<string>.Success("无待执行任务");
            }
            var requests = list.Select(x => new StagingRequestString
            {
                Data = x.ID,
                Suffix = "",
                MallID = 0,
                RouteUrl = _payNotifyRouteUrl
            });

            var result = await _stagingService.SendBatchWithParallelAsync(requests);
            if (result.HasFailed())
            {
                // 失败不需要重试，因为IsLock不设置，所以下次会继续推送
                _log.Error(string.Join(", ", result.GetFailedResults().Select(x => x.Exception)));
                var failedIds = result.GetFailedRequests().Select(x => x.Data).ToList();
                await _appNotifyTaskRep.EnqueueFailAsync(failedIds);
            }
            var successIds = list.Where(x => result.GetFailedRequests().All(f => f.Data != x.ID)).Select(x => x.ID).ToList();
            await _appNotifyTaskRep.EnqueueSuccessAsync(successIds);
            return PayResponse<string>.Success($"推送待执行任务，成功: {result.SucceededCount}, 失败: {result.FailedCount()}");
        }

        /// <summary>
        /// 支付通知出队列
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<PayResponse<int>> PayNotifyDequeue(string id)
        {
            var response = new PayResponse<int>()
            {
                Code = (int)ResponseCode.Success,
                Message = ResponseCode.Success.Description()
            };
            var task = await _appNotifyTaskRep.DequeueTaskAsync(id);
            if (task == null)
            {
                response.Code = ResponseCode.ParameterError.GetValue();
                response.Message = $"AppNotifyTask|不存在（{id}）";
                return response;
            }
            //如果执行成功，直接删除
            if (task.State == Enum.NotifyState.Success)
            {
                await _appNotifyTaskRep.Remove(task);
                return response;
            }

            //这边判断当前渠道有没有在后台配置渠道中，如果在并且启用，就是用通过渠道的方式
            IPayProvider provider = await paymentProviderFactory.GetPayProvider(task.Channel);
            var notifyResult = await provider.OrderPayNotify(task);
            if (notifyResult.Code==(int)ResponseCode.Success)
            {
                await _appNotifyTaskRep.Remove(task);
                return response;
            }
            else
            {
                response.Code = notifyResult.Code;
                response.Message = notifyResult.Message;
                return response;
            }
        }
    }
}
