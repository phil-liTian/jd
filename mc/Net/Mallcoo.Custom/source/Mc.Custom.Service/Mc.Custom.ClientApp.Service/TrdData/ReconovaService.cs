using Mc.Custom.ClientApp.Service.McOpenAPI.McOpenAPI10ContractModel;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Custom.Code;

namespace Mc.Custom.ClientApp.Service.TrdData
{
    /// <summary>
    /// 瑞为
    /// </summary>
    public class ReconovaService
    {
        const string RedisKey_MallAreaTrees = "_BigScreen_MallAreaTrees_";
        const string RedisKey_AccessToken = "_Reconova_AccessToken";
        const string ExMallConfig_AreaCode = "Reconova_MallAreaCode";
        const string ExMallConfig_TrdDataSyncToBI = "Reconova_McOpen10App_ToBI";
        const string TrdAnyMethod_AccessToken = "GetReconovaAccessToken";
        const string TrdAnyMethod_MallList = "GetReconovaMallList";
        const string TrdAnyMethod_MallAreaTree = "GetReconovaMallAreaTree";
        const string TrdAnyMethod_SNAPDataList = "GetReconovaSNAPDataList";
        const string TrdAnyMethod_ReportCustomerList = "GetReconovaReportCustomerList";
        const string TrdAnyMethod_MallStayTripList = "GetReconovaMallStayTripList";
        const string TrdAnyMethod_ShopVisitorAvg = "GetReconovaShopVisitorAvg";
        const string TrdAnyMethod_SnapdataNodeTypeDay = "GetReconovaSnapdataNodeTypeDay";
        const string TrdAnyMethod_SnapdataNodeTypeHour = "GetReconovaSnapdataNodeTypeHour";
        const string TrdAnyMethod_SnapdataMallMultiStayTrip = "GetReconovaSnapdataMallMultiStayTrip";
        const string TrdAnyMethod_SnapdataStayTime = "GetReconovaSnapdataStayTime";




        Lazy<RedisCacheService> RedisCacheService = new Lazy<RedisCacheService>();

        #region 公开接口

        /// <summary>
        /// 获取AccessToken,使用redis管理
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public async Task<string> GetAccessToken(long mallId)
        {
            var redisKey = $"{mallId}{RedisKey_AccessToken}";
            var accessToken = await RedisServiceClient.CacheInstance.GetAsync<string>(redisKey);
            if (string.IsNullOrWhiteSpace(accessToken))
            {
                //从接口获取
                var trdRes = await MallCardHelper.MallCardOutSideHelper.AnyAsync(new MVip.Contract.Param.AnyParam()
                {
                    MallID = mallId,
                    Method = TrdAnyMethod_AccessToken,
                    Args = new List<string>(),
                });
                if (trdRes.Code == 1 && trdRes.Data != null && !string.IsNullOrWhiteSpace(trdRes.Data.Response))
                {
                    var accessTokenRes = JsonConvert.DeserializeObject<ReconovaBaseResponse<AccessTokenReponseData>>(trdRes.Data.Response);
                    if (!string.IsNullOrWhiteSpace(accessTokenRes.data.accessToken))
                    {
                        accessToken = accessTokenRes.data.accessToken;
                        //减少指定的有效期，默认为二天；有效期小于2天时则变为有效期的1/2
                        long seconds = 172800;
                        if (accessTokenRes.data.expiresIn < 172800)
                        {
                            seconds = accessTokenRes.data.expiresIn / 2;
                        }
                        await RedisServiceClient.CacheInstance.SetAsync(redisKey, accessToken, DateTimeOffset.Now.AddSeconds(accessTokenRes.data.expiresIn - seconds));
                    }
                }
            }
            return accessToken;
        }

        /// <summary>
        /// 更新AccessToken
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="accessToken"></param>
        /// <param name="expiresIn"></param>
        /// <returns></returns>
        public async Task UpdateAccessToken(long mallId, string accessToken, long expiresIn)
        {
            var redisKey = $"{mallId}{RedisKey_AccessToken}";
            await RedisServiceClient.CacheInstance.SetAsync(redisKey, accessToken, DateTimeOffset.Now.AddSeconds(expiresIn - 60));
        }

        /// <summary>
        /// 清除缓存的AccessToken
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public async Task ClearAccessToken(long mallId)
        {
            var redisKey = $"{mallId}{RedisKey_AccessToken}";
            await RedisServiceClient.CacheInstance.RemoveAsync(redisKey);
        }

