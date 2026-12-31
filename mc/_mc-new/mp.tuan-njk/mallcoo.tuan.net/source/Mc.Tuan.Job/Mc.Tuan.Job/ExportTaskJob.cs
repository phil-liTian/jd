using Mc.Tuan.Entity.TaskModel;
using Mc.Tuan.Job.ExportProviders;
using Mc.Tuan.Repository.Abstract;
using Mc.Tuan.Util;
using Microsoft.Extensions.DependencyInjection;
using Quartz;

namespace Mc.Tuan.Job
{
    [DisallowConcurrentExecution]
    [DependencyIoc(typeof(ExportTaskJob))]
    public class ExportTaskJob : DistributeJob
    {
        readonly IExportTaskRepository _repository;
        static bool _running = false;
        static Log _log = new Log(nameof(MessageSendJob));
        public ExportTaskJob()
        {
            _repository = GlobalAppContext.ServiceProvider.GetRequiredService<IExportTaskRepository>();
        }

        const int TaskLimit = 1;
        public override async Task DistributeExecute(IJobExecutionContext context)
        {
            if (_running)
                return;
            _running = true;
            try
            {
                //修改逻辑，每次进行一条数据导出
                var list = await _repository.GetPreTasks(TaskLimit);
                if (list.Any() && list.Count() > 0)
                {
                    //Task.WaitAll(list.Select(DoWork).ToArray());
                    await DoWork(list[0]);
                }
            }
            catch (Exception ex)
            {
                _log.Error(ex);
            }
            finally
            {
                _running = false;
            }
        }

        async Task DoWork(ExportTask task)
        {
            try
            {
                var provider = ExportProviderContainer.GetProvider(task.ExportType);
                var url = await provider.Export(task.QueryModel,task.CreatorId);
                task.Success(url);
                await _repository.UpdateTask(task);
            }
            catch (Exception ex)
            {
                _log.Error(ex);
                task.Failed(ex.Message);
                await _repository.UpdateTask(task);
            }
        }
    }
}
