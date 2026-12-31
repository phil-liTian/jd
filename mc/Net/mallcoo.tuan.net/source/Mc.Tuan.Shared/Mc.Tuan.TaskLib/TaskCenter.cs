using Mc.Tuan.TaskLib.Abstract;
using Mc.Tuan.Util;

namespace Mc.Tuan.TaskLib
{
    /// <summary>
    /// 任务中心
    /// </summary>
    public class TaskCenter : IDisposable
    {
        Dictionary<string, TaskRegisterInfo> _registerDict = new Dictionary<string, TaskRegisterInfo>();
        Log _log = new Log("TaskCenter");

        /// <summary>
        /// 注册任务配置
        /// </summary>
        /// <param name="timerConfig"></param>
        /// <param name="storageConfig"></param>
        public void Register(TaskTimerConfig timerConfig, TaskStorageConfig storageConfig)
        {
            if (timerConfig == null || storageConfig == null)
                throw new ArgumentNullException("timerConfig||storageConfig");
            if (string.IsNullOrEmpty(timerConfig.Key))
                throw new ArgumentNullException("timerConfig.Key");
            if (string.IsNullOrEmpty(storageConfig.Key))
                throw new ArgumentNullException("storageConfig.Key");
            if (string.IsNullOrEmpty(storageConfig.StorageType))
                throw new ArgumentNullException("storageConfig.StorageType");
            string key = timerConfig.Key;
            if (key != storageConfig.Key)
                throw new ArgumentException("timerConfig.Key diff from storageConfig.Key");
            ITaskStorage storage = ObjectFactory.GetInstance<ITaskStorage>(GlobalAppContext.ServicesCollection,storageConfig.StorageType);
            if (storage == null)
                throw new ArgumentException(string.Format("create IStorage failed, {0}", storageConfig.StorageType));
            TaskRegisterInfo registerInfo = new TaskRegisterInfo();
            registerInfo.Key = key;
            registerInfo.StorageConfig = storageConfig;
            registerInfo.TimerConfig = timerConfig;
            registerInfo.Storage = storage;
            lock (_registerDict)
            {
                if (_registerDict.ContainsKey(key))
                    _registerDict[key] = registerInfo;
                else
                    _registerDict.Add(key, registerInfo);
            }
        }

        /// <summary>
        /// 异步创建任务
        /// </summary>
        /// <param name="taskInfo"></param>
        /// <returns></returns>
        public async Task<bool> CreateTaskAsync(TaskInfo taskInfo)
        {
            if (taskInfo == null || string.IsNullOrEmpty(taskInfo.Key))
                return false;
            if (!_registerDict.ContainsKey(taskInfo.Key))
                return false;
            TaskRegisterInfo registerInfo = _registerDict[taskInfo.Key];
            return await registerInfo.Storage.SaveTaskInfoAsync(taskInfo, registerInfo.TimerConfig, registerInfo.StorageConfig);
        }
        public bool CreateTask(TaskInfo taskInfo)
        {
            if (taskInfo == null || string.IsNullOrEmpty(taskInfo.Key))
                return false;
            if (!_registerDict.ContainsKey(taskInfo.Key))
                return false;
            TaskRegisterInfo registerInfo = _registerDict[taskInfo.Key];
            return registerInfo.Storage.SaveTaskInfo(taskInfo, registerInfo.TimerConfig, registerInfo.StorageConfig);
        }

        /// <summary>
        /// 新天地自动化营销，添加至消息队列
        /// </summary>
        /// <param name="taskInfo"></param>
        /// <returns></returns>
        public bool SendAutomateMarketTaskToQueue(TaskInfo taskInfo)
        {
            if (taskInfo == null || string.IsNullOrEmpty(taskInfo.Key))
                return false;
            if (!_registerDict.ContainsKey(taskInfo.Key))
                return false;
            TaskRegisterInfo registerInfo = _registerDict[taskInfo.Key];

            RabbitMQ.MQTaskStorage storage = new RabbitMQ.MQTaskStorage();

          return  storage.SendCustomMessageToQueue(taskInfo, registerInfo.TimerConfig);
        }



        /// <summary>
        /// 注册任务运行
        /// </summary>
        /// <param name="key"></param>
        /// <param name="taskRunner"></param>
        /// <returns></returns>
        public bool OnTaskRun(string key, Func<TaskRunInfo, bool> taskRunner)
        {
            if (!_registerDict.ContainsKey(key))
            {
                throw new InvalidOperationException("请先调用Register方法");
            }
            var regInfo = _registerDict[key];
            regInfo.Runner = taskRunner;
            regInfo.Storage.OnTaskRun(key, taskRunner);
            return true;
        }

        public void DisposeTask(TaskRunInfo task)
        {
            TaskRegisterInfo registerInfo = _registerDict[task.Key];
            registerInfo.Storage.DisposeTask(task, registerInfo.StorageConfig);
        }

        public bool RunTask(TaskRunInfo task)
        {
            bool success = false;
            TaskRegisterInfo registerInfo = _registerDict[task.Key];
            if (registerInfo.Runner != null)
            {
                try
                {
                    success = registerInfo.Runner(task);
                }
                catch (Exception ex)
                {
                    if (task.Errors == null)
                        task.Errors = new List<string>();
                    while (ex.InnerException != null)
                    {
                        ex = ex.InnerException;
                    }
                    if (!task.Errors.Contains(ex.Message))
                        task.Errors.Add(ex.Message);
                    _log.Error(ex);
                }
            }
            if (success || task.RetryInterval <= 0 || task.IsExpire())
                registerInfo.Storage.DisposeTask(task, registerInfo.StorageConfig);
            else
                registerInfo.Storage.RetryTask(task, registerInfo.StorageConfig);
            return success;
        }

        public void Dispose()
        {
            foreach (var key in _registerDict.Keys)
            {
                TaskRegisterInfo rInfo = _registerDict[key];
                try
                {
                    rInfo.Storage.Dispose();
                }
                catch { }
            }
        }

        class TaskRegisterInfo
        {
            public string Key { get; set; }

            public TaskTimerConfig TimerConfig { get; set; }

            public TaskStorageConfig StorageConfig { get; set; }

            public ITaskStorage Storage { get; set; }

            public Func<TaskRunInfo, bool> Runner { get; set; }
        }
    }
}
