using Mc.Custom.ClientApp.Repository.TrdData;
using Mc.Custom.ClientApp.Service.ContractModel.MQ;
using Mc.Custom.Entity.TrdData;
using Mc.Custom.Enum.TrdData;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Mc.Custom.ClientApp.Service.TrdData.ReconovaService;

namespace Mc.Custom.ClientApp.Service.TrdData
{
    /// <summary>
    /// 大悦城定制大屏
    /// </summary>
    public class DYCBigScreenService
    {
        const string RedisKey_MallAreaTrees = "_BigScreen_MallAreaTrees";
        const string ExConfig_ExcludeShopCode = "BigScreen_ExcludeShopCode";
        #region 数据仓储
        private DYCBigScreenTempDataRepo repo => RepositoryContainer.Resolve<DYCBigScreenTempDataRepo>();
        #endregion
        #region Service
        Lazy<KeytopService> KeytopService = new Lazy<KeytopService>();
        Lazy<ReconovaService> ReconovaService = new Lazy<ReconovaService>();
        #endregion

        #region 车场
        /// <summary>
        /// 更新车场数据
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="time"></param>
        /// <param name="inTraffic"></param>
        /// <param name="outTraffic"></param>
        /// <returns></returns>
        public async Task UpdateParkingData(long mallId, DateTime time, int inTraffic, int outTraffic)
        {
            DateTime hourTime = time.Date.AddHours(time.Hour);
            var parkingTraffic = new DYCBigScreenTempData()
            {
                MallID = mallId,
                Time = hourTime,
                UpdateTime = DateTime.Now,
                Data = inTraffic,
                Data2 = outTraffic,
                Type = DYCBigScreenTempDataTypeEnum.CarStream,
                TypeName = "车流",
                ItemID = time.Hour,
                //ItemName = "",
            };
            await repo.Save(parkingTraffic);
        }

        /// <summary>
        /// 获取车场车流数据
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="date"></param>
        /// <returns></returns>
        public async Task<List<DYCBigScreenTempData>> GetParkingTrafficData(long mallId, DateTime date)
        {
            return await repo.GetDayDatas(mallId, date, DYCBigScreenTempDataTypeEnum.CarStream);
        }

        public async Task<object> GetParkingTrafficTotal(long mallId, DateTime date)
        {
            var data = await repo.GetDayDatas(mallId, date, DYCBigScreenTempDataTypeEnum.CarStream);
            var res = new[] { new { mallId, traffic = (int)data.Sum(o => o.Data + o.Data2), inTraffic = (int)data.Sum(o => o.Data), outTraffic = (int)data.Sum(o => o.Data2) } };
            return res;
        }

        #endregion

        #region 客流


        //public async Task GetMallStayTrip(long mallId, string areaCode, DateTime startTime, DateTime endTime)
        //{
        //    var reconovaService = ReconovaService.Value;
        //    var accessToken = await reconovaService.GetAccessToken(mallId);
        //    var areaDic = await reconovaService.GetMallAreaTreeDicUseRedis(mallId, accessToken, areaCode);
        //    var floorAreaCodeSet = new HashSet<string>();
        //    var shopAreaCodeSet = new HashSet<string>();
        //    string mallAreaCode = string.Empty;
        //    foreach (var item in areaDic)
        //    {
        //        switch (item.Value.areaType)
        //        {
        //            case 300:
        //                mallAreaCode = item.Value.areaCode;
        //                break;
        //            case 400:
        //                floorAreaCodeSet.Add(item.Value.areaCode);
        //                break;
        //            case 500:
        //                shopAreaCodeSet.Add(item.Value.areaCode);
        //                break;
        //            default: break;
        //        }
        //    }

        //}

        /// <summary>
        /// 获取总人次
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="areaCode"></param>
        /// <param name="date"></param>
        /// <returns></returns>
        public async Task<int> GetMallStayTripTotal(long mallId, string areaCode, DateTime date)
        {
            var customers = await ReconovaService.Value.GetReportCustomerList(mallId, "", areaCode, date.Date.AddHours(8), date.Date.AddHours(23));
            return customers.Sum(o => o.intoTrips);
        }

        /// <summary>
        /// 获取每小时人次
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="areaCode"></param>
        /// <param name="date"></param>
        /// <returns></returns>
        public async Task<List<ReportCustomerResponseDataItem>> GetMallStayTripList(long mallId, string areaCode, DateTime date)
        {
            var customers = await ReconovaService.Value.GetReportCustomerList(mallId, "", areaCode, date.Date.AddHours(8), date.Date.AddHours(23));
            return customers;
        }

