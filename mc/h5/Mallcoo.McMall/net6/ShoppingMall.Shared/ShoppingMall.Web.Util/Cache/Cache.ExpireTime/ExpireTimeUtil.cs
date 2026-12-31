using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Web.Util.Cache.Cache.ExpireTime
{
    //
    // 摘要:
    //     过期时间帮助类
    public class ExpireTimeUtil
    {
        //
        // 摘要:
        //     缓存设定间隔及其对应的所有间隔数 例：假设设定间隔为10分钟，则期对应的所有分钟间隔为：0 10 20 30 40 50 key：intervalType_interval
        //     value：interval List
        private static readonly ConcurrentDictionary<string, List<int>> allIntervalDic = new ConcurrentDictionary<string, List<int>>();

        //
        // 摘要:
        //     缓存设定间隔字段的Key模板
        private const string INTERVAL_DIC_KEY_FORMAT = "{0}_{1}";

        public static DateTime GetNextExpireTime(int interval, IntervalType intervalType, DateTime? settingTime = null)
        {
            CheckParams(interval, intervalType, settingTime);
            return intervalType switch
            {
                IntervalType.Second => GetNextExpireTimeBySecond(interval, settingTime),
                IntervalType.Minute => GetNextExpireTimeByMinute(interval, settingTime),
                IntervalType.Hour => GetNextExpireTimeByHour(interval, settingTime),
                _ => GetNextExpireTimeByMinute(interval, settingTime),
            };
        }

        public static double GetNextExpireMinute(int interval, IntervalType intervalType, DateTime? settingTime = null)
        {
            CheckParams(interval, intervalType, settingTime);
            return intervalType switch
            {
                IntervalType.Second => GetNextExpireMinuteBySecond(interval, settingTime),
                IntervalType.Minute => GetNextExpireMinuteByMinute(interval, settingTime),
                IntervalType.Hour => GetNextExpireMinuteByHour(interval, settingTime),
                _ => GetNextExpireMinuteByMinute(interval, settingTime),
            };
        }

        private static void CheckParams(int interval, IntervalType intervalType, DateTime? settingTime)
        {
            if (interval <= 0)
            {
                throw new ArgumentException("设定的间隔数必须大于0");
            }

            if (intervalType <= IntervalType.None || intervalType > IntervalType.Hour)
            {
                throw new ArgumentException("未找到对应间隔类别");
            }
        }

        //
        // 摘要:
        //     获取下一次过期时间（指定秒钟间隔）（适用于需要设置“DateTime”的场景）
        //
        // 参数:
        //   interval:
        //     设定的间隔秒钟数
        //
        //   settingTime:
        //     设定时间（如果不传，则为当前时间，建议不传）
        //
        // 返回结果:
        //     下一次过期时间
        //
        // 异常:
        //   T:System.ArgumentException:
        //     当给定的 interval 小于等于 0 时，会触发此错误
        private static DateTime GetNextExpireTimeBySecond(int interval, DateTime? settingTime = null)
        {
            DateTime dateTime = settingTime ?? DateTime.Now;
            dateTime = dateTime.AddMilliseconds(-dateTime.Millisecond);
            int nextInterval = GetNextInterval(dateTime, interval, IntervalType.Second);
            if (nextInterval > 0)
            {
                return dateTime.AddSeconds(nextInterval - dateTime.Second);
            }

            return dateTime.AddMinutes(1.0).AddSeconds(-dateTime.Second);
        }

        //
        // 摘要:
        //     获取下一次过期需要多少分钟（指定秒钟间隔）（适用于需要“设置多少分钟后过期”的场景）
        //
        // 参数:
        //   interval:
        //     设定的间隔秒钟数
        //
        //   settingTime:
        //     设定时间（如果不传，则为当前时间，建议不传）
        //
        // 返回结果:
        //     下一次过期时间
        //
        // 异常:
        //   T:System.ArgumentException:
        //     当给定的 interval 小于等于 0 时，会触发此错误
        private static double GetNextExpireMinuteBySecond(int interval, DateTime? settingTime = null)
        {
            DateTime now = DateTime.Now;
            DateTime nextExpireTimeBySecond = GetNextExpireTimeBySecond(interval, settingTime);
            return (nextExpireTimeBySecond - now).TotalMinutes;
        }

        //
        // 摘要:
        //     获取下一次过期时间（指定分钟间隔）（适用于需要设置“DateTime”的场景）
        //
        // 参数:
        //   interval:
        //     设定的间隔分钟数
        //
        //   settingTime:
        //     设定时间（如果不传，则为当前时间，建议不传）
        //
        // 返回结果:
        //     下一次过期时间
        //
        // 异常:
        //   T:System.ArgumentException:
        //     当给定的 interval 小于等于 0 时，会触发此错误
        private static DateTime GetNextExpireTimeByMinute(int interval, DateTime? settingTime = null)
        {
            DateTime useTime = GetUseTime(settingTime);
            int nextInterval = GetNextInterval(useTime, interval, IntervalType.Minute);
            if (nextInterval > 0)
            {
                return useTime.AddMinutes(nextInterval - useTime.Minute);
            }

            return useTime.AddHours(1.0).AddMinutes(-useTime.Minute);
        }

        //
        // 摘要:
        //     获取下一次过期需要多少分钟（指定分钟间隔）（适用于需要“设置多少分钟后过期”的场景）
        //
        // 参数:
        //   interval:
        //     设定的间隔分钟数
        //
        //   settingTime:
        //     设定时间（如果不传，则为当前时间，建议不传）
        //
        // 返回结果:
        //     下一次过期时间
        //
        // 异常:
        //   T:System.ArgumentException:
        //     当给定的 interval 小于等于 0 时，会触发此错误
        private static double GetNextExpireMinuteByMinute(int interval, DateTime? settingTime = null)
        {
            DateTime now = DateTime.Now;
            DateTime nextExpireTimeByMinute = GetNextExpireTimeByMinute(interval, settingTime);
            return (nextExpireTimeByMinute - now).TotalMinutes;
        }

        //
        // 摘要:
        //     获取下一次过期时间（指定小时间隔）（适用于需要设置“DateTime”的场景）
        //
        // 参数:
        //   interval:
        //     设定的间隔小时数
        //
        //   settingTime:
        //     设定时间（如果不传，则为当前时间，建议不传）
        //
        // 返回结果:
        //     下一次过期时间
        //
        // 异常:
        //   T:System.ArgumentException:
        //     当给定的 interval 小于等于 0 时，会触发此错误
        private static DateTime GetNextExpireTimeByHour(int interval, DateTime? settingTime = null)
        {
            DateTime useTime = GetUseTime(settingTime);
            useTime = useTime.AddMinutes(-useTime.Minute);
            int nextInterval = GetNextInterval(useTime, interval, IntervalType.Hour);
            if (nextInterval > 0)
            {
                return useTime.AddHours(nextInterval - useTime.Hour);
            }

            return useTime.AddDays(1.0).AddHours(-useTime.Hour);
        }

        //
        // 摘要:
        //     获取下一次过期需要多少分钟（指定小时间隔）（适用于需要“设置多少分钟后过期”的场景）
        //
        // 参数:
        //   interval:
        //     设定的间隔小时数
        //
        //   settingTime:
        //     设定时间（如果不传，则为当前时间，建议不传）
        //
        // 返回结果:
        //     下一次过期需要的分钟数
        //
        // 异常:
        //   T:System.ArgumentException:
        //     当给定的 interval 小于等于 0 时，会触发此错误
        private static double GetNextExpireMinuteByHour(int interval, DateTime? settingTime = null)
        {
            DateTime now = DateTime.Now;
            DateTime nextExpireTimeByHour = GetNextExpireTimeByHour(interval, settingTime);
            return (nextExpireTimeByHour - now).TotalMinutes;
        }

        //
        // 摘要:
        //     获取设定时间
        //
        // 参数:
        //   settingTime:
        private static DateTime GetUseTime(DateTime? settingTime)
        {
            DateTime dateTime = settingTime ?? DateTime.Now;
            return dateTime.AddSeconds(-dateTime.Second).AddMilliseconds(-dateTime.Millisecond);
        }

        //
        // 摘要:
        //     获取下一次过期的间隔数
        //
        // 参数:
        //   useTime:
        //     设定时间
        //
        //   interval:
        //     设定的间隔数
        //
        //   intervalType:
        //     设定类别
        //
        // 返回结果:
        //     下一次过期的间隔分钟
        private static int GetNextInterval(DateTime useTime, int interval, IntervalType intervalType)
        {
            List<int> allInterval = GetAllInterval(interval, intervalType);
            int result = 0;
            foreach (int item in allInterval)
            {
                if (item > GetNumber(useTime, intervalType))
                {
                    result = item;
                    break;
                }
            }

            return result;
        }

        //
        // 摘要:
        //     获取指定间隔类别的数字
        //
        // 参数:
        //   useTime:
        //     设定时间
        //
        //   intervalType:
        //     设定类别
        private static int GetNumber(DateTime useTime, IntervalType intervalType)
        {
            return intervalType switch
            {
                IntervalType.Second => useTime.Second,
                IntervalType.Minute => useTime.Minute,
                IntervalType.Hour => useTime.Hour,
                _ => useTime.Minute,
            };
        }

        //
        // 摘要:
        //     获取所有可使用的间隔数集合
        //
        // 参数:
        //   interval:
        //     设定的间隔数
        //
        //   intervalType:
        //     设定类别
        //
        // 返回结果:
        //     所有可使用的分钟集合
        private static List<int> GetAllInterval(int interval, IntervalType intervalType)
        {
            string key = $"{intervalType}_{interval}";
            if (allIntervalDic.ContainsKey(key) && allIntervalDic.TryGetValue(key, out var value))
            {
                return value;
            }

            int num = 0;
            List<int> list = new List<int>(20) { num };
            for (int i = 0; i < 60; i++)
            {
                num += interval;
                if (num >= GetMaxInterval(intervalType))
                {
                    break;
                }

                list.Add(num);
            }

            allIntervalDic.TryAdd(key, list);
            return list;
        }

        //
        // 摘要:
        //     获取设定类别的最大间隔
        //
        // 参数:
        //   intervalType:
        //     设定类别
        private static int GetMaxInterval(IntervalType intervalType)
        {
            return intervalType switch
            {
                IntervalType.Second => 60,
                IntervalType.Minute => 60,
                IntervalType.Hour => 24,
                _ => 60,
            };
        }

        //
        // 摘要:
        //     测试：获取下 10 次过期时间（测试用）
        //
        // 参数:
        //   interval:
        //     设定的间隔数
        //
        //   intervalType:
        //     设定类别
        //
        //   settingTime:
        //     设定时间（如果不传，则为当前时间，建议不传）
        //
        // 返回结果:
        //     Tuple中：item1：过期时间，item2：多少分钟后过期
        public static List<Tuple<DateTime, double>> GetNext10ExpireTimeTest(int interval, IntervalType intervalType, DateTime? settingTime = null)
        {
            List<Tuple<DateTime, double>> list = new List<Tuple<DateTime, double>>(10);
            for (int i = 0; i < 10; i++)
            {
                DateTime nextExpireTime = GetNextExpireTime(interval, intervalType, settingTime);
                double nextExpireMinute = GetNextExpireMinute(interval, intervalType, settingTime);
                list.Add(new Tuple<DateTime, double>(nextExpireTime, nextExpireMinute));
                settingTime = nextExpireTime;
            }

            return list;
        }
    }
}
