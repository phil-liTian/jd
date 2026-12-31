using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.EC;
using Mc.Custom.ClientApp.Service.ContractModel.MQ;
using Mc.Custom.MQ.Service.Util;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MQ.Service.Job.EC
{
    /// <summary>
    /// 电商订单退款成功JOB
    /// </summary>
    public class PayOrderReturnNotifyJob : BaseMQSubscribeJobUseMallType<SalesDataReturnSyncRequest, PostReturnSaleToMQTaskModel, ResponseModel>
    {
        private static PayOrderReturnNotifyJob _instance;
        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="client"></param>
        public static new void Init()
        {
            _instance = new PayOrderReturnNotifyJob();
            Mc.Util.LocalLog.GetInstance.LogInfo(_instance.JobName + "-初始化");
        }
        /// <summary>
        /// 获取实例
        /// </summary>
        public static PayOrderReturnNotifyJob GetInstance
        {
            get
            {
                if (_instance == null)
                {
                    throw new Exception("请先执行PayOrderReturnNotifyJob.Init初始化方法");
                }
                return _instance;
            }
        }

        public PayOrderReturnNotifyJob()
        {
            string exChange = "shoppingMall";
            string routeKey = "shoppingMall.PostSaleReturn";
            string queue = "ShoppingMall.PayOrderReturn.Custom";
            string mqConfigName = "PayOrderReturnNotifyJob";
            string jobName = "电商订单退款通知";
            string mallExConfigKey = "Custom_MQ_PayOrderRefundNotify";
            string connectionString = Config.MasterMQConnectionString;
            Init(exChange, routeKey, queue, mqConfigName, jobName, mallExConfigKey, connectionString);
        }

        protected override async Task<ResponseModel> SendRequestTask(SalesDataReturnSyncRequest request)
        {
            return await Mc.Custom.Client.APIClient.GetInstance.ECSalesReturnDataSync(request);
        }
    }
}
