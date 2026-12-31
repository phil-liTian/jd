using Mc.Tuan.TaskLib.Abstract;
using Mc.Tuan.TaskLib.RabbitMQ;
using Mc.Tuan.Util;
using Microsoft.Extensions.DependencyInjection;

namespace Mc.Tuan.TaskLib.Storage
{
    public class MQAndMongoTaskStorage : ITaskStorage
    {
        MQTaskStorage _mqStorage = null;
        MongoTaskStorage _mongoStorage = null;
        public MQAndMongoTaskStorage()
        {
            _mqStorage = GlobalAppContext.ServiceProvider.GetRequiredService<MQTaskStorage>();
            _mongoStorage = GlobalAppContext.ServiceProvider.GetRequiredService<MongoTaskStorage>();
        }
        public void Dispose()
        {
            _mqStorage.Dispose();
            _mongoStorage.Dispose();
        }

        public void DisposeTask(TaskRunInfo task, TaskStorageConfig storageConfig)
        {
            _mqStorage.DisposeTask(task, storageConfig);
            _mongoStorage.DisposeTask(task, storageConfig);
        }

        public void OnTaskRun(string key, Func<TaskRunInfo, bool> taskRunner)
        {
            _mqStorage.OnTaskRun(key, taskRunner);
            _mongoStorage.OnTaskRun(key, taskRunner);
        }

        public void RetryTask(TaskRunInfo task, TaskStorageConfig storageConfig)
        {
            _mqStorage.RetryTask(task, storageConfig);
            _mongoStorage.RetryTask(task, storageConfig);
        }

        public bool SaveTaskInfo(TaskInfo info, TaskTimerConfig timerConfig, TaskStorageConfig storageConfig)
        {
            return _mqStorage.SaveTaskInfo(info, timerConfig, storageConfig) | _mongoStorage.SaveTaskInfo(info, timerConfig, storageConfig);
        }

        public async Task<bool> SaveTaskInfoAsync(TaskInfo info, TaskTimerConfig timerConfig, TaskStorageConfig storageConfig)
        {
            var t1 = await _mqStorage.SaveTaskInfoAsync(info, timerConfig, storageConfig);
            var t2 = await _mongoStorage.SaveTaskInfoAsync(info, timerConfig, storageConfig);
            return t1 | t2;
        }
    }
}
