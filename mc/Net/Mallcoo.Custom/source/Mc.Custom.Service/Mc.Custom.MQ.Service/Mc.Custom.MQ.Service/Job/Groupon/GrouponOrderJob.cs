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
    /// 团购订单
    /// </summary>
    public class GrouponOrderJob : BaseMQSubscribeJobUseMallType<ClientApp.Service.ContractModel.MQ.GrouponOrderSyncRequest, ClientApp.Service.ContractModel.MQ.GrouponOrderSyncModel, ClientApp.Service.ContractModel.MQ.MQNoResultResponse>
    {
        private static GrouponOrderJob _instance;

        public static new void Init()
        {
            _instance = new GrouponOrderJob();
            Mc.Util.LocalLog.GetInstance.LogInfo(_instance.JobName + "-初始化");
        }

        public GrouponOrderJob()
        {
            Init("tuan_taskexchange", "tuan_automatemarket", "tuan.grouponorder.custom", "GrouponOrderJob", "会员团购订单事件", "Custom_MQ_GrouponOrder", Config.MasterMQConnectionString);
        }

        public static GrouponOrderJob GetInstance
        {
            get
            {
                if (_instance == null)
                {
                    throw new Exception("请先执行GrouponOrderJob.Init初始化方法");
                }
                return _instance;
            }
        }

        protected override async Task<ClientApp.Service.ContractModel.MQ.MQNoResultResponse> SendRequestTask(ClientApp.Service.ContractModel.MQ.GrouponOrderSyncRequest request)
        {
            return await Mc.Custom.Client.APIClient.GetInstance.MQGrouponOrderAsync(request);
        }
    }
}
