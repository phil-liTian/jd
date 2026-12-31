using Mc.OpenPlatform.Entity;
using Mc.OpenPlatform.Entity.Log;
using Mc.OpenPlatform.MP.Repository;
using System.Globalization;

namespace Mc.OpenPlatform.MP.Service
{
    /// <summary>
    /// 按水位从 ES 汇总一个已结束小时的请求次数，覆盖写入 OpenAPICallStat。
    /// 由 TSP 调用，不在进程内定时执行。
    /// </summary>
    public class OpenAPICallStatService
    {
        private const string HourFormat = "yyyyMMddHH";
        private static readonly TimeZoneInfo BeijingZone = ResolveBeijingZone();

        /// <summary>
        /// 查询已写入的调用量。未传时间时默认查北京时间今天。
        /// </summary>
        public async Task<OpenAPICallStatPageResult> GetPageAsync(string startTime, string endTime, string appId, string apiName, int pageIndex, int pageSize)
        {
            var statRepo = RepositoryContainer.Resolve<OpenAPICallStatRepositoryAsync>();
            var cursorRepo = RepositoryContainer.Resolve<OpenAPICallStatCursorRepositoryAsync>();
            var cursor = await cursorRepo.GetCursorAsync();
            ResolveQueryHours(startTime, endTime, out var startHour, out var endHour, out var endExclusive, out var rangeText);
            var page = await statRepo.GetPageAsync(startHour, endHour, endExclusive, appId, apiName, pageIndex, pageSize);
            return new OpenAPICallStatPageResult
            {
                List = page.Item1,
                RecordCount = page.Item2,
                CallCount = page.Item3,
                LastSealedHour = cursor == null ? string.Empty : cursor.LastSealedHour,
                RangeText = rangeText
            };
        }

        public async Task<OpenAPICallStatBuildResult> BuildAsync()
        {
            var cursorRepo = RepositoryContainer.Resolve<OpenAPICallStatCursorRepositoryAsync>();
            var statRepo = RepositoryContainer.Resolve<OpenAPICallStatRepositoryAsync>();
            var latest = LatestSealableHour(1);
            var cursor = await cursorRepo.GetOrCreateAsync(FormatHour(latest.AddHours(-1)));
            latest = LatestSealableHour(cursor.LagHours);

            if (!TryGetNextHour(cursor.LastSealedHour, latest, out var nextHour, out var error))
            {
                return error == null ? Idle(cursor.LastSealedHour) : Fail(cursor.LastSealedHour, error);
            }

            var locked = await cursorRepo.TryLockAsync(FormatHour(nextHour));
            if (locked == null)
            {
                return Busy(cursor.LastSealedHour);
            }

            try
            {
                latest = LatestSealableHour(locked.LagHours);
                if (!TryGetNextHour(locked.LastSealedHour, latest, out nextHour, out error))
                {
                    await cursorRepo.ReleaseAsync(locked.LockToken, error);
                    return error == null ? Idle(locked.LastSealedHour) : Fail(locked.LastSealedHour, error);
                }

                var hourKey = FormatHour(nextHour);
                var reader = new OpenAPILogEsStatReader("openapilog" + nextHour.ToString("yyyyMM"));
                var buckets = await reader.AggregateRequestCountAsync(nextHour);
                var now = DateTime.Now;
                var statDate = nextHour.ToString("yyyyMMdd");
                var rows = new List<OpenAPICallStat>(buckets.Count);
                long callCount = 0;
                foreach (var bucket in buckets)
                {
                    var appId = bucket.AppID ?? string.Empty;
                    var apiName = bucket.APIName ?? string.Empty;
                    callCount += bucket.CallCount;
                    rows.Add(new OpenAPICallStat
                    {
                        ID = hourKey + "\u001f" + appId + "\u001f" + apiName,
                        AppID = appId,
                        APIName = apiName,
                        StatHour = hourKey,
                        StatDate = statDate,
                        CallCount = bucket.CallCount,
                        UpdateTime = now
                    });
                }

                await statRepo.ReplaceHourAsync(hourKey, rows);
                await cursorRepo.SealAsync(locked.LockToken, hourKey);
                return new OpenAPICallStatBuildResult
                {
                    Processed = true,
                    StatHour = hourKey,
                    LastSealedHour = hourKey,
                    RowCount = rows.Count,
                    CallCount = callCount
                };
            }
            catch (Exception ex)
            {
                var message = string.IsNullOrWhiteSpace(ex.Message) ? "汇总失败" : ex.Message;
                if (message.Length > 800)
                {
                    message = message.Substring(0, 800);
                }
                try
                {
                    await cursorRepo.ReleaseAsync(locked.LockToken, message);
                }
                catch
                {
                    // 释放失败时租约到期后允许下一次调用接手。
                }
                return Fail(locked.LastSealedHour, message);
            }
        }

