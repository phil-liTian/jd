using Mc.Custom.ClientApp.Service.McOpenAPI.McOpenAPI10ContractModel;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.TrdData
{
    /// <summary>
    /// 腾讯地图
    /// </summary>
    public class TencentMapService
    {
        const string ExMallConfig_TrdDataSyncToBI = "TencentMap_McOpen10App_ToBI";
        const string ExMallConfig_MallRankDataByType_Malls = "TencentMap_GetMallRankDataByType_Malls";
        const string TrdAnyMethod_MallRankDataByType = "TencentGetMallRankDataByType";
        const int SendToBI_EventPageSize = 10;

        #region 实体类
        /// <summary>
        /// 腾讯客流排名
        /// </summary>
        public class TencentMapMallRankIntoTrips
        {
            /// <summary>
            /// 腾讯的商场Id
            /// </summary>
            public string mall_id { get; set; }
            /// <summary>
            /// 商场名称
            /// </summary>
            public string name { get; set; }
            /// <summary>
            /// 客流排名
            /// </summary>
            public int rank { get; set; }
            /// <summary>
            /// 客流量
            /// </summary>
            public int value { get; set; }
        }
        #endregion

        /// <summary>
        /// 获取腾讯地图多商场客流
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="date"></param>
        /// <param name="isFilter"></param>
        /// <returns></returns>
        public async Task<List<TencentMapMallRankIntoTrips>> GetMallRankIntoTrips(long mallId, DateTime? date, bool isFilter = true)
        {
            if (!date.HasValue)
            {
                date = DateTime.Now.Date.AddDays(-1);
            }

            //从接口获取
            var trdRes = await MallCardHelper.MallCardOutSideHelper.AnyAsync(new MVip.Contract.Param.AnyParam()
            {
                MallID = mallId,
                Method = TrdAnyMethod_MallRankDataByType,
                Args = new List<string> {
                        date.Value.ToString("yyyy-MM-dd"),
                    }
            });
            if (trdRes.Code == 1)
            {
                var trdResJson = JsonConvert.DeserializeObject<JToken>(trdRes.Data.Response);
                var trdResData = trdResJson["data"].ToObject<List<TencentMapMallRankIntoTrips>>();
                if (isFilter)
                {
                    var mallsConfig = await MallExtentionConfigService.GetMallExtentionConfigValue<string[]>(new ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
                    {
                        MallID = mallId,
                        ConfigKey = ExMallConfig_MallRankDataByType_Malls,
                    });
                    if (mallsConfig.Item1)
                    {
                        var mallIds = mallsConfig.Item2;
                        var res = new List<TencentMapMallRankIntoTrips>();
                        foreach (var item in trdResData)
                        {
                            if (mallIds.Contains(item.mall_id))
                            {
                                res.Add(item);
                            }
                        }
                        return res;
                    }
                }
                else
                {
                    return trdResData;
                }
            }

            return new List<TencentMapMallRankIntoTrips>();
        }

        /// <summary>
        /// 推送腾讯地图多商场客流到BI
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="date"></param>
        /// <returns></returns>
        public async Task<List<string>> SendMallRankIntoTripsToBI(long mallId, DateTime? date)
        {
            var res = new List<string>();
            if (!date.HasValue)
            {
                date = DateTime.Now.Date.AddDays(-1);
            }
            var openAppConfig = await MallExtentionConfigService.GetMallExtentionConfigMcOpen10AppSetting(new ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
            {
                MallID = mallId,
                ConfigKey = ExMallConfig_TrdDataSyncToBI,
            });
            if (openAppConfig.Item1)
            {
                var list = await GetMallRankIntoTrips(mallId, date, true);
                int _tCount = 0;
                do
                {
                    var _t = list.Skip(_tCount).Take(SendToBI_EventPageSize);
                    _tCount += _t.Count();
                    var eventData = new List<BIEvent103001>();
                    foreach (var item in _t)
                    {
                        eventData.Add(new BIEvent103001()
                        {
                            unique_id = $"TencentMap_{item.mall_id}_{date.Value.ToString("yyyy_MM_dd_HH_mm_ss")}",
                            time = date.Value,
                            vistor_num = item.value,
                            mall_area = "竞品客流",
                            device_id = item.mall_id,
                            position = item.name,
                            position_type = "竞品客流",
                        });
                    }
                    for (int i = 0; i < 3; i++)
                    {
                        var response = await McOpenAPI.McOpenAPI10Client.GetInstance.BIEventDataImport(eventData, openAppConfig.Item2);
                        if (response.Code == 1 && response.Data != null)
                        {
                            res.Add(response.Data.TraceID);
                            break;
                        }
                        else
                        {
                            res.Add(response.Message);
                        }
                    }
                } while (_tCount < list.Count);
            }
            return res;
        }
    }
}
