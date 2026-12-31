using Mc.PayCenter.Data;
using Mc.PayCenter.Util;
using Quartz;

namespace Mc.PayCenter.JobService
{
    /// <summary>
    /// 关闭订单任务
    /// </summary>
    [DisallowConcurrentExecution]
    public class OrderCloseJob : DistributeJob
    {
        readonly IPaymentOrderRepository _repository;
        readonly Log _log;
        static bool _isExecuting = false;
        public OrderCloseJob()
        {
            var _services = GlobalAppContext.ServicesCollection;
            _repository =ObjectFactory.GetInstance<IPaymentOrderRepository>(_services);
            _log = new Log(nameof(OrderCloseJob));
        }

        public  override async Task DistributeExecute(IJobExecutionContext context)
        {
            if (_isExecuting)
                return;
            _isExecuting = true;
            try
            {
                await _repository.CloseOrderAsync();
            }
            catch (Exception ex)
            {
                _log.Error(ex);
            }
            finally
            {
                _isExecuting = false;
            }
        }
    }
}
