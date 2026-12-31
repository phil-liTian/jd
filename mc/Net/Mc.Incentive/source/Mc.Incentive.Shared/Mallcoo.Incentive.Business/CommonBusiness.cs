using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Mc.Incentive.Entity;

namespace Mc.Incentive.Business
{
    /// <summary>
    /// 本项目中使用到的通用工具类
    /// </summary>
    public class CommonBusiness
    {
        /// <summary>
        /// int转十六进制
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static string ConvertHex(int value)
        {
            string s = value.ToString("X");
            return s;
        }

        #region 星期操作

        /// <summary>
        /// 获取某天或今天是星期几的数字（1是周一，2是周二……7是周天）
        /// </summary>
        /// <param name="time">需要转换的时间，若不传值，则为当前时间</param>
        /// <returns></returns>
        public static int GetDayOfWeek(DateTime? time)
        {
            if (!time.HasValue)
            {
                time = DateTime.Now;
            }
            return GetWeekInt(time.Value.DayOfWeek);
        }

        /// <summary>
        /// 获取某天或今天是星期几的数字（1是周一，2是周二……7是周天）
        /// </summary>
        /// <param name="week">需要转换的星期枚举类型</param>
        /// <returns></returns>
        public static int GetDayOfWeek(DayOfWeek week)
        {
            return GetWeekInt(week);
        }

        private static int GetWeekInt(DayOfWeek week)
        {
            switch (week)
            {
                case DayOfWeek.Monday:
                    return 1;
                case DayOfWeek.Tuesday:
                    return 2;
                case DayOfWeek.Wednesday:
                    return 3;
                case DayOfWeek.Thursday:
                    return 4;
                case DayOfWeek.Friday:
                    return 5;
                case DayOfWeek.Saturday:
                    return 6;
                case DayOfWeek.Sunday:
                    return 7;
                default:
                    return 1;
            }
        }