        /// <summary>
        /// 查询商场
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="accessToken"></param>
        /// <returns></returns>
        public async Task<List<KeyValuePair<string, string>>> GetMallList(long mallId, string accessToken)
        {
            if (string.IsNullOrWhiteSpace(accessToken))
            {
                accessToken = await GetAccessToken(mallId);
            }
            var res = new List<KeyValuePair<string, string>>();
            //从配置读取
            var configRes = await MallExtentionConfigService.GetMallExtentionConfigValue<Dictionary<string, string>>(new ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
            {
                MallID = mallId,
                ConfigKey = ExMallConfig_AreaCode,
            });
            if (configRes.Item1 && configRes.Item2.Count > 0)
            {
                res = configRes.Item2.ToList();
            }
#if DEBUG
            res = new List<KeyValuePair<string, string>>()
            {
                new KeyValuePair<string, string>("0001-000H-0005","长沙大悦城")
            };
#endif
            ////从接口获取
            //var trdRes = await MallCardHelper.MallCardOutSideHelper.AnyAsync(new MVip.Contract.Param.AnyParam()
            //{
            //    MallID = mallId,
            //    Method = TrdAnyMethod_MallList,
            //    Args = new List<string> { accessToken }
            //});
            //if (trdRes.Code == 1 && trdRes.Data != null && !string.IsNullOrWhiteSpace(trdRes.Data.Response))
            //{
            //    var mallRes = JsonConvert.DeserializeObject<MallListResponse>(trdRes.Data.Response);
            //    if (mallRes.code == 0 && mallRes.data != null && mallRes.data.Count > 0)
            //    {
            //        foreach (var item in mallRes.data)
            //        {
            //            res.Add(new KeyValuePair<string, string>(item.areaCode, item.name));
            //        }
            //    }
            //}
            return res;
        }

        /// <summary>
        /// 查询抓拍列表 事件级
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="accessToken"></param>
        /// <param name="areaCode"></param>
        /// <param name="date"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <returns></returns>
        public async Task<List<SNAPDataResponseDataListItem>> GetSNAPDataList(long mallId, string accessToken, string areaCode, DateTime date, TimeSpan startTime, TimeSpan endTime)
        {
            var res = new List<SNAPDataResponseDataListItem>();
            int pageIndex = 1;
            int pageSize = 500;
            int getSize;
            if (string.IsNullOrWhiteSpace(accessToken))
            {
                accessToken = await GetAccessToken(mallId);
            }
            do
            {
                getSize = 0;
                //从接口获取
                var trdRes = await MallCardHelper.MallCardOutSideHelper.AnyAsync(new MVip.Contract.Param.AnyParam()
                {
                    MallID = mallId,
                    Method = TrdAnyMethod_SNAPDataList,
                    Args = new List<string> {
                        accessToken,
                        areaCode,
                        pageIndex.ToString(),
                        pageSize.ToString(),
                        date.ToString("yyyy-MM-dd"),
                        startTime.ToString(@"hh\:mm\:ss"),
                        endTime.ToString(@"hh\:mm\:ss")
                    }
                });
                if (trdRes.Code == 1 && trdRes.Data != null && !string.IsNullOrWhiteSpace(trdRes.Data.Response))
                {
                    var trdData = JsonConvert.DeserializeObject<ReconovaBaseResponse<SNAPDataResponseData>>(trdRes.Data.Response);
                    if (trdData.code == 0 && trdData.data != null && trdData.data.list != null)
                    {
                        pageIndex = trdData.data.pageNo + 1;
                        getSize = trdData.data.list.Count;
                        foreach (var item in trdData.data.list)
                        {
                            res.Add(item);
                        }
                    }
                }
            } while (getSize == pageSize);
            return res;
        }

        /// <summary>
        /// 获取商场节点结构
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="accessToken"></param>
        /// <param name="areaCode"></param>
        /// <returns></returns>
        public async Task<List<MallAreaTreeResponseDataListItem>> GetMallAreaTree(long mallId, string accessToken, string areaCode)
        {
            var res = new List<MallAreaTreeResponseDataListItem>();
            if (string.IsNullOrWhiteSpace(accessToken))
            {
                accessToken = await GetAccessToken(mallId);
            }
            //从接口获取
            var trdRes = await MallCardHelper.MallCardOutSideHelper.AnyAsync(new MVip.Contract.Param.AnyParam()
            {
                MallID = mallId,
                Method = TrdAnyMethod_MallAreaTree,
                Args = new List<string> {
                        accessToken,
                        areaCode,
                    }
            });
            if (trdRes.Code == 1 && trdRes.Data != null && !string.IsNullOrWhiteSpace(trdRes.Data.Response))
            {
                var trdData = JsonConvert.DeserializeObject<ReconovaBaseResponse<List<MallAreaTreeResponseDataListItem>>>(trdRes.Data.Response);
                if (trdData.code == 0 && trdData.data != null)
                {
                    foreach (var item in trdData.data)
                    {
                        res.Add(item);
                    }
                }
            }
            return res;
        }

