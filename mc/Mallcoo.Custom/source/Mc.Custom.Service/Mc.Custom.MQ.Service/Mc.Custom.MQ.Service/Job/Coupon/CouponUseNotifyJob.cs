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
    /// 券核销通知
    /// </summary>
    public class CouponUseNotifyJob : BaseMQSubscribeJobUseMallType
    {
        //protected List<string> ExConfigData;
        private static CouponUseNotifyJob _instance;
        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="client"></param>
        public static new void Init()
        {
            _instance = new CouponUseNotifyJob();
            Mc.Util.LocalLog.GetInstance.LogInfo(_instance.JobName + "-初始化");
        }
        /// <summary>
        /// 获取实例
        /// </summary>
        public static CouponUseNotifyJob GetInstance
        {
            get
            {
                if (_instance == null)
                {
                    throw new Exception("请先执行CouponUseNotifyJob.Init初始化方法");
                }
                return _instance;
            }
        }

        public CouponUseNotifyJob()
        {
            string exChange = "Coupon.Notify";
            string routeKey = "Coupon.UseStatus";
            string queue = "Coupon.UseStatus.Custom";
            string mqConfigName = "CouponUseNotifyJob";
            string jobName = "券核销通知";
            string mallExConfigKey = "Custom_MQ_CouponUseNotify";
            string connectionString = Config.MasterMQConnectionString;
            Init(exChange, routeKey, queue, mqConfigName, jobName, mallExConfigKey, connectionString);
        }


        protected override bool MessageReceived(string msg)
        {
            try
            {
                var requestData = JsonConvert.DeserializeObject<ClientApp.Service.ContractModel.Coupons.MQCouponUseNotifyModel>(msg);
                // 集团商场逻辑
                var mall = Mc.Mall.Client.APIClient.GetInstance.GetMallInfo(new Mall.Service.ContractModel.GetMallInfoRequest
                {
                    MallID = requestData.MallID
                });
                if (mall.Code != 1)
                {
                    return true;
                }
                var groupId = mall.Data.GroupID.HasValue ? mall.Data.GroupID.Value : 0;
                if (MallTypes.ContainsKey(requestData.MallID))
                {
                    foreach (var item in MallTypes[requestData.MallID])
                    {
                        var request = new ClientApp.Service.ContractModel.Coupons.MQCouponUseNotifyRequest()
                        {
                            MallType = item,
                            Data = requestData
                        };
                        Mc.Custom.Client.APIClient.GetInstance.MQCouponUseNotify(request).GetAwaiter().GetResult();
                    }
                }
                if (MallTypes.ContainsKey(groupId))
                {
                    foreach (var item in MallTypes[groupId])
                    {
                        var request = new ClientApp.Service.ContractModel.Coupons.MQCouponUseNotifyRequest()
                        {
                            MallType = item,
                            Data = requestData
                        };
                        Mc.Custom.Client.APIClient.GetInstance.MQCouponUseNotify(request).GetAwaiter().GetResult();
                    }
                }
            }
            catch (Exception ex)
            {
                Mc.Util.LocalLog.GetInstance.LogError(ex.Message, ex);
            }
            return true;
        }
    }
}
