using Mc.Custom.MQ.Service.Util;
using Newtonsoft.Json;
using RabbitMQ.Client;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MQ.Service.Job
{
    /// <summary>
    /// 用户协议确认
    /// </summary>
    public class UserAgreementJob : BaseMQTopicSubscribeJobSingle
    {
        private static UserAgreementJob _instance;

        public static new void Init()
        {
            _instance = new UserAgreementJob();
            Mc.Util.LocalLog.GetInstance.LogInfo(_instance.JobName + "-初始化");
        }

        public UserAgreementJob()
        {
            Init("usertopic", "usertopic.useragreementconfirm.*", "usertopic.useragreement.custom", "UserAgreemenJob", "用户协议确认事件", "Custom_MQ_UserAgreement", Config.MasterMQConnectionString);
        }

        public static UserAgreementJob GetInstance
        {
            get
            {
                if (_instance == null)
                {
                    throw new Exception("请先执行UserAgreementJob.Init初始化方法");
                }
                return _instance;
            }
        }

        protected override bool MessageReceived(string msg)
        {
            try
            {
                var requestData = JsonConvert.DeserializeObject<MallCoo.CustomApi.M.ContractModel.CustomMQ.MQModel.UserAgreementModel>(msg);
                if (MallTypes.ContainsKey(requestData.MallID))
                {
                    foreach (var item in MallTypes[requestData.MallID])
                    {

                        var response = MallCoo.CustomApi.Service.Client.APIClient.GetInstance.CustomMQ_UserAgreement(new MallCoo.CustomApi.M.ContractModel.CustomMQ.MQModel.MQUserAgreementRequest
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
