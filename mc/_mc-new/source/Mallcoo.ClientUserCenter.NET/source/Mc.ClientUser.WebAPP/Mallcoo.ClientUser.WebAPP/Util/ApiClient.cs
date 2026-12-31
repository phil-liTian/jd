using Mc.Mobile.WebSite.Util;
using Raven.Rpc.HttpProtocol;
using Raven.Rpc.HttpProtocol.Tracing;
using Raven.Rpc.Tracing;

namespace Mc.ClientUser.WebAPP
{
    /// <summary>
    /// 
    /// </summary>
    public static class ApiClient
    {
        static Raven.Rpc.HttpProtocol.RpcHttpClient client = null;

        /// <summary>
        /// 
        /// </summary>
        static ApiClient()
        {
            Action<HttpResponseMessage, RpcContext, TraceLogs> TraceExtensionAct = (response, context, trace) =>
            {
                IEnumerable<string> values = null;
                response.RequestMessage?.Headers?.TryGetValues("RP-time", out values);
                string nginxResTime = values?.FirstOrDefault();
                if (!string.IsNullOrWhiteSpace(nginxResTime))
                {
                    trace.Extensions.Add("NginxResTime", nginxResTime);
                }
            };
            client = new Raven.Rpc.HttpProtocol.RpcHttpClient(SiteCommon.ProtocolFormat(WebConfig.SiteDomain_UserCenter_API));
            client.RegistTracing(TraceExtensionAct: TraceExtensionAct);
            //client.RequestContentDataHandler += Client_RequestContentDataHandler;
        }        

        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="TData"></typeparam>
        /// <param name="url"></param>
        /// <returns></returns>
        public static API.ContractModel.ResponseModel<TData> Invoke<TData>(string url)
            where TData : class
        {
            var result = client.Invoke<API.ContractModel.ResponseModel<TData>>(url);
            return result;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="url"></param>
        /// <returns></returns>
        public static API.ContractModel.ResponseModel Invoke(string url)
        {
            var result = client.Invoke<API.ContractModel.ResponseModel>(url);
            return result;
        }
        
        //public static API.ContractModel.ResponseModel<string> InvokeS(string url)
        //{
        //    API.ContractModel.ResponseModel<string> result = new API.ContractModel.ResponseModel<string>();
        //    string res = ClientUser.Util.Common.GetReponseByURL(url, "");
        //    var jObj = JsonConvert.DeserializeObject(res) as JObject;
        //    if (jObj != null)
        //    {
        //        result.Code = Convert.ToInt32(jObj["m"].ToString());
        //        result.Message = jObj["e"].ToString();
        //        result.Data = jObj["d"].ToString();
        //    }
        //    return result;
        //}


        //public static API.ContractModel.ResponseModel Invoke(string url)
        //{
        //    API.ContractModel.ResponseModel result = new API.ContractModel.ResponseModel();
        //    string res = ClientUser.Util.Common.GetReponseByURL(url, "");
        //    var jObj = JsonConvert.DeserializeObject(res) as JObject;
        //    if (jObj != null)
        //    {
        //        result.Code = Convert.ToInt32(jObj["m"].ToString());
        //        result.Message = jObj["e"].ToString();
        //    }
        //    return result;
        //}
    }
}