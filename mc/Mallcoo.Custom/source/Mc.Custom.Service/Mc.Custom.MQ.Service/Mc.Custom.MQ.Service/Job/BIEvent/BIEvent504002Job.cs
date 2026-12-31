using Mc.Custom.ClientApp.Service.ContractModel.MQ;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MQ.Service.Job.BIEvent
{
    /// <summary>
    /// BI事件导入-CRM消费积分
    /// </summary>
    public class BIEvent504002Job : BaseMQTopicSubscribeJob<MQBIEvent504002Request, MQBIEvent504002Data>
    {
        #region 初始化
        private static BIEvent504002Job _instance;
        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="client"></param>
        public static new void Init()
        {
            _instance = new BIEvent504002Job();
            Mc.Util.LocalLog.GetInstance.LogInfo(_instance.JobName + "-初始化");
        }
        /// <summary>
        /// 获取实例
        /// </summary>
        public static BIEvent504002Job GetInstance
        {
            get
            {
                if (_instance == null)
                {
                    throw new Exception($"请先执行{nameof(BIEvent504002Job)}.Init初始化方法");
                }
                return _instance;
            }
        }

        public BIEvent504002Job()
        {
            string exChange = "bi.events";
            string routeKey = "{mallid}.504002";
            string queue = "bi.events.{mallid}.504002.Custom";
            string mqConfigName = "BIEvent504002";
            string jobName = "BI事件数据-504002CRM消费积分";
            string mallExConfigKey = "Custom_MQ_BIEvent504002";
            string connectionString = Util.Config.MasterMQConnectionString;
            Init(exChange, routeKey, queue, mqConfigName, jobName, mallExConfigKey, connectionString);
        }
        #endregion

        protected override bool MessageReceivedFunc(string msg)
        {
            var basic = GetBasicMQMessageModel(msg);
            var json = JsonConvert.DeserializeObject<JObject>(msg);
            json["MallId"] = basic.GetMallId();
            var newMsg = JsonConvert.SerializeObject(json);
            return base.MessageReceivedFunc(msg);
        }
        protected override async Task<MQNoResultResponse> SendRequestTask(MQBIEvent504002Request request)
        {
            return await Client.APIClient.GetInstance.MQBIEvent504002(request);
        }
    }
}
