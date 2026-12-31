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
    public class ChangeUserMobileJob : BaseMQTopicSubscribeJobSingle
    {
        //private Dictionary<long, string> MallTypes;
        private static ChangeUserMobileJob _instance;
        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="client"></param>
        public static new void Init()
        {
            _instance = new ChangeUserMobileJob();
            Mc.Util.LocalLog.GetInstance.LogInfo(_instance.JobName + "-初始化");
        }

        /// <summary>
        /// 获取实例
        /// </summary>
        public static ChangeUserMobileJob GetInstance
        {
            get
            {
                if (_instance == null)
                {
                    throw new Exception($"请先执行{nameof(ChangeUserMobileJob)}.Init初始化方法");
                }
                return _instance;
            }
        }
        public ChangeUserMobileJob()
        {
            Init("usertopic",
                "usertopic.usermobilechange.*",
                "usertopic.usermobilechange.custom",
                nameof(ChangeUserMobileJob),
                "会员手机号变更事件",
                "Custom_MQ_ChangeUserMobile",
                Config.MasterMQConnectionString);
            //MallTypes = new Dictionary<long, string>();
        }
        protected override bool MessageReceived(string msg)
        {
            try
            {
                var requestData = JsonConvert.DeserializeObject<ClientApp.Service.ContractModel.MallCard.MQUserMobileChangeModel>(msg);
                if (MallTypes.ContainsKey(requestData.MallID))
                {
                    foreach (var item in MallTypes[requestData.MallID])
                    {

                        var request = new ClientApp.Service.ContractModel.MallCard.MQUserMobileChangeRequest()
                        {
                            MallType = item,
                            Data = requestData
                        };
                        Mc.Custom.Client.APIClient.GetInstance.MQUserMobileChange(request).GetAwaiter().GetResult();
                    }
                }
                else
                {

                }
            }
            catch (Exception ex)
            {
                Mc.Custom.Client.APIClient.GetInstance.AddExceptionLog(new ClientApp.Service.ContractModel.Logs.ExceptionLogRequest()
                {
                    Type = 2,
                    TypeName = "消息订阅—手机号变更订阅",
                    Exception = $"订阅错误：{ex?.Message ?? ""},数据：{msg}"
                });
            }
            return true;
        }

    }
}
