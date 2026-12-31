using Mc.Park.Cache;
using Mc.Park.Entity;
using Mc.Park.Enum;
using Mc.Park.Service.ContractModel;
using Mc.Park.Service.Repository;
using MongoDB.Driver;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Service
{
    /// <summary>
    /// 统计
    /// </summary>
    public class StatisticService : BasicParkService
    {
        //hidden
        ParkFeeOrderHiddenRepo parkFeeOrderHiddenRepo = RepositoryContainer.Resolve<ParkFeeOrderHiddenRepo>();

        OrderStatisticSecondsRepo orderStatisticSecondsRepo = RepositoryContainer.Resolve<OrderStatisticSecondsRepo>();
        OrderStatisticMinutesRepo orderStatisticMinutesRepo = RepositoryContainer.Resolve<OrderStatisticMinutesRepo>();
        OrderStatisticHoursRepo orderStatisticHoursRepo = RepositoryContainer.Resolve<OrderStatisticHoursRepo>();
        OrderStatisticDaysRepo orderStatisticDaysRepo = RepositoryContainer.Resolve<OrderStatisticDaysRepo>();
        OrderStatisticLogsRepo orderStatisticLogsRepo = RepositoryContainer.Resolve<OrderStatisticLogsRepo>();
        static readonly int delaySeconds = 3;

        #region
        public async Task Test(int category, int add = 1)
        {
            for (int i = 1; i <= 100; i++)//100条
            {
                var now = DateTime.Now;
                ParkFeeOrder order = new ParkFeeOrder();
                order.UID = 0;
                order.PlateNo = "鄂A99999";
                order.EntryTime = DateTime.Now.AddHours(-1).ToString("yyyy-MM-dd HH:mm:ss");
                order.SerialNumber = Guid.NewGuid().ToString();//enterInfo.TradeID;//add by wulefu 2018-04-20
                order.Memo = "";
                order.Extensions = "";
                order.FeeID = order.SerialNumber;
                order.MallID = 10050;
                order.MallName = "test statistic";
                order.ParkName = "";
                order.ParkID = 331;
                order.ThirdParkCode = "test";
                order.ThirdPayParkID = "test";
                order.OrderNo = await IncrementedService.GetInstance.GetOrderNo(order.MallID);
                order.OrderTradeNo = await IncrementedService.GetInstance.GetOrderTradeNo(order.MallID, Park.Enum.PayType.NoSelect);
                order.OrderPrice = 1;
                order.PaidAmount = 0;
                order.ParkingFee = 1;
                order.ParkingTotalFee = 1;
                order.ParkingMinutes = 60;
                order.OpenId = "";
                order.MemberInfo = new ParkMemberInfo("", "", "", "", "", 0);
                order.NewVersion = 2;
                order.PayType = Park.Enum.PayType.NoSelect;
                order.PayChannel = 1;
                Random r = new Random((int)DateTime.Now.Ticks);
                int state = r.Next(1, 5);
                if (state == 1)
                    order.ParkOrderStatus = ParkOrderStatus.WaitPay;
                else if (state == 2)
                    order.ParkOrderStatus = ParkOrderStatus.Payed;
                else if (state == 3)
                    order.ParkOrderStatus = ParkOrderStatus.Success;
                else if (state == 4)
                    order.ParkOrderStatus = ParkOrderStatus.Fail;
                order.VerifyStatus = VerifyStatus.VerifySuccess;
                await parkFeeOrderRepo.InsertAsync(order, MongoDB.Driver.WriteConcern.Acknowledged);

                await Task.Delay(1000);

                if (add == 1)
                {
                    if (category == 1)
                    {
                        await AddOrderSecondStatistics(1, now);
                        await AddOrderSecondStatistics(2, now);
                        await AddOrderSecondStatistics(3, now);
                        await AddOrderSecondStatistics(4, now);
                    }
                    else if (category == 2)
                    {
                        await AddOrderMinuteStatistics(1, now);
                        await AddOrderMinuteStatistics(2, now);
                        await AddOrderMinuteStatistics(3, now);
                        await AddOrderMinuteStatistics(4, now);
                    }
                    else if (category == 3)
                    {
                        await AddOrderHourStatistics(1, now);
                        await AddOrderHourStatistics(2, now);
                        await AddOrderHourStatistics(3, now);
                        await AddOrderHourStatistics(4, now);
                    }
                    else if (category == 4)
                    {
                        await AddOrderDayStatistics(1, now);
                        await AddOrderDayStatistics(2, now);
                        await AddOrderDayStatistics(3, now);
                        await AddOrderDayStatistics(4, now);
                    }
                }
                //now = now.AddSeconds(1);
                //await Task.Delay(20);
            }
        }
        #endregion

        /// <summary>
        /// 统计计数
        /// </summary>
        /// <returns></returns>
        public async Task AddOrderStatistics(int category)
        {
            var now = DateTime.Now;
            switch (category)
            {
                case 1:
                    await AddOrderSecondStatistics(1, now);
                    await AddOrderSecondStatistics(2, now);
                    await AddOrderSecondStatistics(3, now);
                    await AddOrderSecondStatistics(4, now);
                    break;
                case 2:
                    await AddOrderMinuteStatistics(1, now);
                    await AddOrderMinuteStatistics(2, now);
                    await AddOrderMinuteStatistics(3, now);
                    await AddOrderMinuteStatistics(4, now);
                    break;
                case 3:
                    await AddOrderHourStatistics(1, now);
                    await AddOrderHourStatistics(2, now);
                    await AddOrderHourStatistics(3, now);
                    await AddOrderHourStatistics(4, now);
                    break;
                default:
                    await AddOrderDayStatistics(1, now);
                    await AddOrderDayStatistics(2, now);
                    await AddOrderDayStatistics(3, now);
                    await AddOrderDayStatistics(4, now);
                    break;
            }
        }

        /// <summary>
        /// 按秒订单数量（每1秒刷新，10秒）
        /// </summary>
        /// <param name="status"></param>
        /// <returns></returns>
        public async Task AddOrderSecondStatistics(int status, DateTime date)
        {
            OrderStatisticLogs log = new OrderStatisticLogs();
            try
            {
                //var endTime = DateTime.Parse(date.ToString("yyyy-MM-dd HH:mm:ss"));
                //var startTime = endTime.AddSeconds(-5);
                DateTime startTime;
                DateTime endTime;
                //延迟3秒
                if (date.Second <= 3)
                {
                    startTime = DateTime.Parse(date.AddMinutes(-1).ToString("yyyy-MM-dd HH:mm:50"));
                    endTime = DateTime.Parse(date.AddMinutes(-1).ToString("yyyy-MM-dd HH:mm:59"));
                }
                else if (date.Second > 3 && date.Second <= 13)
                {
                    startTime = DateTime.Parse(date.ToString("yyyy-MM-dd HH:mm:00"));
                    endTime = DateTime.Parse(date.ToString("yyyy-MM-dd HH:mm:09"));
                }
                else if (date.Second > 13 && date.Second <= 23)
                {
                    startTime = DateTime.Parse(date.ToString("yyyy-MM-dd HH:mm:10"));
                    endTime = DateTime.Parse(date.ToString("yyyy-MM-dd HH:mm:19"));
                }
                else if (date.Second > 23 && date.Second <= 33)
                {
                    startTime = DateTime.Parse(date.ToString("yyyy-MM-dd HH:mm:20"));
                    endTime = DateTime.Parse(date.ToString("yyyy-MM-dd HH:mm:29"));
                }
                else if (date.Second > 33 && date.Second <= 43)
                {
                    startTime = DateTime.Parse(date.ToString("yyyy-MM-dd HH:mm:30"));
                    endTime = DateTime.Parse(date.ToString("yyyy-MM-dd HH:mm:39"));
                }
                else if (date.Second > 43 && date.Second <= 53)
                {
                    startTime = DateTime.Parse(date.ToString("yyyy-MM-dd HH:mm:40"));
                    endTime = DateTime.Parse(date.ToString("yyyy-MM-dd HH:mm:49"));
                }
                else
                {
                    startTime = DateTime.Parse(date.ToString("yyyy-MM-dd HH:mm:50"));
                    endTime = DateTime.Parse(date.ToString("yyyy-MM-dd HH:mm:59"));
                }
                System.Diagnostics.Stopwatch sw = new System.Diagnostics.Stopwatch();
                sw.Start();
                ParkOrderStatus parkOrderStatus = GetOrderStatus(status);
                var count = await parkFeeOrderHiddenRepo.CountAsync(x => x.CreateTime >= startTime && x.CreateTime <= endTime && x.ParkOrderStatus == parkOrderStatus);
                sw.Stop();
                log.ElapsedMilliseconds = sw.ElapsedMilliseconds;

                sw.Start();
                await orderStatisticSecondsRepo.FindOneAndUpdateAsync(x => x.Time >= startTime && x.Time < endTime && x.ParkOrderStatus == status, x => x
                .Set(u => u.Time, startTime)
                .Set(u => u.ParkOrderStatus, status)
                .Set(u => u.Count, count)
                , isUpsert: true, writeConcern: MongoDB.Driver.WriteConcern.Acknowledged);
                sw.Stop();
                log.ElapsedMilliseconds1 = sw.ElapsedMilliseconds;

                log.StartTime = startTime;
                log.EndTime = endTime;
                log.ParkOrderStatus = status;
                log.Count = count;
                log.Category = 1;
                log.CreateTime = date;
            }
            catch (Exception ex)
            {
                log.Exception = ex.Message;
            }
            if (log.ElapsedMilliseconds > 1000 || log.ElapsedMilliseconds1 > 1000 || !string.IsNullOrEmpty(log.Exception))
            {
                await orderStatisticLogsRepo.InsertAsync(log);
            }
        }

        /// <summary>
        /// 每分钟统计订单数量 (每3秒刷新，当前分钟)
        /// </summary>
        /// <param name="status"></param>
        /// <returns></returns>
        public async Task AddOrderMinuteStatistics(int status, DateTime date)
        {
            //测试代码
            //date = DateTime.Parse("2020-04-25 10:06:01");
            //date = DateTime.Parse("2020-04-25 10:06:10");
            OrderStatisticLogs log = new OrderStatisticLogs();
            try
            {
                //var startTime = DateTime.Parse(date.ToString("yyyy-MM-dd HH:mm:00"));
                //var endTime = startTime.AddMinutes(1);
                DateTime startTime;
                DateTime endTime;
                //延迟5秒
                if (date.Second <= 5)
                {
                    startTime = DateTime.Parse(date.AddMinutes(-1).ToString("yyyy-MM-dd HH:mm:00"));
                    endTime = DateTime.Parse(date.AddMinutes(-1).ToString("yyyy-MM-dd HH:mm:59"));
                }
                else
                {
                    startTime = DateTime.Parse(date.ToString("yyyy-MM-dd HH:mm:00"));
                    endTime = DateTime.Parse(date.ToString("yyyy-MM-dd HH:mm:59"));
                }
                System.Diagnostics.Stopwatch sw = new System.Diagnostics.Stopwatch();
                sw.Start();
                ParkOrderStatus parkOrderStatus = GetOrderStatus(status);
                var count = await parkFeeOrderHiddenRepo.CountAsync(x => x.CreateTime >= startTime && x.CreateTime <= endTime && x.ParkOrderStatus == parkOrderStatus);
                sw.Stop();
                log.ElapsedMilliseconds = sw.ElapsedMilliseconds;

                sw.Start();
                await orderStatisticMinutesRepo.FindOneAndUpdateAsync(x => x.Time >= startTime && x.Time < endTime && x.ParkOrderStatus == status, x => x
                    .Set(u => u.Time, startTime)
                    .Set(u => u.ParkOrderStatus, status)
                    .Set(u => u.Count, count)
                    , isUpsert: true, writeConcern: MongoDB.Driver.WriteConcern.Acknowledged);
                sw.Stop();
                log.ElapsedMilliseconds1 = sw.ElapsedMilliseconds;

                log.StartTime = startTime;
                log.EndTime = endTime;
                log.ParkOrderStatus = status;
                log.Count = count;
                log.Category = 2;
                log.CreateTime = date;
            }
            catch (Exception ex)
            {
                log.Exception = ex.Message;
            }
            if (log.ElapsedMilliseconds > 1000 || log.ElapsedMilliseconds1 > 1000 || !string.IsNullOrEmpty(log.Exception))
            {
                await orderStatisticLogsRepo.InsertAsync(log);
            }
        }

        /// <summary>
        /// 每小时统计订单数量 (每分钟刷新，当前小时)
        /// </summary>
        /// <param name="status"></param>
        /// <returns></returns>
        public async Task AddOrderHourStatistics(int status, DateTime date, bool test = false)
        {
            //测试代码
            //date = DateTime.Parse("2020-04-25 10:00:01");
            //date = DateTime.Parse("2020-04-25 10:02:00");
            OrderStatisticLogs log = new OrderStatisticLogs();
            try
            {
                //var startTime = DateTime.Parse(date.ToString("yyyy-MM-dd HH:00:00"));
                //var endTime = startTime.AddHours(1);
                DateTime startTime;
                DateTime endTime;
                //延迟1分钟
                if (date.Minute <= 1)
                {
                    startTime = DateTime.Parse(date.AddHours(-1).ToString("yyyy-MM-dd HH:00:00"));
                    endTime = DateTime.Parse(date.AddHours(-1).ToString("yyyy-MM-dd HH:59:59"));
                }
                else
                {
                    startTime = DateTime.Parse(date.ToString("yyyy-MM-dd HH:00:00"));
                    endTime = DateTime.Parse(date.ToString("yyyy-MM-dd HH:59:59"));
                }
                System.Diagnostics.Stopwatch sw = new System.Diagnostics.Stopwatch();
                sw.Start();
                ParkOrderStatus parkOrderStatus = GetOrderStatus(status);
                var count = await parkFeeOrderHiddenRepo.CountAsync(x => x.CreateTime >= startTime && x.CreateTime <= endTime && x.ParkOrderStatus == parkOrderStatus);
                sw.Stop();
                log.ElapsedMilliseconds = sw.ElapsedMilliseconds;

                sw.Start();
                await orderStatisticHoursRepo.FindOneAndUpdateAsync(x => x.Time >= startTime && x.Time < endTime && x.ParkOrderStatus == status, x => x
                    .Set(u => u.Time, startTime)
                    .Set(u => u.ParkOrderStatus, status)
                    .Set(u => u.Count, count)
                    , isUpsert: true, writeConcern: MongoDB.Driver.WriteConcern.Acknowledged);
                sw.Stop();
                log.ElapsedMilliseconds1 = sw.ElapsedMilliseconds;

                log.StartTime = startTime;
                log.EndTime = endTime;
                log.ParkOrderStatus = status;
                log.Count = count;
                log.Category = 3;
                log.CreateTime = date;
            }
            catch (Exception ex)
            {
                log.Exception = ex.Message;
            }
            if (log.ElapsedMilliseconds > 1000 || log.ElapsedMilliseconds1 > 1000 || !string.IsNullOrEmpty(log.Exception))
            {
                await orderStatisticLogsRepo.InsertAsync(log);
            }
        }

        /// <summary>
        /// 每天统计订单数量 (每分钟刷新，当天)
        /// </summary>
        /// <param name="status"></param>
        /// <returns></returns>
        public async Task AddOrderDayStatistics(int status, DateTime date, bool test = false)
        {
            //测试代码
            //date = DateTime.Parse("2020-04-25 00:00:01");
            //date = DateTime.Parse("2020-04-25 00:02:00");
            OrderStatisticLogs log = new OrderStatisticLogs();
            try
            {
                //var startTime = DateTime.Parse(date.ToString("yyyy-MM-dd"));
                //var endTime = startTime.AddDays(1);
                DateTime startTime;
                DateTime endTime;
                //延迟1分钟
                if (date.Hour == 0 && date.Minute <= 1)
                {
                    startTime = DateTime.Parse(date.AddDays(-1).ToString("yyyy-MM-dd 00:00:00"));
                    endTime = DateTime.Parse(date.AddDays(-1).ToString("yyyy-MM-dd 23:59:59"));
                }
                else
                {
                    startTime = DateTime.Parse(date.ToString("yyyy-MM-dd 00:00:00"));
                    endTime = DateTime.Parse(date.ToString("yyyy-MM-dd 23:59:59"));
                }
                System.Diagnostics.Stopwatch sw = new System.Diagnostics.Stopwatch();
                sw.Start();
                ParkOrderStatus parkOrderStatus = GetOrderStatus(status);
                var count = await parkFeeOrderHiddenRepo.CountAsync(x => x.CreateTime >= startTime && x.CreateTime <= endTime && x.ParkOrderStatus == parkOrderStatus);
                sw.Stop();
                log.ElapsedMilliseconds = sw.ElapsedMilliseconds;

                sw.Start();
                await orderStatisticDaysRepo.FindOneAndUpdateAsync(x => x.Time >= startTime && x.Time < endTime && x.ParkOrderStatus == status, x => x
                    .Set(u => u.Time, startTime)
                    .Set(u => u.ParkOrderStatus, status)
                    .Set(u => u.Count, count)
                    , isUpsert: true, writeConcern: MongoDB.Driver.WriteConcern.Acknowledged);
                sw.Stop();
                log.ElapsedMilliseconds1 = sw.ElapsedMilliseconds;

                log.StartTime = startTime;
                log.EndTime = endTime;
                log.ParkOrderStatus = status;
                log.Count = count;
                log.Category = 4;
                log.CreateTime = date;
            }
            catch (Exception ex)
            {
                log.Exception = ex.Message;
            }
            if (log.ElapsedMilliseconds > 1000 || log.ElapsedMilliseconds1 > 1000 || !string.IsNullOrEmpty(log.Exception))
            {
                await orderStatisticLogsRepo.InsertAsync(log);
            }
        }

        /// <summary>
        /// 按秒查询统计计数
        /// </summary>
        /// <returns></returns>
        public async Task<GetOrderStatisticsResponse> GetOrderStatistics(int category, DateTime startTime, DateTime endTime)
        {
            switch (category)
            {
                case 1:
                    return await GetOrderSecondsStatistics();
                case 2:
                    return await GetOrderMinutesStatistics(startTime, endTime);
                case 3:
                    return await GetOrderHoursStatistics(startTime, endTime);
                default:
                    return await GetOrderDaysStatistics(startTime, endTime);
            }
        }


        /// <summary>
        /// 按秒查询统计计数 每10秒统计一次
        /// </summary>
        /// <returns></returns>
        public async Task<GetOrderStatisticsResponse> GetOrderSecondsStatistics()
        {
            GetOrderStatisticsResponse result = new GetOrderStatisticsResponse();
            var resultData = new List<OrderStatisticModel>();
            int seconds = 200;//200秒
            var endTime = DateTime.Parse(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
            if (!endTime.Second.ToString().EndsWith("0"))
            {
                int s = endTime.Second < 10 ? endTime.Second : int.Parse(endTime.Second.ToString().Substring(1));
                endTime = endTime.AddSeconds(-s);
            }
            var startTime = endTime.AddSeconds(-seconds);
            var list = await orderStatisticSecondsRepo.GetListAsync(x => x.Time >= startTime && x.Time <= endTime/* && x.ParkOrderStatus == status*/);
            //四种状态
            for (int t = 1; t <= 4; t++)
            {
                for (int i = seconds; i >= 0; i -= 10)
                {
                    var model = new OrderStatisticModel { ParkOrderStatus = t };
                    var time = endTime.AddSeconds(-i).ToString("yyyy-MM-dd HH:mm:ss");
                    var entity = list.FirstOrDefault(x => x.Time.ToString("yyyy-MM-dd HH:mm:ss") == time && x.ParkOrderStatus == t);
                    if (entity != null)
                    {
                        model.Count = entity.Count;
                    }
                    model.Time = time;
                    resultData.Add(model);
                }
            }
            result.Data = resultData;
            return result;
        }

        /// <summary>
        /// 按分钟查询统计计数
        /// </summary>
        /// <returns></returns>
        public async Task<GetOrderStatisticsResponse> GetOrderMinutesStatistics(DateTime startTime, DateTime endTime)
        {
            GetOrderStatisticsResponse result = new GetOrderStatisticsResponse();
            var resultData = new List<OrderStatisticModel>();
            DateTime _startTime = DateTime.Parse(startTime.ToString("yyyy-MM-dd HH:mm:00"));
            DateTime _endTime = DateTime.Parse(endTime.ToString("yyyy-MM-dd HH:mm:00"));
            //测试代码
            //startTime = DateTime.Parse(DateTime.Now.ToString("2020-04-29 09:45:00"));
            //endTime = DateTime.Parse(DateTime.Now.ToString("2020-04-29 09:55:59"));
            int minutes = 60;//60分钟
            minutes = (int)(_endTime - _startTime).TotalMinutes;
            //var endTime = DateTime.Parse(DateTime.Now.AddMinutes(1).ToString("yyyy-MM-dd HH:mm:00"));
            //var startTime = endTime.AddMinutes(-minutes);
            var list = await orderStatisticMinutesRepo.GetListAsync(x => x.Time >= _startTime && x.Time <= _endTime/* && x.ParkOrderStatus == status*/);
            //四种状态
            for (int status = 1; status <= 4; status++)
            {
                for (int i = minutes; i >= 0; i--)
                {
                    var model = new OrderStatisticModel { ParkOrderStatus = status };
                    var time = _endTime.AddMinutes(-i).ToString("yyyy-MM-dd HH:mm:00");
                    var entity = list.FirstOrDefault(x => x.Time.ToString("yyyy-MM-dd HH:mm:ss") == time && x.ParkOrderStatus == status);
                    if (entity != null)
                    {
                        model.Count = entity.Count;
                    }
                    model.Time = time;
                    resultData.Add(model);
                }
            }
            result.Data = resultData;
            return result;
        }

        /// <summary>
        /// 按小时查询统计计数
        /// </summary>
        /// <returns></returns>
        public async Task<GetOrderStatisticsResponse> GetOrderHoursStatistics(DateTime startTime, DateTime endTime)
        {
            GetOrderStatisticsResponse result = new GetOrderStatisticsResponse();
            var resultData = new List<OrderStatisticModel>();
            DateTime _startTime = DateTime.Parse(startTime.ToString("yyyy-MM-dd HH:00:00"));
            DateTime _endTime = DateTime.Parse(endTime.ToString("yyyy-MM-dd HH:00:00"));
            int hours = 24;//24小时
            hours = (int)(_endTime - _startTime).TotalHours;
            //var endTime = DateTime.Parse(DateTime.Now.AddHours(1).ToString("yyyy-MM-dd HH:00:00"));
            //var startTime = endTime.AddHours(-hours);
            var list = await orderStatisticHoursRepo.GetListAsync(x => x.Time >= _startTime && x.Time <= _endTime /*&& x.ParkOrderStatus == status*/);
            //四种状态
            for (int status = 1; status <= 4; status++)
            {
                for (int i = hours; i >= 0; i--)
                {
                    var model = new OrderStatisticModel { ParkOrderStatus = status };
                    var time = _endTime.AddHours(-i).ToString("yyyy-MM-dd HH:00:00");
                    var entity = list.FirstOrDefault(x => x.Time.ToString("yyyy-MM-dd HH:mm:ss") == time && x.ParkOrderStatus == status);
                    if (entity != null)
                    {
                        model.Count = entity.Count;
                    }
                    model.Time = time;
                    resultData.Add(model);
                }
            }
            result.Data = resultData;
            return result;
        }

        /// <summary>
        /// 按天查询统计计数
        /// </summary>
        /// <returns></returns>
        public async Task<GetOrderStatisticsResponse> GetOrderDaysStatistics(DateTime startTime, DateTime endTime)
        {
            GetOrderStatisticsResponse result = new GetOrderStatisticsResponse();
            var resultData = new List<OrderStatisticModel>();
            DateTime _startTime = DateTime.Parse(startTime.ToString("yyyy-MM-dd 00:00:00"));
            DateTime _endTime = DateTime.Parse(endTime.ToString("yyyy-MM-dd 00:00:00"));
            int days = 30;//30天
            days = (int)(_endTime - _startTime).TotalDays;
            //var endTime = DateTime.Parse(DateTime.Now.AddDays(1).ToString("yyyy-MM-dd 00:00:00"));
            //var startTime = endTime.AddDays(-days);
            var list = await orderStatisticDaysRepo.GetListAsync(x => x.Time >= _startTime && x.Time <= _endTime /*&& x.ParkOrderStatus == status*/);
            //四种状态
            for (int status = 1; status <= 4; status++)
            {
                for (int i = days; i >= 0; i--)
                {
                    var model = new OrderStatisticModel { ParkOrderStatus = status };
                    var time = _endTime.AddDays(-i).ToString("yyyy-MM-dd 00:00:00");
                    var entity = list.FirstOrDefault(x => x.Time.ToString("yyyy-MM-dd HH:mm:ss") == time && x.ParkOrderStatus == status);
                    if (entity != null)
                    {
                        model.Count = entity.Count;
                    }
                    model.Time = time;
                    resultData.Add(model);
                }
            }
            result.Data = resultData;
            return result;
        }

        private static ParkOrderStatus GetOrderStatus(int status)
        {
            ParkOrderStatus parkOrderStatus = ParkOrderStatus.WaitPay;
            if (status == 2)
                parkOrderStatus = ParkOrderStatus.Payed;
            else if (status == 3)
                parkOrderStatus = ParkOrderStatus.Success;
            else if (status == 4)
                parkOrderStatus = ParkOrderStatus.Fail;
            return parkOrderStatus;
        }
    }
}
