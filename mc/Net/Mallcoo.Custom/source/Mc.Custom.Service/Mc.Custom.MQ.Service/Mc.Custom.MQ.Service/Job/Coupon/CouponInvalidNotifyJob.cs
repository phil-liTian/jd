using Mc.Custom.ClientApp.Service.ContractModel.MQ;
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
    /// <summary>
    /// 券作废通知
    /// </summary>
    public class CouponInvalidNotifyJob : BaseMQSubscribeWithChildJob<MQBaseRequest<MQCouponInvalidNotifyModel>, MQCouponInvalidNotifyModel>
    {
        private static CouponInvalidNotifyJob _instance;
        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="client"></param>
        public static new void Init()
        {
            _instance = new CouponInvalidNotifyJob();
            Mc.Util.LocalLog.GetInstance.LogInfo(_instance.JobName + "-初始化");
        }
        /// <summary>
        /// 获取实例
        /// </summary>
        public static CouponInvalidNotifyJob GetInstance
        {
            get
            {
                if (_instance == null)
                {
                    throw new Exception($"请先执行{nameof(CouponInvalidNotifyJob)}.Init初始化方法");
                }
                return _instance;
            }
        }

        public CouponInvalidNotifyJob()
        {
            string exChange = "Coupon.Notify";
            string routeKey = "Coupon.UseStatusInvalid";
            string queue = "Coupon.UseStatusInvalid.Custom";
            string mqConfigName = "CouponInvalidNotifyJob";
            string jobName = "券作废通知";
            string mallExConfigKey = "Custom_MQ_CouponInvalidNotifyJob";
            string connectionString = Config.MasterMQConnectionString;
            Init(exChange, routeKey, queue, mqConfigName, jobName, mallExConfigKey, connectionString);
        }

        protected override async Task<MQNoResultResponse> SendRequestTask(MQBaseRequest<MQCouponInvalidNotifyModel> request)
        {
            return await Mc.Custom.Client.APIClient.GetInstance.MQCouponInvalidNotify(request);
        }
    }
}
