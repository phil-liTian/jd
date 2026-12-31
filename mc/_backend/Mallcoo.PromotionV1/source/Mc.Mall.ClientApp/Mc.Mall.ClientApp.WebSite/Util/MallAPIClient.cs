using Mc.Mall.ClientApp.Service.ContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Raven.Rpc.HttpProtocol.Tracing;
using Mc.Mobile.WebSite.Util;

namespace Mc.Mall.ClientApp.WebSite.Util
{
    public class MallAPIClient
    {
        Raven.Rpc.HttpProtocol.RpcHttpClient client = new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.ProtocolFormat(BasicWebConfig.SiteDomain_Home_API));

        #region GetInstance

        private static Lazy<MallAPIClient> _instance = new Lazy<MallAPIClient>(() => new MallAPIClient());
        public static MallAPIClient GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion

        public MallAPIClient()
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

        public HomeIndexAllResponse GetIndexAll(HomeIndexRequest request)
        {
            return client.Invoke<HomeIndexRequest, HomeIndexAllResponse>("Home/GetIndexAll", request);
        }

        public HomeIndexAllResponse GetIndexAll_toKey(HomeIndexRequest request)
        {
            return client.Invoke<HomeIndexRequest, HomeIndexAllResponse>("Home/GetIndexAll_toKey", request);
        }

        public GetMallNameResponse GetMallNameByMid(GetMallRequest request)
        {
            return client.Invoke<GetMallRequest, GetMallNameResponse>("Mall/GetMallNameByMid", request);
        }

        public PageThemeResponse GetThemeCss(PageThemeRequest request)
        {
            return client.Invoke<PageThemeRequest, PageThemeResponse>("PageTheme/GetThemeCss", request);
        }

        public ResponseModel<Enum.ShopType> GetShopType(GetShopRequest request)
        {
            return client.Invoke<GetShopRequest, ResponseModel<Enum.ShopType>>("Shop/GetShopType", request);
        }

        public ResponseModel<Enum.ShopType> GetShopTypeV2(GetShopRequest request)
        {
            return client.Invoke<GetShopRequest, ResponseModel<Enum.ShopType>>("Shop/GetShopTypeV2", request);
        }

        /// <summary>
        /// 获取商场配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public GetMallConfigResponse GetMallConfig(GetMallConfigRequest request)
        {
            return client.Invoke<GetMallConfigRequest, GetMallConfigResponse>("MallConfig/GetByMallID",request);
        }
    }
}