        /// <summary>
        /// 查询楼层实时滞留量
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="areaCode"></param>
        /// <returns></returns>
        public async Task<object> GetFloorMallStayTripList(long mallId, string areaCode)
        {
            var floorAreaCodeSet = new HashSet<string>();
            var reconovaService = ReconovaService.Value;
            var accessToken = await reconovaService.GetAccessToken(mallId);
            var areaDic = await reconovaService.GetMallAreaTreeDicUseRedis(mallId, accessToken, areaCode);
            foreach (var item in areaDic)
            {
                if (item.Value.areaType == 400)
                {
                    switch (item.Value.name)
                    {
                        case "B1层":
                            item.Value.name = "B1";
                            break;
                        case "B2层":
                            item.Value.name = "B2";
                            break;
                        case "B3层":
                            continue;
                        case "L00层":
                        case "G层":
                            item.Value.name = "LG";
                            break;
                        case "L1层":
                            item.Value.name = "L1";
                            break;
                        case "L2层":
                            item.Value.name = "L2";
                            break;
                        case "L3层":
                            item.Value.name = "L3";
                            break;
                        case "L4层":
                            item.Value.name = "L4";
                            break;
                        case "L5层":
                            item.Value.name = "L5";
                            break;
                        case "L5M层":
                            item.Value.name = "L5M";
                            break;
                        case "L6层":
                            //item.Value.name = "L6";
                            //break;
                            continue;
                    }
                    floorAreaCodeSet.Add(item.Value.areaCode);
                }
            }
            var mallStayTrips = await reconovaService.GetMallStayTripList(mallId, accessToken, floorAreaCodeSet);
            var res = mallStayTrips.Select(o => new { mallId, o.stayTrips, areaDic[o.areaCode].name }).OrderBy(o => o.name).ToList();
            var _lg = res.FirstOrDefault(o => o.name == "LG");
            if (_lg != null)
            {
                res.Remove(_lg);
                res.Insert(2, _lg);
            }
            var _b2 = res.FirstOrDefault(o => o.name == "B2");
            if (_b2 != null)
            {
                res.Remove(_b2);
                res.Insert(0, _b2);
            }
            return res;
        }

        /// <summary>
        /// 获取店铺客流信息
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="date"></param>
        /// <param name="num"></param>
        /// <returns></returns>
        public async Task<object> GetShopIntoTripsList(long mallId, DateTime date, int num = 10)
        {
            var datas = await repo.GetDayDatas(mallId, date, DYCBigScreenTempDataTypeEnum.TripShop);
            return datas.Where(o => o.Time.Hour > 7).OrderByDescending(o => o.Data).Take(num).Select(o => new { mallId = o.MallID, intoTrips = (int)o.Data, shopName = o.ItemName, hour = o.Time.Hour.ToString() + "点" });
        }
        /// <summary>
        /// 获取店铺客流信息
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="date"></param>
        /// <param name="num"></param>
        /// <returns></returns>
        public async Task<object> GetShopIntoTripsTotal(long mallId, DateTime date, int num = 10)
        {
            var datas = await repo.GetDayDatas(mallId, date, DYCBigScreenTempDataTypeEnum.TripShop);
            datas = datas.GroupBy(o => o.ItemName).Select(o => new DYCBigScreenTempData()
            {
                MallID = mallId,
                Data = o.Sum(p => p.Data),
                ItemName = o.Key,
            }).ToList();
            return datas.OrderByDescending(o => o.Data).Take(num).Select(o => new { mallId = o.MallID, intoTrips = (int)o.Data, shopName = o.ItemName });
        }

        /// <summary>
        /// 获取店铺客流
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="date"></param>
        /// <returns></returns>
        public async Task<List<DYCBigScreenTempData>> GetShopIntoTripsList(long mallId, DateTime date)
        {
            var datas = await repo.GetDayDatas(mallId, date, DYCBigScreenTempDataTypeEnum.TripShop);
            datas = datas.GroupBy(o => o.ItemName).Select(o => new DYCBigScreenTempData()
            {
                MallID = mallId,
                Data = o.Sum(p => p.Data),
                ItemName = o.Key,
            }).ToList();
            return datas;
        }

