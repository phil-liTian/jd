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
    public class PerfectUserInfoJob : BaseMQSubscribeJobUseMallType<ClientApp.Service.ContractModel.MallCard.MQPerfectUserInfoRequest, ClientApp.Service.ContractModel.MallCard.MQPerfectUserInfoModel>
    {
        private static PerfectUserInfoJob _instance;
        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="client"></param>
        public static new void Init()
        {
            _instance = new PerfectUserInfoJob();
            Mc.Util.LocalLog.GetInstance.LogInfo(_instance.JobName + "-初始化");
        }
        /// <summary>
        /// 获取实例
        /// </summary>
        public static PerfectUserInfoJob GetInstance
        {
            get
            {
                if (_instance == null)
                {
                    throw new Exception("请先执行UpdateUserInfoJob.Init初始化方法");
                }
                return _instance;
            }
        }

        public PerfectUserInfoJob()
        {
            string exChange = "user";
            string routeKey = "user.userinfo";
            string queue = "user.userinfo.custom";
            string mqConfigName = "PerfectUserInfoJob";
            string jobName = "开完善用户资料事件";
            string mallExConfigKey = "Custom_MQ_PerfectUserInfo";
            string connectionString = Config.MasterMQConnectionString;
            Init(exChange, routeKey, queue, mqConfigName, jobName, mallExConfigKey, connectionString);
        }

        protected override async Task<ClientApp.Service.ContractModel.MQ.MQNoResultResponse> SendRequestTask(ClientApp.Service.ContractModel.MallCard.MQPerfectUserInfoRequest request)
        {
            return await Mc.Custom.Client.APIClient.GetInstance.MQPerfectUserInfo(request);
        }
    }
}
