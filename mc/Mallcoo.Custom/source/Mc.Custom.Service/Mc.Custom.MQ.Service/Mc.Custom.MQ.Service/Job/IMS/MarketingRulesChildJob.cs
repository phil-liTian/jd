using Mc.Custom.ClientApp.Service.ContractModel.MQ;
using Mc.Custom.MP.Business;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Mc.Custom.MQ.Service.Job
{
    public static class MarketingRulesChildJob
    {
        public const string TaskType = "IMS_MarketingRule";
        private static bool IsRun = true, IsConsume = true;
        private static Queue<MQMarketingRuleActiveRequest> taskQueue = new Queue<MQMarketingRuleActiveRequest>();
        /// <summary>
        /// 接收线程
        /// </summary>
        private static readonly Thread ReceiveThread;
        /// <summary>
        /// 消费线程
        /// </summary>
        private static readonly Thread ConsumeThread;
        /// <summary>
        /// 缓存的队列长度限制
        /// </summary>
        private static int QueueSize = 100;
        static MarketingRulesChildJob()
        {
            //处理消息线程，积压则存放到数据库
            ReceiveThread = new Thread(async () =>
            {
                while (IsRun)
                {
                    await StartTask();
                    await Task.Delay(100);
                }
            });

            //处理积压消息，一次处理十条
            ConsumeThread = new Thread(async () =>
            {
                while (IsRun)
                {
                    //最长休息60s，处理积压数据
                    for (int i = 0; i < 60; i++)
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
                    await StartMultipleTask(10);
                    await Task.Delay(100);
                }
            });
        }
        public static void InitAndStart()
        {
            //启动接收处理线程
            ReceiveThread.Start();
            //启动积压消息消费处理线程
            ConsumeThread.Start();
        }

        public static void AddTask(MQMarketingRuleActiveRequest request)
        {
            taskQueue.Enqueue(request);
        }

        /// <summary>
        /// 处理任务，缓冲超过100个任务则存入数据库
        /// </summary>
        /// <param name="flush"></param>
        /// <returns></returns>
        private static async Task StartTask(bool flush = false)
        {
            if (taskQueue.Count > 0)
            {
                //直接处理一条请求
                var request = taskQueue.Dequeue();

                await MarketingRulesJob.GetInstance.SendRequest(request);


                //存储到数据库
                if (taskQueue.Count > QueueSize || flush == true)
                {
                    var saveList = new List<MQMarketingRuleActiveRequest>();
                    //flush一次缓存队列
                    for (int i = 0; i < QueueSize && taskQueue.Count > 0; i++)
                    {
                        saveList.Add(taskQueue.Dequeue());
                    }
                    await MQTaskBusiness<MQMarketingRuleActiveRequest>.SaveTaskListAsync(TaskType, saveList);
                    IsConsume = true;
                }
            }
        }

        /// <summary>
        /// 处理积压任务
        /// </summary>
        /// <param name="num"></param>
        /// <returns></returns>
        private static async Task StartMultipleTask(int num)
        {
            //处理多条数据
            var list = await MQTaskBusiness<MQMarketingRuleActiveRequest>.GetTaskList(TaskType, num);
            if (list == null)
            {
                IsConsume = false;
                return;
            }
            await MQTaskBusiness<MQMarketingTaskRequest>.RemoveTaskList(list.Select(o => o.Key));
            var taskList = new List<Task>();
            foreach (var item in list)
            {
                taskList.Add(MarketingRulesJob.GetInstance.SendRequest(item.Value));
            }
            await Task.WhenAll(taskList.ToArray());
        }

        public static void Stop()
        {
            IsRun = false;
            FlushTask();
        }

        public static void FlushTask()
        {
            StartTask(true).Wait();
        }
    }
}
