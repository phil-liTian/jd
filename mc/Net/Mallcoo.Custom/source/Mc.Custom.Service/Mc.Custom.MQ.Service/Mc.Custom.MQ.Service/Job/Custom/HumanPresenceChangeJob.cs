using Mc.Custom.MQ.Service.Util;
using MongoDB.Repository;
using Newtonsoft.Json;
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
    public class HumanPresenceChangeJob : BaseMQSubscribeJob
    {
        private static HumanPresenceChangeJob _instance;
        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="client"></param>
        public static new void Init()
        {
            _instance = new HumanPresenceChangeJob();
            Mc.Util.LocalLog.GetInstance.LogInfo(_instance.JobName + "-初始化");
        }
        /// <summary>
        /// 获取实例
        /// </summary>
        public static HumanPresenceChangeJob GetInstance
        {
            get
            {
                if (_instance == null)
                {
                    throw new Exception("HumanPresenceChangeJob.Init初始化方法");
                }
                return _instance;
            }
        }
        
        public HumanPresenceChangeJob()
        {
            string exChange = "EX_SkylineFaceId";
            string routeKey = "RK_SkylineFaceId";
            string queue = "HumanPresence_special_customer";
            string mqConfigName = "HumanPresenceChangeJob";
            string jobName = "人到场订阅事件";
            string mallExConfigKey = "Custom_MQ_HumanPresenceChange";
            string connectionString = Config.MasterMQConnectionString;
            Init(exChange, routeKey, queue, mqConfigName, jobName, mallExConfigKey, connectionString);
        }

        protected override bool MessageReceived(string msg)
        {
            try
            {
                //Mc.Util.LocalLog.GetInstance.LogInfo($"Custom_MQ_HumanPresenceChange的值：{string.Join(",", MallIDs)}");
                var requestData = JsonConvert.DeserializeObject<ClientApp.Service.ContractModel.HGY.HumanPresenceModel>(msg);
                if (MallIDs.Contains(requestData.MallID))
                {
                    var response = Mc.Custom.Client.APIClient.GetInstance.SendMessageAsync(new ClientApp.Service.ContractModel.HGY.SendMessageRequest() {
                        MallID=requestData.MallID,
                        UID=requestData.UserID,
                        FaceId=requestData.FaceId,
                        Time=requestData.Time,
                        DeviceId=requestData.DeviceId
                    }).GetAwaiter().GetResult();
                    //if (response.Code != 1)
                    //{
                    //    Mc.Util.LocalLog.GetInstance.LogInfo($"MallID:{requestData.MallID},UID:{requestData.UserID},{JobName},{response.Message}");
                    //}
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
    }
}
