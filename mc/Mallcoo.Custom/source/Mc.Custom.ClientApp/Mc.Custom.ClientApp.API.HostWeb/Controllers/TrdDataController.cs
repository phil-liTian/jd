using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using Mc.Custom.ClientApp.API.HostCore.Controllers;
using Mc.Custom.ClientApp.Service.Report;
using Mc.Custom.ClientApp.Service.ContractModel;
using System.Web.Http;
using Mc.Custom.ClientApp.Service.TrdData;
using System.Net.Http;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Mc.Custom.ClientApp.Service;
using System.Text;
using Mc.Custom.Code;

namespace Mc.Custom.ClientApp.API.HostWeb.Controllers
{
    /// <summary>
    /// 报表处理
    /// </summary>
    public class TrdDataController : BaseApiController
    {
        const string MalExMallConfig_TrdDataSyncEnabled = "TrdDataSync_Enabled";
        const string MalExMallConfig_BigScreen_QQMapMallRankMallId = "BigScreen_QQMapMallRankMallId";
        const string TrdAnyMethod_TencentGetMallRankDataByType = "TencentGetMallRankDataByType";
        const long ExMallID = 10000L;
        Lazy<ReconovaService> reconovaService => new Lazy<ReconovaService>();
        Lazy<KeytopService> keytopService => new Lazy<KeytopService>();
        Lazy<GooagooService> gooagooService => new Lazy<GooagooService>();

        Lazy<DYCBigScreenService> DYCBigScreenService = new Lazy<DYCBigScreenService>();

        Lazy<TencentMapService> tencentMapService = new Lazy<TencentMapService>();

        Lazy<IKEAReportService> IKEAReportService = new Lazy<IKEAReportService>();

        Lazy<EctripService> EctripService = new Lazy<EctripService>();

        #region 获取配置
        private class SyncConfig
        {
            /// <summary>
            /// 类型
            /// </summary>
            public string Type { get; set; }
            /// <summary>
            /// 周期
            /// </summary>
            public int Cycle { get; set; }
            /// <summary>
            /// 指定小时
            /// </summary>
            public int? Hour { get; set; }
            /// <summary>
            /// 一周的第几天，DayOfWeek枚举，0=周日，1=周一...
            /// </summary>
            public DayOfWeek? DayOfWeek { get; set; }
            /// <summary>
            /// 延后指定分钟
            /// </summary>
            public int Delayed { get; set; }
            /// <summary>
            /// 涉及商场
            /// </summary>
            public long[] MallIds { get; set; }
        }
        private async Task<List<SyncConfig>> GetSyncEnabledConfig()
        {
            var res = await Service.MallExtentionConfigService.GetMallExtentionConfigValue<List<SyncConfig>>(new Service.ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
            {
                MallID = ExMallID,
                ConfigKey = MalExMallConfig_TrdDataSyncEnabled,
            });
            if (res.Item1)
            {
                res.Item2.ForEach(o =>
                {
                    if (o.Cycle < 1)
                    {
                        o.Cycle = 1;
                    }
                });
                return res.Item2;
            }
#if DEBUG
            return JsonConvert.DeserializeObject<List<SyncConfig>>("[{\"Type\":\"GooagooSendShopSaleDataToBI\",\"MallIds\":[10232]},{\"Type\":\"ReconovaSendReportCustomerToBI\",\"Cycle\":60,\"Delayed\":10,\"MallIds\":[10232]},{\"Type\":\"KeytopSendCarInoutInfoToBI\",\"Cycle\":60,\"Delayed\":45,\"Hour\":20,\"MallIds\":[10232]},{\"Type\":\"KeytopSendParkingPaymentListToBI\",\"Cycle\":60,\"Delayed\":45,\"Hour\":20,\"MallIds\":[10232]},{\"Type\":\"DYCBigScreen\",\"Cycle\":10,\"Delayed\":0,\"MallIds\":[10232]}]");
#endif
            return new List<SyncConfig>();
        }

        #endregion

        #region 定时更新任务接口

        /// <summary>
        /// 定时更新任务接口-每天0点
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<ResponseModel> DayJob()
        {
            //异步更新报表
            var _ = Task.Run(async () =>
             {
                 DateTime now = DateTime.Now.Date;
                 DateTime yesterDay = now.AddDays(-1);
                 var syncList = await GetSyncEnabledConfig();
                 foreach (var item in syncList)
                 {
                     switch (item.Type)
                     {
                         //case "GooagooSendShopSaleDataToBI":
                         //    foreach (var mallId in item.MallIds)
                         //    {
                         //        await gooagooService.Value.SendShopSaleDataToBI(mallId, yesterDay, yesterDay);
                         //    }
                         //    break;
                         //case "KeytopSendCarInoutInfoToBI":
                         //    foreach (var mallId in item.MallIds)
                         //    {
                         //        await keytopService.Value.SendCarInoutInfoToBI(mallId, yesterDay, now);
                         //    }
                         //    break;
                         //case "KeytopSendParkingPaymentListToBI":
                         //    foreach (var mallId in item.MallIds)
                         //    {
                         //        await keytopService.Value.SendParkingPaymentListToBI(mallId, yesterDay, now);
                         //    }
                         //    break;
                     }
                 }
             });
            return new ResponseModel() { Code = 1 };
        }

        /// <summary>
        /// 定时更新任务接口-每小时
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<ResponseModel> HourJob()
        {
            var _ = Task.Run(async () =>
             {
                 DateTime now = DateTime.Now;
                 DateTime nowDateHour = now.AddMinutes(0 - now.Minute).AddSeconds(0 - now.Second);
                 DateTime yesterDay = now.AddDays(-1);
                 var syncList = await GetSyncEnabledConfig();
                 foreach (var item in syncList)
                 {
                     switch (item.Type)
                     {
                         case "IKEAShopSaleToBIByOSS":
                             //指定星期才运行
                             if (item.DayOfWeek.HasValue && item.DayOfWeek.Value == now.DayOfWeek)
                             {
                                 //指定小时才运行
                                 if (item.Hour.HasValue && item.Hour.Value == now.Hour)
                                 {
                                     await IKEAReportService.Value.SendShopSaleToBIAsync();
                                 }
                             }
                             break;
                         case "GooagooSendShopSaleDataToBI":
                             foreach (var mallId in item.MallIds)
                             {
                                 //指定小时才运行
                                 if (item.Hour.HasValue && item.Hour.Value == now.Hour)
                                 {
                                     await gooagooService.Value.SendShopSaleDataToBI(mallId, yesterDay, yesterDay);
                                 }
                             }
                             break;
                     }
                 }
             });
            return new ResponseModel() { Code = 1 };
        }


