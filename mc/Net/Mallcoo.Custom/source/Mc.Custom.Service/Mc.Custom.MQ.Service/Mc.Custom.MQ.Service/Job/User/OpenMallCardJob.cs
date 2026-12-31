using Mc.Custom.MQ.Service.Models;
using Mc.Custom.MQ.Service.Util;
using Newtonsoft.Json;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using Raven.Message.RabbitMQ;
using Raven.Message.RabbitMQ.Configuration;
using Raven.Serializer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MQ.Service.Job
{
    public class OpenMallCardJob : BaseMQSubscribeJob
    {
        //private readonly object locker_malltypes = new object();
        //private Dictionary<long, string> _mallTypes;
        private Dictionary<long, string> MallTypes;
        //{
        //    get { return _mallTypes; }
        //    set
        //    {
        //        //lock
        //        lock (locker_malltypes)
        //        {
        //            _mallTypes = value;
        //        }
        //    }
        //}
        //protected List<string> ExConfigData;
        private static OpenMallCardJob _instance;
        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="client"></param>
        public static new void Init()
        {
            _instance = new OpenMallCardJob();
            Mc.Util.LocalLog.GetInstance.LogInfo(_instance.JobName + "-初始化");
        }
        /// <summary>
        /// 获取实例
        /// </summary>
        public static OpenMallCardJob GetInstance
        {
            get
            {
                if (_instance == null)
                {
                    throw new Exception("OpenMallCardJob.Init初始化方法");
                }
                return _instance;
            }
        }

        public OpenMallCardJob()
        {
            string exChange = "user";
            string routeKey = "user.mallcard";
            string queue = "user.mallcard.opencard";
            string mqConfigName = "OpenMallCardJob";
            string jobName = "开卡事件";
            string mallExConfigKey = "Custom_MQ_OpenMallCard";
            string connectionString = Config.MasterMQConnectionString;
            MallTypes = new Dictionary<long, string>();
            Init(exChange, routeKey, queue, mqConfigName, jobName, mallExConfigKey, connectionString);
        }

        protected override bool MessageReceived(string msg)
        {
            try
            {
                //Mc.Util.LocalLog.GetInstance.LogInfo($"调试log-{msg}");
                var requestData = JsonConvert.DeserializeObject<MQMallCard>(msg);
                if (MallIDs.Contains(requestData.MallID) && requestData.UID > 0 && !requestData.IsBindCard)
                {
                    // 
                    var response = Mc.Custom.Client.APIClient.GetInstance.SendRewardAsync(new ClientApp.Service.ContractModel.HGY.SendRewardRequest
                    {
                        MallID = requestData.MallID,
                        UID = requestData.UID,
                        Mobile = requestData.Mobile
                    }).GetAwaiter().GetResult();
#if DEBUG
                    if (response.Code != 1)
                    {
                        Mc.Util.LocalLog.GetInstance.LogInfo($"MallID:{requestData.MallID},UID:{requestData.UID},{JobName},{response.Message}");
                    }
                    else
                    {
                        Mc.Util.LocalLog.GetInstance.LogInfo($"MallID:{requestData.MallID},UID:{requestData.UID},{JobName},正确处理");
                    }
#endif
                }
                else
                {
                    //Mc.Util.LocalLog.GetInstance.LogInfo($"MallID:{requestData.MallID},UID:{requestData.UID},{JobName},未配置订阅，忽略");
                }
            }
            catch (Exception ex)
            {
                Mc.Util.LocalLog.GetInstance.LogError(ex.Message, ex);
            }
            return true;
        }
    }
}