        private static bool TryGetNextHour(string lastSealedHour, DateTime latest, out DateTime nextHour, out string error)
        {
            nextHour = default;
            error = null;
            if (string.IsNullOrWhiteSpace(lastSealedHour)
                || !DateTime.TryParseExact(lastSealedHour, HourFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out var last))
            {
                error = "水位小时格式不正确";
                return false;
            }

            nextHour = last.AddHours(1);
            return nextHour <= latest;
        }

        /// <summary>
        /// 当前北京时间所在小时减去滞后小时。LagHours=1 时，21 点只封闭到 20 点。
        /// </summary>
        private static DateTime LatestSealableHour(int lagHours)
        {
            if (lagHours < 1)
            {
                lagHours = 1;
            }
            var now = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, BeijingZone);
            var currentHour = new DateTime(now.Year, now.Month, now.Day, now.Hour, 0, 0);
            return currentHour.AddHours(-lagHours);
        }

        private static string FormatHour(DateTime hour)
        {
            return hour.ToString(HourFormat);
        }

        private static void ResolveQueryHours(string startTime, string endTime, out string startHour, out string endHour, out bool endExclusive, out string rangeText)
        {
            var now = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, BeijingZone);
            var start = new DateTime(now.Year, now.Month, now.Day);
            var end = start.AddDays(1);
            if (DateTime.TryParse(startTime, out var parsedStart))
            {
                start = parsedStart;
            }
            if (DateTime.TryParse(endTime, out var parsedEnd))
            {
                end = parsedEnd;
            }
            if (end < start)
            {
                var swap = start;
                start = end;
                end = swap;
            }

            startHour = start.ToString(HourFormat);
            endHour = end.ToString(HourFormat);
            endExclusive = end.Minute == 0 && end.Second == 0 && end.Millisecond == 0;
            rangeText = start.ToString("yyyy-MM-dd HH:mm:ss") + " ~ " + end.ToString("yyyy-MM-dd HH:mm:ss");
        }

        private static TimeZoneInfo ResolveBeijingZone()
        {
            try
            {
                return TimeZoneInfo.FindSystemTimeZoneById("China Standard Time");
            }
            catch (TimeZoneNotFoundException)
            {
                return TimeZoneInfo.FindSystemTimeZoneById("Asia/Shanghai");
            }
        }

        private static OpenAPICallStatBuildResult Idle(string lastSealedHour)
        {
            return new OpenAPICallStatBuildResult
            {
                LastSealedHour = lastSealedHour,
                Message = "当前没有可封闭的小时"
            };
        }

        private static OpenAPICallStatBuildResult Busy(string lastSealedHour)
        {
            return new OpenAPICallStatBuildResult
            {
                Busy = true,
                LastSealedHour = lastSealedHour,
                Message = "统计任务执行中"
            };
        }

        private static OpenAPICallStatBuildResult Fail(string lastSealedHour, string message)
        {
            return new OpenAPICallStatBuildResult
            {
                Failed = true,
                LastSealedHour = lastSealedHour,
                Message = message
            };
        }
    }

    /// <summary>
    /// 调用量分页查询结果。
    /// </summary>
    public class OpenAPICallStatPageResult
    {
        public List<OpenAPICallStat> List { get; set; } = new List<OpenAPICallStat>();
        public long RecordCount { get; set; }
        public long CallCount { get; set; }
        public string LastSealedHour { get; set; } = string.Empty;
        public string RangeText { get; set; } = string.Empty;
    }

    /// <summary>
    /// 一次汇总的执行结果。
    /// </summary>
    public class OpenAPICallStatBuildResult
    {
        public bool Processed { get; set; }
        public bool Busy { get; set; }
        public bool Failed { get; set; }
        public string Message { get; set; } = string.Empty;
        public string StatHour { get; set; } = string.Empty;
        public string LastSealedHour { get; set; } = string.Empty;
        public int RowCount { get; set; }
        public long CallCount { get; set; }
    }
}
