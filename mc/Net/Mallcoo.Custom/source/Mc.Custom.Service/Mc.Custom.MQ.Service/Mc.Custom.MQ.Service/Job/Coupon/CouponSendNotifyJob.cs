using Mc.Custom.ClientApp.Service.ContractModel.Coupons;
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
    /// 券发放通知
    /// </summary>
    public class CouponSendNotifyJob : BaseMQSubscribeWithChildJob<MQCouponSendNotifyRequest, MQCouponSendNotifyModel>
    {
        //protected List<string> ExConfigData;
        private static CouponSendNotifyJob _instance;

        /// <summary>
        /// 获取实例
        /// </summary>
        public static CouponSendNotifyJob GetInstance
        {
            get
            {
                if (_instance == null)
                {
                    throw new Exception("请先执行CouponSendNotifyJob.Init初始化方法");
                }
                return _instance;
            }
        }

        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="client"></param>
        public static new void Init()
        {
            _instance = new CouponSendNotifyJob();
            Mc.Util.LocalLog.GetInstance.LogInfo(_instance.JobName + "-初始化");
        }

        public CouponSendNotifyJob()
        {
            string exChange = "Coupon.SendNotify";
            string routeKey = "Coupon.UseStatusSend";
            string queue = "Coupon.UseStatusSend.Custom";
            string mqConfigName = "CouponSendNotifyJob";
            string jobName = "券发放通知";
            string mallExConfigKey = "Custom_MQ_CouponSendNotify";
            string connectionString = Config.MasterMQConnectionString;
            Init(exChange, routeKey, queue, mqConfigName, jobName, mallExConfigKey, connectionString);
        }

        protected override async Task<MQNoResultResponse> SendRequestTask(MQCouponSendNotifyRequest request)
        {
            return await Mc.Custom.Client.APIClient.GetInstance.MQCouponSendNotify(request);
        }
    }
}
