using Mc.Mall.ClientApp.Service.ContractModel;
using Mc.Mobile.WebSite.Util;
using Raven.Rpc.HttpProtocol.Tracing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;

namespace Mc.Mall.ClientApp.WebSite.Util
{
    /// <summary>
    /// 旧版影院已经下线
    /// </summary>
    public class MovieAPIClient
    {
        Raven.Rpc.HttpProtocol.RpcHttpClient client = new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.ProtocolFormat(DomainCommon.DomainFormat(WebConfig.SiteDomain_Movie_API)));
        #region GetInstance

        private static Lazy<MovieAPIClient> _instance = new Lazy<MovieAPIClient>(() => new MovieAPIClient());
        public static MovieAPIClient GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion

        private MovieAPIClient()
        {
            client.RequestContentDataHandler += Client_RequestContentDataHandler;
            client.RegistTracing(WebConfig.SystemID, WebConfig.SystemName, Mc.Mobile.WebSite.Util.BasicWebConfig.EnvironmentType);
        }

        private void Client_RequestContentDataHandler(ref object data)
        {
            Raven.Rpc.IContractModel.RequestModel res = data as Raven.Rpc.IContractModel.RequestModel;
            if (res != null)
            {
                if (res.Header == null)
                {
                    res.Header = new Raven.Rpc.IContractModel.Header();
                }
                res.Header.Token = HttpContextData.Token;
            }
        }

        /// <summary>
        /// 获取影院商户配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetMovieConfigResponse> GetMovieConfig(GetMovieConfigRequest request)
        {
            var res = await client.InvokeAsync<GetMovieConfigRequest, GetMovieConfigResponse>("/Movie/GetMovieConfig", request);
            return res;
        }
    }
}