        ///// <summary>
        ///// 更新客流数据
        ///// </summary>
        ///// <param name="mallId"></param>
        ///// <param name="time"></param>
        ///// <param name="intoTrips"></param>
        ///// <param name="stayTrip"></param>
        ///// <returns></returns>
        //public async Task UpdateMallStayTripData(long mallId, DateTime time, int intoTrips, int stayTrip)
        //{
        //    DateTime hourTime = time.Date.AddHours(time.Hour);
        //    var parkingTraffic = new DYCBigScreenTempData()
        //    {
        //        MallID = mallId,
        //        Time = hourTime,
        //        UpdateTime = DateTime.Now,
        //        Data = stayTrip,
        //        Data2 = intoTrips,
        //        Type = 2,
        //        TypeName = "客流-商场",
        //        //ItemID = time.Hour,
        //        //ItemName = "",
        //    };
        //    await repo.Save(parkingTraffic);
        //}
        ///// <summary>
        ///// 更新客流数据
        ///// </summary>
        ///// <param name="mallId"></param>
        ///// <param name="time"></param>
        ///// <param name="floor"></param>
        ///// <param name="intoTrips"></param>
        ///// <param name="stayTrip"></param>
        ///// <returns></returns>
        //public async Task UpdateFloorMallStayTripData(long mallId, DateTime time, string floor, int intoTrips, int stayTrip)
        //{
        //    DateTime hourTime = time.Date.AddHours(time.Hour);
        //    var parkingTraffic = new DYCBigScreenTempData()
        //    {
        //        MallID = mallId,
        //        Time = hourTime,
        //        UpdateTime = DateTime.Now,
        //        Data = stayTrip,
        //        Data2 = intoTrips,
        //        Type = 3,
        //        TypeName = "客流-楼层",
        //        //ItemID = time.Hour,
        //        ItemName = floor,
        //    };
        //    await repo.Save(parkingTraffic);
        //}

        /// <summary>
        /// 更新店铺客流
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="prevMinuteHour"></param>
        /// <returns></returns>
        public async Task UpdateShopMallStayTrip(long mallId, DateTime prevMinuteHour)
        {
            var reconovaService = ReconovaService.Value;
            var accessToken = await reconovaService.GetAccessToken(mallId);
            var mallList = await reconovaService.GetMallList(mallId, accessToken);
            foreach (var mall in mallList)
            {
                //点位字典
                var areaDic = await reconovaService.GetMallAreaTreeDicUseRedis(mallId, accessToken, mall.Key);
                foreach (var item in areaDic)
                {
                    if (item.Value.areaType == 500)
                    {
                        //接口频率限制，延迟处理
                        await Task.Delay(800);
                        var areaCustomerRes = await reconovaService.GetReportCustomerList(mallId, accessToken, item.Value.areaCode, prevMinuteHour, prevMinuteHour);
                        int intoTrip;
                        if (areaCustomerRes.Count > 0)
                        {
                            intoTrip = areaCustomerRes.First().intoTrips;
                        }
                        else
                        {
                            intoTrip = 0;
                        }
                        await UpdateShopMallStayTripData(mallId, prevMinuteHour, 0, item.Value.areaCode, item.Value.name, intoTrip, 0);
                    }
                }
            }
        }

        /// <summary>
        /// 更新客流数据
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="time"></param>
        /// <param name="shopId"></param>
        /// <param name="shopCode"></param>
        /// <param name="shopName"></param>
        /// <param name="intoTrips"></param>
        /// <param name="stayTrip"></param>
        /// <returns></returns>
        public async Task UpdateShopMallStayTripData(long mallId, DateTime time, long shopId, string shopCode, string shopName, int intoTrips, int stayTrip)
        {
            DateTime hourTime = time.Date.AddHours(time.Hour);
            var data = new DYCBigScreenTempData()
            {
                MallID = mallId,
                Time = hourTime,
                UpdateTime = DateTime.Now,
                Data = intoTrips,
                Type = DYCBigScreenTempDataTypeEnum.TripShop,
                TypeName = "客流-店铺",
                ItemID = shopId,
                ItemCode = shopCode,
                ItemName = shopName,
            };
            await repo.Save(data);
            //var data2 = new DYCBigScreenTempData()
            //{
            //    MallID = mallId,
            //    Time = hourTime.Date,
            //    UpdateTime = DateTime.Now,
            //    Data = intoTrips,
            //    Type = 9,
            //    TypeName = "客流总计-店铺",
            //    ItemID = shopId,
            //    ItemCode = shopCode,
            //    ItemName = shopName,
            //};
            //await repo.Inc(data);
        }
        #endregion

        #region 新增会员
        /// <summary>
        /// 新增会员
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="date"></param>
        /// <returns></returns>
        public async Task<object> GetNewMember(long mallId, DateTime date, int offset = 0)
        {
            var list = await repo.GetDayDatas(mallId, date, DYCBigScreenTempDataTypeEnum.NewMember);
            if (list.Count == 0)
            {
                list.Add(new DYCBigScreenTempData()
                {
                    MallID = mallId,
                    Data = 0,
                });
            }
            return list.Select(o => new { mallId = o.MallID, count = (int)Math.Ceiling(o.Data + offset) }).ToList();
        }
        /// <summary>
        /// 新增会员
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="date"></param>
        /// <returns></returns>
        public async Task<DYCBigScreenTempData> GetNewMemberRAW(long mallId, DateTime date)
        {
            return await repo.GetDayData(mallId, date, DYCBigScreenTempDataTypeEnum.NewMember);
        }
        /// <summary>
        /// 新增会员
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="date"></param>
        /// <returns></returns>
        public async Task UpdateNewMemberData(long mallId, DateTime date)
        {
            var newMemberData = new DYCBigScreenTempData()
            {
                MallID = mallId,
                Time = date,
                UpdateTime = DateTime.Now,
                Data = 1,
                Type = DYCBigScreenTempDataTypeEnum.NewMember,
                TypeName = "新增会员",
                //ItemID = time.Hour,
                //ItemName = floor,
            };
            await repo.Inc(newMemberData);
        }
        #endregion

