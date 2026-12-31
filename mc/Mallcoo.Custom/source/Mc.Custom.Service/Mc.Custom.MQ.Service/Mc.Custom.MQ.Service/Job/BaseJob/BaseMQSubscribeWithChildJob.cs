using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.MQ;
using Mc.Custom.Entity.MQ;

namespace Mc.Custom.MQ.Service.Job
{
    /// <summary>
    /// 带子任务的订阅
    /// </summary>
    /// <typeparam name="TRequest"></typeparam>
    /// <typeparam name="TRequestModel"></typeparam>
    /// <typeparam name="TResponse"></typeparam>
    public abstract class BaseMQSubscribeWithChildJob<TRequest, TRequestModel, TResponse> : BaseMQSubscribeJobUseMallType<TRequest, TRequestModel, TResponse>
        where TRequestModel : IMQMessageModel
        where TRequest : MQBaseRequest<TRequestModel>, new()
        where TResponse : ResponseModel
    {
        /// <summary>
        /// 是否等待当前消息处理完成
        /// </summary>
        private bool IsWaitSendRequest = false;
        /// <summary>
        /// 批量线程运行
        /// </summary>
        protected bool IsRun = true;
        /// <summary>
        /// 消费线程运行
        /// </summary>
        protected bool IsConsume = true;
        ///// <summary>
        ///// 接收线程
        ///// </summary>
        //protected readonly Thread ReceiveThread;
        /// <summary>
        /// 消费线程
        /// </summary>
        protected readonly Thread MultipleConsumeThread;
        ///// <summary>
        ///// 缓存队列触发长度
        ///// </summary>
        //protected int RequestQueueSize = 100;
        ///// <summary>
        ///// 缓存队列
        ///// </summary>
        //private static Queue<TRequest> RequestQueue = new Queue<TRequest>();
        ///// <summary>
        ///// 记录队列触发长度
        ///// </summary>
        //protected int RecordLogQueueSize = 100;
        ///// <summary>
        ///// 记录队列
        ///// </summary>
        //private static Queue<CustomMQRecordLog<TRequest>> recordLogQueue = new Queue<CustomMQRecordLog<TRequest>>();
        const string RedisKey_MultipleConsumeThreadPool_Header = "CustomMQService_MultipleConsumeThreadPool_";
        protected string RedisKey_MultipleConsumeThreadPool { get { return RedisKey_MultipleConsumeThreadPool_Header + MQConfigName; } }
        /// <summary>
        /// 消费线程标识 - 用于分布式调度
        /// </summary>
        protected string MultipleConsumeThreadGUID = Guid.NewGuid().ToString();
        /// <summary>
        /// 消费线程标识过期时间
        /// </summary>
        protected TimeSpan RedisKey_MultipleConsumeThreadPool_Expired = new TimeSpan(0, 0, 20);

        public BaseMQSubscribeWithChildJob() : base()
        {
            //ReceiveThread = new Thread(async () =>
            //{
            //    await ReceiveThreadFunc();
            //});
            MultipleConsumeThread = new Thread(async () =>
            {
                await MultipleConsumeThreadFunc();
            });
        }

        public override void Init(string exChange, string routeKey, string queue, string mqConfigName, string jobName, string mallExConfigKey, string connectionString)
        {
            base.Init(exChange, routeKey, queue, mqConfigName, jobName, mallExConfigKey, connectionString);
            //ReceiveThread.Start();
            MultipleConsumeThread.Start();
        }

        /// <summary>
        /// 接收消息
        /// </summary>
        /// <param name="msg"></param>
        /// <returns></returns>
        protected override bool MessageReceived(string msg)
        {
            bool logFlag = true;
            var record = new CustomMQRecordLog<TRequestModel>()
            {
                QueueName = Queue,
                MsgData = msg,
                CreateTime = DateTime.Now,
            };
            try
            {
                var requestData = JsonConvert.DeserializeObject<TRequestModel>(msg);
                if (MallTypes.ContainsKey(requestData.GetMallID()))
                //if (MallIDs.Contains(requestData.MallID))
                {
                    record.Data = requestData;
                    record.MallID = requestData.GetMallID();
                    record.UID = requestData.GetUID();
                    foreach (var item in MallTypes[requestData.GetMallID()])
                    {

                        string mallType = item;
                        //record.MallType = mallType;
                        //定时发送请求时，阻塞队列处理，防止消息丢失
                        if (IsWaitSendRequest == true)
                        {
                            return false;
                        }
                        //存入缓存表
                        var _request = new TRequest()
                        {
                            MallType = mallType,
                            Data = requestData
                        };
                        MP.Business.MQTaskBusiness<TRequest>.SaveTask(Queue, _request);
                        IsConsume = true;
                        //RequestQueue.Enqueue(_request);
                        //RecordLogQueueEnqueue(_request, msg);
                    }
                }
                else
                {
                    logFlag = false;
                    //Mc.Util.LocalLog.GetInstance.LogInfo($"MallID:{requestData.MallID},UID:{requestData.UserID},{JobName},未配置订阅，忽略");
                }
            }
            catch (Exception ex)
            {
                var basic = GetBasicMQMessageModel(msg);
                if (record.MallID == 0)
                {
                    record.MallID = basic.GetMallId();
                }
                if (record.UID == 0)
                {
                    record.UID = basic.GetUserId();
                }
                //异常直接上抛
                throw ex;
            }
            finally
            {
                if (logFlag == true)
                {
                    //直接入记录库
                    MP.Business.MQ.CustomMQRecordLogBusiness<TRequestModel>.Save(record).GetAwaiter().GetResult();
                }
            }
            return true;
        }

        ///// <summary>
        ///// 接收消息线程-线程主体
        ///// </summary>
        ///// <returns></returns>
        //protected virtual async Task ReceiveThreadFunc()
        //{
        //    while (IsRun)
        //    {
        //        await ReceiveTask();
        //        await Task.Delay(100);
        //    }
        //}

        /// <summary>
        /// 缓存队列线程-线程主体
        /// </summary>
        /// <returns></returns>
        protected virtual async Task MultipleConsumeThreadFunc()
        {
            //初始化注册线程标识 - 强制最后启动的生效
            Mc.Util.LocalLog.GetInstance.LogInfo($"{JobName}-注册缓存队列处理服务-{MultipleConsumeThreadGUID}");
            await Util.RedisServiceClient.CacheInstance.SetAsync(RedisKey_MultipleConsumeThreadPool, MultipleConsumeThreadGUID, RedisKey_MultipleConsumeThreadPool_Expired);
            while (IsRun)
            {
                //最长休息10s，处理积压数据
                for (int i = 0; i < 10; i++)
                {
                    if (false == IsRun)
                    {
                        return;
                    }
                    if (IsConsume == false)
                    {
                        await Task.Delay(1000);
                    }
                    else
                    {
                        break;
                    }
                }
                await MultipleConsumeTask(30);
                await Task.Delay(100);
            }
        }

        ///// <summary>
        ///// 接收消息线程-处理方法
        ///// </summary>
        ///// <param name="flush"></param>
        ///// <returns></returns>
        //protected virtual async Task ReceiveTask(bool flush = false)
        //{
        //    if (RequestQueue.Count > 0)
        //    {
        //        //直接处理一条请求
        //        var request = RequestQueue.Dequeue();

        //        await SendRequest(request);


        //        //存储到数据库
        //        if (RequestQueue.Count > RequestQueueSize || flush == true)
        //        {
        //            IsWaitSendRequest = true;
        //            do
        //            {
        //                var saveList = new List<TRequest>();
        //                //flush一次缓存队列
        //                for (int i = 0; i < RequestQueueSize && RequestQueue.Count > 0; i++)
        //                {
        //                    saveList.Add(RequestQueue.Dequeue());
        //                }
        //                await MP.Business.MQTaskBusiness<TRequest>.SaveTaskListAsync(Queue, saveList);
        //            }//清空缓存模式
        //            while (flush == true && RequestQueue.Count > 0);

        //            IsConsume = true;
        //        }
        //    }
        //    ////存储记录
        //    //if (recordLogQueue.Count > 0)
        //    //{
        //    //    if (recordLogQueue.Count > RecordLogQueueSize || flush == true)
        //    //    {
        //    //        IsWaitSendRequest = true;
        //    //        do
        //    //        {
        //    //            var saveList = new List<CustomMQRecordLog<TRequest>>();
        //    //            //flush一次缓存队列
        //    //            for (int i = 0; i < RecordLogQueueSize && recordLogQueue.Count > 0; i++)
        //    //            {
        //    //                saveList.Add(recordLogQueue.Dequeue());
        //    //            }
        //    //            await MP.Business.MQ.CustomMQRecordLogBusiness<TRequest>.SaveList(saveList);
        //    //        }//清空缓存模式
        //    //        while (flush == true && RequestQueue.Count > 0);
        //    //    }
        //    //}
        //    IsWaitSendRequest = false;
        //}

        /// <summary>
        /// 缓存队列线程-处理方法
        /// </summary>
        /// <param name="taskNum"></param>
        /// <returns></returns>
        protected virtual async Task MultipleConsumeTask(int taskNum)
        {
            //验证是否由当前线程处理
            var threadId = await Util.RedisServiceClient.CacheInstance.GetAsync<string>(RedisKey_MultipleConsumeThreadPool);
            if (threadId == null)
            {
                await Util.RedisServiceClient.CacheInstance.SetAsync(RedisKey_MultipleConsumeThreadPool, MultipleConsumeThreadGUID, RedisKey_MultipleConsumeThreadPool_Expired);
                Mc.Util.LocalLog.GetInstance.LogInfo($"{JobName}-注册缓存队列处理服务-{MultipleConsumeThreadGUID}");
                return;
            }
            if (threadId != MultipleConsumeThreadGUID)
            {
                return;
            }
            //更新线程标识有效期
#if DEBUG
            Mc.Util.LocalLog.GetInstance.LogInfo($"{JobName}-刷新缓存队列处理服务-{MultipleConsumeThreadGUID}");
#endif
            await Util.RedisServiceClient.CacheInstance.SetAsync(RedisKey_MultipleConsumeThreadPool, MultipleConsumeThreadGUID, RedisKey_MultipleConsumeThreadPool_Expired);

            //处理多条数据
            var list = await MP.Business.MQTaskBusiness<TRequest>.GetTaskList(Queue, taskNum);
            if (list == null || list.Count() == 0)
            {
                IsConsume = false;
                return;
            }
#if DEBUG
            Mc.Util.LocalLog.GetInstance.LogInfo($"{JobName}-准备处理缓存数据-{list.Count()}条");
#endif
            var taskList = new List<Task>();
            foreach (var item in list)
            {
                taskList.Add(SendRequest(item.Value));
            }
            await Task.WhenAll(taskList.ToArray());
            //处理后再删除
            await MP.Business.MQTaskBusiness<TRequest>.RemoveTaskList(list.Select(o => o.Key));
#if DEBUG
            Mc.Util.LocalLog.GetInstance.LogInfo($"{JobName}-已处理缓存数据-{list.Count()}条");
#endif
        }

        ///// <summary>
        ///// 入记录队列
        ///// </summary>
        ///// <param name="request"></param>
        ///// <param name="msg"></param>
        //protected virtual void RecordLogQueueEnqueue(TRequest request, string msg)
        //{
        //    recordLogQueue.Enqueue(new CustomMQRecordLog<TRequest>()
        //    {
        //        MallID = request.Data.GetMallID(),
        //        UID = request.Data.GetUID(),
        //        MallType = request.MallType,
        //        QueueName = Queue,
        //        MsgData = msg,
        //        Data = request,
        //        CreateTime = DateTime.Now,
        //    });
        //}

        //protected virtual void FlushTask()
        //{
        //    ReceiveTask(true).Wait();
        //}

        public override void Stop()
        {
            base.Stop();
            //FlushTask();
        }
    }

    /// <summary>
    /// 带子任务的订阅 - NoResult
    /// </summary>
    /// <typeparam name="TRequest"></typeparam>
    /// <typeparam name="TRequestModel"></typeparam>
    public abstract class BaseMQSubscribeWithChildJob<TRequest, TRequestModel> : BaseMQSubscribeWithChildJob<TRequest, TRequestModel, MQNoResultResponse>
        where TRequestModel : IMQMessageModel
        where TRequest : MQBaseRequest<TRequestModel>, new()
    {

    }
}