        /// <summary>
        /// 定时更新任务接口-每分钟
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<ResponseModel> MinuteJob()
        {
            var _ = Task.Run(async () =>
            {
                //时间A     时间B
                //10:00:01  10:20:01
                DateTime now = DateTime.Now;
                //各变量结果

                //10:00:00  10:00:00
                DateTime nowHour = now.Date.AddHours(now.Hour);
                //09:00:00  09:00:00
                DateTime prevHour = nowHour.AddHours(-1);
                //10:00:00  10:20:00
                DateTime nowMinute = nowHour.AddMinutes(now.Minute);
                //09:59:00  10:19:00
                DateTime prevMinute = nowMinute.AddMinutes(-1);
                //09:00:00  10:00:00
                DateTime prevMinuteHour = now.Date.AddHours(prevMinute.Hour);

                var syncList = await GetSyncEnabledConfig();
                foreach (var item in syncList)
                {
                    switch (item.Type)
                    {
                        case "DYCBigScreen":
                            //指定的分钟才运行
                            if (now.Minute % item.Cycle == item.Delayed)
                            {
                                var __ = Task.Run(async () =>
                               {
                                   foreach (var mallId in item.MallIds)
                                   {
                                       await DYCBigScreenService.Value.UpdateMinuteJob(mallId, prevMinuteHour, nowMinute);
                                   }
                               });
                            }
                            break;
                        case "ReconovaSendReportCustomerToBI":
                            //指定的分钟才运行
                            if (now.Minute % item.Cycle == item.Delayed)
                            {
                                var __ = Task.Run(async () =>
                                {
                                    foreach (var mallId in item.MallIds)
                                    {
                                        await reconovaService.Value.SendReportCustomerToBI(mallId, prevHour);
                                    }
                                });
                            }
                            break;

                        case "KeytopSendCarInoutInfoToBI":
                            //每小时运行
                            ////指定的小时才运行
                            //if (item.Hour.HasValue && now.Hour != item.Hour)
                            //{
                            //    break;
                            //}
                            //指定的分钟才运行
                            if (now.Minute % item.Cycle == item.Delayed)
                            {
                                var __ = Task.Run(async () =>
                                {
                                    foreach (var mallId in item.MallIds)
                                    {
                                        await keytopService.Value.SendCarInoutInfoToBI(mallId, nowMinute.AddHours(-1), nowMinute);
                                    }
                                });
                            }
                            break;
                        case "KeytopSendParkingPaymentListToBI":
                            //每小时运行
                            ////指定的小时才运行
                            //if (item.Hour.HasValue && now.Hour != item.Hour)
                            //{
                            //    break;
                            //}
                            //指定的分钟才运行
                            if (now.Minute % item.Cycle == item.Delayed)
                            {
                                var __ = Task.Run(async () =>
                                {
                                    foreach (var mallId in item.MallIds)
                                    {
                                        await keytopService.Value.SendParkingPaymentListToBI(mallId, nowMinute.AddHours(-1), nowMinute);
                                    }
                                });
                            }
                            break;
                        case "TencentMapSendMallRankIntoTripsToBI":
                            //指定的小时才运行
                            if (item.Hour.HasValue && now.Hour != item.Hour)
                            {
                                break;
                            }
                            //指定的分钟才运行
                            if (now.Minute % item.Cycle == item.Delayed)
                            {
                                var __ = Task.Run(async () =>
                                {
                                    foreach (var mallId in item.MallIds)
                                    {
                                        await tencentMapService.Value.SendMallRankIntoTripsToBI(mallId, now.Date.AddDays(-1));
                                    }
                                });
                            }
                            break;

                    }
                }
            });
            return new ResponseModel() { Code = 1 };
        }

        #endregion

        #region 获取数据接口

        public async Task<object> ReconovaGetMallList(long mallId)
        {
            return await reconovaService.Value.GetMallList(mallId, null);
        }
        public async Task<object> ReconovaGetSNAPDataList(long mallId, string areaCode, DateTime date, TimeSpan startTime, TimeSpan endTime)
        {
            return await reconovaService.Value.GetSNAPDataList(mallId, null, areaCode, date, startTime, endTime);
        }
        [HttpGet]
        public async Task<object> ReconovaGetMallAreaTree(long mallId, string areaCode)
        {
            return await reconovaService.Value.GetMallAreaTreeDic(mallId, null, areaCode);
        }

        public async Task<object> ReconovaGetReportCustomerList(long mallId, string areaCode, DateTime startTime, DateTime endTime)
        {
            return await reconovaService.Value.GetReportCustomerList(mallId, null, areaCode, startTime, endTime);
        }

        public async Task<object> ReconovaGetMallStayTripList(dynamic request)
        {
            long mallId = request.mallId;
            string areaCode = request.areaCode;
            var areaCodes = await reconovaService.Value.GetMallAreaTreeDic(mallId, "", areaCode);
            return await reconovaService.Value.GetMallStayTripList(mallId, "", areaCodes.Keys);
        }

        public async Task<object> ReconovaGetShopVisitorAvg(long mallId, string areaCode, DateTime startDate, DateTime endDate)
        {
            return await reconovaService.Value.GetReconovaShopVisitorAvg(mallId, null, areaCode, startDate, endDate);
        }
        public async Task<object> ReconovaGetSnapdataNodeTypeDay(long mallId, string areaCode, DateTime startDate, DateTime endDate)
        {
            return await reconovaService.Value.GetReconovaSnapdataNodeTypeDay(mallId, null, areaCode, startDate, endDate);
        }
        public async Task<object> ReconovaGetSnapdataNodeTypeHour(long mallId, string areaCode, DateTime startDate, DateTime endDate)
        {
            return await reconovaService.Value.GetReconovaSnapdataNodeTypeHour(mallId, null, areaCode, startDate, endDate);
        }
        public async Task<object> ReconovaGetSnapdataMallMultiStayTrip(long mallId, string areaCode, DateTime startDate, DateTime endDate)
        {
            return await reconovaService.Value.GetReconovaSnapdataMallMultiStayTrip(mallId, null, areaCode, startDate, endDate);
        }
        public async Task<object> ReconovaGetSnapdataStayTime(long mallId, string areaCode, DateTime date)
        {
            return await reconovaService.Value.GetReconovaSnapdataStayTime(mallId, null, areaCode, date);
        }


        /// <summary>
        /// 瑞为客流推送到BI
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="time">推送的时间段，到小时</param>
        /// <param name="isSkipStayTrip"></param>
        /// <returns></returns>
        public async Task<object> ReconovaSendReportCustomerToBI(long mallId, DateTime time, bool isSkipStayTrip = false)
        {
            return await reconovaService.Value.SendReportCustomerToBI(mallId, time, isSkipStayTrip);
            //return new { c = 1 };
        }
        /// <summary>
        /// 瑞为客流推送到BI
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="isSkipStayTrip"></param>
        /// <param name="isWait"></param>
        /// <returns></returns>
        public async Task<object> ReconovaSendReportCustomerToBIAsync(long mallId, DateTime startTime, DateTime endTime, bool isSkipStayTrip = true, bool isWait = false)
        {
            if (isWait)
            {
                for (int hour = startTime.Hour; hour <= endTime.Hour; hour++)
                {
                    await reconovaService.Value.SendReportCustomerToBI(mallId, startTime.Date.AddHours(hour), isSkipStayTrip);
                }
            }
            else
            {
                var _ = Task.Run(async () =>
               {
                   for (int hour = startTime.Hour; hour <= endTime.Hour; hour++)
                   {
                       await reconovaService.Value.SendReportCustomerToBI(mallId, startTime.Date.AddHours(hour), isSkipStayTrip);
                   }
               });
            }
            return new { c = 1 };
        }

        public async Task<object> ReconovaUpdateAccessToken(long mallId, string accessToken, long expiresIn)
        {
            await reconovaService.Value.UpdateAccessToken(mallId, accessToken, expiresIn);
            return new { c = 1 };
        }
        public async Task<object> ReconovaClearAccessToken(long mallId)
        {
            await reconovaService.Value.ClearAccessToken(mallId);
            return new { c = 1 };
        }