        #region 消费
        /// <summary>
        /// 获取商场总销售
        /// </summary>
        /// <returns></returns>
        public async Task<object> GetShopSaleTotal(long mallId, DateTime date, double? format = null)
        {
            var datas = await repo.GetDayDatas(mallId, date, DYCBigScreenTempDataTypeEnum.SalesTotal);
            if (format.HasValue && format.Value != 0)
            {
                return new[] { new { mallId, amount = (int)Math.Ceiling(datas.Sum(o => o.Data) / format.Value), count = (int)datas.Sum(o => o.Data2) } };
            }
            return new[] { new { mallId, amount = datas.Sum(o => o.Data), count = (int)datas.Sum(o => o.Data2) } };
        }
        /// <summary>
        /// 获取商场总销售
        /// </summary>
        /// <returns></returns>
        public async Task<DYCBigScreenTempData> GetShopSaleTotalRAW(long mallId, DateTime date)
        {
            var res = new DYCBigScreenTempData() { MallID = mallId };
            var datas = await repo.GetDayDatas(mallId, date, DYCBigScreenTempDataTypeEnum.SalesTotal);
            res.Data = datas.Sum(o => o.Data);
            res.Data2 = datas.Sum(o => o.Data2);
            return res;
        }

        /// <summary>
        /// 获取商场总销售
        /// </summary>
        /// <returns></returns>
        public async Task<object> GetShopSaleMonthlyTotal(long mallId, DateTime date, double? format = null)
        {
            var datas = await repo.GetMonthlyDatas(mallId, date, DYCBigScreenTempDataTypeEnum.SalesTotal);
            if (format.HasValue && format.Value != 0)
            {
                return new[] { new { mallId, amount = (int)Math.Ceiling(datas.Sum(o => o.Data) / format.Value), count = (int)datas.Sum(o => o.Data2) } };
            }
            return new[] { new { mallId, amount = datas.Sum(o => o.Data), count = (int)datas.Sum(o => o.Data2) } };
        }

        /// <summary>
        /// 获取商场总销售
        /// </summary>
        /// <returns></returns>
        public async Task<object> GetShopSaleMonthlyTotal(long mallId, DateTime date, double format)
        {
            var datas = await repo.GetMonthlyDatas(mallId, date, DYCBigScreenTempDataTypeEnum.SalesTotal);
            return new[] { new { mallId, amount = (int)Math.Ceiling(datas.Sum(o => o.Data) / format), count = (int)datas.Sum(o => o.Data2) } };
        }
        /// <summary>
        /// 获取商场总销售 - 每小时
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="date"></param>
        /// <param name="format"></param>
        /// <returns></returns>
        public async Task<object> GetShopSaleTotalHour(long mallId, DateTime date, double? format = null)
        {
            var datas = await repo.GetDayDatas(mallId, date, DYCBigScreenTempDataTypeEnum.SalesTotal);
            for (int hour = 8; hour <= 23; hour++)
            {
                if (!datas.Exists(o => o.ItemID == hour))
                {
                    datas.Add(new DYCBigScreenTempData()
                    {
                        MallID = mallId,
                        Time = date,
                        Data = 0,
                        Data2 = 0,
                        ItemID = hour,
                    });
                }
            }
            if (format.HasValue && format.Value != 0)
            {
                return datas.Where(o => o.ItemID > 7).OrderBy(o => o.ItemID).Select(o => new { mallId = o.MallID, amount = (int)Math.Ceiling(o.Data / format.Value), count = (int)o.Data2, hour = o.ItemID.ToString() + "点" });
            }
            return datas.Where(o => o.ItemID > 7).OrderBy(o => o.ItemID).Select(o => new { mallId = o.MallID, amount = o.Data, count = (int)o.Data2, hour = o.ItemID.ToString() + "点" });
        }
        /// <summary>
        /// 获取商场总销售 - 每小时
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="date"></param>
        /// <param name="hourStart"></param>
        /// <param name="hourEnd"></param>
        /// <returns></returns>
        public async Task<object> GetShopSaleTotalHourRAW(long mallId, DateTime date, int hourStart = 10, int hourEnd = 22)
        {
            var datas = await repo.GetDayDatas(mallId, date, DYCBigScreenTempDataTypeEnum.SalesTotal);
            for (int hour = hourStart; hour <= hourEnd; hour++)
            {
                if (!datas.Exists(o => o.ItemID == hour))
                {
                    datas.Add(new DYCBigScreenTempData()
                    {
                        MallID = mallId,
                        Time = date,
                        Data = 0,
                        Data2 = 0,
                        ItemID = hour,
                    });
                }
            }
            return datas.Where(o => o.ItemID > 7).OrderBy(o => o.ItemID).Select(o => new { mallId = o.MallID, amount = (decimal)Math.Round(o.Data, 2), count = (int)o.Data2, hour = o.ItemID, time = o.Time.AddHours(o.ItemID) });
        }

