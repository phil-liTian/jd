using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Enum;
using Mc.PayCenter.JobService.ExportProviders;
using Mc.PayCenter.Util;
using Quartz;

namespace Mc.PayCenter.JobService
{
    [DisallowConcurrentExecution]
    public class ExportTaskJob:DistributeJob
    {
        readonly IExportTaskRepository _repository;
        static bool _running = false;
        static Log _log = new Log(nameof(ExportTaskJob));

        /// <summary>
        /// 执行失败重试次数
        /// </summary>
        readonly int _retryCount =5;
        readonly Microsoft.Extensions.DependencyInjection.IServiceCollection services;

        public ExportTaskJob()
        {
            var _services = GlobalAppContext.ServicesCollection;
            _repository = ObjectFactory.GetInstance<IExportTaskRepository>(_services);
            services = _services;
        }

        const int TaskLimit = 100;
        public override async Task DistributeExecute(IJobExecutionContext context)
        {
            if (_running)
                return;
            _running = true;
            try
            {
                var list = await _repository.GetPreTasks(TaskLimit);
                if (list.Any())
                {
                    Task.WaitAll(list.Select(DoWork).ToArray());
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
                var provider = ExportProviderContainer.GetProvider(services,task.ExportTaskType);
                var url = await provider.Export(task.FilterExp);

                if (!string.IsNullOrEmpty(url))
                {
                    task.DownloadUrl = url;
                    task.ExportInTime = DateTime.Now;
                    task.Status = ExportTaskStatus.ExportSuccess;
                    task.Desc = "导出成功";
                }
                else
                {
                    task.Status = ExportTaskStatus.Failure;
                    task.Desc = "查询无数据";
                }

                await _repository.ExportInsertOrUpdateAsync(task, null, false);
            }
            catch (Exception ex)
            {
                task.RetriedTimes++;

                _log.Error(ex);
                //失败重试次数
                if (task.RetriedTimes > _retryCount)
                {
                    task.Status = ExportTaskStatus.Failure;
                }
                try
                {
                    ExportRecord record = new ExportRecord();
                    record.Status = task.Status;
                    record.ExcuteTime = DateTime.Now;
                    record.FailReason = ex.Message;

                    if (task.DownloadRecord == null || task.DownloadRecord.Count == 0)
                    {
                        task.DownloadRecord = new System.Collections.Generic.List<ExportRecord>();
                    }
                    task.DownloadRecord.Add(record);
                    await _repository.ExportInsertOrUpdateAsync(task, record, false);
                }
                catch (Exception ex1)
                {
                    _log.Error(ex1);
                }
            }
        }

        private int GetRetryCount(ExportTaskType exportTaskType)
        {
            switch (exportTaskType)
            {
                case ExportTaskType.OfflineOrder:
                case ExportTaskType.OfflineRefund:
                    return 5;
                default:
                    return 5;
            }
        }

    }
}