        /// <summary>
        /// 根据传入的星期集合，获取其对应的组合描述
        /// </summary>
        /// <param name="weekList">星期集合</param>
        /// <returns></returns>
        public static string GetWeekString(List<int> weekList)
        {
            string msg = string.Empty;
            if (weekList == null || !weekList.Any())
            {
                return msg;
            }

            #region 段落匹配
            var weekArray = weekList.Select(x => x.ToString()).ToArray();
            var weekKey = string.Join(" ", weekArray);
            Dictionary<string, string> weekName_Dic = new Dictionary<string, string>();
            weekName_Dic.Add("1 2 3 4 5 6 7", "周一至周日");
            weekName_Dic.Add("1 2 3 4 5 6", "周一至周六");
            weekName_Dic.Add("1 2 3 4 5", "周一至周五");
            weekName_Dic.Add("1 2 3 4", "周一至周四");
            weekName_Dic.Add("1 2 3", "周一至周三");
            
            weekName_Dic.Add("2 3 4 5 6 7", "周二至周日");
            weekName_Dic.Add("2 3 4 5 6", "周二至周六");
            weekName_Dic.Add("2 3 4 5", "周二至周五");
            weekName_Dic.Add("2 3 4", "周二至周四");

            weekName_Dic.Add("3 4 5 6 7", "周三至周日");
            weekName_Dic.Add("3 4 5 6", "周三至周六");
            weekName_Dic.Add("3 4 5", "周三至周五");

            weekName_Dic.Add("4 5 6 7", "周四至周日");
            weekName_Dic.Add("4 5 6", "周四至周六");

            weekName_Dic.Add("5 6 7", "周五至周日");

            weekName_Dic.Add("1 3 4 5", "周一、周三至周五");
            weekName_Dic.Add("1 3 4 5 6", "周一、周三至周六");
            weekName_Dic.Add("1 3 4 5 6 7", "周一、周三至周日");
            weekName_Dic.Add("1 3 5 6 7", "周一、周三、周五至周日");
            weekName_Dic.Add("1 4 5 6 7", "周一、周四至周日");
            weekName_Dic.Add("1 4 5 6", "周一、周四至周六");
            weekName_Dic.Add("1 5 6 7", "周一、周五至周日");
            weekName_Dic.Add("2 4 5 6 7", "周二、周四至周日");
            weekName_Dic.Add("2 4 5 6", "周二、周四至周六");
            weekName_Dic.Add("2 5 6 7", "周二、周五至周日");
            weekName_Dic.Add("3 5 6 7", "周三、周五至周日");

            weekName_Dic.Add("1 2 4 5 6", "周一、周二、周四至周六");
            weekName_Dic.Add("1 2 4 5 6 7", "周一、周二、周四至周日");
            weekName_Dic.Add("1 2 3 5 6 7", "周一至周三、周五至周日");
            weekName_Dic.Add("1 2 3 5 6", "周一至周三、周五、周六");
            weekName_Dic.Add("1 2 3 5 7", "周一至周三、周五、周日");
            weekName_Dic.Add("1 2 3 6 7", "周一至周三、周六、周日");
            weekName_Dic.Add("1 2 3 4 6 7", "周一至周四、周六、周日");
            weekName_Dic.Add("1 2 3 4 5 7", "周一至周五、周日");
            weekName_Dic.Add("1 2 5 6 7", "周一、周二、周五至周日");
            weekName_Dic.Add("1 2 3 5", "周一至周三、周五");
            weekName_Dic.Add("1 2 3 6", "周一至周三、周六");
            weekName_Dic.Add("1 2 3 7", "周一至周三、周日");

            weekName_Dic.Add("2 3 4 6 7", "周二至周四、周六、周日");
            weekName_Dic.Add("2 3 4 5 7", "周二至周五、周日");
            weekName_Dic.Add("2 3 5 6 7", "周二、周三、周五至周日");

            if (weekName_Dic.ContainsKey(weekKey))
            {
                msg = weekName_Dic[weekKey];
                return msg;
            }
            #endregion

            #region 单独匹配
            if (weekList.Contains(1))
            {
                msg += msg == "" ? "周一" : "、周一";
            }
            if (weekList.Contains(2))
            {
                msg += msg == "" ? "周二" : "、周二";
            }
            if (weekList.Contains(3))
            {
                msg += msg == "" ? "周三" : "、周三";
            }
            if (weekList.Contains(4))
            {
                msg += msg == "" ? "周四" : "、周四";
            }
            if (weekList.Contains(5))
            {
                msg += msg == "" ? "周五" : "、周五";
            }
            if (weekList.Contains(6))
            {
                msg += msg == "" ? "周六" : "、周六";
            }
            if (weekList.Contains(7))
            {
                msg += msg == "" ? "周日" : "、周日";
            }
            return msg;
            #endregion
        }

        /// <summary>
        /// 根据传入的时间段组合，获取其对应的组合描述
        /// </summary>
        /// <param name="DPTList"></param>
        /// <returns></returns>
        public static string GetDPTString(List<DailyPartTime> DPTList)
        {
            if (DPTList == null || !DPTList.Any())
            {
                return string.Empty;
            }

            StringBuilder sbMsg = new StringBuilder();
            foreach (var item in DPTList)
            {
                sbMsg.Append(string.Format("  {0}:{1} - {2}:{3}、", TimeConvertToZero(item.TimeBegin.Hours), TimeConvertToZero(item.TimeBegin.Minutes), TimeConvertToZero(item.TimeEnd.Hours), TimeConvertToZero(item.TimeEnd.Minutes)));
            }
            var msg = sbMsg.ToString();
            return msg.Substring(0, msg.Length - 1);
        }

        #endregion

        /// <summary>
        /// 转换
        /// </summary>
        /// <param name="time"></param>
        /// <returns></returns>
        private static string TimeConvertToZero(int time)
        {
            return time < 10 ? "0" + time : time.ToString();
        }


    }
}