        /// <summary>
        /// 店铺销售Top
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="date"></param>
        /// <param name="num"></param>
        /// <param name="format"></param>
        /// <returns></returns>
        public async Task<object> GetShopSaleTop(long mallId, DateTime date, int num, double? format = null)
        {
            var datas = await repo.GetDayDatas(mallId, date, DYCBigScreenTempDataTypeEnum.ShopSales);
            if (format.HasValue && format.Value != 0)
            {
                return datas.OrderByDescending(o => o.Data).Take(num).Select(o => new { mallId = o.MallID, amount = (int)Math.Ceiling(o.Data / format.Value), count = (int)o.Data2, shopName = o.ItemName });
            }
            return datas.OrderByDescending(o => o.Data).Take(num).Select(o => new { mallId = o.MallID, amount = o.Data, count = (int)o.Data2, shopName = o.ItemName });
        }

        /// <summary>
        /// 店铺销售数据
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="date"></param>
        /// <param name="num"></param>
        /// <param name="format"></param>
        /// <returns></returns>
        public async Task<List<DYCBigScreenTempData>> GetShopSaleList(long mallId, DateTime date)
        {
            return await repo.GetDayDatas(mallId, date, DYCBigScreenTempDataTypeEnum.ShopSales);
        }

        /// <summary>
        /// 店铺销售数据
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="date"></param>
        /// <param name="num"></param>
        /// <param name="format"></param>
        /// <returns></returns>
        public async Task<List<DYCBigScreenTempData>> GetNotTodayShopSaleList(long mallId, DateTime date)
        {
            return await repo.GetDayDatas(mallId, date, DYCBigScreenTempDataTypeEnum.ShopSalesNotToday);
        }

        /// <summary>
        /// 业态销售
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="date"></param>
        /// <param name="format"></param>
        /// <returns></returns>
        public async Task<object> GetCommercialTypeSale(long mallId, DateTime date, double? format = null)
        {
            var datas = await repo.GetDayDatas(mallId, date, DYCBigScreenTempDataTypeEnum.ComTypeSales);
            var _datas = new List<DYCBigScreenTempData>();
            var _t = datas.FirstOrDefault(o => o.ItemName == "零售");
            if (_t == null)
            {
                _t = new DYCBigScreenTempData()
                {
                    MallID = mallId,
                    ItemName = "零售",
                };
            }
            _datas.Add(_t);
            _t = datas.FirstOrDefault(o => o.ItemName == "餐饮");
            if (_t == null)
            {
                _t = new DYCBigScreenTempData()
                {
                    MallID = mallId,
                    ItemName = "餐饮",
                };
            }
            _datas.Add(_t);
            _t = datas.FirstOrDefault(o => o.ItemName == "文娱");
            if (_t == null)
            {
                _t = new DYCBigScreenTempData()
                {
                    MallID = mallId,
                    ItemName = "文娱",
                };
            }
            _datas.Add(_t);
            _t = datas.FirstOrDefault(o => o.ItemName == "服务");
            if (_t == null)
            {
                _t = new DYCBigScreenTempData()
                {
                    MallID = mallId,
                    ItemName = "服务",
                };
            }
            _datas.Add(_t);
            //_t = datas.FirstOrDefault(o => o.ItemName == "其他(不含汽车)");
            //if (_t == null)
            //{
            //    _t = new DYCBigScreenTempData()
            //    {
            //        MallID = mallId,
            //        ItemName = "其他(不含汽车)",
            //    };
            //}
            //_datas.Add(_t);
            if (format.HasValue && format.Value != 0)
            {
                return _datas.Select(o => new { mallId = o.MallID, amount = (int)Math.Ceiling(o.Data / format.Value), count = (int)o.Data2, name = o.ItemName });
            }
            return _datas.Select(o => new { mallId = o.MallID, amount = o.Data, count = (int)o.Data2, name = o.ItemName });
        }

