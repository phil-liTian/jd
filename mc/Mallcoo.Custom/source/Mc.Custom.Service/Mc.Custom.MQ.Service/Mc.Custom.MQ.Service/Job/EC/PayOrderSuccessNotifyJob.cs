using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.EC;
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
    /// 电商订单支付成功JOB
    /// </summary>
    public class PayOrderSuccessNotifyJob : BaseMQSubscribeJobUseMallType<SalesDataSyncRequest, PostSaleToMQTaskModel, ResponseModel>
    {
        private static PayOrderSuccessNotifyJob _instance;
        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="client"></param>
        public static new void Init()
        {
            _instance = new PayOrderSuccessNotifyJob();
            Mc.Util.LocalLog.GetInstance.LogInfo(_instance.JobName + "-初始化");
        }
        /// <summary>
        /// 获取实例
        /// </summary>
        public static PayOrderSuccessNotifyJob GetInstance
        {
            get
            {
                if (_instance == null)
                {
                    throw new Exception("请先执行PayOrderSuccessNotifyJob.Init初始化方法");
                }
                return _instance;
            }
        }

        public PayOrderSuccessNotifyJob()
        {
            string exChange = "shoppingMall";
            string routeKey = "shoppingMall.PostSale";
            string queue = "ShoppingMall.PayOrderSuccess.Custom";
            string mqConfigName = "PayOrderSuccessNotifyJob";
            string jobName = "电商订单支付成功通知";
            string mallExConfigKey = "Custom_MQ_PayOrderSuccessNotify";
            string connectionString = Config.MasterMQConnectionString;
            Init(exChange, routeKey, queue, mqConfigName, jobName, mallExConfigKey, connectionString);
        }

        protected override async Task<ResponseModel> SendRequestTask(SalesDataSyncRequest request)
        {
            return await Mc.Custom.Client.APIClient.GetInstance.ECSalesDataSync(request);
        }
    }
}
