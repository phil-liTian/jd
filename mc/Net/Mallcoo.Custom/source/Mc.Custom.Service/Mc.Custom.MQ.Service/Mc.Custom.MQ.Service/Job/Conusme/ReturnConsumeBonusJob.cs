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
    /// 会员退货退积分事件
    /// </summary>
    public class ReturnConsumeBonusJob : BaseMQTopicSubscribeJobSingle
    {
        private static ReturnConsumeBonusJob _instance;

        public static new void Init()
        {
            _instance = new ReturnConsumeBonusJob();
            Mc.Util.LocalLog.GetInstance.LogInfo(_instance.JobName + "-初始化");
        }

        public ReturnConsumeBonusJob()
        {
            Init("usertopic", "usertopic.returnbonushistory.*", "usertopic.returnbonushistory.custom", "ReturnConsumeBonusJob", "会员退货退积分事件", "Custom_MQ_ReturnConsumeBonus", Config.MasterMQConnectionString);
        }

        public static ReturnConsumeBonusJob GetInstance
        {
            get
            {
                if (_instance == null)
                {
                    throw new Exception("请先执行ReturnConsumeBonusJob.Init初始化方法");
                }
                return _instance;
            }
        }

        protected override bool MessageReceived(string msg)
        {
            try
            {
                var requestData = JsonConvert.DeserializeObject<ClientApp.Service.ContractModel.MallCard.MQReturnConsumeBonusModel>(msg);
                if (MallTypes.ContainsKey(requestData.MallID))
                {
                    foreach (var item in MallTypes[requestData.MallID])
                    {
                        var response = Mc.Custom.Client.APIClient.GetInstance.MQReturnConsumeBonusAsync(new ClientApp.Service.ContractModel.MallCard.MQReturnConsumeBonusRequest()
                        {
                            Data = requestData,
                            MallType = item,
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