        public async Task<object> GetCommercialTypeSaleList(long mallId, DateTime date, double? format = null, string excludeName = null)
        {
            var datas = await repo.GetDayDatas(mallId, date, DYCBigScreenTempDataTypeEnum.ComTypeSales);
            if (!string.IsNullOrWhiteSpace(excludeName))
            {
                if (format.HasValue && format.Value != 0)
                {
                    return datas.Where(o => !o.ItemName.Contains(excludeName)).OrderByDescending(o => o.Data).Select(o => new { mallId = o.MallID, amount = (int)Math.Ceiling(o.Data / format.Value), count = (int)o.Data2, name = o.ItemName });
                }
                return datas.Where(o => !o.ItemName.Contains(excludeName)).OrderByDescending(o => o.Data).Select(o => new { mallId = o.MallID, amount = o.Data, count = (int)o.Data2, name = o.ItemName });
            }
            if (format.HasValue && format.Value != 0)
            {
                return datas.OrderByDescending(o => o.Data).Select(o => new { mallId = o.MallID, amount = (int)Math.Ceiling(o.Data / format.Value), count = (int)o.Data2, name = o.ItemName });
            }
            return datas.OrderByDescending(o => o.Data).Select(o => new { mallId = o.MallID, amount = o.Data, count = (int)o.Data2, name = o.ItemName });
        }

        public async Task<object> GetCommercialTypeSaleList(long mallId, DateTime date, double format)
        {
            var datas = await repo.GetDayDatas(mallId, date, DYCBigScreenTempDataTypeEnum.ComTypeSales);
            return datas.OrderByDescending(o => o.Data).Select(o => new { mallId = o.MallID, amount = (int)Math.Ceiling(o.Data / format), count = (int)o.Data2, name = o.ItemName });
        }

        /// <summary>
        /// 获取楼层销售
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="date"></param>
        /// <param name="format"></param>
        /// <returns></returns>
        public async Task<object> GetFloorSale(long mallId, DateTime date, double? format = null)
        {
            var datas = await repo.GetDayDatas(mallId, date, DYCBigScreenTempDataTypeEnum.FloorSales);
            var floorNames = new string[] { "B2", "B1", "LG", "L1", "L2", "L3", "L4", "L5", "L5M" };
            foreach (var item in floorNames)
            {
                if (!datas.Exists(o => o.ItemName == item))
                {
                    datas.Add(new DYCBigScreenTempData()
                    {
                        MallID = mallId,
                        ItemName = item,
                    });
                }
            }
            var res = datas.OrderBy(o => o.ItemName).Select(o => new { mallId = o.MallID, amount = (decimal)o.Data, count = (int)o.Data2, name = o.ItemName }).ToList();
            if (format.HasValue && format.Value != 0)
            {
                res = datas.Select(o => new { mallId = o.MallID, amount = (decimal)Math.Ceiling(o.Data / format.Value), count = (int)o.Data2, name = o.ItemName }).ToList();
            }
            var _b3 = res.FirstOrDefault(o => o.name == "B3");
            if (_b3 != null)
            {
                res.Remove(_b3);
            }
            var _b2 = res.FirstOrDefault(o => o.name == "B2");
            if (_b2 != null)
            {
                res.Remove(_b2);
                res.Insert(0, _b2);
            }
            var _lg = res.FirstOrDefault(o => o.name == "LG");
            if (_lg != null)
            {
                res.Remove(_lg);
                res.Insert(2, _lg);
            }
            var _l6 = res.FirstOrDefault(o => o.name == "L6");
            if (_l6 != null)
            {
                res.Remove(_l6);
            }
            return res;
        }

        /// <summary>
        /// 会员消费总计
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="date"></param>
        /// <param name="num"></param>
        /// <param name="format"></param>
        /// <returns></returns>
        public async Task<object> GetConsumerTotal(long mallId, DateTime date, double? format = 1)
        {
            var datas = await repo.GetDayDatas(mallId, date, DYCBigScreenTempDataTypeEnum.CRMSalesTotal);
            if (format.HasValue && format.Value != 0)
            {
                return new[] { new { mallId, amount = (int)Math.Ceiling(datas.Sum(o => o.Data) / format.Value), count = (int)datas.Sum(o => o.Data2) } };
            }
            return new[] { new { mallId, amount = datas.Sum(o => o.Data), count = (int)datas.Sum(o => o.Data2) } };
        }

        /// <summary>
        /// 会员消费人数
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="date"></param>
        /// <param name="offset"></param>
        /// <returns></returns>
        public async Task<object> GetConsumerCount(long mallId, DateTime date, int offset = 0)
        {
            var data = await repo.CountAsync(o => o.MallID == mallId && o.Time == date.Date && o.Type == DYCBigScreenTempDataTypeEnum.MemberSales);
            return new[] { new { mallId, count = data + offset } };
        }