        public async Task<object> KeytopGetCarInoutInfo(long mallId, DateTime startTime, DateTime endTime)
        {
            var list = await keytopService.Value.GetCarInoutInfo(mallId, startTime, endTime);
            //Dictionary<string, object> set = new Dictionary<string, object>();
            //List<object> contains = new List<object>();
            //foreach (var item in list)
            //{
            //    string unique_id = item.trafficId + "_" + item.capFlag;
            //    if (set.ContainsKey(unique_id))
            //    {
            //        contains.Add(set[unique_id]);
            //        contains.Add(item);
            //    }
            //    else
            //    {
            //        set.Add(unique_id, item);
            //    }
            //}
            return GetResultJson(new { count = list.Count, /*contains = contains,*/ @in = list.Count(o => o.capFlag == 0), @out = list.Count(o => o.capFlag == 1), biCount = list.Count(o => !string.IsNullOrWhiteSpace(o.plateNo)), biIn = list.Count(o => !string.IsNullOrWhiteSpace(o.plateNo) && o.capFlag == 0), biOut = list.Count(o => !string.IsNullOrWhiteSpace(o.plateNo) && o.capFlag == 1)/* list = list*/ });
        }
        public async Task<object> KeytopSendCarInoutInfoToBI(long mallId, DateTime startTime, DateTime endTime)
        {
            var res = await keytopService.Value.SendCarInoutInfoToBI(mallId, startTime, endTime);
            return GetResultJson(new { count = res.Count, list = res });
        }
        public async Task<object> KeytopSendCarInoutInfoToBIAsync(long mallId, DateTime startTime, DateTime endTime)
        {
            var _ = Task.Run(async () =>
            {
                for (DateTime _startTime = startTime; _startTime.Date <= endTime.Date; _startTime = _startTime.AddDays(1))
                {
                    var _endTime = _startTime.AddDays(1);
                    if (_startTime.Date == endTime.Date)
                    {
                        _endTime = endTime;
                    }
                    await keytopService.Value.SendCarInoutInfoToBI(mallId, _startTime, _endTime);
                }
            });
            return new { c = 1 };
        }

        public async Task<object> KeytopGetParkingPaymentList(long mallId, DateTime startTime, DateTime endTime)
        {
            var list = await keytopService.Value.GetParkingPaymentList(mallId, startTime, endTime);
            HashSet<string> set = new HashSet<string>();
            foreach (var item in list)
            {
                set.Add(item.orderNo);
            }
            return GetResultJson(new { count = set.Count, total = list.Count });
        }
        public async Task<object> KeytopSendParkingPaymentListToBI(long mallId, DateTime startTime, DateTime endTime)
        {
            await keytopService.Value.SendParkingPaymentListToBI(mallId, startTime, endTime);
            return new { c = 1 };
        }
        public async Task<object> KeytopSendParkingPaymentListToBIAsync(long mallId, DateTime startTime, DateTime endTime)
        {

            var _ = Task.Run(async () =>
            {
                for (DateTime _startTime = startTime; _startTime <= endTime; _startTime = _startTime.AddDays(1))
                {
                    var _endTime = _startTime.AddDays(1);
                    if (_startTime.Date == endTime.Date)
                    {
                        _endTime = endTime;
                    }
                    await keytopService.Value.SendParkingPaymentListToBI(mallId, _startTime, _endTime);
                }
            });
            return new { c = 1 };
        }
        public async Task<object> KeytopGetParkingFlowReport(long mallId, DateTime startTime, DateTime endTime)
        {
            return await keytopService.Value.GetParkingFlowReport(mallId, startTime, endTime);
        }

        public async Task<object> KeytopGetReservableInfo(long mallId)
        {
            return await keytopService.Value.GetReservableInfo(mallId, DateTime.Now);
        }

        public async Task<object> GooagooShopSaleDataQuery(long mallId, DateTime fromDate, DateTime toDate, long devId)
        {
            return await gooagooService.Value.ShopSaleDataQuery(mallId, null, fromDate, toDate, devId);
        }

        public async Task<object> GooagooSendShopSaleDataToBI(long mallId, DateTime fromDate, DateTime toDate)
        {
            await gooagooService.Value.SendShopSaleDataToBI(mallId, fromDate, toDate);
            return new { c = 1 };
        }

        /// <summary>
        /// 获取腾讯地图多商场客流
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="date"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IHttpActionResult> TencentMapGetMallRankIntoTrips(long mallId, DateTime? date)
        {
            var res = await tencentMapService.Value.GetMallRankIntoTrips(mallId, date);
            return ResponseMessage(GetResultJson(res));
        }
        /// <summary>
        /// 获取腾讯地图多商场客流
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="date"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IHttpActionResult> TencentMapSendMallRankIntoTripsToBI(long mallId, DateTime? date)
        {
            var res = await tencentMapService.Value.SendMallRankIntoTripsToBI(mallId, date);
            return ResponseMessage(GetResultJson(res));
        }

        #endregion

        #region 大屏用接口

        #region 车场
        /// <summary>
        /// 获取车场每小时车流
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="date"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IHttpActionResult> GetParkingTraffic(long mallId, DateTime? date)
        {
            if (!date.HasValue)
            {
                date = DateTime.Now.Date;
            }
            var data = await DYCBigScreenService.Value.GetParkingTrafficData(mallId, date.Value);
            for (int hour = 8; hour <= 23; hour++)
            {
                if (!data.Exists(o => o.ItemID == hour))
                {
                    data.Add(new Entity.TrdData.DYCBigScreenTempData()
                    {
                        MallID = mallId,
                        ItemID = hour,
                        Data = 0,
                    });
                }
            }
            var res = data.Where(o => o.ItemID > 7).OrderBy(o => o.ItemID).Select(o => new { mallId = o.MallID, time = o.ItemID + "点", traffic = (int)(o.Data + o.Data2), inTraffic = (int)o.Data, outTraffic = (int)o.Data2 });
            return ResponseMessage(GetResultJson(res));
        }

        /// <summary>
        /// 获取车场车流总计
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="date"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IHttpActionResult> GetParkingTrafficTotal(long mallId, DateTime? date)
        {
            if (!date.HasValue)
            {
                date = DateTime.Now.Date;
            }
            var data = await DYCBigScreenService.Value.GetParkingTrafficData(mallId, date.Value);
            var res = new[] { new { mallId, traffic = (int)data.Sum(o => o.Data + o.Data2), inTraffic = (int)data.Sum(o => o.Data), outTraffic = (int)data.Sum(o => o.Data2) } };
            return ResponseMessage(GetResultJson(res));
        }
        #endregion

        /// <summary>
        /// 获取新增会员
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="date"></param>
        /// <param name="offset"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IHttpActionResult> GetNewMemberTotal(long mallId, DateTime? date, int offset = 0)
        {
            if (!date.HasValue)
            {
                date = DateTime.Now.Date;
            }
            var data = await DYCBigScreenService.Value.GetNewMember(mallId, date.Value, offset);
            return ResponseMessage(GetResultJson(data));
        }

