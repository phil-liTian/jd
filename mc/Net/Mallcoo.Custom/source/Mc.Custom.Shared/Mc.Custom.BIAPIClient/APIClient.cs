using Mc.Custom.BIAPIClient.ContractModel;
using Mc.Custom.BIAPIClient.Utils;
using Newtonsoft.Json;
using Raven.Rpc.HttpProtocol;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.BIAPIClient
{
    public class APIClient
    {
        #region 接口类型
        private const string Segment = "Segment";
        private const string SegmentV2 = "SegmentV2";
        private const string Attribute = "Attribute";
        private const string AttributeV2 = "AttributeV2";
        private const string Event = "Event";
        private const string EventV2 = "EventV2";
        private const string Template = "Template";
        private const string TemplateV2 = "TemplateV2";
        private const string Scatter = "Scatter";
        private const string ScatterV2 = "ScatterV2";
        #endregion
        private static APIClient _Init;
        private RpcHttpClient _client;
        private RpcHttpClient _v2Client;
        private HttpClient _httpClient;
        private HttpClient _SPLBIHttpClient;
        private Func<string> tokenFunc;
        public static APIClient GetInstance
        {
            get
            {
                if (_Init == null)
                {
                    throw new Exception("请先执行APIClient.Init方法初始化客户端");
                }
                return _Init;
            }
        }
        public APIClient(RpcHttpClient rpcHttpClient, RpcHttpClient rpcHttpClient2, string environmentType = "")
        {
            _client = rpcHttpClient;
            _v2Client = rpcHttpClient2;
            _httpClient = new HttpClient();
            _httpClient.Timeout = new TimeSpan(0, 3, 0);
            _httpClient.DefaultRequestHeaders.Clear();
            _SPLBIHttpClient = new HttpClient();
            _SPLBIHttpClient.Timeout = new TimeSpan(0, 3, 0);
            _SPLBIHttpClient.DefaultRequestHeaders.Clear();
            //_httpClient.DefaultRequestHeaders.Add("Content-Type", MediaType.json);
        }
        private void _client_OnError(Exception ex, System.Net.Http.HttpRequestMessage request, RpcContext rpcContext)
        {
            ;
        }

        private void _client_OnResponse(System.Net.Http.HttpResponseMessage response, RpcContext rpcContext)
        {
            ;
        }

        private void _client_OnRequest(System.Net.Http.HttpRequestMessage request, RpcContext rpcContext)
        {
            var content = request.Content;
            ;
        }
        private void APIClient_RequestContentDataHandler(ref object data)
        {
            if (tokenFunc != null)
            {
                var reqModel = (data as RequestModel);
                if (reqModel != null)
                {
                    reqModel.Header.Token = tokenFunc();
                }
            }
        }
        public void RegisterTokenFunc(Func<string> tokenFunc)
        {
            this.tokenFunc = tokenFunc;
        }

        public static void Init(RpcHttpClient rpcHttpClient, RpcHttpClient rpcHttpClient2, string environmentType = "")
        {
            _Init = new APIClient(rpcHttpClient, rpcHttpClient2, environmentType);
        }

        public async Task<TResponse> BIAPI<TResponse, TRequest>(TRequest request)
            where TRequest : BaseBIRequest
            where TResponse : BIResponse
        {
            //if (!BIAPIID.APIID.ContainsKey(request.APIKey))
            //{
            //    return new BIResponse() { code = -1, msg = "未配置对应的APIID" } as TResponse;
            //}
            //request.APIId = BIAPIID.APIID[request.APIKey];
            if (string.IsNullOrWhiteSpace(request.Url))
            {
                switch (request.Version)
                {
                    case 2:
                        return await _v2Client.PostAsync<TRequest, TResponse>(request.Action, request);
                    default:
                        return await _client.PostAsync<TRequest, TResponse>(request.Action, request);
                }
            }
            else
            {
                var requestJson = JsonConvert.SerializeObject(request);
                if (!string.IsNullOrWhiteSpace(request.BISecret))
                {
                    //私有化BI公网访问模式
                    //处理私有化BI Analysis类型
                    //int categoryType = 0;
                    //switch (request.APIType)
                    //{
                    //    case Event:
                    //    case EventV2:
                    //        categoryType = 40001;
                    //        break;
                    //    case Template:
                    //    case TemplateV2:
                    //        categoryType = 40002;
                    //        break;
                    //    case Scatter:
                    //    case ScatterV2:
                    //        categoryType = 40003;
                    //        break;
                    //    case Attribute:
                    //    case AttributeV2:
                    //        categoryType = 40006;
                    //        break;
                    //}
                }
                var requestContent = new StringContent(requestJson, encoding: Encoding.UTF8, MediaType.json);
                var url = request.Url + request.Action;
                var response = await _httpClient.PostAsync(url, requestContent);
                if (response.IsSuccessStatusCode)
                {
                    var responseJson = await response.Content.ReadAsStringAsync();
#if DEBUG
                    try
                    {
                        return JsonConvert.DeserializeObject<TResponse>(responseJson);
                    }
                    catch
                    {
                        throw new Exception(responseJson);
                    }
#endif
                    return JsonConvert.DeserializeObject<TResponse>(responseJson);
                }
                else
                {
                    var res = System.Activator.CreateInstance<TResponse>();
                    res.code = -1;
                    res.msg = $"code:{(int)response.StatusCode}";
                    return res;
                }
            }
        }

        public async Task<List<TResponseItemModel>> GetBIAPITable<TResponseItemModel>(BIRequest request)
                    where TResponseItemModel : class
        {
            if (!string.IsNullOrWhiteSpace(request.APIType) && request.APIType.EndsWith("V2"))
            {
                request.Version = 2;
            }
            //私有化BI
            if (!string.IsNullOrWhiteSpace(request.BISecret))
            {
                string requestJson = JsonConvert.SerializeObject(request);
                var result = await SPLBIPostAsync<SPLBIAnalysisResponse<TResponseItemModel>>(request.Url, request.Action, requestJson, request.APPID, request.BISecret, request.BIIV, request.Version + "");
                if (result.code == 1 && result.data != null)
                {
                    return result.data.table.current.Result;
                }
                return new List<TResponseItemModel>();
            }
            switch (request.APIType)
            {
                case Attribute:
                case AttributeV2:
                case Template:
                case TemplateV2:
                    var biAttributeResponse = await BIAPI<BIAttributeResponse<TResponseItemModel>, BIRequest>(request);
                    if (biAttributeResponse == null)
                    {
                        return new List<TResponseItemModel>();
                    }
                    return biAttributeResponse.table;
                case Segment:
                case SegmentV2:
                    var biSegmentResponse = await BIAPI<BISegmentResponse<TResponseItemModel>, BIRequest>(request);
                    if (biSegmentResponse == null)
                    {
                        return new List<TResponseItemModel>();
                    }
                    return biSegmentResponse.table;
                case Scatter:
                case ScatterV2:
                    var biScatterResponse = await BIAPI<BIScatterResponse<TResponseItemModel>, BIRequest>(request);
                    if (biScatterResponse == null)
                    {
                        return new List<TResponseItemModel>();
                    }
                    return biScatterResponse.table;
                //case EventV2:
                //    var biResponseEventV2 = await BIAPI<BIResponseV2<TResponseItemModel>, BIRequest>(request);
                //    if (biResponseEventV2 == null)
                //    {
                //        return new List<TResponseItemModel>();
                //    }
                //    return biResponseEventV2.data.rows;
                case Event:
                case EventV2:
                default:
                    var biResponse = await BIAPI<BIResponse<TResponseItemModel>, BIRequest>(request);
                    if (biResponse == null)
                    {
                        return new List<TResponseItemModel>();
                    }
                    return biResponse.table.current.Result;
            }

        }

        /// <summary>
        /// IMS消费发券追溯接口-旧
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<BIGetBatchOrderSendResResponse> BIGetBatchOrderSendRes(BIGetBatchOrderSendResRequest request)
        {
            return await _client.PostAsync<BIGetBatchOrderSendResRequest, BIGetBatchOrderSendResResponse>("Query/GetBatchOrderSendRes", request);
        }

        /// <summary>
        /// BI消费发资源(积分、券、抽奖机会)追溯接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<BIGetConsumeSendResourceRecordResponse> BIGetConsumeSendResource(BIGetConsumeSendResourceRecordRequest request)
        {
            return await _client.PostAsync<BIGetConsumeSendResourceRecordRequest, BIGetConsumeSendResourceRecordResponse>("Query/GetConsumeRecords", request);
        }
        /// <summary>
        /// 本地BI-根据临时标签Code查询用户列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<SPLBIProjectNewTagGetUserListByUniqIDRsponse> SPLBIProjectNewTagGetUserListByUniqID(SPLBIProjectNewTagGetUserListByUniqIDRequest request)
        {
            var dataDic = new Dictionary<string, string> { { "projectid", request.projectId + "" }, { "category", "user" }, { "uniqueid", request.uniqueid }, { "type", "export" } };
            var url = ApiEncryptSvc.BuildApiUrl(null, request.Secret, request.Url + "api/Project/NewTagGetUserListByUniqID/" + request.projectId);

            var requestJson = JsonConvert.SerializeObject(dataDic);
            var requestContent = new StringContent(requestJson, encoding: Encoding.UTF8, MediaType.json);

            var response = await _httpClient.PostAsync(url, requestContent);
            if (response.IsSuccessStatusCode)
            {
                var responseJson = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<SPLBIProjectNewTagGetUserListByUniqIDRsponse>(responseJson);
            }
            else
            {
                //var res = System.Activator.CreateInstance<TResponse>();
                //res.code = -1;
                //res.msg = $"code:{(int)response.StatusCode}";
                //return res;
                return null;
            }

        }
        /// <summary>
        /// 本地BI-获取标签列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<object> SPLBIProjectGetTags(SPLBIProjectNewTagGetUserListByUniqIDRequest request)
        {
            var dataDic = new Dictionary<string, string> { { "projectid", request.projectId + "" } };
            var url = ApiEncryptSvc.BuildApiUrl(null, request.Secret, request.Url + "api/Project/GetTags/" + request.projectId);

            var requestJson = JsonConvert.SerializeObject(dataDic);
            var requestContent = new StringContent(requestJson, encoding: Encoding.UTF8, MediaType.json);

            var response = await _httpClient.PostAsync(url, requestContent);
            if (response.IsSuccessStatusCode)
            {
                var responseJson = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<object>(responseJson);
            }
            else
            {
                //var res = System.Activator.CreateInstance<TResponse>();
                //res.code = -1;
                //res.msg = $"code:{(int)response.StatusCode}";
                //return res;
                return null;
            }

        }
        /// <summary>
        /// 本地BI-生成临时标签
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<SPLBIProjectTempCodeQuerySqlResponse> SPLBIProjectTempCodeQuerySql(SPLBIProjectTempCodeQuerySql request)
        {
            var dataDic = new Dictionary<string, object> { { "projectid", request.projectId + "" }, { "tags", request.tags } };
            var url = ApiEncryptSvc.BuildApiUrl(null, request.Secret, request.Url + "api/Project/TempCodeQuerySql/" + request.projectId);

            var requestJson = JsonConvert.SerializeObject(dataDic);
            var requestContent = new StringContent(requestJson, encoding: Encoding.UTF8, MediaType.json);

            var response = await _httpClient.PostAsync(url, requestContent);
            if (response.IsSuccessStatusCode)
            {
                var responseJson = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<SPLBIProjectTempCodeQuerySqlResponse>(responseJson);
            }
            else
            {
                //var res = System.Activator.CreateInstance<TResponse>();
                //res.code = -1;
                //res.msg = $"code:{(int)response.StatusCode}";
                //return res;
                return null;
            }

        }

        /// <summary>
        /// BI获取用户标签
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<BITagsResponse> BITagsList(BITagsRequest request)
        {
            return await _client.PostAsync<BITagsRequest, BITagsResponse>("Query/GetUserTags", request);
        }

        public async Task<TResponse> BasicAPI<TResponse, TRequest>(string action, TRequest request)
            where TRequest : class
            where TResponse : class
        {
            return await _client.PostAsync<TRequest, TResponse>(action, request);
        }


        /// <summary>
        /// 本地BI-获取用户标签列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<SPLBIProjectGetUserTagsByMemberIDRsponse> SPLBIProjectGetUserTagsByMemberID(SPLBIProjectGetUserTagsByMemberIDRequest request)
        {
            var dataDic = new Dictionary<string, string> { { "PID", request.projectId.ToString() }, { "MemberID", request.memberId } };
            var url = ApiEncryptSvc.BuildApiUrl(null, request.Secret, request.Url + request.biAction);//https://middleware.spl-bi.com/api/Query/GetUserTags

            var requestJson = JsonConvert.SerializeObject(dataDic);
            var requestContent = new StringContent(requestJson, encoding: Encoding.UTF8, MediaType.json);

            var response = await _httpClient.PostAsync(url, requestContent);
            if (response.IsSuccessStatusCode)
            {
                var responseJson = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<SPLBIProjectGetUserTagsByMemberIDRsponse>(responseJson);
            }
            else
            {
                //var res = System.Activator.CreateInstance<TResponse>();
                //res.code = -1;
                //res.msg = $"code:{(int)response.StatusCode}";
                //return res;
                return null;
            }

        }

        #region BI 2.0

        /// <summary>
        /// 本地BI2.0-获取用户标签列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<SPLBIProjectGetUserTagsByMemberIDRsponseV2> SPLBIProjectGetUserTagsByMemberIDV2(SPLBIProjectGetUserTagsByMemberIDRequestV2 request)
        {

            var otherDic = JsonConvert.DeserializeObject<Dictionary<string, object>>(request.OtherData);
            var secret = otherDic != null ? otherDic["Secret"].ToString() : null;
            var iv = otherDic != null ? otherDic["IV"].ToString() : null;
            var appId = otherDic != null ? otherDic["AppId"].ToString() : null;

            var dataDic = new Dictionary<string, long> { { "project_id", request.projectId }, { "member_id", long.Parse(request.memberId) } };
            var url = request.Url + request.biAction;//https://middleware.spl-bi.com/api/Query/GetUserTags

            var requestJson = JsonConvert.SerializeObject(dataDic);
            #region 加密
            var body = AESUtil.AESEncrypt(requestJson, secret, iv);
            #endregion

            #region 签名
            var sign = MD5Util.GetMd5Hash(body + "&" + secret);
            #endregion

            var requestContent = new StringContent(body, encoding: Encoding.UTF8, MediaType.json);
            requestContent.Headers.Clear();
            requestContent.Headers.Add("content-type", "application/json; charset=utf-8");
            requestContent.Headers.Add("appId", appId);
            requestContent.Headers.Add("sign", sign);
            var response = await _httpClient.PostAsync(url, requestContent);

            if (response.IsSuccessStatusCode)
            {
                var responseJson = await response.Content.ReadAsStringAsync();
                try
                {
                    return JsonConvert.DeserializeObject<SPLBIProjectGetUserTagsByMemberIDRsponseV2>(responseJson);
                }
                catch (Exception ex)
                {
                    return null;
                }
            }
            else
            {
                //var res = System.Activator.CreateInstance<TResponse>();
                //res.code = -1;
                //res.msg = $"code:{(int)response.StatusCode}";
                //return res;
                return null;
            }

        }

        /// <summary>
        /// 本地BI2.0 获取当前项目标签
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<SPLBIProjectGetMallTagsRsponseV2> SPLBIProjectGetMallTagsV2(SPLBIProjectGetUserTagsByMemberIDRequestV2 request)
        {

            var otherDic = JsonConvert.DeserializeObject<Dictionary<string, object>>(request.OtherData);
            var secret = otherDic != null ? otherDic["Secret"].ToString() : null;
            var iv = otherDic != null ? otherDic["IV"].ToString() : null;
            var appId = otherDic != null ? otherDic["AppId"].ToString() : null;

            var dataDic = new Dictionary<string, long> { { "project_id", request.projectId } };
            var url = request.Url + request.biAction;

            var requestJson = JsonConvert.SerializeObject(dataDic);
            #region 加密
            var body = AESUtil.AESEncrypt(requestJson, secret, iv);
            #endregion

            #region 签名
            var sign = MD5Util.GetMd5Hash(body + "&" + secret);
            #endregion

            var requestContent = new StringContent(body, encoding: Encoding.UTF8, MediaType.json);
            requestContent.Headers.Clear();
            requestContent.Headers.Add("content-type", "application/json; charset=utf-8");
            requestContent.Headers.Add("appId", appId);
            requestContent.Headers.Add("sign", sign);
            var response = await _httpClient.PostAsync(url, requestContent);

            if (response.IsSuccessStatusCode)
            {
                var responseJson = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<SPLBIProjectGetMallTagsRsponseV2>(responseJson);
            }
            else
            {
                //var res = System.Activator.CreateInstance<TResponse>();
                //res.code = -1;
                //res.msg = $"code:{(int)response.StatusCode}";
                //return res;
                return null;
            }

        }

        #endregion BI 2.0


        /// <summary>
        /// 请求接口
        /// </summary>
        /// <param name="path"></param>
        /// <param name="categoryType"></param>
        /// <param name="body"></param>
        /// <param name="appId"></param>
        /// <param name="secret"></param>
        /// <param name="iv"></param>
        /// <returns></returns>
        public async Task<T> SPLBIPostAsync<T>(string url, string action, string body, string appId, string secret, string iv, string version = null) where T : SPLBIResponse, new()
        {
            //压缩json字符串
            //body = JsonConvert.SerializeObject(JsonConvert.DeserializeObject(body));

            #region 加密

            body = ApiEncryptSvc.AESEncrypt(body, secret, iv);

            #endregion

            #region 签名

            var sign = ApiEncryptSvc.GetMd5Hash(body + "&" + secret);

            #endregion

            using (var httpClient = new HttpClient())
            {
                url = url + (action.EndsWith("/") ? action : action + "/");
                var stringContent = new StringContent(body);
                stringContent.Headers.Clear();
                stringContent.Headers.Add("content-type", "application/json; charset=utf-8");
                stringContent.Headers.Add("appId", appId);
                stringContent.Headers.Add("sign", sign);
                if (!string.IsNullOrWhiteSpace(version))
                {
                    stringContent.Headers.Add("Mallcoo-BI-Version", version);
                }
                try
                {
                    var res = await httpClient.PostAsync(url, stringContent);
                    if (res.StatusCode != System.Net.HttpStatusCode.OK)
                    {
                        var resEntity = new T
                        {
                            code = 0,
                            message = res.StatusCode.GetHashCode().ToString(),
                            content = res.ReasonPhrase
                        };
                        return resEntity;
                    }
                    var res1 = await res.Content.ReadAsStringAsync();
                    try
                    {
                        return JsonConvert.DeserializeObject<T>(res1);
                    }
                    catch
                    {
                        return new T() { code = -2, message = res1 };
                    }
                }
                catch (Exception ex)
                {
                    return new T() { code = -1, message = ex.Message };
                }
            }
        }
    }
}
