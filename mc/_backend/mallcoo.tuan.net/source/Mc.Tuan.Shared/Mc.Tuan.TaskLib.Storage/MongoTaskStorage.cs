using Mc.Tuan.TaskLib.Abstract;
using Mc.Tuan.TaskLib.Storage.Mongo;
using Mc.Tuan.Util;
using Microsoft.Extensions.DependencyInjection;

namespace Mc.Tuan.TaskLib.Storage
{

    [DependencyIoc(typeof(ITaskStorage), "Mc.Tuan.TaskLib.Storage.MongoTaskStorage,Mc.Tuan.TaskLib.Storage")]
    public class MongoTaskStorage : ITaskStorage
    {
        TaskRepository _repository = null;
        public MongoTaskStorage()
        {
            _repository = GlobalAppContext.ServiceProvider.GetRequiredService<TaskRepository>();
        }

        public bool SaveTaskInfo(TaskInfo info, TaskTimerConfig timerConfig, TaskStorageConfig storageConfig)
        {
            TaskEntity entity = CreateEntity(info, timerConfig);
            if (entity == null)
                return false;
            string collectionName = null;
            if (storageConfig.Isolated)
                collectionName = info.Key;
            return _repository.InsertTask(entity, collectionName);
        }

        public void Dispose()
        {
            try
            {
                if (_repository != null)
                    _repository.Dispose();
            }
            catch { }
        }

        public async Task<bool> SaveTaskInfoAsync(TaskInfo info, TaskTimerConfig timerConfig, TaskStorageConfig storageConfig)
        {
            TaskEntity entity = CreateEntity(info, timerConfig);
            if (entity == null)
                return false;
            string collectionName = null;
            if (storageConfig.Isolated)
                collectionName = info.Key;
            return await _repository.InsertTaskAsync(entity, collectionName);
        }

        public async Task<List<TaskRunInfo>> GetPreparedTasksAsync(DateTime cutTime, int count, string collectionName = null)
        {
            DateTime now = DateTime.Now;
            List<TaskEntity> entityList = await _repository.GetPreparedEntitysAsync(cutTime, now, count, collectionName);
            if (entityList == null || entityList.Count == 0)
                return null;
            List<TaskRunInfo> result = new List<TaskRunInfo>(entityList);
            return result;
        }

        public void DisposeTask(TaskRunInfo runInfo, TaskStorageConfig storageConfig)
        {
            //if (storageConfig.Durable)
            //{
            //    _repository.DisposeTask(runInfo.RunId, storageConfig.Key);
            //    return;
            //}

            if (storageConfig.Isolated)
            {
                 //_repository.Delete(runInfo.RunId, storageConfig.Key);
                _repository.FindOneAndDelete(runInfo.RunId,storageConfig.Key);
            }
            else
            {
                //_repository.Delete(runInfo.RunId);
                _repository.FindOneAndDelete(runInfo.RunId);
            }
        }

        public void OnTaskRun(string key, Func<TaskRunInfo, bool> taskRunner)
        {
        }

        public void RetryTask(TaskRunInfo task, TaskStorageConfig storageConfig)
        {
            if (task.RetryInterval <= 0)
                return;
            task.RunTime = DateTime.Now.AddSeconds(task.RetryInterval);
            task.RetryCount++;
            task.Locked = false;
            if (task.Key == TaskConstant.DeliveryCouponTaskKey)
            {
                task.RunTime = DateTime.Now.AddSeconds(task.RetryInterval * task.RetryCount);
            }
            if (storageConfig.Isolated)
                _repository.Retry(task.RunId, task.RunTime, task.Errors,storageConfig.Key);
            else
                _repository.Retry(task.RunId, task.RunTime,task.Errors);
        }

        TaskEntity CreateEntity(TaskInfo info, TaskTimerConfig timerConfig)
        {
            TaskEntity entity = new TaskEntity();
            entity.Populate(info, timerConfig);
            entity.ExpireTime = entity.GetExpireTime();
            if (entity.ExpireTime != null && entity.RunTime >= entity.ExpireTime.Value)
                return null;
            return entity;
        }
    }
}