        #region 客流
        /// <summary>
        /// 获取客流统计
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="areaCode"></param>
        /// <param name="date"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IHttpActionResult> GetMallStayTripTotal(long mallId, string areaCode, DateTime? date)
        {
            if (!date.HasValue)
            {
                date = DateTime.Now.Date;
            }
            var data = await DYCBigScreenService.Value.GetMallStayTripTotal(mallId, areaCode, date.Value);
            var res = new[] { new { mallId, trip = data } };
            return ResponseMessage(GetResultJson(res));
        }
        /// <summary>
        /// 获取客流列表
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="areaCode"></param>
        /// <param name="date"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IHttpActionResult> GetMallStayTripList(long mallId, string areaCode, DateTime? date)
        {
            if (!date.HasValue)
            {
                date = DateTime.Now.Date;
            }
            var data = await DYCBigScreenService.Value.GetMallStayTripList(mallId, areaCode, date.Value);
            for (int hour = 8; hour <= 23; hour++)
            {
                if (!data.Exists(o => o.date.Hour == hour))
                {
                    data.Add(new ReconovaService.ReportCustomerResponseDataItem()
                    {
                        hour = date.Value.AddHours(hour).ToString("yyyy-MM-dd HH:mm"),
                        intoTrips = 0,
                    });
                }
            }
            var res = data.OrderBy(o => o.hour).Select(o => new { mallId, trip = o.intoTrips, time = o.date.Hour.ToString() + "点" });
            return ResponseMessage(GetResultJson(res));
        }
        /// <summary>
        /// 获取楼层实时滞留
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="areaCode"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IHttpActionResult> GetFloorMallStayTrip(long mallId, string areaCode)
        {
            var data = await DYCBigScreenService.Value.GetFloorMallStayTripList(mallId, areaCode);
            //var res = new[] { new { mallId, trip = data } };
            return ResponseMessage(GetResultJson(data));
        }

        /// <summary>
        /// 获取店铺客流 - Top - 每小时
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="date"></param>
        /// <param name="num"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IHttpActionResult> GetShopIntoTripsList(long mallId, DateTime? date, int num = 10)
        {
            if (num < 1)
            {
                num = 10;
            }
            if (!date.HasValue)
            {
                date = DateTime.Now.Date;
            }
            var data = await DYCBigScreenService.Value.GetShopIntoTripsList(mallId, date.Value, num);
            //var res = new[] { new { mallId, trip = data } };
            return ResponseMessage(GetResultJson(data));
        }

        /// <summary>
        /// 获取店铺客流 - Top总计
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="date"></param>
        /// <param name="num"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IHttpActionResult> GetShopIntoTripsTotal(long mallId, DateTime? date, int num = 10)
        {
            if (num < 1)
            {
                num = 10;
            }
            if (!date.HasValue)
            {
                date = DateTime.Now.Date;
            }
            var data = await DYCBigScreenService.Value.GetShopIntoTripsTotal(mallId, date.Value, num);
            //var res = new[] { new { mallId, trip = data } };
            return ResponseMessage(GetResultJson(data));
        }

        /// <summary>
        /// 获取腾讯地图多商场客流
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="malls"></param>
        /// <param name="date"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IHttpActionResult> GetMallRankIntoTrips(long mallId, string malls, DateTime? date)
        {
            var res = await GetQQMapMallRankIntoTrips(mallId, malls, date);
            return ResponseMessage(GetResultJson(res));
        }

        /// <summary>
        /// 获取腾讯地图商场客流排名，默认数据为昨日
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="malls"></param>
        /// <param name="date"></param>
        /// <returns></returns>
        private async Task<List<object>> GetQQMapMallRankIntoTrips(long mallId, string malls = null, DateTime? date = null)
        {
            var res = new List<object>();
            if (!date.HasValue)
            {
                date = DateTime.Now.Date.AddDays(-1);
            }
            if (string.IsNullOrWhiteSpace(malls))
            {
                //通过扩展配置获取
                var configRes = await MallExtentionConfigService.GetMallExtentionConfigValue<string>(new Service.ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
                {
                    MallID = mallId,
                    ConfigKey = MalExMallConfig_BigScreen_QQMapMallRankMallId,
                });
                if (configRes.Item1)
                {
                    malls = configRes.Item2;
                }
            }
            if (!string.IsNullOrWhiteSpace(malls))
            {
                var mall_ids = malls.Split(',');
                var resDic = mall_ids.ToDictionary<string, string, object>(o => o, o => { return null; });
                //从接口获取
                var trdRes = await MallCardHelper.MallCardOutSideHelper.AnyAsync(new MVip.Contract.Param.AnyParam()
                {
                    MallID = mallId,
                    Method = TrdAnyMethod_TencentGetMallRankDataByType,
                    Args = new List<string> {
                        date.Value.ToString("yyyy-MM-dd"),
                    }
                });
                if (trdRes.Code == 1)
                {
                    var trdResJson = JsonConvert.DeserializeObject<JToken>(trdRes.Data.Response);
                    var trdResData = trdResJson["data"];
                    foreach (var json in trdResData)
                    {
                        var mall_id = json.Value<string>("mall_id");
                        if (resDic.ContainsKey(mall_id))
                        {
                            resDic[mall_id] = new
                            {
                                mallid = mallId,
                                mall_id,
                                name = json.Value<string>("name"),
                                value = json.Value<int>("value"),
                                rank = json.Value<int>("rank"),
                            };
                        }
                        //res.Add(new
                        //{
                        //    mall_id = json.Value<string>("mall_id"),
                        //    name = json.Value<string>("name"),
                        //    value = json.Value<int>("value"),
                        //    rank = json.Value<int>("rank"),
                        //});
                    }
                    res = resDic.Values.ToList();
                }
            }
            return res;
        }

        #endregion

        #region 销售

        /// <summary>
        /// 获取销售总计
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="date"></param>
        /// <param name="format"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IHttpActionResult> GetShopSaleTotal(long mallId, DateTime? date, double format = 1)
        {
            if (!date.HasValue)
            {
                date = DateTime.Now.Date;
            }
            if (format < 1)
            {
                format = 1;
            }
            var data = await DYCBigScreenService.Value.GetShopSaleTotal(mallId, date.Value, format);
            return ResponseMessage(GetResultJson(data));
        }

        /// <summary>
        /// 获取销售总计 - 每小时
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="date"></param>
        /// <param name="format"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IHttpActionResult> GetShopSaleTotalHour(long mallId, DateTime? date, double format = 1)
        {
            if (!date.HasValue)
            {
                date = DateTime.Now.Date;
            }
            if (format < 1)
            {
                format = 1;
            }
            var data = await DYCBigScreenService.Value.GetShopSaleTotalHour(mallId, date.Value, format);
            return ResponseMessage(GetResultJson(data));
        }
        /// <summary>
        /// 获取店铺销售 - Top
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="date"></param>
        /// <param name="num"></param>
        /// <param name="format"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IHttpActionResult> GetShopSaleTop(long mallId, DateTime? date, int num = 10, double format = 1)
        {
            if (!date.HasValue)
            {
                date = DateTime.Now.Date;
            }
            if (format < 1)
            {
                format = 1;
            }
            if (num < 1)
            {
                num = 10;
            }
            var data = await DYCBigScreenService.Value.GetShopSaleTop(mallId, date.Value, num, format);
            return ResponseMessage(GetResultJson(data));
        }
        /// <summary>
        /// 获取楼层销售
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="date"></param>
        /// <param name="format"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IHttpActionResult> GetFloorSale(long mallId, DateTime? date, double format = 1)
        {
            if (!date.HasValue)
            {
                date = DateTime.Now.Date;
            }
            var data = await DYCBigScreenService.Value.GetFloorSale(mallId, date.Value, format);
            return ResponseMessage(GetResultJson(data));
        }
        /// <summary>
        /// 获取业态销售
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="date"></param>
        /// <param name="format"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IHttpActionResult> GetCommercialTypeSale(long mallId, DateTime? date, double format = 1)
        {
            if (!date.HasValue)
            {
                date = DateTime.Now.Date;
            }
            var data = await DYCBigScreenService.Value.GetCommercialTypeSale(mallId, date.Value, format);
            return ResponseMessage(GetResultJson(data));
        }
        #endregion

