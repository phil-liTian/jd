using Mc.Custom.BIAPIClient.ContractModel;
using Mc.Custom.ClientApp.Repository.BI;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.BI;
using Mc.Custom.Code;
using Mc.Custom.Extensions;
using MongoDB.Repository;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service
{
    public class BIService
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

        private static BIRequestConfigRepo biRequestConfigRepo => RepositoryContainer.Resolve<BIRequestConfigRepo>();

        public static async Task<BIRequestConfigResponse> GetBIRequestConfigAsync(BIRequestConfigRequest request)
        {
            var configs = await biRequestConfigRepo.GetListAsync(o => o.MallID == request.MallID && request.APIKeys.Contains(o.APIKey));
            if (configs == null)
            {
                return new BIRequestConfigResponse() { Code = 0 };
            }
            return new BIRequestConfigResponse()
            {
                Data = configs.Select(config =>
                {
                    var _o = new ContractModel.BI.BIRequestConfigModel()
                    {
                        Action = config.Action,
                        APIUrl = config.APIUrl,
                        APIId = config.APIID,
                        APIKey = config.APIKey,
                        APIType = config.APIType,
                        ProjectId = config.ProjectId,
                        MallId = config.MallID,
                        OtherData = config.OtherData,
                        SelectedGroups = config.SelectGroups.Select(o => new ContractModel.BI.BIRequestConfigModel.BISelectedGroupsModel()
                        {
                            Category = o.Category,
                            Code = o.Code,
                            Type = o.Type,
                            Value = o.Value,
                        }).ToList()
                    };
                    if (config.SPLBIApp != null)
                    {
                        _o.SPLBIApp = new SPLBIApp()
                        {
                            AppId = config.SPLBIApp.AppId,
                            Secret = config.SPLBIApp.Secret,
                            IV = config.SPLBIApp.IV,
                            Version = config.SPLBIApp.Version,
                        };
                    }
                    return _o;
                }).ToList()
            };
        }
        public static async Task<Entity.BI.BIRequestConfig> GetBIRequestConfigAsync(long mallId, string apiKey)
        {
            return await biRequestConfigRepo.GetAsync(o => o.MallID == mallId && o.APIKey == apiKey);
        }

        public static async Task<List<Entity.BI.BIRequestConfig>> GetBIRequestConfigsAsync(long mallId, IEnumerable<string> apiKeys)
        {
            return await biRequestConfigRepo.GetListAsync(o => o.MallID == mallId && apiKeys.Contains(o.APIKey));
        }


        public static async Task<BIRequestConfigResponse> GetALLBIRequestConfigAsync(long mallId)
        {
            var configs = await biRequestConfigRepo.GetListAsync(o => o.MallID == mallId);
            if (configs == null)
            {
                return new BIRequestConfigResponse() { Code = 0 };
            }
            return new BIRequestConfigResponse()
            {
                Data = configs.Select(config => new ContractModel.BI.BIRequestConfigModel()
                {
                    Action = config.Action,
                    APIUrl = config.APIUrl,
                    APIId = config.APIID,
                    APIKey = config.APIKey,
                    APIType = config.APIType,
                    ProjectId = config.ProjectId,
                    MallId = config.MallID,
                    SelectedGroups = config.SelectGroups.Select(o => new ContractModel.BI.BIRequestConfigModel.BISelectedGroupsModel()
                    {
                        Category = o.Category,
                        Code = o.Code,
                        Type = o.Type,
                        Value = o.Value,
                    }).ToList()
                }).ToList()
            };
        }

        public static async Task<List<BIRequest>> GetALLBIRequestAsync(long mallId)
        {
            var configs = await biRequestConfigRepo.GetListAsync(o => o.MallID == mallId);
            if (configs == null)
            {
                return null;
            }
            return configs.Select(config =>
            {
                var _o = new BIRequest()
                {
                    Action = config.Action,
                    Url = config.APIUrl,
                    APIId = config.APIID,
                    APIKey = config.APIKey,
                    APIType = config.APIType,
                    ProjectId = config.ProjectId,
                    MallID = config.MallID,
                    Version = config.APIType.EndsWith("V2") ? "2.0" : "",
                    SelectedGroups = config.SelectGroups.Select(o => new BISelectedGroupsModel()
                    {
                        Category = o.Category,
                        Code = o.Code,
                        Type = o.Type,
                        Value = o.Value,
                    }).ToList()
                };
                //SPLBI-私有化BI信息
                if (config.SPLBIApp != null)
                {
                    _o.APPID = config.SPLBIApp.AppId;
                    _o.BISecret = config.SPLBIApp.Secret;
                    _o.BIIV = config.SPLBIApp.IV;
                    _o.Version = config.SPLBIApp.Version;
                }
                return _o;
            }).ToList();
        }

        /// <summary>
        /// 获取指定配置，带附加数据字段
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public static async Task<List<BIRequestWithOtherData<T>>> GetBIRequestListWithOtherDataByKeysAsync<T>(long mallId, IEnumerable<string> keys)
        {
            var configs = await biRequestConfigRepo.GetListAsync(o => o.MallID == mallId && keys.Contains(o.APIKey));
            if (configs == null)
            {
                return null;
            }
            return configs.Select(config =>
            {
                var _o = new BIRequestWithOtherData<T>()
                {
                    Action = config.Action,
                    Url = config.APIUrl,
                    APIId = config.APIID,
                    APIKey = config.APIKey,
                    APIType = config.APIType,
                    ProjectId = config.ProjectId,
                    MallID = config.MallID,
                    Version = config.APIType.EndsWith("V2") ? "2.0" : "",
                    SelectedGroups = config.SelectGroups.Select(o => new BISelectedGroupsModel()
                    {
                        Category = o.Category,
                        Code = o.Code,
                        Type = o.Type,
                        Value = o.Value,
                    }).ToList(),
                    //附加数据
                    OtherData = JsonConvert.DeserializeObject<T>(config.OtherData),
                };
                //SPLBI-私有化BI信息
                if (config.SPLBIApp != null)
                {
                    _o.APPID = config.SPLBIApp.AppId;
                    _o.BISecret = config.SPLBIApp.Secret;
                    _o.BIIV = config.SPLBIApp.IV;
                    _o.Version = config.SPLBIApp.Version;
                }
                return _o;
            }).ToList();
        }
        /// <summary>
        /// 获取指定配置，带附加数据字段
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="filter"></param>
        /// <returns></returns>
        public static async Task<List<BIRequestWithOtherData<T>>> GetBIRequestsWithOtherDataByFilterAsync<T>(Expression<Func<Entity.BI.BIRequestConfig, bool>> filter)
        {
            var configs = await biRequestConfigRepo.GetListAsync(filter);
            if (configs == null)
            {
                return null;
            }
            return configs.Select(config =>
            {
                var _o = new BIRequestWithOtherData<T>()
                {
                    Action = config.Action,
                    Url = config.APIUrl,
                    APIId = config.APIID,
                    APIKey = config.APIKey,
                    APIType = config.APIType,
                    ProjectId = config.ProjectId,
                    MallID = config.MallID,
                    Version = config.APIType.EndsWith("V2") ? "2.0" : "",
                    SelectedGroups = config.SelectGroups.Select(o => new BISelectedGroupsModel()
                    {
                        Category = o.Category,
                        Code = o.Code,
                        Type = o.Type,
                        Value = o.Value,
                    }).ToList(),
                    //附加数据
                    OtherData = JsonConvert.DeserializeObject<T>(config.OtherData),
                };
                //SPLBI-私有化BI信息
                if (config.SPLBIApp != null)
                {
                    _o.APPID = config.SPLBIApp.AppId;
                    _o.BISecret = config.SPLBIApp.Secret;
                    _o.BIIV = config.SPLBIApp.IV;
                    _o.Version = config.SPLBIApp.Version;
                }
                return _o;
            }).ToList();
        }


        /// <summary>
        /// 更新邀新数量
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ResponseModel> UpdateInviteCount(BaseRequest request)
        {
            var configs = await biRequestConfigRepo.GetListAsync(o => o.APIKey == "CodePerPersonAggregate");
            if (configs == null)
            {
                return new ResponseModel() { Code = 0 };
            }
            //属性分析条件
            var bIAttributeConditionGroup = new Mc.Custom.BIAPIClient.ContractModel.BIConditionGroupModel();
            //事件分析条件
            var bIEventConditionGroup = new Mc.Custom.BIAPIClient.ContractModel.BIConditionGroupModel()
            {
                Conditions = new List<Mc.Custom.BIAPIClient.ContractModel.BIConditionModel>()
            };

            foreach (var config in configs)
            {
                var biRequest = new BIRequest()
                {
                    Action = config.Action,
                    APIType = config.APIType,
                    APIKey = config.APIKey,
                    ProjectId = config.ProjectId,
                    Url = config.APIUrl,
                    APIId = config.APIID,
                    MallID = config.MallID,
                    SelectedGroups = config.SelectGroups.Select(o => new BISelectedGroupsModel()
                    {
                        Category = o.Category,
                        Code = o.Code,
                        Type = o.Type,
                        Value = o.Value,
                    }).ToList()
                };
                biRequest.StartDate = "2020-01-01";
                biRequest.EndDate = DateTime.Now.ToString("yyyy-MM-dd");
                switch (biRequest.APIType)
                {
                    case Attribute:
                    case AttributeV2:
                        biRequest.ConditionGroup = bIAttributeConditionGroup;
                        break;
                    case Event:
                    case EventV2:
                    default:
                        biRequest.ConditionGroup = bIEventConditionGroup;
                        break;
                }

                var biRes = await BIAPI<BIResponse<CodePerPersonBIModel>, BIRequest>(biRequest);
                if (biRes.code == 1 && biRes.table.current.Result != null)
                    await OA.Client.APIClient.GetInstance.UpdateInviteCount(new OA.ClientApp.Service.ContractModel.ShopCoupon.UpdateInviteCountRequest
                    {
                        MallID = config.MallID,
                        UICModels = biRes.table.current.Result.Select(e => new OA.ClientApp.Service.ContractModel.ShopCoupon.UpdateInviteCountModel
                        {
                            Code = e.biz_source_data_dim,
                            Count = e.distinct_totalcount_25013
                        }).ToList()
                    });
            }

            return new ResponseModel();
        }

        public async static Task<BIRequest> GetBIRequest(long mallId, string apiKey)
        {
            var config = await biRequestConfigRepo.GetConfigByAPIKey(mallId, apiKey);
            if (config == null)
            {
                return null;
            }
            var biRequest = new BIRequest()
            {
                Action = config.Action,
                APIType = config.APIType,
                APIKey = apiKey,
                ProjectId = config.ProjectId,
                Url = config.APIUrl,
                APIId = config.APIID,
                MallID = config.MallID,
                Version = config.APIType.EndsWith("V2") ? "2.0" : "",
                SelectedGroups = config.SelectGroups.Select(o => new BISelectedGroupsModel()
                {
                    Category = o.Category,
                    Code = o.Code,
                    Type = o.Type,
                    Value = o.Value,
                }).ToList()
            };
            if (config.SPLBIApp != null)
            {
                biRequest.APPID = config.SPLBIApp.AppId;
                biRequest.BISecret = config.SPLBIApp.Secret;
                biRequest.BIIV = config.SPLBIApp.IV;
                biRequest.Version = config.SPLBIApp.Version;
            }
            return biRequest;
        }
        public async static Task<BIAPIResponse> FXBIAPI(FXBIAPIRequest request)
        {
            return await BIAPI(request);
        }

        public async static Task<int> SaveBIConfig(SaveBIConfigRequest request)
        {
            var config = await biRequestConfigRepo.GetConfigByAPIKey(request.MallId, request.ApiKey);
            if (config == null)
            {
                await biRequestConfigRepo.InsertAsync(new Entity.BI.BIRequestConfig()
                {
                    MallID = request.MallId,
                    Action = request.Action,
                    APIID = request.APIID,
                    APIKey = request.ApiKey,
                    APIType = request.APIType,
                    APIUrl = request.APIUrl,
                    MallName = request.MallName,
                    OtherData = request.OtherData,
                    ProjectId = request.ProjectId,
                    PropertiesMapperDic = request.PropertiesMapperDic,
                    RequestHeader = request.RequestHeader,
                    SelectGroups = request.SelectGroups,
                    SPLBIApp = request.SPLBIApp,

                    UpdateTime = DateTime.Now,
                    CreateTime = DateTime.Now,
                    Updator = "",
                    UpdatorID = 0,
                    Creator = "",
                    CreatorID = 0
                });
                return 1;
            }
            //else
            //{
            //    await biRequestConfigRepo.UpdateOneAsync(x => x.ID == config.ID, new Entity.BI.BIRequestConfig()
            //    {
            //        MallID = request.MallId,
            //        Action = request.Action,
            //        APIID = request.APIID,
            //        APIKey = request.ApiKey,
            //        APIType = request.APIType,
            //        APIUrl = request.APIUrl,
            //        MallName = request.MallName,
            //        OtherData = request.OtherData,
            //        ProjectId = request.ProjectId,
            //        PropertiesMapperDic = request.PropertiesMapperDic,
            //        RequestHeader = request.RequestHeader,
            //        SelectGroups = request.SelectGroups,
            //        SPLBIApp = request.SPLBIApp,

            //        UpdateTime = DateTime.Now,
            //        CreateTime = DateTime.Now,
            //        Updator = "",
            //        UpdatorID = 0,
            //        Creator = "",
            //        CreatorID = 0
            //    });
            //}
            return 0;
        }

        public async static Task<BIAPIResponse> BIAPI(BaseBIAPIRequest request)
        {

            var biRequest = await GetBIRequest(request.MallID, request.Action);

            //事件时间分组
            if (!string.IsNullOrEmpty(request.DateType))
            {
                //增加分组条件
                if (biRequest.SelectedGroups == null)
                {
                    biRequest.SelectedGroups = new System.Collections.Generic.List<BISelectedGroupsModel>();
                }
                var eventTimeModel = biRequest.SelectedGroups.FirstOrDefault(o => o.Code == "eventTime");
                if (eventTimeModel == null)
                {
                    eventTimeModel = new BISelectedGroupsModel()
                    {
                        Category = 3,
                        Code = "eventTime",
                        Type = "date",
                    };
                }
                eventTimeModel.Value = request.DateType;
                biRequest.SelectedGroups.Add(eventTimeModel);
            }
            if (biRequest == null)
            {
                return new BIAPIResponse()
                {
                    Code = 0,
                    Message = $"未配置当前请求【{request.Action}】"
                };
            }
            biRequest.StartDate = request.StartDate;
            biRequest.EndDate = request.EndDate;
            if (request.ConditionGroup != null && request.ConditionGroup.Conditions != null && request.ConditionGroup.Conditions.Count > 0)
            {
                biRequest.ConditionGroup = new BIAPIClient.ContractModel.BIConditionGroupModel()
                {
                    Conditions = request.ConditionGroup.Conditions.Select(x => new BIAPIClient.ContractModel.BIConditionModel()
                    {
                        Code = x.Code,
                        Operator = x.Operator,
                        Type = x.Type,
                        Values = x.Values,
                    }).ToList(),
                    Operator = request.ConditionGroup.Operator
                };
            }
            try
            {
                switch (biRequest.APIType)
                {
                    case Attribute:
                    case AttributeV2:
                        var biAttributeResponse = await BIAPI<BIAttributeResponse<object>, BIRequest>(biRequest);
                        if (biAttributeResponse.code == 1)
                        {
                            return new BIAPIResponse()
                            {
                                Data = biAttributeResponse.table
                            };
                        }
                        else
                        {
                            return new BIAPIResponse()
                            {
                                Code = biAttributeResponse.code,
                                Message = biAttributeResponse.msg
                            };
                        }
                    default:
                        var biResponse = await BIAPI<BIResponse<object>, BIRequest>(biRequest);
                        if (biResponse.code == 1)
                        {
                            return new BIAPIResponse()
                            {
                                Data = biResponse.table.current.Result
                            };
                        }
                        else
                        {
                            return new BIAPIResponse()
                            {
                                Code = biResponse.code,
                                Message = biResponse.msg
                            };
                        }
                }
            }
            catch (Exception ex)
            {
                return new BIAPIResponse()
                {
                    Code = -1,
                    Message = ex.Message
                };
            }
        }

        public async static Task<TResponse> BIAPI<TResponse, TRequest>(TRequest request)
            where TRequest : BIRequest
            where TResponse : BIResponse
        {
            if (request.SelectedGroups != null && request.SelectedGroups.Count == 0)
            {
                request.SelectedGroups = null;
            }
            if (request.FilterConditions[0].Conditions.Count == 0)
            {
                request.FilterConditions = null;
            }
            if (request.ConditionGroup != null && request.ConditionGroup.Conditions.Count == 0)
            {
                request.ConditionGroup = null;
            }
            if (CommonService.EnvironmentType == "0" && (string.IsNullOrWhiteSpace(request.Url) || request.APIType == Segment))
            {
                //测试
                //request.APIId = BIAPIClient.BIAPIID.APIID[request.APIKey];
                string url = "https://m.mallcoo.cn/api/custom/bi/developbi";
                string action = "http://biopenapi.service.mallcoo.cn/" + request.Action;
                if (request.APIType == Segment && !string.IsNullOrEmpty(request.Url))
                {
                    action = request.Url + request.Action;
                }
                string requestJson = JsonConvert.SerializeObject(new { action, request = JsonConvert.SerializeObject(request) });
                var responseStr = await PostAsync(url, requestJson);

                var res = JsonConvert.DeserializeObject<ResponseModel<string>>(responseStr);
                //var res = JsonConvert.DeserializeObject<Raven.Rpc.IContractModel.ResponseModel<string>>(responseStr);
                if (res.Code == 1)
                {
                    return JsonConvert.DeserializeObject<TResponse>(res.Data);
                }
                var r = System.Activator.CreateInstance<TResponse>();
                r.msg = res.Message;
                return r;
            }
            else
            {
                return await Custom.BIAPIClient.APIClient.GetInstance.BIAPI<TResponse, TRequest>(request);
            }
            //default:
            //    return default(TResponse);
            //}

        }

        /// <summary>
        /// 使用BIRequestConfig配置调用BI接口方法，直接返回解析后的ItemModel集合
        /// </summary>
        /// <typeparam name="TResponseItemModel">BI接口返回ItemModel</typeparam>
        /// <param name="mallId"></param>
        /// <param name="apiKey"></param>
        /// <param name="startDate">yyyy-MM-dd</param>
        /// <param name="endDate">yyyy-MM-dd</param>
        /// <returns></returns>
        public async static Task<List<TResponseItemModel>> BIAPI_New<TResponseItemModel>(long mallId, string apiKey, string startDate, string endDate)
             where TResponseItemModel : class
        {
            var biRequest = await GetBIRequest(mallId, apiKey);
            biRequest.StartDate = startDate;
            biRequest.EndDate = endDate;
            return await BIAPI_New<TResponseItemModel, BIRequest>(biRequest);
        }
        /// <summary>
        /// 使用BIRequestConfig配置调用BI接口方法，直接返回解析后的ItemModel集合
        /// </summary>
        /// <typeparam name="TResponseItemModel">BI接口返回ItemModel</typeparam>
        /// <param name="mallId"></param>
        /// <param name="apiKey"></param>
        /// <param name="startDate"></param>
        /// <param name="endDate"></param>
        /// <returns></returns>
        public async static Task<List<TResponseItemModel>> BIAPI_New<TResponseItemModel>(long mallId, string apiKey, DateTime startDate, DateTime endDate)
             where TResponseItemModel : class
        {
            var biRequest = await GetBIRequest(mallId, apiKey);
            biRequest.StartDate = startDate.ToDateString();
            biRequest.EndDate = endDate.ToDateString();
            //return await BIAPI_New<TResponseItemModel, BIRequest>(biRequest);
            return await Mc.Custom.BIAPIClient.APIClient.GetInstance.GetBIAPITable<TResponseItemModel>(biRequest);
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
#if DEBUG
            //string redisKey = $"{request.MallID}_{EncryptHelper.SHA256String(JsonConvert.SerializeObject(request))}";
            //var res = await RedisServiceClient.CacheInstance.TryGetByJsonAsync<List<TResponseItemModel>>(redisKey, async () =>
            //  {
            //      return await BIAPI_New<TResponseItemModel, BIRequest>(request);
            //  }, 30);
            //return res;
#endif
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
            //if (!string.IsNullOrWhiteSpace(request.APIType) && request.APIType.EndsWith("V2"))
            //{
            //    request.Version = 2;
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
            //    //    var biResponseEventV2 = await BIAPI<BIResponseV2<TResponseItemModel>, BIRequest>(request);
            //    //    if (biResponseEventV2 == null)
            //    //    {
            //    //        return new List<TResponseItemModel>();
            //    //    }
            //    //    return biResponseEventV2.data.rows;
            //    case Event:
            //    case EventV2:
            //    default:
            //        var biResponse = await BIAPI<BIResponse<TResponseItemModel>, BIRequest>(request);
            //        if (biResponse == null)
            //        {
            //            return new List<TResponseItemModel>();
            //        }
            //        return biResponse.table.current.Result;
            //}

        }



        //public async static Task<BIGetBatchOrderSendResResponse> BIGetBatchOrderSendRes(BIGetBatchOrderSendResRequest request)
        //{
        //    return await Mc.Custom.BIAPIClient.APIClient.GetInstance.BIGetBatchOrderSendRes(request);
        //}

        ///// <summary>
        ///// BI消费发资源追溯
        ///// </summary>
        ///// <param name="request"></param>
        ///// <returns></returns>
        //public async static Task<BIGetConsumeSendResourceRecordResponse> BIGetConsumeSendResourceRecordRes(BIGetConsumeSendResourceRecordRequest request)
        //{
        //    return await Mc.Custom.BIAPIClient.APIClient.GetInstance.BIGetConsumeSendResource(request);
        //}

        /// <summary>
        /// BI获取用户标签
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async static Task<BITagsResponse> BITagsList(BITagsRequest request)
        {
            return await BIAPIClient.APIClient.GetInstance.BITagsList(request);
        }

        /// <summary>
        /// Post提交[异步]
        /// </summary>
        /// <param name="url">地址</param>
        /// <param name="JsonData">待传输的数据（JSON类型的字符串）</param>
        /// <returns></returns>
        public async static Task<string> PostAsync(string url, string JsonData)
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
    }

    #region BI辅助model
    public class CodePerPersonBIModel
    {
        public string biz_source_data_dim { get; set; }

        public int distinct_totalcount_25013 { get; set; } = 0;
    }
    #endregion

    #region 客户经理券
    public class CustomerManagerForMemberCouponBIModel
    {
        /// <summary>
        /// 姓名
        /// </summary>
        public string _name_dim { get; set; }
        /// <summary>
        /// 客户经理姓名
        /// </summary>
        public string _manager_name_dim { get; set; }
        /// <summary>
        /// 会员卡号（用户）
        /// </summary>
        public string _membercard_id_dim { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        public string _mobile_dim { get; set; }

        /// <summary>
        /// 领取券的总人数
        /// </summary>
        public string distinct_totalcount_21001 { get; set; }

        /// <summary>
        /// 领取券的总次数
        /// </summary>
        public string totalcount_21001 { get; set; }

        /// <summary>
        /// 客户经理ID
        /// </summary>
        public string _manager_cms_uid_dim { get; set; }

    }
    #endregion
}
