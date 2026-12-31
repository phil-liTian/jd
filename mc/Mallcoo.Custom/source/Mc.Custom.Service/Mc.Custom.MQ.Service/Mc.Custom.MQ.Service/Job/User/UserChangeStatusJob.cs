using Mc.Custom.MQ.Service.Util;
using Newtonsoft.Json;
using RabbitMQ.Client;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Mc.Custom.MQ.Service.Job
{
    /// <summary>
    /// 用户状态变更job
    /// </summary>
    public class UserChangeStatusJob : BaseMQTopicSubscribeJobSingle
    {
        private static UserChangeStatusJob _instance;

        public static new void Init()
        {
            _instance = new UserChangeStatusJob();
            Mc.Util.LocalLog.GetInstance.LogInfo(_instance.JobName + "-初始化");
        }

        public UserChangeStatusJob()
        {
            Init("usertopic", "usertopic.userchangestatus.*", "usertopic.userchangestatus.custom", "UserChangeStatusJob", "用户状态变更事件", "Custom_MQ_UserChangeStatus", Config.MasterMQConnectionString);
        }

        public static UserChangeStatusJob GetInstance
        {
            get
            {
                if (_instance == null)
                {
                    throw new Exception("请先执行UserChangeStatusJob.Init初始化方法");
                }
                return _instance;
            }
        }

        protected override bool MessageReceived(string msg)
        {
            try
            {
                var requestData = JsonConvert.DeserializeObject<ClientApp.Service.ContractModel.MallCard.MQUserChangeStatusModel>(msg);
                if (MallTypes.ContainsKey(requestData.MallID))
                {
                    foreach (var item in MallTypes[requestData.MallID])
                    {

                        var response = Mc.Custom.Client.APIClient.GetInstance.MQUserChangeStatusAsync(new ClientApp.Service.ContractModel.MallCard.MQUserChangeStatusRequest()
                        {
                            Data = requestData,
                            MallType = item,
                        }).GetAwaiter().GetResult();
#if DEBUG
                        if (response.Code != 1)
                        {
                            Mc.Util.LocalLog.GetInstance.LogInfo($"MallID:{requestData.MallID},UID:{requestData.UserID},{JobName},{response.Message}");
                        }
                        else
                        {
                            Mc.Util.LocalLog.GetInstance.LogInfo($"MallID:{requestData.MallID},UID:{requestData.UserID},{JobName},正确处理");
                        }
#endif
                    }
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
