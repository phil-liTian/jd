using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity.TaskModel;
using Mc.PayCenter.IService;
using Mc.PayCenter.Util;
using Quartz;

namespace Mc.PayCenter.JobService
{
    public class ConsumeBonusJob : DistributeJob
    {
        readonly IConsumeBonusTaskRepository _repository;
        readonly IPaPayOffLineService _service;
        readonly Log _log;
        static bool _isExecuting = false;
        static int _currentTaskCount = 0;
        static readonly AutoResetEvent AutoReset = new AutoResetEvent(false);
        static int pageSize = 100;
        public ConsumeBonusJob()
        {

            var _services = GlobalAppContext.ServicesCollection;
            _repository = ObjectFactory.GetInstance<IConsumeBonusTaskRepository>(_services);
            _service = ObjectFactory.GetInstance<IPaPayOffLineService>(_services);
            _log = new Log(nameof(ConsumeBonusJob));
        }

        public override async Task DistributeExecute(IJobExecutionContext context)
        {
            if (_isExecuting)
                return;
            _isExecuting = true;
#if DEBUG
            _log.Info($"{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}  {context.JobDetail.Description} 开始执行");
#endif
            try
            {
                string lastId = "";

                //如果当前任务数已超过100，则等待执行完一个任务
                if (_currentTaskCount >= pageSize)
                    AutoReset.WaitOne();
                //取出数据
                var list = await _repository.GetWattingTask(pageSize-_currentTaskCount, lastId);
                //如果有数据，就开始丢入线程池
                if (list.Any())
                {
                    foreach (var order in list)
                    {
                        //增加任务计数器
                        Interlocked.Increment(ref _currentTaskCount);
                        ThreadPool.QueueUserWorkItem(GetConsumeBonus, order);
                        //Excetue(order);
                    }
                   // lastId = list.Last().ID;
                }
                //while (_currentTaskCount != 0)
                //{
                //    Thread.Sleep(200);
                //}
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
        private async void GetConsumeBonus(object order)
        {
            var task = order as ConsumeBonusTask;
            if (task == null)
                return;
            try
            {
                await _service.GetConsumeBonus(task);
            }
            catch (Exception ex)
            {
                _log.Error(ex);
            }
            finally
            {
                //任务执行完成或异常，减计数器，并通知主线程可以继续放入任务到线程池
                Interlocked.Decrement(ref _currentTaskCount);
                AutoReset.Set();
            }
        }
    }
}
