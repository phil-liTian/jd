using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Custom.ClientApp.Service.ContractModel.MQ;

namespace Mc.Custom.MQ.Service.Job
{
    public class CouponSyncErrorRetryJob : BaseMQSubscribeWithChildJob<MQCouponSyncRequest, MQCouponSyncRequestModel>
    {
        #region 静态单例化
        /// <summary>
        /// 静态构造初始化
        /// </summary>
        static CouponSyncErrorRetryJob()
        {
            Init();
        }
        private static CouponSyncErrorRetryJob _instance;
        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="client"></param>
        public static new void Init()
        {
            _instance = new CouponSyncErrorRetryJob();
            Mc.Util.LocalLog.GetInstance.LogInfo(_instance.JobName + "-初始化");
        }
        /// <summary>
        /// 获取实例
        /// </summary>
        public static CouponSyncErrorRetryJob GetInstance
        {
            get
            {
                if (_instance == null)
                {
                    throw new Exception($"请先执行{nameof(CouponSyncErrorRetryJob)}.Init初始化方法");
                }
                return _instance;
            }
        }
        #endregion
        public CouponSyncErrorRetryJob()
        {
            string exChange = "custom";
            string routeKey = "couponSync.ErrorRetry";
            string queue = "couponSync.ErrorRetry.Custom";
            string mqConfigName = "CouponSyncErrorRetryJob";
            string jobName = "券同步失败重试";
            string mallExConfigKey = "Custom_MQ_CouponSyncErrorRetry";
            string connectionString = Util.Config.MasterMQConnectionString;
            Init(exChange, routeKey, queue, mqConfigName, jobName, mallExConfigKey, connectionString);
        }

        protected override async Task<MQNoResultResponse> SendRequestTask(MQCouponSyncRequest request)
        {
           return await Mc.Custom.Client.APIClient.GetInstance.MQCustomCouponSyncNotify(request);
        }
    }
}
