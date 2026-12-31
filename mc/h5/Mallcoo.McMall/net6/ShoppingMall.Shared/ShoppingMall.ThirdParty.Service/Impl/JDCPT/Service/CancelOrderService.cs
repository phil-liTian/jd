using Org.BouncyCastle.Asn1.X509.Qualified;
using ShoppingMall.Enum;
using ShoppingMall.ThirdParty.Service.Model.JD;
using ShoppingMall.ThirdParty.Service.Model.JD.JDCPT.CPT_Order;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.JDCPT.Service
{
    public class CancelOrderService : JDCPTBaseService<JDCPTResponseBase<CPT_CancelOrderResponse>, CPT_CancelOrderRequest>
    {
        #region GetInstance
        private static Lazy<CancelOrderService> _instance = new Lazy<CancelOrderService>(() => new CancelOrderService());
        public static CancelOrderService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion
        public override string ApiName { get => "订单取消API"; set => throw new NotImplementedException(); }
        public override string APIMethod { get => "jingdong.ctp.order.cancelOrder"; set => throw new NotImplementedException(); }
        public override bool NeedAccessToken { get => true; set => throw new NotImplementedException(); }

        public CPT_CancelOrderRequest GetRequest(long jdOrderID, long cancelReasonCode, ThirdApiType thirdApiType )
        {
            CPT_CancelOrderRequest request = new CPT_CancelOrderRequest()
            {
                traceId = Guid.NewGuid().ToString(),
                clientIp = "127.0.0.1",
                customerId = Convert.ToInt64(ConfigurationManager.AppSettings["JDCPTCustomerID"]),
                clientPort = "",
                appKey = ConfigurationManager.AppSettings["JDCPTApp_key"],
                channelId = Convert.ToInt64(ConfigurationManager.AppSettings["JDCPTChannelID"]),
                orderId = jdOrderID,
                pin = ConfigurationManager.AppSettings["JDCPTOrder_Pin"],
                cancelReasonCode = cancelReasonCode,
                cancelReasonType = "2", //2：用户取消
                cancelType = 2 //2：订单拦截
            };
            if (thirdApiType == ThirdApiType.JDWorldwide) {
                request.customerId = Convert.ToInt64(ConfigurationManager.AppSettings["JDWorldwideCustomerID"]);
                request.appKey = ConfigurationManager.AppSettings["JDWorldwideApp_key"];
                request.channelId = Convert.ToInt64(ConfigurationManager.AppSettings["JDWorldwideChannelID"]);
                request.pin = ConfigurationManager.AppSettings["JDWorldwideOrder_Pin"];
            }

            return request;
        }
    }
}
