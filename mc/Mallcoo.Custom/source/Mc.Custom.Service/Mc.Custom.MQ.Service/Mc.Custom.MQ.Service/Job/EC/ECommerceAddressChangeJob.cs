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
    /// 电商收货地址变更
    /// </summary>
    public class ECommerceAddressChangeJob : BaseMQSubscribeJobUseMallType
    {
        private static ECommerceAddressChangeJob _instance;

        public static new void Init()
        {
            _instance = new ECommerceAddressChangeJob();
            Mc.Util.LocalLog.GetInstance.LogInfo(_instance.JobName + "-初始化");
        }

        public ECommerceAddressChangeJob()
        {
            Init("shoppingMall", "shoppingMall.UserAddressChange", "shoppingMall.UserAddressChange.custom", "ECommerceAddressChangeJob", "电商收货地址变更事件", "Custom_MQ_ECommerce_AddressChange", Config.MasterMQConnectionString);
        }

        public static ECommerceAddressChangeJob GetInstance
        {
            get
            {
                if (_instance == null)
                {
                    throw new Exception("请先执行ECommerceAddressChangeJob.Init初始化方法");
                }
                return _instance;
            }
        }

        protected override bool MessageReceived(string msg)
        {
            try
            {
                var requestData = JsonConvert.DeserializeObject<ClientApp.Service.ContractModel.EC.ECommerceAddressChangeModel>(msg);
                var response = Mc.Custom.Client.APIClient.GetInstance.ECommerceAddressDataSync(new ClientApp.Service.ContractModel.EC.ECommerceAddressChangeRequest
                {
                    Data = requestData,
                    MallType = "CQDDH",
                }).GetAwaiter().GetResult();
            }
            catch (Exception ex)
            {
                Mc.Util.LocalLog.GetInstance.LogError(ex.Message, ex);
            }
            return true;
        }

    }
}
