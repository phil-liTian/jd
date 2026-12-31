using Newtonsoft.Json;
using Mc.Custom.MQ.Service.Util;
using Raven.Message.RabbitMQ;
using Raven.Message.RabbitMQ.Configuration;
using Raven.Serializer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net;
using System.IO;
using Raven.Message.RabbitMQ.Abstract;

namespace Mc.Custom.MQ.Service.Job
{
    public static class WeiXinUserInvoiceAuthJob
    {
        static readonly string ExChange = "wx.event";
        static readonly string Queue = "wxevent.user_authorize_invoice.allmall.invoice";
        static readonly string RouteKey = "wxevent.user_authorize_invoice.allmall";
        static readonly string clientName = "WeiXinUserInvoiceAuthJob";
        public static void Start()
        {
            Subscribe();
        }
        public static bool Subscribe()
        {
            Mc.Util.LocalLog.GetInstance.LogInfo("订阅消息:微信开票授权");

            string exchange = ExChange;
            //配置
            var RabbitClient = ClientFactory.Create(config: new ClientConfiguration
            {
                Uri = Config.OpServiceMQConnectionString,
                Name = clientName,
                SerializerType = SerializerType.NewtonsoftJson
            });
            //订阅
            return RabbitClient.Subscribe<string>(Queue, exchange, RouteKey, msg => MessageReceived(msg));
        }

        private static bool MessageReceived(string msg)
        {
            try
            {
                var requestData = JsonConvert.DeserializeObject<ClientApp.Service.ContractModel.WeiXin.WeiXinUserInvoiceAuthRequest>(msg);
                var isAuth = string.IsNullOrEmpty(requestData.SuccOrderId) ? 0 : 1;
                var orderNo = string.IsNullOrEmpty(requestData.SuccOrderId) ? requestData.FailOrderId : requestData.SuccOrderId;
                var authRes = Mc.InvoiceCenter.Client.APIClient.GetInstance.WxInvoiceAuth(new InvoiceCenter.ClientApp.Service.ContractModel.WxAuthRequest
                {
                    MallID = requestData.MallID,
                    AuthStatus = isAuth,
                    InvoiceOrderNo = orderNo
                });
                return true;
            }
            catch (Exception ex)
            {
                Mc.Util.LocalLog.GetInstance.LogError(ex.Message, ex);
            }
            return false;
        }

        public static void CancelSubscribe()
        {
            ClientFactory.DisposeClient(clientName);
        }

        public static void Stop()
        {
            CancelSubscribe();
        }
    }
}