        /// <summary>
        /// 获取消费会员统计
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="date"></param>
        /// <param name="num"></param>
        /// <param name="format"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IHttpActionResult> GetConsumerTotal(long mallId, DateTime? date, int num = 10, double format = 1)
        {
            if (!date.HasValue)
            {
                date = DateTime.Now.Date;
            }
            if (format < 1)
            {
                format = 1;
            }
            if (num < 1)
            {
                num = 10;
            }
            var data = await DYCBigScreenService.Value.GetConsumerTotal(mallId, date.Value, format);
            return ResponseMessage(GetResultJson(data));
        }

        /// <summary>
        /// 获取消费会员数
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="date"></param>
        /// <param name="offset"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IHttpActionResult> GetConsumerCount(long mallId, DateTime? date, int offset = 0)
        {
            if (!date.HasValue)
            {
                date = DateTime.Now.Date;
            }
            var data = await DYCBigScreenService.Value.GetConsumerCount(mallId, date.Value, offset);
            return ResponseMessage(GetResultJson(data));
        }

        /// <summary>
        /// BI双接口组合 - 仅单数值加减乘除
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="apiKeys"></param>
        /// <param name="type"></param>
        /// <param name="startDate"></param>
        /// <param name="endDate"></param>
        /// <param name="num"></param>
        /// <param name="rate"></param>
        /// <param name="range"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IHttpActionResult> GetBIDualCombo(long mallId, string apiKeys, string type, DateTime? startDate, DateTime? endDate, int? num, decimal? rate, string range)
        {
            var responses = new decimal[2];
            object res;
            var APIKeys = apiKeys.Split(',');
            var tasks = new List<Task<List<JToken>>>();
            if (!startDate.HasValue)
            {
                startDate = DateTime.Now.Date.AddDays(-1);
            }
            if (!endDate.HasValue)
            {
                endDate = DateTime.Now.Date;
            }
            if (!num.HasValue)
            {
                num = 0;
            }
            if (!rate.HasValue)
            {
                rate = 1;
            }
            switch (range)
            {
                case "day":
                    startDate = DateTime.Now.Date.AddDays(-1);
                    break;
                case "month":
                    startDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
                    endDate = startDate.Value.AddMonths(1).AddDays(-1);
                    break;
                case "prevmonth":
                    startDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1).AddMonths(-1);
                    endDate = startDate.Value.AddMonths(1).AddDays(-1);
                    break;
                case "year":
                    startDate = new DateTime(DateTime.Now.Year, 1, 1);
                    break;
            }
            foreach (var apiKey in APIKeys)
            {
                var biResponse = Service.BIService.BIAPI_New<JToken>(mallId, apiKey, startDate.Value, endDate.Value);
                tasks.Add(biResponse);
            }
            await Task.WhenAll(tasks);
            if (tasks[0].Result.Count > 0)
            {
                responses[0] = (tasks[0].Result.First().Children().First().First.Value<decimal>());
            }
            if (tasks[1].Result.Count > 0)
            {
                responses[1] = (tasks[1].Result.First().Children().First().First.Value<decimal>());
            }
            decimal _res;
            switch (type)
            {
                case "add":
                    _res = responses[0] + responses[1];
                    break;
                case "subtract":
                    _res = responses[0] - responses[1];
                    break;
                case "multiply":
                    _res = responses[0] * responses[1];
                    break;
                case "rate":
                case "divisor":
                case "percentage":
                    if (responses[1] == 0)
                    {
                        _res = 0;
                    }
                    else
                    {
                        _res = responses[0] / responses[1];
                    }
                    break;
                //case "rate":
                //    if (responses[0] == 0)
                //    {
                //        _res = 0;
                //    }
                //    else
                //    {
                //        _res = responses[0] / responses[1];
                //    }
                //    break;
                //case "percentage":
                //    if (responses[0] == 0)
                //    {
                //        _res = 0.ToString($"p{num}");
                //    }
                //    else
                //    {
                //        _res = (responses[0] / responses[1]).ToString($"p{num}");
                //    }
                //    break;
                default:
                    _res = 0;
                    break;
            }
            _res = _res * rate.Value;
            if (type == "percentage")
            {
                res = _res.ToString($"p{num.Value}");
            }
            else
            {
                if (num.Value == 0)
                {
                    res = (long)Math.Round(_res, MidpointRounding.AwayFromZero);
                }
                else
                {
                    res = Math.Round(_res, num.Value, MidpointRounding.AwayFromZero);
                }
            }
            return ResponseMessage(GetResultJson(new[] { new { mallid = mallId, value = res } }));
        }

        #region 大悦城报表-C端

        class BIAPIShopInfo
        {
            public long GetShopID()
            {
                long shopId = 0;
                long.TryParse(_shop_id_dim, out shopId);
                return shopId;
            }
            /// <summary>
            /// 店铺自定义编号
            /// </summary>
            public string _shop_code_dim { get; set; }
            /// <summary>
            /// 店铺名称
            /// </summary>
            public string _shop_name_dim { get; set; }
            /// <summary>
            /// 备注
            /// </summary>
            public string _remark_dim { get; set; }
            /// <summary>
            /// 店铺ID
            /// </summary>
            public string _shop_id_dim { get; set; }
            /// <summary>
            /// 一级业态
            /// </summary>
            public string _commercial_type_dim { get; set; }
            /// <summary>
            /// 所属楼栋(to B)
            /// </summary>
            public string _building_number_to_b_dim { get; set; }
            /// <summary>
            /// 合同状态
            /// </summary>
            public string _contract_status_dim { get; set; }
            /// <summary>
            /// 铺位性质
            /// </summary>
            public string _property_dim { get; set; }
            public double Amount { get; set; }
            public double Count { get; set; }
            public double Trip { get; set; }
        }

