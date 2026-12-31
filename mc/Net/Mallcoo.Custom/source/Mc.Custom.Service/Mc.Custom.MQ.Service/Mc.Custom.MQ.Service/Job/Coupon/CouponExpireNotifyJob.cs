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
    /// 券过期通知
    /// </summary>
    public class CouponExpireNotifyJob : BaseMQSubscribeWithChildJob<MQBaseRequest<MQCouponExpireNotifyModel>, MQCouponExpireNotifyModel>
    {
        private static CouponExpireNotifyJob _instance;
        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="client"></param>
        public static new void Init()
        {
            _instance = new CouponExpireNotifyJob();
            Mc.Util.LocalLog.GetInstance.LogInfo(_instance.JobName + "-初始化");
        }
        /// <summary>
        /// 获取实例
        /// </summary>
        public static CouponExpireNotifyJob GetInstance
        {
            get
            {
                if (_instance == null)
                {
                    throw new Exception($"请先执行{nameof(CouponExpireNotifyJob)}.Init初始化方法");
                }
                return _instance;
            }
        }

        public CouponExpireNotifyJob()
        {
            string exChange = "Coupon.Notify";
            string routeKey = "Coupon.UseStatusExpire";
            string queue = "Coupon.UseStatusExpire.Custom";
            string mqConfigName = "CouponExpireNotifyJob";
            string jobName = "券过期通知";
            string mallExConfigKey = "Custom_MQ_CouponExpireNotifyJob";
            string connectionString = Config.MasterMQConnectionString;
            Init(exChange, routeKey, queue, mqConfigName, jobName, mallExConfigKey, connectionString);
        }

        protected override async Task<MQNoResultResponse> SendRequestTask(MQBaseRequest<MQCouponExpireNotifyModel> request)
        {
            return await Mc.Custom.Client.APIClient.GetInstance.MQCouponExpireNotify(request);
        }

    }
}
