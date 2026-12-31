using Mc.MPUserIdentity.AuthService.Client;
using Raven.Rpc.HttpProtocol;
using Raven.Rpc.HttpProtocol.Tracing;
using ConfigurationManager = Mallcoo.AspNetCore.ConfigurationManager;

namespace Mc.Gift.MP.API.HostWeb.App_Start
{
    public class ServiceConfig
    {
        public static void Init()
        {
            #region 后台SSO
            AuthAPIClient.Init(RegRpcHttpClient("MPAuth_Service"));
            #endregion

            #region 券
            Mc.Coupon.API.Client.V1.CouponAPIClient.Init(RegRpcHttpClient("CardVoucher_Service"));
            #endregion

            #region 积分换礼
            Mc.Gift.Client.APIClient.Init(RegRpcHttpClient("Gift_Service"));
            #endregion

            #region 资格优惠
            Mc.ZGDiscount.Service.Client.ServiceClient.Init(RegRpcHttpClient("ZGDiscount_Service"));
            #endregion

            #region 优惠核心
            Mc.DiscountCore.Client.ServiceClient.Init(RegRpcHttpClient("DiscountCore_Service"));
            #endregion

            #region 付费会员 
            Mc.MemberPro.Service.Client.APIClient.Init(RegRpcHttpClient("VIPCard_Service"));
            #endregion

            #region MallCardHelper
            Mc.MallCardHelper.MallCardOutSideHelper.Init(RegRpcHttpClient(""));
            #endregion

            #region  用户中心
            Mc.ClientUser.Service.Client.APIClient.Init(RegRpcHttpClient("UserCenter_Service"));
            #endregion

            #region  商场服务
            Mc.Mall.Client.APIClient.Init(RegRpcHttpClient("Mall_Service"));
            #endregion

            #region  UniqueCode
            Mc.UniqueCode.Client.UniqueCodeAPIClient.Init(RegRpcHttpClient("UniqueCode_Service"));
            #endregion

            #region 支付中心
            Mc.PayCenter.Client.PayService.Init(RegRpcHttpClient("PayCenter_Service"));
            #endregion

            #region
            //消息中心2.0
            string MessageCenterV2ServiceUrl = ConfigurationManager.AppSettings["MessageCenterV2Service"];
            Mc.MessageCenter2.Client.Std.MessageService.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(MessageCenterV2ServiceUrl));
            #endregion
        }
        public static RpcHttpClient RegRpcHttpClient(string configKey, bool initTracing = true)
        {
            var httpClient = new Raven.Rpc.HttpProtocol.RpcHttpClient(ConfigurationManager.AppSettings[configKey]);
            if (initTracing)
            {
                httpClient.RegistTracing(
                    ConfigurationManager.AppSettings["Tracing.SystemID"],
                    ConfigurationManager.AppSettings["Tracing.SystemName"],
                    ConfigurationManager.AppSettings["Tracing.Environment"]);
            }
            return httpClient;
        }
    }
}
