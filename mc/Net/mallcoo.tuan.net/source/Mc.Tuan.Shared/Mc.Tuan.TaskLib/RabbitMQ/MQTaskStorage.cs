using Mc.Tuan.Config;
using Mc.Tuan.TaskLib.Abstract;
using Mc.Tuan.Util;
using Microsoft.Extensions.DependencyInjection;
using Newtonsoft.Json;

namespace Mc.Tuan.TaskLib.RabbitMQ
{
    public class MQTaskStorage : ITaskStorage
    {
        TaskCenter _taskCenter = null;
        Log _log = new Log("MQTaskStorage");
        bool _disposed = false;

        public MQTaskStorage()
        {
            _taskCenter = GlobalAppContext.ServiceProvider.GetRequiredService<TaskCenter>();
        }



        public void DisposeTask(TaskRunInfo task, TaskStorageConfig storageConfig)
        {
        }

        public void OnTaskRun(string key, Func<TaskRunInfo, bool> taskRunner)
        {
            SubscribeMQTask(key, taskRunner);
        }

        public void RetryTask(TaskRunInfo task, TaskStorageConfig storageConfig)
        {
        }

        public bool SaveTaskInfo(TaskInfo info, TaskTimerConfig timerConfig, TaskStorageConfig storageConfig)
        {
            try
            {
                return SendToQueue(info, timerConfig, storageConfig);
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> SaveTaskInfoAsync(TaskInfo info, TaskTimerConfig timerConfig, TaskStorageConfig storageConfig)
        {
            try
            {
                return SendToBuff(info, timerConfig, storageConfig);
            }
            catch
            {
                return false;
            }
        }

        bool SendToBuff(TaskInfo info, TaskTimerConfig timerConfig, TaskStorageConfig storageConfig)
        {
            TaskRunInfo runInfo = new TaskRunInfo();
            runInfo.Populate(info, timerConfig);
            //if (timerConfig.Delay > 0)
            //    mqClient.Producer.SendDelayToBuff(runInfo, info.Key);
            //else
            //    mqClient.Producer.SendToBuff(runInfo, info.Key);

            if (timerConfig.Delay > 0)
                //TODO延迟发送，写入消息队列
                 TuanMQClient.Instance.MqClient.Send(runInfo, info.Key);
            else
                 TuanMQClient.Instance.MqClient.Send(runInfo, info.Key);
            return true;
        }

        bool SendToQueue(TaskInfo info, TaskTimerConfig timerConfig, TaskStorageConfig storageConfig)
        {

            TaskRunInfo runInfo = new TaskRunInfo();
            runInfo.Populate(info, timerConfig);
            if (timerConfig.Delay > 0)
                //TODO延迟发送，写入消息队列
                return TuanMQClient.Instance.MqClient.Send(runInfo, info.Key);
            else
                return TuanMQClient.Instance.MqClient.Send(runInfo, info.Key);
        }
        void SubscribeMQTask(string key, Func<TaskRunInfo, bool> taskRunner)
        {
            try
            {
                if (!ConfigContainer.SubscribeMQ)
                    return;

                bool subSuccess = TuanBiMQClient.Instance.MqClient.Recived(key, OnMQTaskRun);
                if (!subSuccess)
                    _log.Error("SubscribeMQTask failed, " + key);
            }
            catch (Exception ex)
            {
                _log.Error(ex);
            }
        }
        bool OnMQTaskRun(string message)
        {
            bool success = false;
            try
            {
                success = _taskCenter.RunTask(JsonConvert.DeserializeObject<TaskRunInfo>(message));
            }
            catch (Exception ex)
            {
                _log.Error(ex);
            }
            return success;
        }

       /// <summary>
        /// 
        /// </summary>
        /// <param name="info"></param>
        /// <param name="timerConfig"></param>
        /// <returns></returns>
        public bool SendCustomMessageToQueue(TaskInfo info, TaskTimerConfig timerConfig)
        {
            try
            {
                return SendContextToQueue(info, timerConfig);
            }
            catch
            {
                return false;
            }
        }


        /// <summary>
        /// 添加上下文到消息队列
        /// </summary>
        /// <param name="info"></param>
        /// <param name="timerConfig"></param>
        /// <returns></returns>
        bool SendContextToQueue(TaskInfo info, TaskTimerConfig timerConfig)
        {
            if (info.IsUseExchange)
            {
                return TuanBiMQClient.Instance.MqClient.Publish(info.Context, info.RouteKey, info.Key);
            }
            else
            {
                if (timerConfig.Delay > 0)
                {
                    //TODO延迟发送，写入消息队列
                    return TuanBiMQClient.Instance.MqClient.Send(info.Context, info.Key);
                }
                else
                {
                    return TuanBiMQClient.Instance.MqClient.Send(info.Context, info.Key);
                }
            }
        }

        public void Dispose()
        {
            throw new NotImplementedException();
        }
    }
}
