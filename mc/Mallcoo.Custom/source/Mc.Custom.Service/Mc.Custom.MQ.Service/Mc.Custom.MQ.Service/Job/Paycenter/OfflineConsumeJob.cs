using Mc.Custom.ClientApp.Service.ContractModel.MQ;
using Mc.Custom.ClientApp.Service.ContractModel.PayCenter;
using Mc.Custom.MQ.Service.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MQ.Service.Job
{
    public class OfflineConsumeJob : BaseMQSubscribeWithChildJob<MQOfflineConsumeNotifyRequest, MQOfflineConsumeNotifyModel>
    {
        private static OfflineConsumeJob _instance;
        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="client"></param>
        public static new void Init()
        {
            _instance = new OfflineConsumeJob();
            Mc.Util.LocalLog.GetInstance.LogInfo(_instance.JobName + "-初始化");
        }
        /// <summary>
        /// 获取实例
        /// </summary>
        public static OfflineConsumeJob GetInstance
        {
            get
            {
                if (_instance == null)
                {
                    throw new Exception($"请先执行{nameof(OfflineConsumeJob)}.Init初始化方法");
                }
                return _instance;
            }
        }

        public OfflineConsumeJob()
        {
            string exChange = "paycenter";
            string routeKey = "paycenter.OfflineConsume";
            string queue = "custom.paycenter.OfflineConsume";
            string mqConfigName = "OfflineConsumeJob";
            string jobName = "商圈消费积分消息通知";
            string mallExConfigKey = "Custom_MQ_OfflineConsumeJob";
            string connectionString = Config.OpServiceMQConnectionString;
            Init(exChange, routeKey, queue, mqConfigName, jobName, mallExConfigKey, connectionString);
        }

        protected override async Task<MQNoResultResponse> SendRequestTask(MQOfflineConsumeNotifyRequest request)
        {
            return await Mc.Custom.Client.APIClient.GetInstance.MQOfflineConsumeNotify(request);
        }
    }
}
