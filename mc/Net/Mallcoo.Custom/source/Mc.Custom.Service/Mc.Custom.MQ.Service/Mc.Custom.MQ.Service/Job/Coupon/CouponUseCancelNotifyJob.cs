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
    /// 券撤销核销通知
    /// </summary>
    public class CouponUseCancelNotifyJob : BaseMQSubscribeJobUseMallType
    {
        //protected List<string> ExConfigData;
        private static CouponUseCancelNotifyJob _instance;
        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="client"></param>
        public static new void Init()
        {
            _instance = new CouponUseCancelNotifyJob();
            Mc.Util.LocalLog.GetInstance.LogInfo(_instance.JobName + "-初始化");
        }
        /// <summary>
        /// 获取实例
        /// </summary>
        public static CouponUseCancelNotifyJob GetInstance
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

        public CouponUseCancelNotifyJob()
        {
            string exChange = "Coupon.Notify";
            string routeKey = "Coupon.UseStatusUseCancel";
            string queue = "Coupon.UseStatusUseCancel.Custom";
            string mqConfigName = "CouponUseCancelNotifyJob";
            string jobName = "券撤销核销通知";
            string mallExConfigKey = "Custom_MQ_CouponUseCancelNotify";
            string connectionString = Config.MasterMQConnectionString;
            Init(exChange, routeKey, queue, mqConfigName, jobName, mallExConfigKey, connectionString);
        }


        protected override bool MessageReceived(string msg)
        {
            try
            {
#if DEBUG
                Mc.Util.LocalLog.GetInstance.LogInfo(msg);
#endif
                var requestData = JsonConvert.DeserializeObject<ClientApp.Service.ContractModel.Coupons.MQCouponCancelUseNotifyModel>(msg);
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
                ///单商城
                if (MallTypes.ContainsKey(requestData.MallID))
                {
                    foreach (var item in MallTypes[requestData.MallID])
                    {
                        var mallType = MallTypes.ContainsKey(requestData.MallID) ? MallTypes[requestData.MallID] : MallTypes[groupId];
                        var request = new ClientApp.Service.ContractModel.Coupons.MQCouponCancelUseNotifyRequest()
                        {
                            MallType = item,
                            Data = requestData
                        };
                        Mc.Custom.Client.APIClient.GetInstance.MQCouponCancelUseNotify(request).GetAwaiter().GetResult();
                    }
                }
                ///集团
                if (MallTypes.ContainsKey(groupId))
                {
                    foreach (var item in MallTypes[groupId])
                    {

                        var request = new ClientApp.Service.ContractModel.Coupons.MQCouponCancelUseNotifyRequest()
                        {
                            MallType = item,
                            Data = requestData
                        };
                        Mc.Custom.Client.APIClient.GetInstance.MQCouponCancelUseNotify(request).GetAwaiter().GetResult();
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