        /// <summary>
        /// 获取商场节点关系
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="accessToken"></param>
        /// <param name="areaCode"></param>
        /// <param name="isSetRedis"></param>
        /// <returns></returns>
        public async Task<Dictionary<string, MallAreaTreeListItem>> GetMallAreaTreeDic(long mallId, string accessToken, string areaCode, bool isSetRedis = true)
        {
            var mallAreaTrees = await GetMallAreaTree(mallId, accessToken, areaCode);
            var res = new Dictionary<string, MallAreaTreeListItem>();
            ConvertMallAreaTreeFunc(res, mallAreaTrees);
            if (isSetRedis && res.Count > 0)
            {
                var redisCacheService = RedisCacheService.Value;
                var redisKey = $"{mallId}{RedisKey_MallAreaTrees}{areaCode}";
                await redisCacheService.SetAsync(redisKey, res, new TimeSpan(2, 1, 0));
            }
            return res;
        }

        /// <summary>
        /// 获取商场节点关系 使用Redis
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="accessToken"></param>
        /// <param name="areaCode"></param>
        /// <returns></returns>
        public async Task<Dictionary<string, MallAreaTreeListItem>> GetMallAreaTreeDicUseRedis(long mallId, string accessToken, string areaCode)
        {

            var redisCacheService = RedisCacheService.Value;
            var redisKey = $"{mallId}{RedisKey_MallAreaTrees}{areaCode}";
            var redisRes = await redisCacheService.GetAsync<Dictionary<string, MallAreaTreeListItem>>(redisKey);
            if (redisRes == null)
            {
                var res = new Dictionary<string, MallAreaTreeListItem>();
                var _mallAreaTrees = await GetMallAreaTree(mallId, accessToken, areaCode);
                ConvertMallAreaTreeFunc(res, _mallAreaTrees);
                await redisCacheService.SetAsync(redisKey, res, new TimeSpan(2, 1, 0));
                return res;
            }
            else
            {
                return redisRes;
            }
        }

        /// <summary>
        /// 转换节点关系
        /// </summary>
        /// <param name="dic"></param>
        /// <param name="datas"></param>
        private async void ConvertMallAreaTreeFunc(Dictionary<string, MallAreaTreeListItem> dic, List<MallAreaTreeResponseDataListItem> datas)
        {
            foreach (var item in datas)
            {
                dic.Add(item.areaCode, new MallAreaTreeListItem(item));
                if (item.children != null)
                {
                    ConvertMallAreaTreeFunc(dic, item.children);
                }
            }
        }

        /// <summary>
        /// 客流统计接口 小时级
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="accessToken"></param>
        /// <param name="areaCode"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <returns></returns>
        public async Task<List<ReportCustomerResponseDataItem>> GetReportCustomerList(long mallId, string accessToken, string areaCode, DateTime startTime, DateTime endTime)
        {
            if (string.IsNullOrWhiteSpace(accessToken))
            {
                accessToken = await GetAccessToken(mallId);
            }
            var res = new List<ReportCustomerResponseDataItem>();
            var request = new MVip.Contract.Param.AnyParam()
            {
                MallID = mallId,
                Method = TrdAnyMethod_ReportCustomerList,
                Args = new List<string> {
                        accessToken,
                        areaCode,
                        startTime.ToDateString(),
                        endTime.ToDateString(),
                        startTime.ToString("HH"),
                        endTime.ToString("HH"),
                    }
            };
            //从接口获取
            var trdRes = await MallCardHelper.MallCardOutSideHelper.AnyAsync(request);
            if (trdRes.Code == 1 && trdRes.Data != null && trdRes.Data.IsSuccess && !string.IsNullOrWhiteSpace(trdRes.Data.Response))
            {
                var trdData = JsonConvert.DeserializeObject<ReconovaBaseResponse<List<ReportCustomerResponseDataItem>>>(trdRes.Data.Response);
                if (trdData.code == 0 && trdData.data != null && trdData.data != null)
                {
                    foreach (var item in trdData.data)
                    {
                        res.Add(item);
                    }
                }
            }
            else
            {
                //重试一次
                //延迟半秒再重试
                await Task.Delay(500);
                trdRes = await MallCardHelper.MallCardOutSideHelper.AnyAsync(request);
                if (trdRes.Code == 1 && trdRes.Data != null && trdRes.Data.IsSuccess && !string.IsNullOrWhiteSpace(trdRes.Data.Response))
                {
                    var trdData = JsonConvert.DeserializeObject<ReconovaBaseResponse<List<ReportCustomerResponseDataItem>>>(trdRes.Data.Response);
                    if (trdData.code == 0 && trdData.data != null && trdData.data != null)
                    {
                        foreach (var item in trdData.data)
                        {
                            res.Add(item);
                        }
                    }
                }
            }
            return res;
        }

