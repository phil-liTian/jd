using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Custom.MQ.Service.Util;
using Mc.Custom.MQ.Service.Job.Event.Dto;
using System.Collections.Concurrent;
using System.Threading;
using Mc.Custom.Entity.Event;
using Mc.Custom.MP.Repository.Base;

namespace Mc.Custom.MQ.Service.Job.Event
{
    public class AddMQEvent : BaseMQSubscribeJob
    {
        static LBaseRepository<AutoEventConfig> autoEventConfigRepository => MongoDB.Repository.RepositoryContainer.Resolve<LBaseRepository<AutoEventConfig>>();
        private ConcurrentDictionary<string, Task> groupTasks = new ConcurrentDictionary<string, Task>();
        private static AddMQEvent _instance;
        public static AddMQEvent Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new AddMQEvent();
                    Mc.Util.LocalLog.GetInstance.LogInfo(_instance.JobName + "-初始化");
                }
                return _instance;
            }
        }
        public AddMQEvent()
        {
            string exChange = "Custom.AddMQEvent.Notify";
            string routeKey = "Custom.AddMQEvent";
            string queue = "Custom.AddMQEvent";
            string mqConfigName = "Custom.AddMQEvent.Job";
            string jobName = "自动订阅服务";
            string mallExConfigKey = "";
            string connectionString = Config.MasterMQConnectionString;
            Init(exChange, routeKey, queue, mqConfigName, jobName, mallExConfigKey, connectionString);
        }
        public override async Task Start()
        {
            MallIDs = new List<long>();
            var listTask = await autoEventConfigRepository.GetListAsync(x => x.EventType == 1 && !x.IsDel);
            if (listTask.Count > 0)
            {
                foreach (var item in listTask)
                {
                    MessageReceived(Newtonsoft.Json.JsonConvert.SerializeObject(item));
                }
            }
            bool isSub = Subscribe(ConnectionString);
        }

        protected override bool MessageReceived(string msg)
        {
            AddEventRequest request = Newtonsoft.Json.JsonConvert.DeserializeObject<AddEventRequest>(msg);
            var config = autoEventConfigRepository.GetAsync(x => x.ID == request.Id).GetAwaiter().GetResult();
            if (config != null)
            {
                if (config.EventType.HasValue)
                {
                    if (config.EventType == 1)
                    {
                        groupTasks.GetOrAdd($"{config.GroupId}.{config.EventId}", key =>
                        {
                            return Task.Run(() =>
                            {
                                var jobTask = TaskManagerQuartzJob.SearchJob(x => (x is AutoSubscrilbeJob) && ((AutoSubscrilbeJob)x).getEventId() == (config.GroupId + config.EventId));
                                if (jobTask == null)
                                {
                                    try
                                    {
                                        jobTask = AutoSubscrilbeJob.CreaceJob(config);
                                    }
                                    catch (Exception ex)
                                    {
                                        Mc.Custom.Client.APIClient.GetInstance.AddExceptionLog(new ClientApp.Service.ContractModel.Logs.ExceptionLogRequest()
                                        {
                                            Type = 0,
                                            Exception = ex.getErrorMsg(),
                                            StackTrace = ex.StackTrace,
                                            TypeName = "创建自动订阅服务异常"
                                        });
                                        return;
                                    }
                                }
                                TaskManagerQuartzJob.AddJobAndRun(jobTask);
                            });
                        });
                    }
                    else
                    {
                        groupTasks.TryGetValue($"{config.GroupId}.{config.EventId}", out Task t);
                        if (t != null)
                        {
                            var job = TaskManagerQuartzJob.SearchJob(x => (x is AutoSubscrilbeJob k) && k.getEventId() == (config.GroupId + config.EventId));
                            if (job != null)
                            {
                                job.Stop();
                                TaskManagerQuartzJob.delJob(job);
                            }
                            _ = Task.Run(() =>
                            {
                                Thread.Sleep(1000);
                                groupTasks.TryRemove($"{config.GroupId}.{config.EventId}", out t);
                            });
                        }
                    }
                }
            }
            return true;
        }

        public override void CancelSubscribe()
        {
            base.CancelSubscribe();
        }

        public override Task CheckUpdate()
        {
            return Task.Run(() => { });
        }

    }
}
