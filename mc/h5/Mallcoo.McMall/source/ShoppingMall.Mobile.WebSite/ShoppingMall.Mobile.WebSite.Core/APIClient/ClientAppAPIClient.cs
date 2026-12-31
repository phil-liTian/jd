using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Mobile.WebSite.Core.APIClient
{
    /// <summary>
    /// 用户端应用服务调用客户端
    /// </summary>
    public class ClientAppAPIClient : Raven.Rpc.HttpProtocol.RpcHttpClient
    {
        #region GetInstance

        private static Lazy<ClientAppAPIClient> _instance = new Lazy<ClientAppAPIClient>(() => new ClientAppAPIClient(WebConfig.SiteDomain_ClientAppService));

        /// <summary>
        /// 获取实例
        /// </summary>
        public static ClientAppAPIClient GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        private ClientAppAPIClient(string baseUrl)
            : base(baseUrl)
        {
            this.RequestContentDataHandler += ClientAppAPIClient_RequestContentDataHandler;
            this.DefaultUrlParametersHandler += ClientAppAPIClient_DefaultUrlParametersHandler;
        }

        private void ClientAppAPIClient_DefaultUrlParametersHandler(ref IDictionary<string, string> urlParameters)
        {
            if (urlParameters == null)
            {
                urlParameters = new Dictionary<string, string>();
            }

            urlParameters.Add("_mid", HttpContextData.MallID.ToString());
            if (HttpContextData.ShopID.HasValue && HttpContextData.ShopID.Value > 0)
            {
                urlParameters.Add("_sid", HttpContextData.ShopID.Value.ToString());
            }
            urlParameters.Add("_token",HttpContextData.Token);
        }

        private void ClientAppAPIClient_RequestContentDataHandler(ref object data)
        {
            Raven.Rpc.IContractModel.RequestModel res = data as Raven.Rpc.IContractModel.RequestModel;
            if (res == null)
            {
                res = new Raven.Rpc.IContractModel.RequestModel();
            }
            if (res.Header == null)
            {
                res.Header = new Raven.Rpc.IContractModel.Header();
            }
            res.Header.Token = Mc.Mobile.WebSite.Util.HttpContextData.Token;
        }

        #endregion
    }
}