        /// <summary>
        /// 大悦城昨日报表
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="date"></param>
        /// <param name="areaCode"></param>
        /// <returns></returns>
        public async Task<object> DYCYesterdayConsume(long mallId, string areaCode, DateTime? date = null)
        {
            if (!date.HasValue)
            {
                date = DateTime.Now.AddDays(-1).Date;
            }
            //date = date.Value.Date;
            int format = 1;

            var res = await RedisServiceClient.CacheInstance.TryGetByJsonAsync($"Custom_{mallId}_DYCYesterdayConsume_{date.Value.ToString("yyyyMMdd")}", async () =>
            {
                //获取BI的店铺区域业态分组信息
                var biapiShopInfos = await BIService.BIAPI_New<BIAPIShopInfo>(mallId, "ShopInfo", date.Value, date.Value);
                ////过滤铺位性质
                //biapiShopInfos = biapiShopInfos.Where(o => o._property_dim == "店铺").ToList();
                var shopInfoDicByShopCode = new Dictionary<string, BIAPIShopInfo>();
                var shopInfoDicByShopName = new Dictionary<string, BIAPIShopInfo>();
                var areaA = new List<BIAPIShopInfo>();
                var areaD = new List<BIAPIShopInfo>();
                var areaOther = new List<BIAPIShopInfo>();
                foreach (var item in biapiShopInfos)
                {

                    if (!shopInfoDicByShopCode.ContainsKey(item._shop_code_dim))
                    {
                        shopInfoDicByShopCode.Add(item._shop_code_dim, item);
                    }
                    if (!shopInfoDicByShopName.ContainsKey(item._shop_name_dim))
                    {
                        shopInfoDicByShopName.Add(item._shop_name_dim, item);
                    }
                    if (item._contract_status_dim == "营业")
                    {
                        switch (item._building_number_to_b_dim)
                        {
                            case "A区":
                                areaA.Add(item);
                                break;
                            case "D区":
                                areaD.Add(item);
                                break;
                            default:
                                areaOther.Add(item);
                                break;
                        }
                    }
                    else
                    {
                        areaOther.Add(item);
                    }
                }
                //月累计销售
                var saleMonthlyTotal = await DYCBigScreenService.Value.GetShopSaleMonthlyTotal(mallId, date.Value, format);
                //昨日销售
                var saleTotal = await DYCBigScreenService.Value.GetShopSaleTotal(mallId, date.Value, format);
                //月累计客流
                var mallstaytripMonthly = (await reconovaService.Value.GetReportCustomerList(mallId, "", areaCode, date.Value.AddDays(1 - date.Value.Day), date.Value.AddHours(23))).Sum(o => o.intoTrips) / format;

                //昨日客流
                //接口频率限制，延迟处理
                await Task.Delay(1100);
                var mallstaytrip = await DYCBigScreenService.Value.GetMallStayTripTotal(mallId, areaCode, date.Value);
                //A区客流
                //接口频率限制，延迟处理
                await Task.Delay(1100);
                var mallstaytripA = await DYCBigScreenService.Value.GetMallStayTripTotal(mallId, "0001-000H-0005-003G", date.Value);
                //D区客流
                //接口频率限制，延迟处理
                await Task.Delay(1100);
                var mallstaytripD = await DYCBigScreenService.Value.GetMallStayTripTotal(mallId, "0001-000H-0005-003H", date.Value);


                //业态排名 - 不含其他
                var commercialTypeSale = await DYCBigScreenService.Value.GetCommercialTypeSaleList(mallId, date.Value, format, "其他");
                //全部店铺销售数据
                var allShopSale = await DYCBigScreenService.Value.GetShopSaleList(mallId, date.Value);
                var otherShopSales = new List<Entity.TrdData.DYCBigScreenTempData>();
                foreach (var item in allShopSale)
                {
                    if (shopInfoDicByShopCode.ContainsKey(item.ItemCode))
                    {
                        shopInfoDicByShopCode[item.ItemCode].Amount = item.Data;
                        shopInfoDicByShopCode[item.ItemCode].Count = item.Data2;
                    }
                    else
                    {
                        otherShopSales.Add(item);
                    }
                }

                //全部店铺的客流
                var allShopStayTrip = await DYCBigScreenService.Value.GetShopIntoTripsList(mallId, date.Value);
                foreach (var item in allShopStayTrip)
                {
                    if (shopInfoDicByShopName.ContainsKey(item.ItemName))
                    {
                        shopInfoDicByShopName[item.ItemName].Trip = item.Data;
                    }
                }

                //var shopSaleTop10 = allShopSale.OrderByDescending(o => o.Data).Take(10);

                var areaAData = new { amount = areaA.Sum(o => o.Amount), trip = mallstaytripA, count = areaA.Sum(o => o.Count) };
                var areaDData = new { amount = areaD.Sum(o => o.Amount), trip = mallstaytripD, count = areaD.Sum(o => o.Count) };
                var areaOtherData = new { amount = areaOther.Sum(o => o.Amount), count = areaOther.Sum(o => o.Count) };

                var topLS = biapiShopInfos.Where(o => o._commercial_type_dim == "零售").OrderByDescending(o => o.Amount).Take(5).ToList();
                var topCY = biapiShopInfos.Where(o => o._commercial_type_dim == "餐饮").OrderByDescending(o => o.Amount).Take(5).ToList();
                var importantLS = biapiShopInfos.Where(o => o._commercial_type_dim == "零售" && o._remark_dim == "是").OrderByDescending(o => o.Amount).ToList();
                var importantWY = biapiShopInfos.Where(o => o._commercial_type_dim == "文娱" && o._remark_dim == "是").OrderByDescending(o => o.Amount).ToList();
                var importantFW = biapiShopInfos.Where(o => o._commercial_type_dim == "服务" && o._remark_dim == "是").OrderByDescending(o => o.Amount).ToList();
                var importantCY = biapiShopInfos.Where(o => o._commercial_type_dim == "餐饮" && o._remark_dim == "是").OrderByDescending(o => o.Amount).ToList();
                var zeroShop = biapiShopInfos.Where(o => o._contract_status_dim == "营业" && o.Amount == 0).ToList();
                var zeroShopName = string.Join("，", zeroShop.Select(o => o._shop_name_dim));

                return new
                {
                    saleMonthlyTotal,
                    saleTotal,
                    mallstaytripMonthly,
                    mallstaytrip,
                    areaAData,
                    areaDData,
                    areaOtherData,
                    commercialTypeSale,
                    //shopSaleTop10,
                    topLS,
                    topCY,
                    importantLS,
                    importantWY,
                    importantFW,
                    importantCY,
                    zeroShop,
                    zeroShopName,
                    otherShopSales,
                    areaOther,
                };
            }, 10);
            return res;
        }


        public async Task<object> DYCYesterdayConsumeDevelop(long mallId, string areaCode, DateTime? date = null)
        {
            string res;
            var handler = new System.Net.Http.HttpClientHandler();
            using (var http = new System.Net.Http.HttpClient(handler))
            {
                var content = new System.Net.Http.StringContent("", Encoding.UTF8, "application/json");
                var response = await http.PostAsync($"https://m.mallcoo.cn/api/custom/TrdData/DYCYesterdayConsume?mallid=11703&date&areaCode={areaCode}", content);
                //确保HTTP成功状态值
                response.EnsureSuccessStatusCode();
                res = await response.Content.ReadAsStringAsync();
            }

            return JsonConvert.DeserializeObject(res);
        }

        /// <summary>
        /// 大悦城今日报表
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="areaCode"></param>
        /// <returns></returns>
        public async Task<object> DYCTodayConsume(long mallId, string areaCode)
        {
            var res = await RedisServiceClient.CacheInstance.TryGetByJsonAsync($"Custom_{mallId}_DYCTodayConsume_{DateTime.Now.Date.ToString("yyyyMMdd")}", async () =>
            {
                var date = DateTime.Now.Date;
                var mallSaleTotal = await DYCBigScreenService.Value.GetShopSaleTotal(mallId, date);
                var newMemberCount = await DYCBigScreenService.Value.GetNewMember(mallId, date);
                var memberConsumeTotal = await DYCBigScreenService.Value.GetConsumerTotal(mallId, date);
                var memberConsumeCount = await DYCBigScreenService.Value.GetConsumerCount(mallId, date);
                var tripTotal = await DYCBigScreenService.Value.GetMallStayTripTotal(mallId, areaCode, date);
                var parkingTrafficTotal = await DYCBigScreenService.Value.GetParkingTrafficTotal(mallId, date);
                var commercialTypeSale = await DYCBigScreenService.Value.GetCommercialTypeSale(mallId, date);
                var floorSale = await DYCBigScreenService.Value.GetFloorSale(mallId, date);
                var shopSaleTop = await DYCBigScreenService.Value.GetShopSaleTop(mallId, date, 10);
                var shopTripTop = await DYCBigScreenService.Value.GetShopIntoTripsList(mallId, date, 10);
                var floorTrip = await DYCBigScreenService.Value.GetFloorMallStayTripList(mallId, areaCode);
                var trdTrip = await GetQQMapMallRankIntoTrips(mallId);
                var data = new
                {
                    mallSaleTotal,
                    newMemberCount,
                    memberConsumeTotal,
                    memberConsumeCount,
                    tripTotal,
                    parkingTrafficTotal,
                    commercialTypeSale,
                    floorSale,
                    shopSaleTop,
                    shopTripTop,
                    floorTrip,
                    trdTrip
                };
                return data;
            }, 3);
            return ResponseMessage(GetResultJson(res));
        }

