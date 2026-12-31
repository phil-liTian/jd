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
    public class OpenOrBindingMallCard : BaseMQSubscribeJobUseMallType
    {
        //private readonly object locker_malltypes = new object();
        //private Dictionary<long, string> _mallTypes;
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
        private static OpenOrBindingMallCard _instance;
        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="client"></param>
        public static new void Init()
        {
            _instance = new OpenOrBindingMallCard();
            Mc.Util.LocalLog.GetInstance.LogInfo(_instance.JobName + "-初始化");
        }
        /// <summary>
        /// 获取实例
        /// </summary>
        public static OpenOrBindingMallCard GetInstance
        {
            get
            {
                if (_instance == null)
                {
                    throw new Exception("请先执行OpenOrBindingMallCard.Init初始化方法");
                }
                return _instance;
            }
        }

        public OpenOrBindingMallCard()
        {
            string exChange = "user";
            string routeKey = "user.mallcard";
            string queue = "user.mallcard.openorbindingcard";
            string mqConfigName = "OpenOrBindingMallCardJob";
            string jobName = "开绑卡事件";
            string mallExConfigKey = "Custom_MQ_OpenOrBindingMallCard";
            string connectionString = Config.MasterMQConnectionString;
            Init(exChange, routeKey, queue, mqConfigName, jobName, mallExConfigKey, connectionString);
        }


        protected override bool MessageReceived(string msg)
        {
            var requestData = JsonConvert.DeserializeObject<ClientApp.Service.ContractModel.MallCard.MQOpenOrBindingMallCardModel>(msg);
            if (MallTypes.ContainsKey(requestData.MallID))
            {
                foreach (var item in MallTypes[requestData.MallID])
                {
                    var request = new ClientApp.Service.ContractModel.MallCard.MQOpenOrBindingMallCardRequest()
                    {
                        MallType = item,
                        Data = requestData
                    };
                    var response = Mc.Custom.Client.APIClient.GetInstance.MQOpenOrBindingMallCard(request).GetAwaiter().GetResult();
                    if (response.Code != 1)
                    {
                        LogError(requestData.MallID, requestData.UID, request.MallType, msg, response);
                    }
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
                //Mc.Util.LocalLog.GetInstance.LogInfo($"MallID:{requestData.MallID},UID:{requestData.UID},{JobName},未配置订阅，忽略");
            }
            return true;
        }

    }
}
