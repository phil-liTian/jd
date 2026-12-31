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
    public class MallCardBonusChangeJob : BaseMQSubscribeJobUseMallType
    {
        //protected List<string> ExConfigData;
        private static MallCardBonusChangeJob _instance;
        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="client"></param>
        public static new void Init()
        {
            _instance = new MallCardBonusChangeJob();
            Mc.Util.LocalLog.GetInstance.LogInfo(_instance.JobName + "-初始化");
        }
        /// <summary>
        /// 获取实例
        /// </summary>
        public static MallCardBonusChangeJob GetInstance
        {
            get
            {
                if (_instance == null)
                {
                    throw new Exception("请先执行MallCardBonusChangeJob.Init初始化方法");
                }
                return _instance;
            }
        }

        public MallCardBonusChangeJob()
        {
            string exChange = "user";
            string routeKey = "user.bonuschange";
            string queue = "user.mallcard.bonuschange.custom";
            string mqConfigName = "MallCardBonusChangeJob";
            string jobName = "会员积分变动事件";
            string mallExConfigKey = "Custom_MQ_MallCardBonusChange";
            string connectionString = Config.MasterMQConnectionString;
            Init(exChange, routeKey, queue, mqConfigName, jobName, mallExConfigKey, connectionString);
        }


        protected override bool MessageReceived(string msg)
        {
            try
            {
                var requestData = JsonConvert.DeserializeObject<ClientApp.Service.ContractModel.MallCard.MQBonusChangeModel>(msg);
                if (MallTypes.ContainsKey(requestData.MallID))
                {
                    foreach (var item in MallTypes[requestData.MallID])
                    {

                        var request = new ClientApp.Service.ContractModel.MallCard.MQBonusChangeRequest()
                        {
                            MallType = item,
                            Data = requestData
                        };
                        var response = Mc.Custom.Client.APIClient.GetInstance.MQBonusChange(request).GetAwaiter().GetResult();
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