        public async Task<object> DYCTodayConsumeDevelop(long mallId, string areaCode)
        {
            string res;
            var handler = new System.Net.Http.HttpClientHandler();
            using (var http = new System.Net.Http.HttpClient(handler))
            {
                var content = new System.Net.Http.StringContent("", Encoding.UTF8, "application/json");
                var response = await http.PostAsync($"https://m-p.mallcoo.cn/api/custom/TrdData/DYCTodayConsume?mallid=11703&areaCode={areaCode}", content);
                //确保HTTP成功状态值
                response.EnsureSuccessStatusCode();
                res = await response.Content.ReadAsStringAsync();
            }

            return JsonConvert.DeserializeObject(res);
        }

        #endregion

        /// <summary>
        /// 返回Json数据
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        private HttpResponseMessage GetResultJson(object obj)
        {
            var resJson = JsonConvert.SerializeObject(obj);
            return new HttpResponseMessage(System.Net.HttpStatusCode.OK) { Content = new StringContent(resJson, System.Text.Encoding.UTF8, "application/json") };
        }
        #endregion

        #region 荟聚集团
        /// <summary>
        /// 荟聚集团-销售数据进BI
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<object> IKEASendShopSaleToBIAsync(long mallId = 0)
        {
            //构建并同步数据
            return await IKEAReportService.Value.SendShopSaleToBIAsync(mallId);
        }
        #endregion

        #region 鼎游

        /// <summary>
        /// 票务数据-总门票 3.1
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="date"></param>
        /// <param name="providerid"></param>
        /// <param name="isMergeHours"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IHttpActionResult> EctripGetSaleInfoByHours(long mallId, DateTime? date = null, string providerid = "", bool isMergeHours = false)
        {
            if (!date.HasValue)
            {
                date = DateTime.Now;
            }
            if (string.IsNullOrEmpty(providerid))
            {
                providerid = "";
            }
            var res = await EctripService.Value.GetSaleInfoByHours(mallId, new Service.TrdData.EctripService.GetSaleInfoByHoursRequest()
            {
                date = date.DateTimeToString(),
                time = "",
                providerid = providerid,
            }, isMergeHours);
            res.ForEach(x => x.mall_id = mallId);
            return ResponseMessage(GetResultJson(res));
        }
        /// <summary>
        /// 票务数据-售票数据多天 3.1 - 默认不含当日
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="date"></param>
        /// <param name="providerid"></param>
        /// <param name="day"></param>
        /// <param name="isMergeHours"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IHttpActionResult> EctripGetSaleInfoByHoursManyDay(long mallId, DateTime? date = null, string providerid = "", int day = 10, bool isMergeHours = false)
        {
            if (!date.HasValue)
            {
                date = DateTime.Now.AddDays(-1);
            }
            var res = await EctripService.Value.GetSaleInfoByHoursManyDay(mallId, date.Value, providerid, day, isMergeHours);
            res.ForEach(x => x.mall_id = mallId);
            return ResponseMessage(GetResultJson(res));
        }
        /// <summary>
        /// 票务数据-预售门票 3.2
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="date"></param>
        /// <param name="providerid"></param>
        /// <param name="isMergeHours"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IHttpActionResult> EctripGetFutureInfo(long mallId, DateTime? date = null, string providerid = "", bool isMergeHours = false)
        {
            if (!date.HasValue)
            {
                date = DateTime.Now.AddDays(1);
            }
            var res = await EctripService.Value.GetFutureInfo(mallId, new Service.TrdData.EctripService.GetFutureInfoRequest()
            {
                date = date.DateTimeToString(),
                providerid = providerid,
                //enddate = date.DateTimeToString(),
            }, isMergeHours);
            res.ForEach(x => x.mall_id = mallId);
            return ResponseMessage(GetResultJson(res));
        }

        /// <summary>
        /// 票务数据-核验门票 3.5
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="date"></param>
        /// <param name="providerid"></param>
        /// <param name="isMergeHours"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IHttpActionResult> EctripGetSaleInfoByCheck(long mallId, DateTime? date = null, string providerid = "", bool isMergeHours = false)
        {
            if (!date.HasValue)
            {
                date = DateTime.Now;
            }
            var res = await EctripService.Value.GetSaleInfoByCheck(mallId, new Service.TrdData.EctripService.GetSaleInfoByCheckRequest()
            {
                date = date.DateTimeToString(),
                providerid = providerid,
                //enddate = date.DateTimeToString(),
            }, isMergeHours);
            res.ForEach(x => x.mall_id = mallId);
            return ResponseMessage(GetResultJson(res));
        }

        /// <summary>
        /// 客流数据-入园人数 3.5
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="date"></param>
        /// <param name="providerid"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IHttpActionResult> EctripGetSaleInfoByCheckMerge(long mallId, DateTime? date = null, string providerid = "")
        {
            if (!date.HasValue)
            {
                date = DateTime.Now;
            }
            var res = await EctripService.Value.GetSaleInfoByCheck(mallId, new Service.TrdData.EctripService.GetSaleInfoByCheckRequest()
            {
                date = date.DateTimeToString(),
                providerid = providerid,
                //enddate = date.DateTimeToString(),
            }, true);
            res.ForEach(x => x.mall_id = mallId);
            return ResponseMessage(GetResultJson(res));
        }

        /// <summary>
        /// 客流数据-入园人数 3.5 - 默认不含当日
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="date"></param>
        /// <param name="providerid"></param>
        /// <param name="day"></param>
        /// <param name="isMergeHours"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IHttpActionResult> EctripGetSaleInfoByCheckMergeManyDay(long mallId, DateTime? date = null, string providerid = "", int day = 10, bool isMergeHours = false)
        {
            if (!date.HasValue)
            {
                date = DateTime.Now.AddDays(-1);
            }
            var res = await EctripService.Value.GetSaleInfoByCheckManyDay<Service.TrdData.EctripService.GetSaleInfoByCheckResponse>(mallId, new Service.TrdData.EctripService.GetSaleInfoByCheckRequest()
            {
                date = date.DateTimeToString(),
                providerid = providerid,
                //enddate = date.DateTimeToString(),
            }, day, isMergeHours);
            res.ForEach(x => x.mall_id = mallId);
            return ResponseMessage(GetResultJson(res));
        }

        /// <summary>
        /// 客流数据-出园人数 3.15
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="date"></param>
        /// <param name="providerid"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IHttpActionResult> EctripGetOutInfoByCheckGateMerge(long mallId, DateTime? date = null, string providerid = "")
        {
            if (!date.HasValue)
            {
                date = DateTime.Now;
            }
            var res = await EctripService.Value.GetOutInfoByCheckGate(mallId, new Service.TrdData.EctripService.GetOutInfoByCheckGateRequest()
            {
                date = date.DateTimeToString(),
                providerid = providerid,
                //enddate = date.DateTimeToString(),
            }, true);
            res.ForEach(x => x.mall_id = mallId);
            return ResponseMessage(GetResultJson(res));
        }