        /// <summary>
        /// 查询实时滞留量
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="accessToken"></param>
        /// <param name="areaCodes"></param>
        /// <returns></returns>
        public async Task<List<MallStayTripResponseListItem>> GetMallStayTripList(long mallId, string accessToken, IEnumerable<string> areaCodes)
        {
            var res = new List<MallStayTripResponseListItem>();
            if (string.IsNullOrWhiteSpace(accessToken))
            {
                accessToken = await GetAccessToken(mallId);
            }
            int pageSize = 10;
            for (int i = 0; i < areaCodes.Count(); i += pageSize)
            {
                var page = areaCodes.Skip(i).Take(pageSize).ToList();
                //提供一次重试
                bool isRetry = false;
            RetryPoint:
                //从接口获取
                var trdRes = await MallCardHelper.MallCardOutSideHelper.AnyAsync(new MVip.Contract.Param.AnyParam()
                {
                    MallID = mallId,
                    Method = TrdAnyMethod_MallStayTripList,
                    Args = new List<string> {
                        accessToken,
                        JsonConvert.SerializeObject(page),
                    }
                });
                if (trdRes.Code == 1 && trdRes.Data != null && !string.IsNullOrWhiteSpace(trdRes.Data.Response))
                {
                    var trdData = JsonConvert.DeserializeObject<ReconovaBaseResponse<List<MallStayTripResponseListItem>>>(trdRes.Data.Response);
                    if (trdData.code == 0 && trdData.data != null)
                    {
                        foreach (var item in trdData.data)
                        {
                            res.Add(item);
                        }
                    }
                }
                else
                {
                    if (!isRetry)
                    {
                        isRetry = true;
                        goto RetryPoint;
                    }
                }
            }
            return res;
        }

        /// <summary>
        /// 查询时间段平均游逛店数
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="accessToken"></param>
        /// <param name="areaCode"></param>
        /// <param name="startDate"></param>
        /// <param name="endDate"></param>
        /// <returns></returns>
        public async Task<List<ShopVisitorAvg>> GetReconovaShopVisitorAvg(long mallId, string accessToken, string areaCode, DateTime startDate, DateTime endDate)
        {
            var res = new List<ShopVisitorAvg>();
            if (string.IsNullOrWhiteSpace(accessToken))
            {
                accessToken = await GetAccessToken(mallId);
            }
            //从接口获取
            var trdRes = await MallCardHelper.MallCardOutSideHelper.AnyAsync(new MVip.Contract.Param.AnyParam()
            {
                MallID = mallId,
                Method = TrdAnyMethod_ShopVisitorAvg,
                Args = new List<string> {
                        accessToken,
                        areaCode,
                        startDate.ToDateString(),
                        endDate.ToDateString()
                    }
            });
            if (trdRes.Code == 1 && trdRes.Data != null && !string.IsNullOrWhiteSpace(trdRes.Data.Response))
            {
                var trdData = JsonConvert.DeserializeObject<RecordResponse<ShopVisitorAvg>>(trdRes.Data.Response);
                if (trdData.code == 0 && trdData.data != null)
                {
                    foreach (var item in trdData.data.record)
                    {
                        res.Add(item);
                    }
                }
            }
            return res;
        }

        /// <summary>
        /// 获取指定节点客流
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="accessToken"></param>
        /// <param name="areaCode"></param>
        /// <param name="startDate"></param>
        /// <param name="endDate"></param>
        /// <returns></returns>
        public async Task<List<SnapdataNodeTypeDay>> GetReconovaSnapdataNodeTypeDay(long mallId, string accessToken, string areaCode, DateTime startDate, DateTime endDate)
        {
            var res = new List<SnapdataNodeTypeDay>();
            if (string.IsNullOrWhiteSpace(accessToken))
            {
                accessToken = await GetAccessToken(mallId);
            }
            //从接口获取
            var trdRes = await MallCardHelper.MallCardOutSideHelper.AnyAsync(new MVip.Contract.Param.AnyParam()
            {
                MallID = mallId,
                Method = TrdAnyMethod_SnapdataNodeTypeDay,
                Args = new List<string> {
                        accessToken,
                        areaCode,
                        startDate.ToDateString(),
                        endDate.ToDateString()
                    }
            });
            if (trdRes.Code == 1 && trdRes.Data != null && !string.IsNullOrWhiteSpace(trdRes.Data.Response))
            {
                var trdData = JsonConvert.DeserializeObject<RecordResponse<SnapdataNodeTypeDay>>(trdRes.Data.Response);
                if (trdData.code == 0 && trdData.data != null)
                {
                    foreach (var item in trdData.data.record)
                    {
                        res.Add(item);
                    }
                }
            }
            return res;
        }