        /// <summary>
        /// 更新商场总销售数据
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="time"></param>
        /// <param name="amount"></param>
        /// <param name="num"></param>
        /// <returns></returns>
        public async Task UpdateMallSaleData(long mallId, DateTime time, double amount, double num = 1)
        {
            var data = new DYCBigScreenTempData()
            {
                MallID = mallId,
                Time = time.Date,
                UpdateTime = DateTime.Now,
                Data = amount,
                Data2 = num,
                Type = DYCBigScreenTempDataTypeEnum.SalesTotal,
                TypeName = "商场总销售",
                ItemID = time.Hour,
                ItemName = "点",
            };
            await repo.Inc(data);
        }
        /// <summary>
        /// 更新会员总消费数据
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="time"></param>
        /// <param name="amount"></param>
        /// <param name="num"></param>
        /// <returns></returns>
        public async Task UpdateMemberConsumeTotalData(long mallId, DateTime time, double amount, double num = 1)
        {
            var data = new DYCBigScreenTempData()
            {
                MallID = mallId,
                Time = time.Date,
                UpdateTime = DateTime.Now,
                Data = amount,
                Data2 = num,
                Type = DYCBigScreenTempDataTypeEnum.CRMSalesTotal,
                TypeName = "会员总消费金额",
            };
            await repo.Inc(data);
        }
        /// <summary>
        /// 更新会员消费数据
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="time"></param>
        /// <param name="cardNo"></param>
        /// <param name="amount"></param>
        /// <param name="num"></param>
        /// <returns></returns>
        public async Task UpdateMemberConsumeData(long mallId, DateTime time, string cardNo, double amount, double num = 1)
        {
            var data = new DYCBigScreenTempData()
            {
                MallID = mallId,
                Time = time.Date,
                UpdateTime = DateTime.Now,
                Data = amount,
                Data2 = num,
                Type = DYCBigScreenTempDataTypeEnum.MemberSales,
                TypeName = "单个会员消费金额",
                ItemCode = cardNo,
            };
            await repo.Inc(data);
        }
        /// <summary>
        /// 店铺销售数据
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="time"></param>
        /// <param name="shopId"></param>
        /// <param name="shopCode"></param>
        /// <param name="shopName"></param>
        /// <param name="amount"></param>
        /// <param name="num"></param>
        /// <returns></returns>
        public async Task UpdateShopSaleData(long mallId, DateTime time, long shopId, string shopCode, string shopName, double amount, double num = 1)
        {
            var data = new DYCBigScreenTempData()
            {
                MallID = mallId,
                Time = time.Date,
                UpdateTime = DateTime.Now,
                Data = amount,
                Data2 = num,
                Type = DYCBigScreenTempDataTypeEnum.ShopSales,
                TypeName = "店铺销售金额",
                ItemID = shopId,
                ItemCode = shopCode,
                ItemName = shopName,
            };
            await repo.Inc(data);
        }
        /// <summary>
        /// 店铺销售数据
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="time"></param>
        /// <param name="ctId"></param>
        /// <param name="ctCode"></param>
        /// <param name="ctName"></param>
        /// <param name="amount"></param>
        /// <param name="num"></param>
        /// <returns></returns>
        public async Task UpdateCommercialTypeSaleData(long mallId, DateTime time, long ctId, string ctCode, string ctName, double amount, double num = 1)
        {
            var data = new DYCBigScreenTempData()
            {
                MallID = mallId,
                Time = time.Date,
                UpdateTime = DateTime.Now,
                Data = amount,
                Data2 = num,
                Type = DYCBigScreenTempDataTypeEnum.ComTypeSales,
                TypeName = "业态销售金额",
                ItemID = ctId,
                ItemCode = ctCode,
                ItemName = ctName,
            };
            await repo.Inc(data);
        }
        /// <summary>
        /// 更新楼层销售
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="time"></param>
        /// <param name="floorId"></param>
        /// <param name="floorName"></param>
        /// <param name="amount"></param>
        /// <param name="num"></param>
        /// <returns></returns>
        public async Task UpdateFloorSaleData(long mallId, DateTime time, long floorId, string floorName, double amount, double num = 1)
        {
            var data = new DYCBigScreenTempData()
            {
                MallID = mallId,
                Time = time.Date,
                UpdateTime = DateTime.Now,
                Data = amount,
                Data2 = num,
                Type = DYCBigScreenTempDataTypeEnum.FloorSales,
                TypeName = "楼层销售金额",
                ItemID = floorId,
                //ItemCode = ctCode,
                ItemName = floorName,
            };
            await repo.Inc(data);
        }

        /// <summary>
        /// 店铺销售数据
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="time"></param>
        /// <param name="shopId"></param>
        /// <param name="shopCode"></param>
        /// <param name="shopName"></param>
        /// <param name="amount"></param>
        /// <param name="num"></param>
        /// <returns></returns>
        public async Task UpdateNotTodayShopSaleData(long mallId, DateTime time, long shopId, string shopCode, string shopName, double amount, double num = 1)
        {
            var data = new DYCBigScreenTempData()
            {
                MallID = mallId,
                Time = time.Date,
                UpdateTime = DateTime.Now,
                Data = amount,
                Data2 = num,
                Type = DYCBigScreenTempDataTypeEnum.ShopSalesNotToday,
                TypeName = "店铺非当日销售金额",
                ItemID = shopId,
                ItemCode = shopCode,
                ItemName = shopName,
            };
            await repo.Inc(data);
        }

