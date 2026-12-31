using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Mc.Invite.ClientApp.Service.ContractModel.MQ;
using System.Collections.Concurrent;

namespace Mc.Invite.MQ.Service.Job
{
    public abstract class BaseMQSubscribeWithChildJob<TRequest> : BaseMQSubscribeJob
        where TRequest : Mc.Invite.ClientApp.Service.ContractModel.MQ.IMQRequestWithMallID, new()
    {
        /// <summary>
        /// 是否等待当前消息处理完成
        /// </summary>
        private bool IsWaitSendRequest = false;
        public DateTime LastSendTime = DateTime.Now;
        /// <summary>
        /// 批量线程运行
        /// </summary>
        protected bool IsRun = true;
        /// <summary>
        /// 单个消费线程运行
        /// </summary>
        protected bool IsConsume = true;
        /// <summary>
        /// 接收线程
        /// </summary>
        protected readonly Thread ReceiveThread;
        /// <summary>
        /// 消费线程
        /// </summary>
        protected readonly Thread MultipleConsumeThread;
        /// <summary>
        /// 缓存的队列长度限制
        /// </summary>
        protected int RequestQueueSize = 100;
        /// <summary>
        /// 缓存队列
        /// </summary>
        private static ConcurrentQueue<TRequest> RequestQueue = new ConcurrentQueue<TRequest>();

        public BaseMQSubscribeWithChildJob() : base()
        {
            ReceiveThread = new Thread(async () =>
            {
                await ReceiveThreadFunc();
            });
            MultipleConsumeThread = new Thread(async () =>
            {
                await MultipleConsumeThreadFunc();
            });
        }

        public override void Init(string exChange, string routeKey, string queue, string mqConfigName, string jobName, string mallExConfigKey, string connectionString)
        {
            Mc.Util.LocalLog.GetInstance.LogInfo(jobName + "-初始化");
            base.Init(exChange, routeKey, queue, mqConfigName, jobName, mallExConfigKey, connectionString);
        }

        public async override Task Start()
        {
            await base.Start();
            ReceiveThread.Start();
            MultipleConsumeThread.Start();
        }

        /// <summary>
        /// 接收消息
        /// </summary>
        /// <param name="msg"></param>
        /// <returns></returns>
        protected override bool MessageReceived(string msg)
        {
            try
            {
#if DEBUG
                Mc.Util.LocalLog.GetInstance.LogDebug(msg);
#endif
                LastSendTime = DateTime.Now;

                var request = JsonConvert.DeserializeObject<TRequest>(msg);
                if (MallIDs.Contains(request.GetMallID()))
                //if (MallIDs.Contains(requestData.MallID))
                {
                    //定时发送请求时，阻塞队列处理，防止消息丢失
                    if (IsWaitSendRequest == true)
                    {
                        return false;
                    }
                    //存入缓存队列
                    RequestQueue.Enqueue(request);

                }
                else
                {
                    //Mc.Util.LocalLog.GetInstance.LogInfo($"MallID:{requestData.MallID},UID:{requestData.UserID},{JobName},未配置订阅，忽略");
                }
            }
            catch (Exception ex)
            {
                Mc.Util.LocalLog.GetInstance.LogError(ex.Message, ex);
            }
            return true;
        }

        /// <summary>
        /// 发送请求方法
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        protected abstract Task SendRequestTask(TRequest request);

        /// <summary>
        /// 发送请求-包裹异常处理及debug记录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        protected virtual async Task SendRequest(TRequest request)
        {
            try
            {
                await SendRequestTask(request);
            }
            catch (Exception ex)
            {
                Mc.Util.LocalLog.GetInstance.LogError(ex.Message, ex);
            }
#if DEBUG
            var property = request.GetType().GetProperty("UserID");

            if (property != null)
            {
                Mc.Util.LocalLog.GetInstance.LogInfo($"MallID:{request.GetMallID()},UID:{property.GetMethod.Invoke(request, null)},{JobName}, 正确处理");
            }
            else
            {
                Mc.Util.LocalLog.GetInstance.LogInfo($"MallID:{request.GetMallID()},{JobName}, 正确处理");
            }
#endif
        }

        /// <summary>
        /// 接收消息线程-线程主体
        /// </summary>
        /// <returns></returns>
        protected virtual async Task ReceiveThreadFunc()
        {
            while (IsRun)
            {
                await ReceiveTask();
                await Task.Delay(100);
            }
        }

        /// <summary>
        /// 缓存队列线程-线程主体
        /// </summary>
        /// <returns></returns>
        protected virtual async Task MultipleConsumeThreadFunc()
        {
            while (IsRun)
            {
                //最长休息600s，处理积压数据
                for (int i = 0; i < 600; i++)
                {
                    if (IsConsume == false)
                    {
                        await Task.Delay(1000);
                    }
                    if (false == IsRun)
                    {
                        return;
                    }
                }
                await MultipleConsumeTask(10);
                await Task.Delay(100);
            }
        }

        /// <summary>
        /// 接收消息线程-处理方法
        /// </summary>
        /// <param name="flush"></param>
        /// <returns></returns>
        protected virtual async Task ReceiveTask(bool flush = false)
        {
            if (RequestQueue.Count > 0)
            {
                //直接处理一条请求
                if(RequestQueue.TryDequeue(out TRequest request))
                {
                    await SendRequest(request);
                }


                //存储到数据库
                if (RequestQueue.Count > RequestQueueSize || flush == true)
                {
                    IsWaitSendRequest = true;
                    var saveList = new List<TRequest>();
                    //flush一次缓存队列
                    for (int i = 0; i < RequestQueueSize && RequestQueue.Count > 0; i++)
                    {
                        if(RequestQueue.TryDequeue(out TRequest over_request))
                        {
                            saveList.Add(over_request);
                        }
                    }
                    await MP.Business.MQTaskBusiness<TRequest>.SaveTaskList(Queue, saveList);
                    IsWaitSendRequest = false;
                    IsConsume = true;
                }
            }
        }

        /// <summary>
        /// 缓存队列线程-处理方法
        /// </summary>
        /// <param name="taskNum"></param>
        /// <returns></returns>
        protected virtual async Task MultipleConsumeTask(int taskNum)
        {
            //处理多条数据
            var list = await MP.Business.MQTaskBusiness<TRequest>.GetTaskList(Queue, taskNum);
            if (list == null)
            {
                IsConsume = false;
                return;
            }
            await MP.Business.MQTaskBusiness<TRequest>.RemoveTaskList(list.Select(o => o.Key));
            var taskList = new List<Task>();
            foreach (var item in list)
            {
                taskList.Add(SendRequest(item.Value));
            }
            await Task.WhenAll(taskList.ToArray());
        }

        protected virtual void FlushTask()
        {
            ReceiveTask(true).Wait();
        }

        public override void Stop()
        {
            base.Stop();
            FlushTask();
        }
    }
}