        /// <summary>
        /// 获取指定节点客流
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="accessToken"></param>
        /// <param name="areaCode"></param>
        /// <param name="startDate"></param>
        /// <param name="endDate"></param>
        /// <returns></returns>
        public async Task<List<SnapdataNodeTypeHour>> GetReconovaSnapdataNodeTypeHour(long mallId, string accessToken, string areaCode, DateTime startDate, DateTime endDate)
        {
            var res = new List<SnapdataNodeTypeHour>();
            if (string.IsNullOrWhiteSpace(accessToken))
            {
                accessToken = await GetAccessToken(mallId);
            }
            //从接口获取
            var trdRes = await MallCardHelper.MallCardOutSideHelper.AnyAsync(new MVip.Contract.Param.AnyParam()
            {
                MallID = mallId,
                Method = TrdAnyMethod_SnapdataNodeTypeHour,
                Args = new List<string> {
                        accessToken,
                        areaCode,
                        startDate.ToDateString(),
                        endDate.ToDateString()
                    }
            });
            if (trdRes.Code == 1 && trdRes.Data != null && !string.IsNullOrWhiteSpace(trdRes.Data.Response))
            {
                var trdData = JsonConvert.DeserializeObject<RecordResponse<SnapdataNodeTypeHour>>(trdRes.Data.Response);
                if (trdData.code == 0 && trdData.data != null)
                {
                    foreach (var item in trdData.data.record)
                    {
                        res.Add(item);
                    }
                }
            }
            return res;
        }
        /// <summary>
        /// 获取滞留数据
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="accessToken"></param>
        /// <param name="areaCode"></param>
        /// <param name="startDate"></param>
        /// <param name="endDate"></param>
        /// <returns></returns>
        public async Task<List<SnapdataMallMultiStayTrip>> GetReconovaSnapdataMallMultiStayTrip(long mallId, string accessToken, string areaCode, DateTime startDate, DateTime endDate)
        {
            var res = new List<SnapdataMallMultiStayTrip>();
            if (string.IsNullOrWhiteSpace(accessToken))
            {
                accessToken = await GetAccessToken(mallId);
            }
            //从接口获取
            var trdRes = await MallCardHelper.MallCardOutSideHelper.AnyAsync(new MVip.Contract.Param.AnyParam()
            {
                MallID = mallId,
                Method = TrdAnyMethod_SnapdataMallMultiStayTrip,
                Args = new List<string> {
                        accessToken,
                        areaCode,
                        startDate.ToDateString(),
                        endDate.ToDateString()
                    }
            });
            if (trdRes.Code == 1 && trdRes.Data != null && !string.IsNullOrWhiteSpace(trdRes.Data.Response))
            {
                var trdData = JsonConvert.DeserializeObject<RecordResponse<SnapdataMallMultiStayTrip>>(trdRes.Data.Response);
                if (trdData.code == 0 && trdData.data != null)
                {
                    foreach (var item in trdData.data.record)
                    {
                        res.Add(item);
                    }
                }
            }
            return res;
        }
        /// <summary>
        /// 获取滞留数据
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="accessToken"></param>
        /// <param name="areaCode"></param>
        /// <param name="date"></param>
        /// <returns></returns>
        public async Task<SnapdataStayTime> GetReconovaSnapdataStayTime(long mallId, string accessToken, string areaCode, DateTime date)
        {
            if (string.IsNullOrWhiteSpace(accessToken))
            {
                accessToken = await GetAccessToken(mallId);
            }
            //从接口获取
            var trdRes = await MallCardHelper.MallCardOutSideHelper.AnyAsync(new MVip.Contract.Param.AnyParam()
            {
                MallID = mallId,
                Method = TrdAnyMethod_SnapdataStayTime,
                Args = new List<string> {
                        accessToken,
                        areaCode,
                        date.ToDateString(),
                    }
            });
            if (trdRes.Code == 1 && trdRes.Data != null && !string.IsNullOrWhiteSpace(trdRes.Data.Response))
            {
                var trdData = JsonConvert.DeserializeObject<ReconovaBaseResponse<SnapdataStayTime>>(trdRes.Data.Response);
                if (trdData.code == 0 && trdData.data != null)
                {
                    return trdData.data;
                }
            }
            return null;
        }



        private string GetAreaType(int areaType)
        {
            switch (areaType)
            {
                case 100: return "合作方";
                case 200: return "品牌";
                case 300: return "商场";
                case 400: return "楼层";
                case 500: return "商铺";
                case 600: return "出入口";
                case 700: return "关注区域";
                default: return "";
            }
        }

        /// <summary>
        /// 获取楼层
        /// </summary>
        /// <param name="areaDic"></param>
        /// <param name="areaCode"></param>
        /// <returns></returns>
        private string GetFloor(Dictionary<string, MallAreaTreeListItem> areaDic, string areaCode)
        {
            if (areaDic.ContainsKey(areaCode))
            {
                var area = areaDic[areaCode];
                if (area.areaType == 400)
                {
                    return area.name;
                }
                else if (area.areaType < 400)
                {
                    return "";
                }
                else
                {
                    return GetFloor(areaDic, area.parentAreaCode);
                }
            }
            else
            {
                return "";
            }
        }
        #endregion

        #region 获取客流数据并推送到BI