        /// <summary>
        /// 客流数据-场内人数 3.5减3.15
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="date"></param>
        /// <param name="providerid"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IHttpActionResult> EctripGetStayInfo(long mallId, DateTime? date = null, string providerid = "")
        {
            if (!date.HasValue)
            {
                date = DateTime.Now;
            }
            var inRes = await EctripService.Value.GetSaleInfoByCheck(mallId, new Service.TrdData.EctripService.GetSaleInfoByCheckRequest()
            {
                date = date.DateTimeToString(),
                providerid = providerid,
                //enddate = date.DateTimeToString(),
            }, true);
            var outRes = await EctripService.Value.GetOutInfoByCheckGate(mallId, new Service.TrdData.EctripService.GetOutInfoByCheckGateRequest()
            {
                date = date.DateTimeToString(),
                providerid = providerid,
                //enddate = date.DateTimeToString(),
            }, true);

            decimal numb = 0;
            if (inRes.Count > 0)
            {
                numb = inRes.FirstOrDefault()?.numb ?? 0;
                if (outRes.Count > 0)
                {
                    numb = numb - outRes.FirstOrDefault()?.numb ?? 0;
                }
            }

            return ResponseMessage(GetResultJson(new[] { new { mall_id = mallId, numb = numb } }));
        }

        /// <summary>
        /// 客流数据-游客来源分布-昨日
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="date"></param>
        /// <param name="providerid"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IHttpActionResult> EctripQueryKydfenbu(long mallId, DateTime? date = null, string providerid = "", string status = null)
        {
            if (!date.HasValue)
            {
                date = DateTime.Now.AddDays(-1);
            }
            if (string.IsNullOrEmpty(status))
            {
                status = "";
            }
            var res = await EctripService.Value.QueryKydfenbu(mallId, new Service.TrdData.EctripService.QueryKydfenbuRequest()
            {
                date = date.DateTimeToString(),
                //enddate = date.DateTimeToString(),
                providerid = providerid,
                status = status,
                //enddate = date.DateTimeToString(),
            });
            res.ForEach(x => x.mall_id = mallId);
            return ResponseMessage(GetResultJson(res));
        }

        /// <summary>
        /// 客流数据-游客性别分布-昨日
        /// 2022-09-14 调整为默认昨日数据
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="date"></param>
        /// <param name="providerid"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IHttpActionResult> EctripQueryMyzjSet(long mallId, DateTime? date = null, string providerid = null, string status = null)
        {
            if (!date.HasValue)
            {
                date = DateTime.Now.AddDays(-1);
            }
            if (string.IsNullOrEmpty(status))
            {
                status = "";
            }
            var res = await EctripService.Value.QueryMyzjSet(mallId, new Service.TrdData.EctripService.QueryMyzjSetRequest()
            {
                date = date.DateTimeToString(),
                //enddate = date.Value.AddDays(30).DateTimeToString(),
                providerid = providerid,
                status = status,
                //enddate = date.DateTimeToString(),
            });
            res.ForEach(x => x.mall_id = mallId);
            return ResponseMessage(GetResultJson(res));
        }

        /// <summary>
        /// 客流数据-游客年龄分布-昨日
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="date"></param>
        /// <param name="providerid"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IHttpActionResult> EctripQueryMyzjAge(long mallId, DateTime? date = null, string providerid = null, string status = null)
        {
            if (!date.HasValue)
            {
                date = DateTime.Now.AddDays(-1);
            }
            if (string.IsNullOrEmpty(status))
            {
                status = "";
            }
            var res = await EctripService.Value.QueryMyzjAge(mallId, new Service.TrdData.EctripService.QueryMyzjAgeRequest()
            {
                date = date.DateTimeToString(),
                //enddate = date.Value.AddDays(7).DateTimeToString(),
                providerid = providerid,
                status = status,
                //enddate = date.DateTimeToString(),
            });
            res.ForEach(x => x.mall_id = mallId);
            return ResponseMessage(GetResultJson(res));
        }

        /// <summary>
        /// 客单价 
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="date"></param>
        /// <param name="providerid"></param>
        /// <param name="day"></param>
        /// <param name="decimals"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IHttpActionResult> EctripBIConsumePriceManyDay(long mallId, DateTime? date = null, string providerid = "", int day = 10, int? decimals = 0)
        {
            //获取鼎游客流
            if (!date.HasValue)
            {
                date = DateTime.Now.AddDays(-1);
            }
            var res = await EctripService.Value.GetSaleInfoByCheckManyDay<Service.TrdData.EctripService.GetConsumeInfoAndSaleInfoByCheckResponse>(mallId, new Service.TrdData.EctripService.GetSaleInfoByCheckRequest()
            {
                date = date.DateTimeToString(),
                providerid = providerid,
                //enddate = date.DateTimeToString(),
            }, day, true);
            res.ForEach(x => x.mall_id = mallId);
            //获取BI销售
            var biRes = await BIService.BIAPI_New<JToken>(mallId, "ShopSales", date.Value.AddDays(1 - day), date.Value);
            foreach (var item in biRes)
            {
                if (item != null)
                {
                    var day_dim = item.Value<string>("time_dim");
                    var amount = item.Value<decimal>("payment_amount_sum_1001");
                    var tagItem = res.FirstOrDefault(o => o.date == day_dim);
                    if (tagItem != null)
                    {
                        tagItem.amount = amount;
                        if (tagItem.numb != 0)
                        {
                            tagItem.price = Math.Round(tagItem.amount / tagItem.numb, decimals.Value, MidpointRounding.AwayFromZero);
                        }
                    }
                }
            }
            return ResponseMessage(GetResultJson(res));
        }
        /// <summary>
        /// 系统运行门票销售收入 3.12
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="date"></param>
        /// <param name="providerid"></param>
        /// <param name="isMerge"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IHttpActionResult> EctripGetSaleInfo12(long mallId, DateTime? date = null, string providerid = null, bool isMerge = false)
        {
            if (!date.HasValue)
            {
                date = DateTime.Now.AddDays(-1);
            }
            var res = await EctripService.Value.GetSaleInfo12(mallId, new Service.TrdData.EctripService.GetSaleInfo12Request()
            {
                date = date.DateTimeToString(),
                //enddate = date.Value.AddDays(30).DateTimeToString(),
                providerid = providerid,
                //enddate = date.DateTimeToString(),
            });
            if (isMerge)
            {
                var mergeRes = new List<EctripService.GetSaleInfo12Response>();
                mergeRes.Add(new Service.TrdData.EctripService.GetSaleInfo12Response()
                {
                    amount = res.Sum(x => x.amount),
                    number = res.Sum(x => x.number),
                });
                res = mergeRes;
            }
            res.ForEach(x => x.mall_id = mallId);
            return ResponseMessage(GetResultJson(res));
        }


        #endregion

        #region 修订接口
        /// <summary>
        /// 更新大悦城大屏数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IHttpActionResult> UpdateDYCBigScreenTempData(Newtonsoft.Json.Linq.JToken request)
        {
            if (request != null)
            {
                await DYCBigScreenService.Value.UpdateDBData(request.ToObject<Entity.TrdData.DYCBigScreenTempData>());
                return ResponseMessage(GetResultJson(new ResponseModel() { Code = 1 }));
            }
            return ResponseMessage(GetResultJson(new ResponseModel()));
        }

        /// <summary>
        /// 更新大悦城大屏数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IHttpActionResult> UpdateDYCBigScreenTempDatas(Newtonsoft.Json.Linq.JToken request)
        {
            if (request != null)
            {
                var datas = request.ToObject<List<Entity.TrdData.DYCBigScreenTempData>>();
                foreach (var item in datas)
                {
                    await DYCBigScreenService.Value.UpdateDBData(item);
                }
                return ResponseMessage(GetResultJson(new ResponseModel() { Code = 1 }));
            }
            return ResponseMessage(GetResultJson(new ResponseModel()));
        }
        #endregion
    }
}