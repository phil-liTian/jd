using Mc.Custom.BIAPIClient.ContractModel;
using Newtonsoft.Json;
using Raven.Rpc.HttpProtocol;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Linq;

namespace Mc.Custom.BIAPIClient
{
    public class APIClient
    {

        private static APIClient _Init;


        /// <summary>
        /// BI1.0
        /// </summary>
        private HttpClient _client;
        /// <summary>
        /// BI2.0
        /// </summary>
        private HttpClient _v2client;
        /// <summary>
        /// 私有化BI
        /// </summary>
        private HttpClient _splbiHttpClient;
        private Func<string> tokenFunc;
        private int _environmentType;
        private JsonConvertHelper.IJsonConvert _jsonConvertHelper;
        internal JsonConvertHelper.IJsonConvert JsonConvert
        {
            get
            {
                if (_jsonConvertHelper == null)
                {
                    _jsonConvertHelper = new JsonConvertHelper.NewtonsoftJsonConvert();
                }
                return _jsonConvertHelper;
            }
            set { _jsonConvertHelper = value; }
        }
        internal Func<long, IList<string>, Task<List<BIRequestConfigModel>>> GetBIRequestsFunc { get; set; }
        public static APIClient GetInstance
        {
            get
            {
                if (_Init == null)
                {
                    throw new Exception($"请先执行{typeof(APIClient).FullName}.Init方法初始化客户端");
                }
                if (_Init.GetBIRequestsFunc == null && CustomAPIClient.GetInstance == null)
                {
                    throw new Exception($"请注册biRequestConfigGetFunc或传入定制站点V1客户端");
                }
                return _Init;
            }
        }
        public APIClient(HttpClient httpClient, HttpClient httpClientV2, int environmentType)
        {
            _client = httpClient;
            _v2client = httpClientV2;
            #region 私有化BI客户端配置
            _splbiHttpClient = new HttpClient();
            //超时时间180s
            _splbiHttpClient.Timeout = new TimeSpan(0, 3, 0);
            _splbiHttpClient.DefaultRequestHeaders.Clear();
            #endregion
            _environmentType = environmentType;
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

        /// <summary>
        /// 初始化客户端
        /// </summary>
        /// <param name="biOpenApi">BI2.0</param>
        /// <param name="rpcHttpClientCustomAPI"></param>
        /// <param name="environmentType">当前环境 0.本地、测试，1.预发布，2.正式</param>
        public static void Init(string biOpenApi, int environmentType, RpcHttpClient rpcHttpClientCustomAPI)
        {
            var httpClient = new HttpClient()
            {
                BaseAddress = new Uri(biOpenApi),
                Timeout = new TimeSpan(0, 2, 0),
            };
            var httpClientV2 = new HttpClient()
            {
                BaseAddress = new Uri(biOpenApi),
                Timeout = new TimeSpan(0, 2, 0),
            };
            _Init = new APIClient(httpClient, httpClientV2, environmentType);
            CustomAPIClient.Init(rpcHttpClientCustomAPI);
        }
        /// <summary>
        /// 初始化客户端
        /// </summary>
        /// <param name="biOpenApi">BI2.0</param>
        /// <param name="environmentType">当前环境 0.本地、测试，1.预发布，2.正式</param>
        /// <param name="biRequestConfigGetFunc">mallid,biKeys</param>
        public static void Init(string biOpenApi, int environmentType, Func<long, IList<string>, Task<List<ContractModel.BIRequestConfigModel>>> biRequestConfigGetFunc)
        {
            var httpClient = new HttpClient()
            {
                BaseAddress = new Uri(biOpenApi),
                Timeout = new TimeSpan(0, 2, 0),
            };
            var httpClientV2 = new HttpClient()
            {
                BaseAddress = new Uri(biOpenApi),
                Timeout = new TimeSpan(0, 2, 0),
            };
            _Init = new APIClient(httpClient, httpClientV2, environmentType);
            _Init.GetBIRequestsRegister(biRequestConfigGetFunc);
        }



        /// <summary>
        /// 获取BIRequest配置列表
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="apiKeys"></param>
        /// <returns></returns>
        public async Task<List<BIRequest>> GetBIRequests(long mallId, List<string> apiKeys)
        {
            List<BIRequestConfigModel> BIConfigList = null;
            if (GetBIRequestsFunc == null)
            {
                var biRequests = await CustomAPIClient.GetInstance.BIRequestConfig(new CustomAPIClient.BIRequestConfigRequest()
                {
                    MallID = mallId,
                    APIKeys = apiKeys,
                });
                if (biRequests.Code == 1 && biRequests.Data != null)
                {
                    BIConfigList = biRequests.Data;
                }
            }
            else
            {
                BIConfigList = await GetBIRequestsFunc(mallId, apiKeys);
            }
            if (BIConfigList != null)
            {
                return BIConfigList.Select(o =>
                {
                    var _o = new BIRequest()
                    {
                        MallID = mallId,
                        Action = o.Action,
                        APIId = o.APIId,
                        APIKey = o.APIKey,
                        APIType = o.APIType,
                        ProjectId = o.ProjectId,
                        Url = o.APIUrl,
                        HasBIWebData = o.HasBIWebData,
                        ContrastType = o.ContrastType,
                        Version = o.APIType.EndsWith("V2") ? "2.0" : "",
                        SelectedGroups = o.SelectedGroups.Select(p => new BISelectedGroupsModel
                        {
                            Category = p.Category,
                            Code = p.Code,
                            Type = p.Type,
                            Value = p.Value
                        }).ToList(),
                    };
                    //SPLBI-私有化BI信息
                    if (o.SPLBIApp != null)
                    {
                        _o.APPID = o.SPLBIApp.AppId;
                        _o.BISecret = o.SPLBIApp.Secret;
                        _o.BIIV = o.SPLBIApp.IV;
                        _o.Version = o.SPLBIApp.Version;
                    }
                    //OtherData格式化
                    try
                    {
                        if (!string.IsNullOrWhiteSpace(o.OtherData))
                        {
                            var otherData = JsonConvert.Deserialize<CustomAPIClient.BIRequestConfigOtherData>(o.OtherData);
                            if (otherData != null)
                            {
                                _o.RequestHeader = otherData.RequestHeader;
                            }
                        }
                    }
                    catch { }
                    return _o;
                }).ToList();
            }
            return new List<BIRequest>();
        }
        public async Task<BIRequest> GetBIRequest(long mallId, string apiKey)
        {
            var list = await GetBIRequests(mallId, new List<string>() { apiKey });
            return list.FirstOrDefault();
        }

        public async Task<TResponse> BIAPI<TResponse, TRequest>(TRequest request)
            where TRequest : BaseBIRequest
            where TResponse : BIResponse
        {
            if (request.SelectedGroups?.Count == 0)
            {
                request.SelectedGroups = null;
            }
            if (request.FilterConditions?[0].Conditions?.Count == 0)
            {
                request.FilterConditions = null;
            }
            if (request.ConditionGroup?.Conditions?.Count == 0)
            {
                request.ConditionGroup = null;
            }
            if (_environmentType == 0 && string.IsNullOrWhiteSpace(request.Url))
            {
                //使用CustomAPI实现本地及测试环境调用正式BI接口
                //request.APIId = BIAPIClient.BIAPIID.APIID[request.APIKey];
                string url = "https://m.mallcoo.cn/api/custom/bi/developbiv2";
                //string url = "http://localhost:52165/bi/developbiv2";
                string action = "http://biopenapi.service.mallcoo.cn/" + request.Action;
                if ((request.APIType == Common.Segment || request.APIType == Common.SegmentV2) && !string.IsNullOrEmpty(request.Url))
                {
                    action = request.Url + request.Action;
                }
                string json = JsonConvert.Serialize(request);
                long timestamp = ApiEncryptSvc.GetTimeStamp();
                string sign = Common.DevelopAPISign(new { action, request = json, header = request.RequestHeader, timestamp });
                string requestJson = JsonConvert.Serialize(new { action, request = json, header = request.RequestHeader, timestamp, sign });
                var requestContent = new StringContent(requestJson, encoding: Encoding.UTF8, MediaType.json);
                var response = await _splbiHttpClient.PostAsync(url, requestContent);
                response.EnsureSuccessStatusCode();
                var responseJson = await response.Content.ReadAsStringAsync();
                var res = JsonConvert.Deserialize<CustomAPIClient.ResponseModel<string>>(responseJson);
                //var res = JsonConvert.Deserialize<Raven.Rpc.IContractModel.ResponseModel<string>>(responseStr);
                if (res.Code == 1)
                {
                    return JsonConvert.Deserialize<TResponse>(res.Data);
                }
                var r = System.Activator.CreateInstance<TResponse>();
                r.msg = res.Message;
                return r;
            }
            //if (!BIAPIID.APIID.ContainsKey(request.APIKey))
            //{
            //    return new BIResponse() { code = -1, msg = "未配置对应的APIID" } as TResponse;
            //}
            //request.APIId = BIAPIID.APIID[request.APIKey];
            if (string.IsNullOrWhiteSpace(request.Url))
            {
                switch (request.Version)
                {
                    case "2":
                    case "2.0":
                        return await V2PostAsync<TRequest, TResponse>(request.Action, request, request.RequestHeader);
                    default:
                        return await PostAsync<TRequest, TResponse>(request.Action, request, request.RequestHeader);
                }
            }
            else
            {
                var requestJson = JsonConvert.Serialize(request);
                var requestContent = new StringContent(requestJson, encoding: Encoding.UTF8, MediaType.json);
                var url = request.Url + request.Action;
                var response = await _splbiHttpClient.PostAsync(url, requestContent);
                if (response.IsSuccessStatusCode)
                {
                    var responseJson = await response.Content.ReadAsStringAsync();
                    //DEBUG模式反序列化出现异常直接返回原始Json文本
#if DEBUG
                    try
                    {
                        return JsonConvert.Deserialize<TResponse>(responseJson);
                    }
                    catch
                    {
                        throw new Exception(responseJson);
                    }
#endif
                    return JsonConvert.Deserialize<TResponse>(responseJson);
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

        /// <summary>
        /// 通用调用BI接口方法，直接返回解析后的ItemModel集合
        /// </summary>
        /// <typeparam name="TResponseItemModel">BI接口返回ItemModel</typeparam>
        /// <typeparam name="TRequest"></typeparam>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<List<TResponseItemModel>> GetBIAPITable<TResponseItemModel>(BIRequest request)
        //where TRequest : BIRequest
        //where TResponseItemModel : class
        {
            var res = await GetBIAPIDataAndColumns<TResponseItemModel>(request);
            if (res.Code == 1 && res.Data != null)
            {
                return res.Data.table;
            }
            else
            {
                throw new Exception(res.Message);
            }
            //if (!string.IsNullOrWhiteSpace(request.APIType) && request.APIType.EndsWith("V2"))
            //{
            //    request.Version = "2.0";
            //}
            //switch (request.APIType)
            //{
            //    case Common.SPLBIEvent:
            //        string requestJson = JsonConvert.Serialize(request);
            //        var result = await SPLBIPostAsync<SPLBIAnalysisResponse<TResponseItemModel>>(request);
            //        if (result.code == 1 && result.data != null)
            //        {
            //            return result.data.table.current.Result;
            //        }
            //        else
            //        {
            //            return new List<TResponseItemModel>();
            //        }
            //    case Common.Attribute:
            //    case Common.AttributeV2:
            //    case Common.Template:
            //    case Common.TemplateV2:
            //        var biAttributeResponse = await BIAPI<BIAttributeResponse<TResponseItemModel>, BIRequest>(request);
            //        if (biAttributeResponse != null && biAttributeResponse.code == 1)
            //        {
            //            return biAttributeResponse.table;
            //        }
            //        return new List<TResponseItemModel>();
            //    case Common.Segment:
            //    case Common.SegmentV2:
            //        var biSegmentResponse = await BIAPI<BISegmentResponse<TResponseItemModel>, BIRequest>(request);
            //        if (biSegmentResponse != null && biSegmentResponse.code == 1)
            //        {
            //            return biSegmentResponse.table;
            //        }
            //        return new List<TResponseItemModel>();
            //    case Common.Scatter:
            //    case Common.ScatterV2:
            //        var biScatterResponse = await BIAPI<BIScatterResponse<TResponseItemModel>, BIRequest>(request);
            //        if (biScatterResponse != null && biScatterResponse.code == 1)
            //        {
            //            return biScatterResponse.table;
            //        }
            //        return new List<TResponseItemModel>();
            //    //case EventV2:
            //    //    var biResponseEventV2 = await BIAPI<BIResponseV2<TResponseItemModel>, BIRequest>(request);
            //    //    if (biResponseEventV2 == null)
            //    //    {
            //    //        return new List<TResponseItemModel>();
            //    //    }
            //    //    return biResponseEventV2.data.rows;
            //    case Common.Event:
            //    case Common.EventV2:
            //    default:
            //        var biResponse = await BIAPI<BIResponse<TResponseItemModel>, BIRequest>(request);
            //        if (biResponse != null && biResponse.code == 1)
            //        {
            //            return biResponse.table.current.Result;
            //        }
            //        return new List<TResponseItemModel>();
            //}

        }

        /// <summary>
        /// 通用调用BI接口方法，直接返回Data和Columns
        /// </summary>
        /// <typeparam name="TResponseItemModel">BI接口返回ItemModel</typeparam>
        /// <typeparam name="TRequest"></typeparam>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel<BIResponseData<TResponseItemModel>, int>> GetBIAPIDataAndColumns<TResponseItemModel>(BIRequest request)
        //where TRequest : BIRequest
        //where TResponseItemModel : class
        {
            if (!string.IsNullOrWhiteSpace(request.APIType) && request.APIType.EndsWith("V2"))
            {
                request.Version = "2.0";
            }
            var res = new ResponseModel<BIResponseData<TResponseItemModel>, int>()
            {
                Code = 1,
                Data = new BIResponseData<TResponseItemModel>(),
            };
            try
            {
                switch (request.APIType)
                {
                    case Common.SPLBIEvent:
                        var splbiResult = await SPLBIPostAsync<SPLBIAnalysisResponse<TResponseItemModel>>(request);
                        if (splbiResult.code == 1 && splbiResult.data != null)
                        {
                            res.Data.table = splbiResult.data.table.current.Result;
                            res.Data.columns = splbiResult.data.columns;
                        }
                        else
                        {
                            res.Code = splbiResult.code;
                            res.Message = splbiResult.message;
                        }
                        break;
                    case Common.SPLBIAttribute:
                    case Common.SPLBIScatter:
                    case Common.SPLBITemplate:
                        var splbiAttributeResult = await SPLBIPostAsync<SPLBIAnalysisAttributeResponse<TResponseItemModel>>(request);
                        if (splbiAttributeResult.code == 1 && splbiAttributeResult.data != null)
                        {
                            res.Data.table = splbiAttributeResult.data.table;
                            res.Data.columns = splbiAttributeResult.data.columns;
                        }
                        else
                        {
                            res.Code = splbiAttributeResult.code;
                            res.Message = splbiAttributeResult.message;
                        }
                        break;
                    case Common.SPLBIScatterV2:
                        var splbiSegmentResult = await SPLBIPostAsync<SPLBIAnalysisSegmentResponse<TResponseItemModel>>(request, isConvertSPLBIV2Request: true);
                        if (splbiSegmentResult.code == 200 && splbiSegmentResult.data != null)
                        {
                            res.Data.table = splbiSegmentResult.data.table;
                            res.Data.columns = splbiSegmentResult.data.columns;
                        }
                        else
                        {
                            res.Code = splbiSegmentResult.code;
                            res.Message = splbiSegmentResult.message;
                        }
                        break;
                    case Common.Attribute:
                    case Common.AttributeV2:
                    case Common.Template:
                    case Common.TemplateV2:
                        var biAttributeResponse = await BIAPI<BIAttributeResponse<TResponseItemModel>, BIRequest>(request);
                        if (biAttributeResponse != null && biAttributeResponse.code == 1)
                        {
                            res.Data.table = biAttributeResponse.table;
                            res.Data.columns = biAttributeResponse.columns;
                        }
                        else
                        {
                            res.Code = biAttributeResponse.code;
                            res.Message = biAttributeResponse.msg;
                        }
                        break;
                    case Common.Segment:
                    case Common.SegmentV2:
                        var biSegmentResponse = await BIAPI<BISegmentResponse<TResponseItemModel>, BIRequest>(request);
                        if (biSegmentResponse != null && biSegmentResponse.code == 1)
                        {
                            res.Data.table = biSegmentResponse.table;
                            res.Data.columns = biSegmentResponse.columns;
                        }
                        else
                        {
                            res.Code = biSegmentResponse.code;
                            res.Message = biSegmentResponse.msg;
                        }
                        break;
                    case Common.Scatter:
                    case Common.ScatterV2:
                        var biScatterResponse = await BIAPI<BIScatterResponse<TResponseItemModel>, BIRequest>(request);
                        if (biScatterResponse != null && biScatterResponse.code == 1)
                        {
                            res.Data.table = biScatterResponse.table;
                            res.Data.columns = biScatterResponse.columns;
                        }
                        else
                        {
                            res.Code = biScatterResponse.code;
                            res.Message = biScatterResponse.msg;
                        }
                        break;
                    //case EventV2:
                    //    var biResponseEventV2 = await BIAPI<BIResponseV2<TResponseItemModel>, BIRequest>(request);
                    //    if (biResponseEventV2 == null)
                    //    {
                    //        return new List<TResponseItemModel>();
                    //    }
                    //    return biResponseEventV2.data.rows;
                    case Common.Event:
                    case Common.EventV2:
                    default:
                        var biResponse = await BIAPI<BIResponse<TResponseItemModel>, BIRequest>(request);
                        if (biResponse != null && biResponse.code == 1)
                        {
                            res.Data.table = biResponse.table.current.Result;
                            res.Data.columns = biResponse.columns;
                        }
                        else
                        {
                            res.Code = biResponse.code;
                            res.Message = biResponse.msg;
                        }
                        break;
                }
            }
            catch (Exception ex)
            {
                if (_environmentType != 2)
                {
                    throw new Exception(ex.Message + " | " + ex.InnerException?.Message);
                }
                res.Code = -1;
                res.Message = ex.Message;
            }
            return res;
        }

        /// <summary>
        /// 获取单个APIID的数据
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="mallId"></param>
        /// <param name="key"></param>
        /// <param name="startDate"></param>
        /// <param name="endDate"></param>
        /// <param name="biRequestOptions"></param>
        /// <returns></returns>
        public async Task<List<T>> GetBIAPITable<T>(long mallId, string key, DateTime? startDate = null, DateTime? endDate = null, Action<BIRequest> biRequestOptions = null)
        {
            var biRequest = await GetBIRequest(mallId, key);
            if (biRequest == null)
            {
                return new List<T>();
            }
            if (startDate.HasValue)
            {
                biRequest.StartDateTime = startDate.Value.Date;
            }
            if (endDate.HasValue)
            {
                biRequest.EndDateTime = endDate.Value.Date;
            }
            if (biRequestOptions != null)
            {
                biRequestOptions(biRequest);
            }
            return await GetBIAPITable<T>(biRequest);
        }

        /// <summary>
        /// 获取单个返回值
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="mallId"></param>
        /// <param name="key"></param>
        /// <param name="startDate"></param>
        /// <param name="endDate"></param>
        /// <param name="biRequestOptions"></param>
        /// <returns></returns>
        public async Task<T> GetBIAPIDataSingelElement<T>(long mallId, string key, DateTime? startDate = null, DateTime? endDate = null, Action<BIRequest> biRequestOptions = null)
        {
            var res = default(T);
            var resData = await GetBIAPITable<Dictionary<string, T>>(mallId, key, startDate, endDate, biRequestOptions);
            if (resData != null && resData.Count > 0 && resData.FirstOrDefault()?.Count > 0)
            {
                res = resData.First().First().Value;
            }
            return res;
        }

        #region 已废弃接口
        ///// <summary>
        ///// IMS消费发券追溯接口-旧
        ///// </summary>
        ///// <param name="request"></param>
        ///// <returns></returns>
        //public async Task<BIGetBatchOrderSendResResponse> BIGetBatchOrderSendRes(BIGetBatchOrderSendResRequest request)
        //{
        //    return await V2PostAsync<BIGetBatchOrderSendResRequest, BIGetBatchOrderSendResResponse>("Query/GetBatchOrderSendRes", request);
        //}

        ///// <summary>
        ///// BI消费发资源(积分、券、抽奖机会)追溯接口
        ///// </summary>
        ///// <param name="request"></param>
        ///// <returns></returns>
        //public async Task<BIGetConsumeSendResourceRecordResponse> BIGetConsumeSendResource(BIGetConsumeSendResourceRecordRequest request)
        //{
        //    return await V2PostAsync<BIGetConsumeSendResourceRecordRequest, BIGetConsumeSendResourceRecordResponse>("Query/GetConsumeRecords", request);
        //}

        #endregion

        /// <summary>
        /// 本地BI-根据临时标签Code查询用户列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<SPLBIProjectNewTagGetUserListByUniqIDRsponse> PrivateBIProjectNewTagGetUserListByUniqID(SPLBIProjectNewTagGetUserListByUniqIDRequest request)
        {
            var dataDic = new Dictionary<string, string> { { "projectid", request.projectId + "" }, { "category", "user" }, { "uniqueid", request.uniqueid }, { "type", "export" } };
            var url = ApiEncryptSvc.BuildApiUrl(null, request.Secret, request.Url + "api/Project/NewTagGetUserListByUniqID/" + request.projectId);

            var requestJson = JsonConvert.Serialize(dataDic);
            var requestContent = new StringContent(requestJson, encoding: Encoding.UTF8, MediaType.json);

            var response = await _splbiHttpClient.PostAsync(url, requestContent);
            if (response.IsSuccessStatusCode)
            {
                var responseJson = await response.Content.ReadAsStringAsync();
                return JsonConvert.Deserialize<SPLBIProjectNewTagGetUserListByUniqIDRsponse>(responseJson);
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
        public async Task<object> PrivateBIProjectGetTags(SPLBIProjectNewTagGetUserListByUniqIDRequest request)
        {
            var dataDic = new Dictionary<string, string> { { "projectid", request.projectId + "" } };
            var url = ApiEncryptSvc.BuildApiUrl(null, request.Secret, request.Url + "api/Project/GetTags/" + request.projectId);

            var requestJson = JsonConvert.Serialize(dataDic);
            var requestContent = new StringContent(requestJson, encoding: Encoding.UTF8, MediaType.json);

            var response = await _splbiHttpClient.PostAsync(url, requestContent);
            if (response.IsSuccessStatusCode)
            {
                var responseJson = await response.Content.ReadAsStringAsync();
                return JsonConvert.Deserialize<object>(responseJson);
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
        public async Task<SPLBIProjectTempCodeQuerySqlResponse> PrivateBIProjectTempCodeQuerySql(SPLBIProjectTempCodeQuerySql request)
        {
            var dataDic = new Dictionary<string, object> { { "projectid", request.projectId + "" }, { "tags", request.tags } };
            var url = ApiEncryptSvc.BuildApiUrl(null, request.Secret, request.Url + "api/Project/TempCodeQuerySql/" + request.projectId);

            var requestJson = JsonConvert.Serialize(dataDic);
            var requestContent = new StringContent(requestJson, encoding: Encoding.UTF8, MediaType.json);

            var response = await _splbiHttpClient.PostAsync(url, requestContent);
            if (response.IsSuccessStatusCode)
            {
                var responseJson = await response.Content.ReadAsStringAsync();
                return JsonConvert.Deserialize<SPLBIProjectTempCodeQuerySqlResponse>(responseJson);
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
            return await V2PostAsync<BITagsRequest, BITagsResponse>("Query/GetUserTags", request);
        }

        #region 私有化BI

        /// <summary>
        /// 私有化BI-获取用户标签列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<SPLBIProjectGetUserTagsByMemberIDRsponse> SPLBIProjectGetUserTagsByMemberID(SPLBIProjectGetUserTagsByMemberIDRequest request)
        {
            var dataDic = new Dictionary<string, string> { { "PID", request.projectId.ToString() }, { "MemberID", request.memberId } };
            var url = ApiEncryptSvc.BuildApiUrl(null, request.Secret, request.Url + request.biAction);//https://middleware.spl-bi.com/api/Query/GetUserTags

            var requestJson = JsonConvert.Serialize(dataDic);
            var requestContent = new StringContent(requestJson, encoding: Encoding.UTF8, MediaType.json);

            var response = await _splbiHttpClient.PostAsync(url, requestContent);
            if (response.IsSuccessStatusCode)
            {
                var responseJson = await response.Content.ReadAsStringAsync();
                return JsonConvert.Deserialize<SPLBIProjectGetUserTagsByMemberIDRsponse>(responseJson);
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
        /// 本地BI2.0-打会员标签
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<SPLBIResponse> SPLBIProjectAddMemberTagsByMemberIDV2(SPLBIProjectAddMemberTagsByMemberIDRequestV2 request)
        {

            var otherDic = JsonConvert.Deserialize<Dictionary<string, object>>(request.OtherData);
            var secret = otherDic != null ? otherDic["Secret"].ToString() : null;
            var iv = otherDic != null ? otherDic["IV"].ToString() : null;
            var appId = otherDic != null ? otherDic["AppId"].ToString() : null;

            var dataDic = new Dictionary<string, object> { { "project_id", request.projectId }, { "membership_id", request.memberId }, { "tag_name", request.tagName } };
            var url = request.Url + request.biAction;

            var requestJson = JsonConvert.Serialize(dataDic);
            #region 加密
            var body = ApiEncryptSvc.AESEncrypt(requestJson, secret, iv);
            #endregion

            #region 签名
            var sign = ApiEncryptSvc.GetMd5Hash(body + "&" + secret);
            #endregion

            var requestContent = new StringContent(body, encoding: Encoding.UTF8, MediaType.json);
            requestContent.Headers.Clear();
            requestContent.Headers.Add("content-type", "application/json; charset=utf-8");
            requestContent.Headers.Add("appId", appId);
            requestContent.Headers.Add("sign", sign);
            var response = await _splbiHttpClient.PostAsync(url, requestContent);

            if (response.IsSuccessStatusCode)
            {
                var result = response.Content.ReadAsStringAsync().Result;
                try
                {
                    return JsonConvert.Deserialize<SPLBIResponse>(result);
                }
                catch (Exception ex)
                {
                    var resEntity = new SPLBIResponse
                    {
                        code = 0,
                        message = ex.Message,
                    };
                    return resEntity;
                }
            }
            else
            {
                var resEntity = new SPLBIResponse
                {
                    code = 0,
                    message = response.StatusCode.GetHashCode().ToString(),
                    content = response.ReasonPhrase
                };
                return resEntity;// JsonConvert.Serialize(resEntity);
            }

        }


        /// <summary>
        /// 私有化BI2.0-获取用户标签列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<SPLBIProjectGetUserTagsByMemberIDRsponseV2> SPLBIProjectGetUserTagsByMemberIDV2(SPLBIProjectGetUserTagsByMemberIDRequestV2 request)
        {

            var otherDic = JsonConvert.Deserialize<Dictionary<string, object>>(request.OtherData);
            var secret = otherDic != null ? otherDic["Secret"].ToString() : null;
            var iv = otherDic != null ? otherDic["IV"].ToString() : null;
            var appId = otherDic != null ? otherDic["AppId"].ToString() : null;

            var dataDic = new Dictionary<string, long> { { "project_id", request.projectId }, { "member_id", long.Parse(request.memberId) } };
            var url = request.Url + request.biAction;//https://middleware.spl-bi.com/api/Query/GetUserTags

            var requestJson = JsonConvert.Serialize(dataDic);
            #region 加密
            var body = ApiEncryptSvc.AESEncrypt(requestJson, secret, iv);
            #endregion

            #region 签名
            var sign = ApiEncryptSvc.GetMd5Hash(body + "&" + secret);
            #endregion

            var requestContent = new StringContent(body, encoding: Encoding.UTF8, MediaType.json);
            requestContent.Headers.Clear();
            requestContent.Headers.Add("content-type", "application/json; charset=utf-8");
            requestContent.Headers.Add("appId", appId);
            requestContent.Headers.Add("sign", sign);
            var response = await _splbiHttpClient.PostAsync(url, requestContent);

            if (response.IsSuccessStatusCode)
            {
                var responseJson = await response.Content.ReadAsStringAsync();
                try
                {
                    return JsonConvert.Deserialize<SPLBIProjectGetUserTagsByMemberIDRsponseV2>(responseJson);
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
        /// 私有化BI2.0 获取当前项目标签
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<SPLBIProjectGetMallTagsRsponseV2> SPLBIProjectGetMallTagsV2(SPLBIProjectGetUserTagsByMemberIDRequestV2 request)
        {

            var otherDic = JsonConvert.Deserialize<Dictionary<string, object>>(request.OtherData);
            var secret = otherDic != null ? otherDic["Secret"].ToString() : null;
            var iv = otherDic != null ? otherDic["IV"].ToString() : null;
            var appId = otherDic != null ? otherDic["AppId"].ToString() : null;

            var dataDic = new Dictionary<string, long> { { "project_id", request.projectId } };
            var url = request.Url + request.biAction;

            var requestJson = JsonConvert.Serialize(dataDic);
            #region 加密
            var body = ApiEncryptSvc.AESEncrypt(requestJson, secret, iv);
            #endregion

            #region 签名
            var sign = ApiEncryptSvc.GetMd5Hash(body + "&" + secret);
            #endregion

            var requestContent = new StringContent(body, encoding: Encoding.UTF8, MediaType.json);
            requestContent.Headers.Clear();
            requestContent.Headers.Add("content-type", "application/json; charset=utf-8");
            requestContent.Headers.Add("appId", appId);
            requestContent.Headers.Add("sign", sign);
            var response = await _splbiHttpClient.PostAsync(url, requestContent);

            if (response.IsSuccessStatusCode)
            {
                var responseJson = await response.Content.ReadAsStringAsync();
                return JsonConvert.Deserialize<SPLBIProjectGetMallTagsRsponseV2>(responseJson);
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
        /// 私有化BI2.0 - 事件数据导入
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="eventData"></param>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<SPLBIResponse> SPLBIEventImport<T>(T eventData, BIRequest request) where T : ContractModel.SPLBI.Event
        {
            eventData.projectid = request.ProjectId;
            if (string.IsNullOrWhiteSpace(eventData.GetUniqueId()))
            {
                return new SPLBIResponse() { code = -1, message = "unique_id不能为空" };
            }
            var bodyJson = JsonConvert.Serialize(eventData);
            return await SPLBIPostAsync<SPLBIResponse>(request.Url, request.Action, bodyJson, request.APPID, request.BISecret, request.BIIV, request.Version);
        }
        /// <summary>
        /// 私有化BI2.0 - 事件数据导入
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="eventData"></param>
        /// <param name="mallId"></param>
        /// <param name="key"></param>
        /// <returns></returns>
        public async Task<SPLBIResponse> SPLBIEventImport<T>(T eventData, long mallId, string key) where T : ContractModel.SPLBI.Event
        {
            if (eventData != null)
            {
                var request = await GetBIRequest(mallId, key);
                if (request != null)
                {
                    var res = await SPLBIEventImport(eventData, request);
                    return res;
                }
                return new SPLBIResponse() { code = -1, message = "功能未配置" };
            }
            return new SPLBIResponse() { code = 0, message = "数据异常，未处理" };
        }

        /// <summary>
        /// 私有化BI2.0 - 事件数据导入
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="eventData"></param>
        /// <param name="mallId"></param>
        /// <param name="key"></param>
        /// <param name="ImportResultAsync">每条推送结果的处理</param>
        /// <returns></returns>
        public async Task<SPLBIResponse> SPLBIEventImport<T>(List<T> eventData, long mallId, string key, Func<SPLBIResponse, Task> ImportResultAsync = null) where T : ContractModel.SPLBI.Event
        {
            if (eventData?.Count > 0)
            {
                var request = await GetBIRequest(mallId, key);
                if (request != null)
                {
                    return await SPLBIEventImport(eventData, request);
                }
                else
                {
                    return new SPLBIResponse() { code = -1, message = "功能未配置" };
                }
            }
            else
            {
                return new SPLBIResponse() { code = 0, message = "数据异常，未处理" };
            }
        }

        /// <summary>
        /// 私有化BI2.0 - 事件数据导入
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="eventData"></param>
        /// <param name="request"></param>
        /// <param name="ImportResultAsync">每条推送结果的处理</param>
        /// <returns></returns>
        public async Task<SPLBIResponse> SPLBIEventImport<T>(List<T> eventData, BIRequest request, Func<SPLBIResponse, Task> ImportResultAsync = null) where T : ContractModel.SPLBI.Event
        {
            if (eventData?.Count > 0)
            {
                if (request != null)
                {
                    if (ImportResultAsync == null)
                    {
                        foreach (var item in eventData)
                        {
                            item.projectid = request.ProjectId;
                            if (string.IsNullOrWhiteSpace(item.GetUniqueId()))
                            {
                                return new SPLBIResponse() { code = -1, message = "unique_id不能为空" };
                            }
                        };
                        var bodyJson = JsonConvert.Serialize(eventData);
                        return await SPLBIPostAsync<SPLBIResponse>(request.Url, request.Action, bodyJson, request.APPID, request.BISecret, request.BIIV, request.Version);
                    }
                    else
                    {
                        foreach (var item in eventData)
                        {
                            if (item != null)
                            {
                                var res = await SPLBIEventImport(item, request);
                                await ImportResultAsync(res);
                            }
                        }
                    }
                    return new SPLBIResponse() { code = 1 };
                }
                else
                {
                    return new SPLBIResponse() { code = -1, message = "功能未配置" };
                }
            }
            else
            {
                return new SPLBIResponse() { code = 0, message = "数据异常，未处理" };
            }
        }

        /// <summary>
        /// 私有化BI-请求接口
        /// </summary>
        /// <param name="request"></param>
        /// <param name="isConvertSPLBIV2Request"></param>
        /// <returns></returns>
        public async Task<T> SPLBIPostAsync<T>(BIRequest request, bool isConvertSPLBIV2Request = false) where T : SPLBIResponse, new()
        {
            if (request.SelectedGroups?.Count == 0)
            {
                request.SelectedGroups = null;
            }
            if (request.FilterConditions?[0].Conditions?.Count == 0)
            {
                request.FilterConditions = null;
            }
            if (request.ConditionGroup?.Conditions?.Count == 0)
            {
                request.ConditionGroup = null;
            }
            string bodyJson;
            if (isConvertSPLBIV2Request)
            {
                var splbiRequest = request.ToSPLBIAPIV2Request();
                bodyJson = JsonConvert.Serialize(splbiRequest);
            }
            else
            {
                bodyJson = JsonConvert.Serialize(request);
            }
            return await SPLBIPostAsync<T>(request.Url, request.Action, bodyJson, request.APPID, request.BISecret, request.BIIV, request.Version);
        }
        /// <summary>
        /// 私有化BI-请求接口
        /// </summary>
        /// <param name="url"></param>
        /// <param name="action"></param>
        /// <param name="body"></param>
        /// <param name="appId"></param>
        /// <param name="secret"></param>
        /// <param name="iv"></param>
        /// <param name="version"></param>
        /// <returns></returns>
        public async Task<T> SPLBIPostAsync<T>(string url, string action, string body, string appId, string secret, string iv, string version) where T : SPLBIResponse, new()
        {
            //压缩json字符串
            //body = JsonConvert.SerializeObject(JsonConvert.DeserializeObject(body));

            #region 加密

            var requestJson = ApiEncryptSvc.AESEncrypt(body, secret, iv);

            #endregion

            #region 签名

            var sign = ApiEncryptSvc.GetMd5Hash(requestJson + "&" + secret);

            #endregion

            using (var httpClient = new HttpClient())
            {
                url = url + (action.EndsWith("/") ? action : action + "/");
                var stringContent = new StringContent(requestJson);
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
                        return JsonConvert.Deserialize<T>(res1);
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


        #endregion 私有化BI

        /// <summary>
        /// BI1.0-请求接口
        /// </summary>
        /// <typeparam name="TRequest"></typeparam>
        /// <typeparam name="TResponse"></typeparam>
        /// <param name="action"></param>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<TResponse> PostAsync<TRequest, TResponse>(string action, TRequest request, Dictionary<string, string> header = null) where TResponse : BIResponse
        {
            try
            {
                var requestJson = JsonConvert.Serialize(request);
                var requestContent = new StringContent(requestJson, Encoding.UTF8, MediaType.json);
                if (header != null)
                {
                    foreach (var item in header)
                    {
                        requestContent.Headers.Add(item.Key, item.Value);
                    }
                }
                var response = await _client.PostAsync(action, requestContent);
                if (response.IsSuccessStatusCode)
                {
                    var resJson = await response.Content.ReadAsStringAsync();
                    return JsonConvert.Deserialize<TResponse>(resJson);
                }
                var res = System.Activator.CreateInstance<TResponse>();
                res.code = (int)response.StatusCode;
                res.msg = "请求失败";
                return res;
            }
            catch (Exception ex)
            {
                if (_environmentType != 2)
                {
                    throw new Exception(ex.Message + " | " + ex.InnerException?.Message);
                }
                var res = System.Activator.CreateInstance<TResponse>();
                res.code = -1;
                res.msg = ex.Message;
                return res;
            }
        }
        /// <summary>
        /// BI2.0-请求接口
        /// </summary>
        /// <typeparam name="TRequest"></typeparam>
        /// <typeparam name="TResponse"></typeparam>
        /// <param name="action"></param>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<TResponse> V2PostAsync<TRequest, TResponse>(string action, TRequest request, Dictionary<string, string> header = null) where TResponse : BIResponse
        {
            try
            {
                var requestJson = JsonConvert.Serialize(request);
                var requestContent = new StringContent(requestJson, Encoding.UTF8, MediaType.json);
                if (header != null)
                {
                    foreach (var item in header)
                    {
                        requestContent.Headers.Add(item.Key, item.Value);
                    }
                }
                var response = await _v2client.PostAsync(action, requestContent);
                if (response.IsSuccessStatusCode)
                {
                    var resJson = await response.Content.ReadAsStringAsync();
                    return JsonConvert.Deserialize<TResponse>(resJson);
                }
                var res = System.Activator.CreateInstance<TResponse>();
                res.code = (int)response.StatusCode;
                res.msg = "请求失败";
                return res;
            }
            catch (Exception ex)
            {
                if (_environmentType != 2)
                {
                    throw new Exception(ex.Message + " | " + ex.InnerException?.Message);
                }
                var res = System.Activator.CreateInstance<TResponse>();
                res.code = -1;
                res.msg = ex.Message;
                return res;
            }
        }
    }
}