        #endregion

        #region 更新接口
        /// <summary>
        /// 直接更新DB数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task UpdateDBData(DYCBigScreenTempData request)
        {
            if (request.ID == 0)
            {
                await repo.InsertAsync(request);
            }
            else
            {
                await repo.UpdateOneAsync(o => o.ID == request.ID, request, isUpsert: true);
            }
        }
        /// <summary>
        /// 更新及获取接口，定时任务
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="prevMinuteHour"></param>
        /// <param name="nowMinute"></param>
        /// <returns></returns>
        public async Task UpdateMinuteJob(long mallId, DateTime prevMinuteHour, DateTime nowMinute)
        {
            if (prevMinuteHour > nowMinute)
            {
                return;
            }
            var parkingFlowRes = await KeytopService.Value.GetParkingFlowReport(mallId, prevMinuteHour, nowMinute);
            await UpdateParkingData(mallId, prevMinuteHour, parkingFlowRes.inNum, parkingFlowRes.outNum);
            await UpdateShopMallStayTrip(mallId, prevMinuteHour);
        }

        /// <summary>
        /// BI事件数据导入 - 店铺销售
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        public async Task UpdateBIEvent401001(MQBIEvent401001Data data)
        {
            var shopCodeRes = await MallExtentionConfigService.GetMallExtentionConfigValue<List<string>>(new ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
            {
                MallID = data.MallId,
                ConfigKey = ExConfig_ExcludeShopCode,
            });
            if (shopCodeRes.Item1)
            {
                if (shopCodeRes.Item2.Contains(data.shop_code))
                {
                    //跳过汽车店铺
                    return;
                }
            }
            //更新商场总销售
            await UpdateMallSaleData(data.MallId, data.time, data.payment_amount, data.sales_number);
            //更新店铺销售
            await UpdateShopSaleData(data.MallId, data.time, data.shop_id, data.shop_code, data.shop_name, data.payment_amount, data.sales_number);
            //更新非当日销售
            if (data.time.Date != DateTime.Now.Date)
            {
                await UpdateNotTodayShopSaleData(data.MallId, data.time, data.shop_id, data.shop_code, data.shop_name, data.payment_amount, data.sales_number);
            }
            if (!string.IsNullOrWhiteSpace(data.member_card_id))
            {
                //更新会员消费
                await UpdateMemberConsumeTotalData(data.MallId, data.time, data.payment_amount, data.sales_number);
                await UpdateMemberConsumeData(data.MallId, data.time, data.member_card_id, data.payment_amount, data.sales_number);
            }
            //获取店铺信息 - 仅处理正常店铺
            var shopRes = await Mc.Mall.Client.APIClient.GetInstance.GetShopInfoAsync(new Mall.Service.ContractModel.GetShopInfoRequest()
            {
                MallID = data.MallId,
                ShopCode = data.shop_code,
                ShopID = data.shop_id,
                IsIgoredStatus = false,
            });
            if (shopRes.Code == 1 && shopRes.Data != null)
            {
                //更新业态销售
                await UpdateCommercialTypeSaleData(data.MallId, data.time, shopRes.Data.CommercialTypeID, "", shopRes.Data.CommercialTypeName, data.payment_amount, data.sales_number);
                //更新楼层销售
                await UpdateFloorSaleData(data.MallId, data.time, shopRes.Data.FloorID, shopRes.Data.FloorName, data.payment_amount, data.sales_number);
            }
        }

        /// <summary>
        /// BI事件数据导入 - CRM消费积分
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        public async Task UpdateBIEvent504002(MQBIEvent504002Data data)
        {
            //更新会员总消费
            await UpdateMemberConsumeTotalData(data.MallId, data.time, data.payment_amount);
            await UpdateMemberConsumeData(data.MallId, data.time, data.member_card_id, data.payment_amount);
        }

        #endregion

        #region 数据处理
        private void BuildMissingHourData(ref List<DYCBigScreenTempData> datas, long mallId, DateTime date, int start = 8, int end = 23)
        {
            if (datas == null)
            {
                return;
            }
            for (int hour = 0; hour <= end; hour++)
            {
                if (!datas.Exists(o => o.Time.Hour == hour))
                {
                    datas.Add(new DYCBigScreenTempData()
                    {
                        MallID = mallId,
                        Time = date.AddHours(hour),
                        Data = 0,
                        Data2 = 0,
                    });
                }
            }

        }
        #endregion
    }
}
