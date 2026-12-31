using Mc.Custom.MQ.Service.Util;
using Newtonsoft.Json;
using RabbitMQ.Client;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Mc.Custom.MQ.Service.Job
{
    /// <summary>
    /// 用户注销job
    /// </summary>
    public class UserLoginOffJob : BaseMQTopicSubscribeJobSingle
    {
        private static UserLoginOffJob _instance;

        public static new void Init()
        {
            _instance = new UserLoginOffJob();
            Mc.Util.LocalLog.GetInstance.LogInfo(_instance.JobName + "-初始化");
        }

        public UserLoginOffJob()
        {
            Init("usertopic", "usertopic.userloginoff.*", "user.userloginoff.custom", "UserLoginOffJob", "用户注销事件", "Custom_MQ_UserLoginOff", Config.MasterMQConnectionString);
        }

        public static UserLoginOffJob GetInstance
        {
            get
            {
                if (_instance == null)
                {
                    throw new Exception("请先执行UserLoginOffJob.Init初始化方法");
                }
                return _instance;
            }
        }

        protected override bool MessageReceived(string msg)
        {
            try
            {
                var requestData = JsonConvert.DeserializeObject<ClientApp.Service.ContractModel.MallCard.MQUserLoginOffModel>(msg);
                if (MallTypes.ContainsKey(requestData.MallID))
                {
                    foreach (var MallType in MallTypes[requestData.MallID])
                    {
                        var response = Mc.Custom.Client.APIClient.GetInstance.MQUserLoginOffAsync(new ClientApp.Service.ContractModel.MallCard.MQUserLoginOffRequest()
                        {
                            Data = requestData,
                            MallType = MallType,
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