        /// <summary>
        /// 获取客流数据并推送到BI - 只处理一个小时的数据
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="dateTime">指定小时 2001-01-01 12:00:00 </param>
        /// <param name="isSkipStayTrip">跳过滞留量获取</param>
        /// <returns></returns>
        public async Task<List<BaseResponse<BIEventResponseData>>> SendReportCustomerToBI(long mallId, DateTime dateTime,bool isSkipStayTrip = false)
        {
            var res = new List<BaseResponse<BIEventResponseData>>();
            //var res = new List<object>();
            string accessToken = await GetAccessToken(mallId);
            var mallList = await GetMallList(mallId, accessToken);
            var openAppSetting = await MallExtentionConfigService.GetMallExtentionConfigMcOpen10AppSetting(new ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
            {
                MallID = mallId,
                ConfigKey = ExMallConfig_TrdDataSyncToBI,
            });
            #region 本地调试
#if DEBUG

            openAppSetting = new Tuple<bool, Entity.OpenPlatform.AppSetting>(true, new Entity.OpenPlatform.AppSetting()
            {
                AppId = "60dc72191c415a38e011bead",
                PublicKey = "g6TPjX",
                PrivateKey = "52591b4fd9204435",
            });
#endif
            #endregion
            if (openAppSetting.Item1)
            {
                foreach (var mall in mallList)
                {
                    //点位字典
                    var areaTrees = await GetMallAreaTreeDic(mallId, accessToken, mall.Key);
                    var mallStayTripDic = new Dictionary<string, int>();
                    if (!isSkipStayTrip)
                    {
                        var mallStayTrips = await GetMallStayTripList(mallId, accessToken, areaTrees.Keys);
                        mallStayTrips.ForEach((o) =>
                        {
                            if (!mallStayTripDic.ContainsKey(o.areaCode))
                            {
                                mallStayTripDic.Add(o.areaCode, o.stayTrips);
                            }
                        });
                    }
                    foreach (var item in areaTrees.Values)
                    {
                        var reportCustomer = (await GetReportCustomerList(mallId, accessToken, item.areaCode, dateTime, dateTime)).FirstOrDefault();

                        //接口频率限制，延迟处理
                        await Task.Delay(1100);
                        //生成唯一ID
                        string unique_id = $"{item.areaCode}_{dateTime.ToString("yyyy_MM_dd_HH_00_00")}";
                        MallAreaTreeListItem parentNode = null;
                        if (areaTrees.ContainsKey(item.parentAreaCode))
                        {
                            parentNode = areaTrees[item.parentAreaCode];
                        }
                        var eventRequest = new BIEvent103001()
                        {
                            unique_id = unique_id,
                            //device_id = item.areaCode,
                            position = item.name,
                            //mall_area = item.areaTypeName,
                            mall_area = parentNode == null ? string.Empty : GetAreaType(parentNode.areaType),
                            position_type = GetAreaType(item.areaType),
                            time = dateTime.Date.AddHours(dateTime.Hour),
                            traffic_flow = mallStayTripDic.ContainsKey(item.areaCode) ? mallStayTripDic[item.areaCode] : 0,
                            vistor_num = reportCustomer?.intoTrips ?? 0,
                            floor_name = GetFloor(areaTrees, item.areaCode),
                        };

                        //商场层级节点，推送游逛、分性别客流及滞留统计数据。
                        if (item.areaType == 300 && reportCustomer != null)
                        {
                            var stayTime = await GetReconovaSnapdataStayTime(mallId, accessToken, item.areaCode, dateTime.Date);
                            if (stayTime != null)
                            {
                                eventRequest.duration = stayTime.stayTime;
                            }
                            var shopVisitorAvg = await GetReconovaShopVisitorAvg(mallId, accessToken, item.areaCode, dateTime.Date, dateTime.Date);
                            if (shopVisitorAvg.Count > 0)
                            {
                                eventRequest.arrive_shop_count = (int)Math.Ceiling(shopVisitorAvg.Last().avgCount);
                            };
                            var genderTrips = await GetReconovaSnapdataNodeTypeHour(mallId, accessToken, item.areaCode, dateTime.Date, dateTime.Date);
                            if (genderTrips.Count > 0)
                            {
                                var genderTrip = genderTrips.FirstOrDefault(o => o.hour == dateTime.Hour) ?? new SnapdataNodeTypeHour();
                                eventRequest.stay_num = genderTrip.males;
                                eventRequest.vistor_gender = "男";

                                //推送女性客流
                                var openapiResFemale = await McOpenAPI.McOpenAPI10Client.GetInstance.BIEventDataImport(new BIEvent103001()
                                {
                                    unique_id = unique_id + "_gender_f",
                                    //device_id = item.areaCode,
                                    position = item.name,
                                    //mall_area = item.areaTypeName,
                                    mall_area = parentNode == null ? string.Empty : GetAreaType(parentNode.areaType),
                                    position_type = GetAreaType(item.areaType),
                                    time = dateTime.Date.AddHours(dateTime.Hour),
                                    stay_num = genderTrip.females,
                                    vistor_gender = "女",
                                    leaving_num = 1,
                                }, openAppSetting.Item2);
                                res.Add(openapiResFemale);
                            }
                        }

                        var openapiRes = await McOpenAPI.McOpenAPI10Client.GetInstance.BIEventDataImport(eventRequest, openAppSetting.Item2);

                        //推送店铺客流
                        if (item.areaType == 500 && reportCustomer != null && !string.IsNullOrWhiteSpace(reportCustomer.relCode))
                        {
                            var openapiRes2 = await McOpenAPI.McOpenAPI10Client.GetInstance.BIEventDataImport(new BIEvent103003
                            {
                                unique_id = unique_id,
                                time = reportCustomer.date,
                                position = reportCustomer.nodeCode,
                                shop_code = reportCustomer.relCode,
                                vistor_num = reportCustomer.visitors,
                            }, openAppSetting.Item2);
                            res.Add(openapiRes2);
                        }



                        res.Add(openapiRes);
                        //res.Add(eventRequest);
                    }
                }
            }
            return res;
        }
        #endregion

