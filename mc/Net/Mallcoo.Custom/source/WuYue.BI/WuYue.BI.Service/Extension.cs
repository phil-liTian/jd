using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using WuYue.BI.ContractModel.BI;
using WuYue.BI.ContractModel.MP;

namespace WuYue.BI.Service
{
    public static class Extension
    {
        /// <summary>
        /// 获取周一
        /// </summary>
        /// <param name="dateTime"></param>
        /// <returns></returns>
        public static DateTime GetMonDay(this DateTime dateTime)
        {
            DateTime temp = new DateTime(dateTime.Year, dateTime.Month, dateTime.Day);
            int count = dateTime.DayOfWeek - DayOfWeek.Monday;
            if (count == -1) count = 6;
            return temp.AddDays(-count);
        }
        /// <summary>
        /// 获取周日
        /// </summary>
        /// <param name="dateTime"></param>
        /// <returns></returns>
        public static DateTime GetSunDay(this DateTime dateTime)
        {
            DateTime temp = new DateTime(dateTime.Year, dateTime.Month, dateTime.Day);
            int count = dateTime.DayOfWeek - DayOfWeek.Sunday;
            if (count != 0) count = 7 - count;

            return temp.AddDays(count);
        }

        /// <summary>
        /// 获取周一
        /// </summary>
        /// <param name="dateTime"></param>
        /// <returns></returns>
        public static DateTime GetMonDay(this string dateTime)
        {
            return DateTime.Parse(dateTime).GetMonDay();
        }
        /// <summary>
        /// 获取周日
        /// </summary>
        /// <param name="dateTime"></param>
        /// <returns></returns>
        public static DateTime GetSunDay(this string dateTime)
        {
            return DateTime.Parse(dateTime).GetSunDay();
        }


        /// <summary>
        /// 获取此月第一天
        /// </summary>
        /// <param name="dateTime"></param>
        /// <returns></returns>
        public static DateTime GetMonthFirstDay(this DateTime dateTime)
        {
            DateTime temp = new DateTime(dateTime.Year, dateTime.Month, 1);
            return temp;
        }
        /// <summary>
        /// 获取此月最后一天
        /// </summary>
        /// <param name="dateTime"></param>
        /// <returns></returns>
        public static DateTime GetMonthLastDay(this DateTime dateTime)
        {
            DateTime temp = dateTime.GetMonthFirstDay().AddMonths(1).AddDays(-1);
            return temp;
        }


        public static DateTime ToDateTime(this string date)
        {
            return DateTime.Parse(date);
        }

        public static string ToDateString(this DateTime date)
        {
            return date.ToString("yyyy-MM-dd");
        }

        /// <summary>
        /// 利用Json.NET克隆
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="obj"></param>
        /// <returns></returns>
        public static T CloneBIRequest<T>(this T obj) where T : BIRequest
        {
            string _t = JsonConvert.SerializeObject(obj);
            var res = JsonConvert.DeserializeObject<T>(_t);
            if (res.SelectedGroups != null)
            {
                res.SelectedGroups = res.SelectedGroups.GroupBy(o => o.Code).Select(o => o.First()).ToList();
            }
            res.FilterConditions = obj.FilterConditions;
            //if (res.FilterConditions != null)
            //{
            //    res.FilterConditions = res.FilterConditions.GroupBy(o => o.Code).Select(o => o.First()).ToList();
            //    foreach (var item in res.FilterConditions)
            //    {
            //        item.Conditions = item.Conditions.GroupBy(o => o.Code).Select(o => o.First()).ToList();
            //    }
            //}
            return res;
        }

    }
}