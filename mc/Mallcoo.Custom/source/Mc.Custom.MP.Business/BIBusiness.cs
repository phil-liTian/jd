using Mc.Custom.BIAPIClient;
using Mc.Custom.BIAPIClient.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.BI;
using Mc.Custom.Entity.BI;
using Mc.Custom.MP.Repository.BI;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Business
{
    public class BIBusiness
    {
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
        private const string SPLBIEvent = "SPLBIEvent";
        private const string SPLBIAttribute = "SPLBIAttribute";
        private static BIRequestConfigRepository biRequestConfigRepository = MongoDB.Repository.RepositoryContainer.Resolve<BIRequestConfigRepository>();
        private static bool IsPublished = true;
        public static void Init(bool isPublished)
        {
            IsPublished = isPublished;
        }
        /// <summary>
        /// 兼容性保留，不应继续使用
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async static Task<BIAPIResponse> BIAPI(BaseBIAPIRequest request)
        {
            //获取BI接口配置
            var biRequestConfig = await biRequestConfigRepository.GetAsync(o => o.MallID == request.MallID && o.APIKey == request.Action);
            if (biRequestConfig == null)
            {
                return new BIAPIResponse()
                {
                    Code = 0,
                    Message = $"未配置当前请求【{request.Action}】"
                };
            }

            BIRequest biRequest = new BIRequest()
            {
                Action = biRequestConfig.Action,
                Url = biRequestConfig.APIUrl,
                APIType = biRequestConfig.APIType,
                APIId = biRequestConfig.APIID,
                ProjectId = biRequestConfig.ProjectId,
                SelectedGroups = biRequestConfig.SelectGroups.Select(o => new BISelectedGroupsModel()
                {
                    Category = o.Category,
                    Code = o.Code,
                    Type = o.Type,
                    Value = o.Value,
                    Values = o.Values,
                }).ToList(),
                StartDate = request.StartDate,
                EndDate = request.EndDate,
            };

            var biResponse = await BIAPI<BIResponse<object>, BIRequest>(biRequest);
            return new BIAPIResponse()
            {
                Data = biResponse.table.current.Result
            };
        }

        public async static Task<List<TResponseItemModel>> BIAPI_New<TResponseItemModel>(BaseBIAPIRequest request)
            where TResponseItemModel : class
        {
            var biRequest = await GetBIRequest(request);

            return await BIAPI_New<TResponseItemModel>(biRequest);
        }
        public async static Task<List<TResponseItemModel>> BIAPI_New<TResponseItemModel>(long mallId, string apiKey, DateTime startDate, DateTime? endDate = null, Action<BIRequest> biRequestOptions = null)
    where TResponseItemModel : class
        {
            var biRequest = await GetBIRequest(mallId, apiKey);
            biRequest.SetTime(startDate, endDate);
            if (biRequestOptions != null)
            {
                biRequestOptions(biRequest);
            }
            return await BIAPI_New<TResponseItemModel>(biRequest);
        }
        public async static Task<List<TResponseItemModel>> BIAPI_New<TResponseItemModel>(long mallId, string apiKey, string startDate, string endDate = null, Action<BIRequest> biRequestOptions = null)
where TResponseItemModel : class
        {
            var biRequest = await GetBIRequest(mallId, apiKey);
            biRequest.SetTime(startDate, endDate);
            if (biRequestOptions != null)
            {
                biRequestOptions(biRequest);
            }
            return await BIAPI_New<TResponseItemModel>(biRequest);
        }
        /// <summary>
        /// 通用调用BI接口方法，直接返回解析后的ItemModel集合
        /// </summary>
        /// <typeparam name="TResponseItemModel">BI接口返回ItemModel</typeparam>
        /// <typeparam name="TRequest"></typeparam>
        /// <param name="request"></param>
        /// <returns></returns>
        public async static Task<List<TResponseItemModel>> BIAPI_New<TResponseItemModel>(BIRequest request)
            where TResponseItemModel : class
        {
            return await BIAPI_New<TResponseItemModel, BIRequest>(request);
        }

        /// <summary>
        /// 通用调用BI接口方法，直接返回解析后的ItemModel集合
        /// </summary>
        /// <typeparam name="TResponseItemModel">BI接口返回ItemModel</typeparam>
        /// <typeparam name="TRequest"></typeparam>
        /// <param name="request"></param>
        /// <returns></returns>
        public async static Task<List<TResponseItemModel>> BIAPI_New<TResponseItemModel, TRequest>(TRequest request)
            where TRequest : BIRequest
            where TResponseItemModel : class
        {
            return await Mc.Custom.BIAPIClient.APIClient.GetInstance.GetBIAPITable<TResponseItemModel>(request);

            #region 旧
            //if (!string.IsNullOrEmpty(request.APIType) && request.APIType.EndsWith("V2"))
            //{
            //    request.Version = "2";
            //}
            //switch (request.APIType)
            //{
            //    case Attribute:
            //    case AttributeV2:
            //    case Template:
            //    case TemplateV2:
            //        var biAttributeResponse = await BIAPI<BIAttributeResponse<TResponseItemModel>, BIRequest>(request);
            //        if (biAttributeResponse == null)
            //        {
            //            return new List<TResponseItemModel>();
            //        }
            //        return biAttributeResponse.table;
            //    case Segment:
            //    case SegmentV2:
            //        var biSegmentResponse = await BIAPI<BISegmentResponse<TResponseItemModel>, BIRequest>(request);
            //        if (biSegmentResponse == null)
            //        {
            //            return new List<TResponseItemModel>();
            //        }
            //        return biSegmentResponse.table;
            //    case Scatter:
            //    case ScatterV2:
            //        var biScatterResponse = await BIAPI<BIScatterResponse<TResponseItemModel>, BIRequest>(request);
            //        if (biScatterResponse == null)
            //        {
            //            return new List<TResponseItemModel>();
            //        }
            //        return biScatterResponse.table;
            //    //case EventV2:
            //    //    var biResponseEvent2 = await BIAPI<BIResponseV2<TResponseItemModel>, BIRequest>(request);
            //    //    if (biResponseEvent2 == null)
            //    //    {
            //    //        return new List<TResponseItemModel>();
            //    //    }
            //    //    return biResponseEvent2.data.rows;
            //    case EventV2:
            //    case Event:
            //    default:
            //        var biResponse = await BIAPI<BIResponse<TResponseItemModel>, BIRequest>(request);
            //        if (biResponse == null)
            //        {
            //            return new List<TResponseItemModel>();
            //        }
            //        return biResponse.table.current.Result;
            //}
            #endregion

        }

        public async static Task<TResponse> BIAPI<TResponse, TRequest>(TRequest request)
            where TRequest : BaseBIRequest
            where TResponse : BIResponse
        {
            return await Mc.Custom.BIAPIClient.APIClient.GetInstance.BIAPI<TResponse, TRequest>(request);

            #region 旧
            //if (request.SelectedGroups != null && request.SelectedGroups.Count == 0)
            //{
            //    request.SelectedGroups = null;
            //}

            //if (request.FilterConditions[0].Conditions.Count == 0)
            //{
            //    request.FilterConditions = null;
            //}

            //if (request.ConditionGroup != null && request.ConditionGroup.Conditions.Count == 0)
            //{
            //    request.ConditionGroup = null;
            //}

            //if (!IsPublished && (string.IsNullOrWhiteSpace(request.Url) || request.APIType == Segment))
            //{
            //    //测试
            //    //request.APIId = BIAPIClient.BIAPIID.APIID[request.APIKey];
            //    string url = "https://m.mallcoo.cn/api/custom/bi/developbi";
            //    string action = "http://biopenapi.service.mallcoo.cn/" + request.Action;
            //    if (request.APIType == Segment && !string.IsNullOrEmpty(request.Url))
            //    {
            //        action = request.Url + request.Action;
            //    }
            //    string requestJson = JsonConvert.SerializeObject(new { action, request = JsonConvert.SerializeObject(request) });
            //    var responseStr = await PostAsync(url, requestJson);

            //    var res = JsonConvert.DeserializeObject<ClientApp.Service.ContractModel.ResponseModel<string>>(responseStr);
            //    //var res = JsonConvert.DeserializeObject<Raven.Rpc.IContractModel.ResponseModel<string>>(responseStr);
            //    if (res.Code == 1)
            //    {
            //        return JsonConvert.DeserializeObject<TResponse>(res.Data);
            //    }
            //    var r = System.Activator.CreateInstance<TResponse>();
            //    r.msg = res.Message;
            //    return r;
            //}
            //return await Mc.Custom.BIAPIClient.APIClient.GetInstance.BIAPI<TResponse, TRequest>(request);
            #endregion
        }

        #region DebugOnly

        /// <summary>
        /// 调试及测试用，禁止在正式业务中使用，正式业务应使用 BIAPI_New 方法
        /// </summary>
        /// <param name="request"></param>
        /// <param name="EnvironmentType"></param>
        /// <returns></returns>
        public async static Task<Raven.Rpc.IContractModel.ResponseModel<BIResponseData<object>, int>> BIAPIDebugOnly(long mallId, string apikey, string dateType, string startDate, string endDate, bool hasWebTable = false, string alias = null, string direction = null, int topRangeStart = 0, int topRangeEnd = 0)
        {
            //获取BI接口配置
            var biRequestConfig = await biRequestConfigRepository.GetAsync(o => o.MallID == mallId && o.APIKey == apikey);
            if (biRequestConfig == null)
            {
                return new Raven.Rpc.IContractModel.ResponseModel<BIResponseData<object>, int>()
                {
                    Code = 0,
                    Message = $"未配置当前请求【{apikey}】"
                };
            }

            BIRequest biRequest = new BIRequest()
            {
                Url = biRequestConfig.APIUrl,
                APIType = biRequestConfig.APIType,
                Action = biRequestConfig.Action,
                APIId = biRequestConfig.APIID,
                ProjectId = biRequestConfig.ProjectId,
                MallID = biRequestConfig.MallID,
                SelectedGroups = biRequestConfig.SelectGroups.Select(o => new BISelectedGroupsModel()
                {
                    Category = o.Category,
                    Code = o.Code,
                    Type = o.Type,
                    Value = o.Value,
                    Values = o.Values,
                }).ToList(),
                StartDate = startDate,
                EndDate = endDate,
                HasBIWebData = hasWebTable,
                RequestHeader = biRequestConfig.RequestHeader,
            };

            //SPLBI-私有化BI信息
            if (biRequestConfig.SPLBIApp != null)
            {
                biRequest.APPID = biRequestConfig.SPLBIApp.AppId;
                biRequest.BISecret = biRequestConfig.SPLBIApp.Secret;
                biRequest.BIIV = biRequestConfig.SPLBIApp.IV;
                biRequest.Version = biRequestConfig.SPLBIApp.Version;
            }

            //OtherData格式化
            if (!string.IsNullOrWhiteSpace(biRequestConfig.OtherData))
            {
                var otherData = JsonConvert.DeserializeObject<BIRequestConfigOtherData>(biRequestConfig.OtherData);
                if (otherData != null)
                {
                    biRequest.RequestHeader = otherData.RequestHeader;
                }
            }

            if (!string.IsNullOrWhiteSpace(dateType))
            {
                string eventTimeDim = biRequest.APIType.EndsWith("V2") ? "time" : "eventTime";
                if (!biRequest.SelectedGroups.Exists(o => o.Code == eventTimeDim))
                {
                    biRequest.SelectedGroups.Add(new BISelectedGroupsModel()
                    {
                        Category = 3,
                        Code = eventTimeDim,
                        Type = "date",
                        Value = dateType,
                        Values = null,
                    });
                }
                else
                {
                    biRequest.SelectedGroups.Find(o => o.Code == eventTimeDim).Value = dateType;
                }
            }

            //分页
            if (topRangeStart > 0 && topRangeEnd >= topRangeStart)
            {
                biRequest.SetPageRange(topRangeStart, topRangeEnd, alias, direction);
            }

            var res = await Mc.Custom.BIAPIClient.APIClient.GetInstance.GetBIAPIDataAndColumns<object>(biRequest);

            return res;
            //var res = new ClientApp.Service.ContractModel.ResponseModel<Tuple<List<object>, List<BIColumnModel>>>();
            //switch (biRequest.APIType)
            //{
            //    case SPLBIEvent:
            //        var splbiEventResult = await Mc.Custom.BIAPIClient.APIClient.GetInstance.SPLBIPostAsync<SPLBIAnalysisResponse<object>>(biRequest);
            //        if (splbiEventResult.code == 1 && splbiEventResult.data != null)
            //        {
            //            res.Data = new Tuple<List<object>, List<BIColumnModel>>(splbiEventResult.data.table?.current.Result, splbiEventResult.data.columns);
            //        }
            //        else
            //        {
            //            res.Code = splbiEventResult.code;
            //            res.Message = splbiEventResult.message;
            //        }
            //        break;
            //    case SPLBIAttribute:
            //        var result = await Mc.Custom.BIAPIClient.APIClient.GetInstance.SPLBIPostAsync<SPLBIAnalysisAttributeResponse<object>>(biRequest);
            //        if (result.code == 1 && result.data != null)
            //        {
            //            res.Data = new Tuple<List<object>, List<BIColumnModel>>(result.data.table, result.data.columns);
            //        }
            //        else
            //        {
            //            res.Code = result.code;
            //            res.Message = result.message;
            //        }
            //        break;
            //    case Attribute:
            //    case AttributeV2:
            //    case Template:
            //    case TemplateV2:
            //        var biAttributeResponse = await BIAPIDebugOnly<BIAttributeResponse<object>, BIRequest>(biRequest, IsPublished);
            //        if (biAttributeResponse == null || biAttributeResponse.code != 1)
            //        {
            //            res.Code = biAttributeResponse.code;
            //            res.Message = biAttributeResponse.msg;
            //        }
            //        res.Data = new Tuple<List<object>, List<BIColumnModel>>(biAttributeResponse.table, biAttributeResponse.columns);
            //        break;
            //    case Segment:
            //    case SegmentV2:
            //        var biSegmentResponse = await BIAPIDebugOnly<BISegmentResponse<object>, BIRequest>(biRequest, IsPublished);
            //        if (biSegmentResponse == null || biSegmentResponse.code != 1)
            //        {
            //            res.Code = biSegmentResponse.code;
            //            res.Message = biSegmentResponse.msg;

            //        }
            //        res.Data = new Tuple<List<object>, List<BIColumnModel>>(biSegmentResponse.table, biSegmentResponse.columns);
            //        break;
            //    case Scatter:
            //    case ScatterV2:
            //        var biScatterResponse = await BIAPIDebugOnly<BIScatterResponse<object>, BIRequest>(biRequest, IsPublished);
            //        if (biScatterResponse == null)
            //        {
            //            res.Code = biScatterResponse.code;
            //            res.Message = biScatterResponse.msg;
            //        }
            //        res.Data = new Tuple<List<object>, List<BIColumnModel>>(biScatterResponse.table, biScatterResponse.columns);
            //        break;
            //    //case EventV2:
            //    //    var biResponseEventV2 = await BIAPIDebugOnly<BIResponseV2<object>, BIRequest>(biRequest, IsPublished);
            //    //    if (biResponseEventV2 == null || biResponseEventV2.code != 200)
            //    //    {
            //    //        return new ClientApp.Service.ContractModel.ResponseModel<Tuple<List<object>, List<BIColumnModel>>>()
            //    //        {
            //    //            Code = biResponseEventV2.code,
            //    //            Message = biResponseEventV2.msg,
            //    //        };
            //    //    }
            //    //    return new ClientApp.Service.ContractModel.ResponseModel<Tuple<List<object>, List<BIColumnModel>>>()
            //    //    {
            //    //        Data = new Tuple<List<object>, List<BIColumnModel>>(biResponseEventV2.data.rows, biResponseEventV2.data.columns)
            //    //    };

            //    case EventV2:
            //    case Event:
            //        var biResponse = await BIAPIDebugOnly<BIResponse<object>, BIRequest>(biRequest, IsPublished);
            //        if (biResponse == null || biResponse.code != 1)
            //        {
            //            res.Code = biResponse.code;
            //            res.Message = biResponse.msg;
            //        }
            //        res.Data = new Tuple<List<object>, List<BIColumnModel>>(biResponse.table.current.Result, biResponse.columns);
            //        break;
            //    default:
            //        res.Code = 0;
            //        res.Message = "不支持此方法";
            //        break;
            //}
            //return res;
        }
        /// <summary>
        /// 调试及测试用，禁止在正式业务中使用
        /// </summary>
        /// <typeparam name="TResponse"></typeparam>
        /// <typeparam name="TRequest"></typeparam>
        /// <param name="request"></param>
        /// <param name="EnvironmentType"></param>
        /// <returns></returns>
        private async static Task<TResponse> BIAPIDebugOnly<TResponse, TRequest>(TRequest request, bool isPublished)
            where TRequest : BaseBIRequest
            where TResponse : BIResponse
        {
            return await Mc.Custom.BIAPIClient.APIClient.GetInstance.BIAPI<TResponse, TRequest>(request);

            #region 旧
            //if (request.SelectedGroups != null && request.SelectedGroups.Count == 0)
            //{
            //    request.SelectedGroups = null;
            //}

            //if (request.FilterConditions[0].Conditions.Count == 0)
            //{
            //    request.FilterConditions = null;
            //}

            //if (request.ConditionGroup != null && request.ConditionGroup.Conditions.Count == 0)
            //{
            //    request.ConditionGroup = null;
            //}
            //if (isPublished == false && (string.IsNullOrWhiteSpace(request.Url)))
            //{
            //    //测试
            //    //request.APIId = BIAPIClient.BIAPIID.APIID[request.APIKey];
            //    string url = "https://m.mallcoo.cn/api/custom/bi/developbi";
            //    string action = "http://biopenapi.service.mallcoo.cn/" + request.Action;
            //    //if (request.APIType == Segment && !string.IsNullOrEmpty(request.Url))
            //    //{
            //    //    action = request.Url + request.Action;
            //    //}
            //    //object _request;
            //    //if (request.Version == 2)
            //    //{
            //    //    _request = request.ConvertToV2();
            //    //}
            //    //else
            //    //{
            //    //    _request = request;
            //    //}
            //    string requestJson = JsonConvert.SerializeObject(new { action, request = JsonConvert.SerializeObject(request) });
            //    var responseStr = await PostAsync(url, requestJson);
            //    try
            //    {
            //        var res = JsonConvert.DeserializeObject<ClientApp.Service.ContractModel.ResponseModel<string>>(responseStr);
            //        //var res = JsonConvert.DeserializeObject<Raven.Rpc.IContractModel.ResponseModel<string>>(responseStr);
            //        if (res.Code == 1)
            //        {
            //            return JsonConvert.DeserializeObject<TResponse>(res.Data);
            //        }
            //        var r = System.Activator.CreateInstance<TResponse>();
            //        r.msg = res.Message;
            //        return r;
            //    }
            //    catch
            //    {
            //        throw new Exception(responseStr);
            //    }
            //}
            //else
            //{
            //    return await Mc.Custom.BIAPIClient.APIClient.GetInstance.BIAPI<TResponse, TRequest>(request);
            //}
            #endregion
        }
        #endregion

        /// <summary>
        /// Post提交[异步]
        /// </summary>
        /// <param name="url">地址</param>
        /// <param name="JsonData">待传输的数据（JSON类型的字符串）</param>
        /// <returns></returns>
        private async static Task<string> PostAsync(string url, string JsonData)
        {
            ////设置HttpClientHandler的AutomaticDecompression
            ////var handler = new HttpClientHandler() { AutomaticDecompression = DecompressionMethods.GZip };
            var handler = new HttpClientHandler();
            using (var http = new HttpClient(handler))
            {
                var content = new StringContent(JsonData, Encoding.UTF8, "application/json");
                var response = await http.PostAsync(url, content);
                //确保HTTP成功状态值
                response.EnsureSuccessStatusCode();
                var result = await response.Content.ReadAsStringAsync();
                return result;
            }
        }

        /// <summary>
        /// Post提交[异步]
        /// </summary>
        /// <param name="url">地址</param>
        /// <param name="JsonData">待传输的数据（JSON类型的字符串）</param>
        /// <returns></returns>
        private async static Task<string> PostDebugOnlyAsync(string url, string JsonData)
        {
            ////设置HttpClientHandler的AutomaticDecompression
            ////var handler = new HttpClientHandler() { AutomaticDecompression = DecompressionMethods.GZip };
            var handler = new HttpClientHandler();
            using (var http = new HttpClient(handler))
            {
                var content = new StringContent(JsonData, Encoding.UTF8, "application/json");
                var response = await http.PostAsync(url, content);
                //确保HTTP成功状态值
                response.EnsureSuccessStatusCode();
                var result = await response.Content.ReadAsStringAsync();
                return result;
            }
        }




        /// <summary>
        /// 获取商场扩展信息配置
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="action"></param>
        /// <param name="pageSize"></param>
        /// <param name="pageIndex"></param>
        /// <returns></returns>
        public static async Task<Tuple<List<BIRequestConfig>, long>> GetBIRequestList(long? mallID, string action, int pageSize = 10, int pageIndex = 1)
        {
            return await biRequestConfigRepository.GetList(mallID, action, pageSize, pageIndex);
        }

        /// <summary>
        /// 根据商场获取商场扩展信息配置
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public static async Task<List<BIRequestConfig>> GetBIRequestListByMallID(long mallID)
        {
            return await biRequestConfigRepository.GetListByMallID(mallID);
        }

        /// <summary>
        /// 根据ID查询
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public static async Task<BIRequestConfig> GetBIRequestConfig(string id)
        {
            return await biRequestConfigRepository.GetConfigByID(id);
        }

        /// <summary>
        /// 创建配置信息
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public static async Task AddBIRequestConfig(BIRequestConfig model)
        {
            await biRequestConfigRepository.InsertAsync(model);
        }

        /// <summary>
        /// 更新配置信息
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public static async Task UpdateBIRequestConfig(BIRequestConfig model)
        {
            await biRequestConfigRepository.UpdateConfig(model);
        }

        /// <summary>
        /// 校验可以是否已存在
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="actions"></param>
        /// <returns></returns>
        public static async Task<bool> IsExistBIRequestConfigKey(long mallID, List<string> actions)
        {
            return await biRequestConfigRepository.IsExistConfigAction(mallID, actions);
        }

        /// <summary>
        /// 根据action查询
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<BIRequestConfig> GetBIRequestConfig(long mallID, string action)
        {
            var configModel = await biRequestConfigRepository.GetConfigByMallIDAndAction(mallID, action);
            if (configModel == null)
            {
                return null;
            }
            return configModel;
        }

        public static async Task<BIRequest> GetBIRequest(long mallID, string action)
        {
            var configModel = await biRequestConfigRepository.GetConfigByMallIDAndAction(mallID, action);
            if (configModel == null)
            {
                return null;
            }
            BIRequest biRequest = new BIRequest()
            {
                Action = configModel.Action,
                Url = configModel.APIUrl,
                APIType = configModel.APIType,
                APIId = configModel.APIID,
                ProjectId = configModel.ProjectId,
                SelectedGroups = configModel.SelectGroups.Select(o => new BISelectedGroupsModel()
                {
                    Category = o.Category,
                    Code = o.Code,
                    Type = o.Type,
                    Value = o.Value,
                    Values = o.Values,
                }).ToList(),
                StartDate = configModel.StartDate,
                EndDate = configModel.EndDate,
            };
            //SPLBI-私有化BI信息
            if (configModel.SPLBIApp != null)
            {
                biRequest.APPID = configModel.SPLBIApp.AppId;
                biRequest.BISecret = configModel.SPLBIApp.Secret;
                biRequest.BIIV = configModel.SPLBIApp.IV;
                biRequest.Version = configModel.SPLBIApp.Version;
            }

            //OtherData格式化
            if (!string.IsNullOrWhiteSpace(configModel.OtherData))
            {
                var otherData = JsonConvert.DeserializeObject<BIRequestConfigOtherData>(configModel.OtherData);
                if (otherData != null)
                {
                    biRequest.RequestHeader = otherData.RequestHeader;
                }
            }
            return biRequest;
        }

        /// <summary>
        /// 从BIRequestConfig加载配置信息
        /// </summary>
        /// <typeparam name="TBIRequest"></typeparam>
        /// <param name="mallId"></param>
        /// <param name="biRequest"></param>
        /// <returns></returns>
        public static async Task<TBIRequest> GetBIRequest<TBIRequest>(long mallId, TBIRequest biRequest) where TBIRequest : BIRequest
        {
            var config = await GetBIRequestConfig(mallId, biRequest.APIKey);
            biRequest.MallID = config.MallID;
            biRequest.ProjectId = config.ProjectId;
            biRequest.Action = config.Action;
            biRequest.APIId = config.APIID;
            biRequest.APIType = config.APIType;
            biRequest.Url = config.APIUrl;
            //SPLBI-私有化BI信息
            if (config.SPLBIApp != null)
            {
                biRequest.APPID = config.SPLBIApp.AppId;
                biRequest.BISecret = config.SPLBIApp.Secret;
                biRequest.BIIV = config.SPLBIApp.IV;
                biRequest.Version = config.SPLBIApp.Version;
            }
            //OtherData格式化
            if (!string.IsNullOrWhiteSpace(config.OtherData))
            {
                var otherData = JsonConvert.DeserializeObject<BIRequestConfigOtherData>(config.OtherData);
                if (otherData != null)
                {
                    biRequest.RequestHeader = otherData.RequestHeader;
                }
            }
            if (config.SelectGroups != null && config.SelectGroups.Count > 0)
            {
                if (biRequest.SelectedGroups == null)
                {
                    biRequest.SelectedGroups = new List<BISelectedGroupsModel>();
                }
                foreach (var item in config.SelectGroups)
                {
                    if (item.Code != "eventTime" || !biRequest.SelectedGroups.Exists(o => o.Code == "eventTime"))
                    {
                        biRequest.SelectedGroups.Add(new BISelectedGroupsModel()
                        {
                            Category = item.Category,
                            Code = item.Code,
                            Type = item.Type,
                            Value = item.Value,
                            Values = item.Values,
                        });
                    }
                }
            }
            return biRequest;
        }

        public static BIRequest GetBIRequest(BIRequestConfig config)
        {
            BIRequest biRequest = new BIRequest();
            biRequest.MallID = config.MallID;
            biRequest.ProjectId = config.ProjectId;
            biRequest.Action = config.Action;
            biRequest.APIId = config.APIID;
            biRequest.APIType = config.APIType;
            biRequest.Url = config.APIUrl;
            //SPLBI-私有化BI信息
            if (config.SPLBIApp != null)
            {
                biRequest.APPID = config.SPLBIApp.AppId;
                biRequest.BISecret = config.SPLBIApp.Secret;
                biRequest.BIIV = config.SPLBIApp.IV;
                biRequest.Version = config.SPLBIApp.Version;
            }
            //OtherData格式化
            if (!string.IsNullOrWhiteSpace(config.OtherData))
            {
                var otherData = JsonConvert.DeserializeObject<BIRequestConfigOtherData>(config.OtherData);
                if (otherData != null)
                {
                    biRequest.RequestHeader = otherData.RequestHeader;
                }
            }
            if (config.SelectGroups != null && config.SelectGroups.Count > 0)
            {
                if (biRequest.SelectedGroups == null)
                {
                    biRequest.SelectedGroups = new List<BISelectedGroupsModel>();
                }
                foreach (var item in config.SelectGroups)
                {
                    if (item.Code != "eventTime" || !biRequest.SelectedGroups.Exists(o => o.Code == "eventTime"))
                    {
                        biRequest.SelectedGroups.Add(new BISelectedGroupsModel()
                        {
                            Category = item.Category,
                            Code = item.Code,
                            Type = item.Type,
                            Value = item.Value,
                            Values = item.Values,
                        });
                    }
                }
            }
            return biRequest;
        }

        /// <summary>
        /// 从BIRequestConfig加载配置信息
        /// </summary>
        /// <typeparam name="TBIRequest"></typeparam>
        /// <param name="mallId"></param>
        /// <param name="biRequest"></param>
        /// <returns></returns>
        public static async Task<BIRequest> GetBIRequest(BaseBIAPIRequest biAPIRequest)
        {
            var config = await GetBIRequestConfig(biAPIRequest.MallID, biAPIRequest.Action);
            var biRequest = new BIRequest();
            biRequest.ProjectId = config.ProjectId;
            biRequest.Url = config.APIUrl;
            biRequest.APIType = config.APIType;
            biRequest.Action = config.Action;
            biRequest.APIId = config.APIID;
            biRequest.StartDate = biAPIRequest.StartDate;
            biRequest.EndDate = biAPIRequest.EndDate;
            if (config.SelectGroups != null && config.SelectGroups.Count > 0)
            {
                if (biRequest.SelectedGroups == null)
                {
                    biRequest.SelectedGroups = new List<BISelectedGroupsModel>();
                }
                if (!string.IsNullOrWhiteSpace(biAPIRequest.DateType))
                {
                    biRequest.SelectedGroups.Add(new BISelectedGroupsModel()
                    {
                        Category = 3,
                        Code = "eventTime",
                        Type = "date",
                        Value = biAPIRequest.DateType,
                        Values = null,
                    });
                }
                foreach (var item in config.SelectGroups)
                {
                    if (item.Code != "eventTime" || !biRequest.SelectedGroups.Exists(o => o.Code == "eventTime"))
                    {
                        biRequest.SelectedGroups.Add(new BISelectedGroupsModel()
                        {
                            Category = item.Category,
                            Code = item.Code,
                            Type = item.Type,
                            Value = item.Value,
                            Values = item.Values,
                        });
                    }
                }
            }
            //SPLBI-私有化BI信息
            if (config.SPLBIApp != null)
            {
                biRequest.APPID = config.SPLBIApp.AppId;
                biRequest.BISecret = config.SPLBIApp.Secret;
                biRequest.BIIV = config.SPLBIApp.IV;
                biRequest.Version = config.SPLBIApp.Version;
            }
            //OtherData格式化
            if (!string.IsNullOrWhiteSpace(config.OtherData))
            {
                var otherData = JsonConvert.DeserializeObject<BIRequestConfigOtherData>(config.OtherData);
                if (otherData != null)
                {
                    biRequest.RequestHeader = otherData.RequestHeader;
                }
            }
            return biRequest;
        }

        public class BIRequestConfigOtherData
        {
            public Dictionary<string, string> RequestHeader { get; set; }
        }
    }
}