        #region 实体类
        class ReconovaBaseRequest
        {
            public string accessToken { get; set; }
        }
        class ReconovaBaseResponse<T>
        {
            /// <summary>
            /// 状态码
            /// </summary>
            public int code { get; set; }
            /// <summary>
            /// 返回数据
            /// </summary>
            public T data { get; set; }
            /// <summary>
            /// 错误信息
            /// </summary>
            public string message { get; set; }
        }
        class AccessTokenReponseData
        {
            public string accessToken { get; set; }
            /// <summary>
            /// 有效时间 秒
            /// </summary>
            public long expiresIn { get; set; }
        }

        /// <summary>
        /// 查询商场
        /// </summary>
        class MallListResponse : ReconovaBaseResponse<List<MallListResponseDataItem>>
        {

        }
        /// <summary>
        /// 商场信息
        /// </summary>
        class MallListResponseDataItem
        {
            /// <summary>
            /// 商场编码
            /// </summary>
            public string areaCode { get; set; }
            /// <summary>
            /// 商场名称
            /// </summary>
            public string name { get; set; }
        }
        /// <summary>
        /// 查询抓拍列表
        /// </summary>
        class SNAPDataRequest
        {
            /// <summary>
            /// 商场编码
            /// </summary>
            public string areaCode { get; set; }
            /// <summary>
            /// 起始主键位置 非必填
            /// </summary>
            public long id { get; set; }
            /// <summary>
            /// 页码，从1开始
            /// </summary>
            public int pageNo { get; set; }
            /// <summary>
            /// 页容量，小于500
            /// </summary>
            public int pageSize { get; set; }
            /// <summary>
            /// 抓拍日期 yyyy-MM-dd
            /// </summary>
            public string snapTime { get; set; }
            /// <summary>
            /// 开始时刻 HH:mm:ss
            /// </summary>
            public string startTime { get; set; }
            /// <summary>
            /// 结束时刻 HH:mm:ss
            /// </summary>
            public string endTime { get; set; }
        }
        /// <summary>
        /// 查询抓拍列表
        /// </summary>
        class SNAPDataResponseData
        {
            public List<SNAPDataResponseDataListItem> list { get; set; }
            public int pageNo { get; set; }
            public int pageSize { get; set; }
            public int total { get; set; }
        }
        /// <summary>
        /// 查询抓拍列表
        /// </summary>
        public class SNAPDataResponseDataListItem
        {
            /// <summary>
            /// 设备编码
            /// </summary>
            public string deviceCode { get; set; }
            /// <summary>
            /// 出入口faceId
            /// </summary>
            public string gatewayFaceId { get; set; }
            /// <summary>
            /// 出入口人脸库-客流处理状态 0 :计入客流 1:去重
            /// </summary>
            public string gatewayRecordStatus { get; set; }
            /// <summary>
            /// 唯一主键
            /// </summary>
            public string id { get; set; }
            /// <summary>
            /// 商户编码
            /// </summary>
            public string mallCode { get; set; }
            /// <summary>
            /// 节点编码
            /// </summary>
            public string nodeCode { get; set; }
            /// <summary>
            /// 节点名称
            /// </summary>
            public string nodeName { get; set; }
            /// <summary>
            /// 抓拍时间
            /// </summary>
            public DateTime snapTime { get; set; }
            /// <summary>
            /// 客流方向标志,2:入店,4:出店,
            /// </summary>
            public string userStatus { get; set; }
        }

        public class MallAreaTreeListItem
        {
            public MallAreaTreeListItem() { }
            public MallAreaTreeListItem(MallAreaTreeListItem entity)
            {
                this.name = entity.name;
                this.areaCode = entity.areaCode;
                this.parentAreaCode = entity.parentAreaCode;
                this.areaType = entity.areaType;
                this.areaTypeName = entity.areaTypeName;
            }
            /// <summary>
            /// 节点名称
            /// </summary>
            public string name { get; set; }
            /// <summary>
            /// 节点编码
            /// </summary>
            public string areaCode { get; set; }
            /// <summary>
            /// 父节点编码
            /// </summary>
            public string parentAreaCode { get; set; }
            /// <summary>
            /// 节点类型
            /// </summary>
            public int areaType { get; set; }
            /// <summary>
            /// 节点类型名称
            /// </summary>
            public string areaTypeName { get; set; }
        }

