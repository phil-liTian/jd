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
    /// BI事件导入-店铺销售 实际为401001
    /// </summary>
    public class BIEvent401001Job : BaseMQTopicSubscribeJob<MQBIEvent401001Request, MQBIEvent401001Data>
    {
        #region 初始化
        private static BIEvent401001Job _instance;
        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="client"></param>
        public static new void Init()
        {
            _instance = new BIEvent401001Job();
            Mc.Util.LocalLog.GetInstance.LogInfo(_instance.JobName + "-初始化");
        }
        /// <summary>
        /// 获取实例
        /// </summary>
        public static BIEvent401001Job GetInstance
        {
            get
            {
                if (_instance == null)
                {
                    throw new Exception($"请先执行{nameof(BIEvent401001Job)}.Init初始化方法");
                }
                return _instance;
            }
        }

        public BIEvent401001Job()
        {
            string exChange = "bi.events";
            //string routeKey = "{mallid}.401002";
            string routeKey = "{mallid}.401001";
            string queue = "bi.events.{mallid}.401001.Custom";
            string mqConfigName = "BIEvent401001";
            string jobName = "BI事件数据-401001商家销售";
            string mallExConfigKey = "Custom_MQ_BIEvent401001";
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
            return base.MessageReceivedFunc(newMsg);
        }

        protected override async Task<MQNoResultResponse> SendRequestTask(MQBIEvent401001Request request)
        {
            return await Client.APIClient.GetInstance.MQBIEvent401001(request);
        }
    }
}
