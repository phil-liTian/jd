using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using WuYue.BI.ContractModel.MP;

namespace WuYue.BI.Api.Util
{
    public static class Extension
    {
        public static DateTime GetMonDay(this DateTime dateTime)
        {
            DateTime temp = new DateTime(dateTime.Year, dateTime.Month, dateTime.Day);
            int count = dateTime.DayOfWeek - DayOfWeek.Monday;
            if (count == -1) count = 6;
            return temp.AddDays(-count);
        }

        public static DateTime GetSunDay(this DateTime dateTime)
        {
            DateTime temp = new DateTime(dateTime.Year, dateTime.Month, dateTime.Day);
            int count = dateTime.DayOfWeek - DayOfWeek.Sunday;
            if (count != 0) count = 7 - count;

            return temp.AddDays(count);
        }

        public static DateTime GetMonDay(this string dateTime)
        {
            return DateTime.Parse(dateTime).GetMonDay();
        }
        public static DateTime GetSunDay(this string dateTime)
        {
            return DateTime.Parse(dateTime).GetSunDay();
        }

        public static DateTime ToDateTime(this string date)
        {
            return DateTime.Parse(date);
        }

        /// <summary>
        /// 格式化时间格式，与前端保持一致
        /// </summary>
        /// <param name="request"></param>
        /// <param name="date"></param>
        /// <returns></returns>
        public static string ExportFormatDate(this string date, BaseBIAPIRequest request)
        {
            DateTime dateTime = DateTime.Parse(date);
            switch (request.DateType)
            {
                case "week":
                    var monday = dateTime.GetMonDay();
                    var sunDay = monday.AddDays(6);
                    return $"{(monday > request.StartDateTime ? monday : request.StartDateTime).Value.ToString("yyyy-MM-dd") }~{(sunDay < request.EndDateTime ? sunDay : request.EndDateTime).Value.ToString("yyyy-MM-dd") }";
                case "month":
                    var monthStart = dateTime.ToString("yyyy-MM-01").ToDateTime();
                    var monthEnd = monthStart.AddMonths(1).AddDays(-1);
                    return $"{(monthStart > request.StartDateTime ? monthStart : request.StartDateTime).Value.ToString("yyyy-MM-dd") }~{(monthEnd < request.EndDateTime ? monthEnd : request.EndDateTime).Value.ToString("yyyy-MM-dd") }";
                case "year":
                    var yearStart = dateTime.ToString("yyyy-01-01").ToDateTime();
                    var yearEnd = dateTime.ToString("yyyy-12-31").ToDateTime();
                    return $"{(yearStart > request.StartDateTime ? yearStart : request.StartDateTime).Value.ToString("yyyy-MM-dd") }~{(yearEnd < request.EndDateTime ? yearEnd : request.EndDateTime).Value.ToString("yyyy-MM-dd") }";
            }
            return date;
        }

        /// <summary>
        /// Url解码
        /// </summary>
        /// <param name="inString"></param>
        /// <returns></returns>
        public static string UrlDecode(this string inString)
        {
            return System.Web.HttpUtility.UrlDecode(inString);
        }
    }
}