        public class MallAreaTreeResponseDataListItem : MallAreaTreeListItem
        {
            /// <summary>
            /// 子节点
            /// </summary>
            public List<MallAreaTreeResponseDataListItem> children { get; set; }
        }

        /// <summary>
        /// 客流统计接口
        /// </summary>
        class ReportCustomerRequest : ReconovaBaseRequest
        {
            /// <summary>
            /// 节点编码
            /// </summary>
            public string areaCode { get; set; }
            /// <summary>
            /// 开始日期
            /// </summary>
            public string startDate { get; set; }
            /// <summary>
            /// 结束日期
            /// </summary>
            public string endDate { get; set; }
            /// <summary>
            /// 开始时刻
            /// </summary>
            public string startHour { get; set; }
            /// <summary>
            /// 结束时刻
            /// </summary>
            public string endHour { get; set; }
        }
        /// <summary>
        /// 客流统计接口
        /// </summary>
        public class ReportCustomerResponseDataItem
        {
            /// <summary>
            /// 节点编码
            /// </summary>
            public string nodeCode { get; set; }
            /// <summary>
            /// 关联Code
            /// </summary>
            public string relCode { get; set; }
            /// <summary>
            /// 人数
            /// </summary>
            public int visitors { get; set; }
            /// <summary>
            /// 人次
            /// </summary>
            public int intoTrips { get; set; }
            /// <summary>
            /// 统计时间段
            /// </summary>
            public string hour { get; set; }
            /// <summary>
            /// 最新统计时间
            /// </summary>
            public DateTime date
            {
                get
                {
                    DateTime _t;
                    DateTime.TryParseExact(hour.Substring(0, 16), "yyyy-MM-dd HH:mm", System.Globalization.CultureInfo.CurrentCulture, System.Globalization.DateTimeStyles.None, out _t);
                    return _t;
                }
            }
        }
        class MallStayTripRequest : ReconovaBaseRequest
        {
            /// <summary>
            /// 节点编码
            /// </summary>
            public List<string> areaCodes { get; set; }
        }
        /// <summary>
        /// 实时滞留量接口
        /// </summary>
        public class MallStayTripResponseListItem
        {
            /// <summary>
            /// 区域编码
            /// </summary>
            public string areaCode { get; set; }
            /// <summary>
            /// 实时滞留量
            /// </summary>
            public int stayTrips { get; set; }
        }
        class RecordResponse<T> : ReconovaBaseResponse<RecordResponseData<T>>
        {


        }
        public class RecordResponseData<T>
        {
            public string areaCode { get; set; }
            public string relCode { get; set; }
            public List<T> record { get; set; }
        }
        /// <summary>
        /// 店铺游逛
        /// </summary>
        public class ShopVisitorAvg
        {
            /// <summary>
            /// 日期 yyyy-MM-dd
            /// </summary>
            public string date { get; set; }
            /// <summary>
            /// 游逛数
            /// </summary>
            public decimal avgCount { get; set; }
        }
        /// <summary>
        /// 日客流数据
        /// </summary>
        public class SnapdataNodeTypeDay
        {
            /// <summary>
            /// 日期 yyyy-MM-dd
            /// </summary>
            public string date { get; set; }
            /// <summary>
            /// 人数
            /// </summary>
            public int visitors { get; set; }
            /// <summary>
            /// 人次
            /// </summary>
            public int intoTrips { get; set; }
            /// <summary>
            /// 男性人数
            /// </summary>
            public int males { get; set; }
            /// <summary>
            /// 女性人数
            /// </summary>
            public int females { get; set; }

        }
        /// <summary>
        /// 小时客流数据
        /// </summary>
        public class SnapdataNodeTypeHour : SnapdataNodeTypeDay
        {
            /// <summary>
            /// 小时
            /// </summary>
            public int hour { get; set; }
        }
        /// <summary>
        /// 滞留统计
        /// </summary>
        public class SnapdataMallMultiStayTrip
        {
            /// <summary>
            /// 日期 yyyy-MM-dd
            /// </summary>
            public string date { get; set; }
            /// <summary>
            /// 实时滞留量
            /// </summary>
            public int stayTrips { get; set; }
        }
        /// <summary>
        /// 滞留时长
        /// </summary>
        public class SnapdataStayTime
        {
            public string areaCode { get; set; }
            public string relCode { get; set; }
            /// <summary>
            /// 平均滞留时长 分钟
            /// </summary>
            public decimal stayTime { get; set; }
            /// <summary>
            /// 访客滞留时长占比(<1小时、1-3小时、3-5小时、<5小时)百分比，两位小数
            /// </summary>
            public List<decimal> stayTimePct { get; set; }
        }
        #endregion
    }
}
