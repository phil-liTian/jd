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
    public class APIClient
    {
        Raven.Rpc.HttpProtocol.RpcHttpClient client = new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.MallcooAPI);
        #region GetInstance

        private static Lazy<APIClient> _instance = new Lazy<APIClient>(() => new APIClient());
        public static APIClient GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion

        private APIClient()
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
        /// 获取电影商户列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<CinemaListResponse> GetCinemaList(ShopRequest request)
        {
            var res = await client.InvokeAsync<CinemaListResponse>("/Movie/GetCinemaListV1", request.GetDictionary(), timeout: 30000);
            return res;
        }

        /// <summary>
        /// 获取微信公众号支付配置（同步获取）
        /// </summary>
        /// <param name="mid">商场id</param>
        /// <param name="pt">支付对象</param>
        /// <param name="pct">商场|1，商家|2</param>
        /// <param name="shopID">商户ID</param>
        /// <returns></returns>
        public MpPayConfigResponse GetMpPayConfig(long mid, Enum.PayTarget pt, Enum.PayConfigType pct =  Enum.PayConfigType.Mall, long shopID = 0)
        {
            var url = string.Format("/Pay/GetMpPayConfig?mid={0}&pt={1}&pct={2}&shopID={3}", mid, pt,pct,shopID);
            var res = client.Invoke<MpPayConfigResponse>(url);
            return res;
        }
    }
}