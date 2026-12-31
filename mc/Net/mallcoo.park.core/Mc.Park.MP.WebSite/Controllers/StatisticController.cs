using Mc.Park.MP.WebSite.Util;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;

namespace Mc.Park.MP.WebSite.Controllers
{
    public class StatisticController : BaseController
    {
        //[CheckPermission(ParkPermission.DiscountManage)]
        public ActionResult OrderStatisticsIndex()
        {
            ViewBag.mallID = Identity.MallID;

            //ViewBag._rangeMinuteStart = DateTime.Now.AddMinutes(-60);//60分钟
            //ViewBag._rangeHourStart = DateTime.Now.AddDays(-2);//48小时
            //ViewBag._rangeDayStart = DateTime.Now.AddDays(-30);//30天
            //ViewBag._now = DateTime.Now;
            return View();
        }

        public ActionResult OrderStatisticsGetData(int category, DateTime? startTime, DateTime? endTime, int e = 2)
        {
            string err = string.Empty;
            try
            {
                var baseUrl = GetBaseUrl(e);
                var queryModel = Newtonsoft.Json.JsonConvert.SerializeObject(new
                {
                    Category = category,
                    StartTime = startTime ?? DateTime.Now,
                    EndTime = endTime ?? DateTime.Now
                });
                string response = Post(baseUrl, "ParkOrder/GetOrderStatistics", queryModel);
                var result = JsonConvert.DeserializeObject<ResultModel>(response);
                if (result.d?.Count > 0)
                {
                    var data = result.d;
                    var data1 = data.Where(x => x.ParkOrderStatus == 1).ToList();
                    var data2 = data.Where(x => x.ParkOrderStatus == 2).ToList();
                    var data3 = data.Where(x => x.ParkOrderStatus == 3).ToList();
                    var data4 = data.Where(x => x.ParkOrderStatus == 4).ToList();
                    List<string> xTimeData = null;
                    if (category == 4)
                        xTimeData = data1.Select(x => x.Time.Split(' ')[0]).ToList();
                    else if (category == 2 || category == 3)
                        xTimeData = data1.Select(x => x.Time.Substring(0, 16)).ToList();
                    else
                        xTimeData = data1.Select(x => x.Time.Split(' ')[1]).ToList();
                    List<long> yStatus1Data = data1.Select(x => x.Count).ToList();
                    List<long> yStatus2Data = data2.Select(x => x.Count).ToList();
                    List<long> yStatus3Data = data3.Select(x => x.Count).ToList();
                    List<long> yStatus4Data = data4.Select(x => x.Count).ToList();

                    return Json(new
                    {
                        success = true,
                        xTimeData = xTimeData,
                        yStatus1Data = yStatus1Data,
                        yStatus2Data = yStatus2Data,
                        yStatus3Data = yStatus3Data,
                        yStatus4Data = yStatus4Data,
                    });
                }
            }
            catch (Exception ex)
            {
                err = ex.Message;
            }
            return Json(new { success = false, err = err });
        }

        private string GetBaseUrl(int e = 2)
        {
            string baseUrl = string.Empty;
            if (WebConfig.ParkMPEnvironmentType == "0")
            {
                //baseUrl = "http://parkapi1.m-t.mallcoo.cn/";
                //baseUrl = e == 2 ? "https://m.mallcoo.cn/api/park/" : "http://park.api-t.mallcoo.cn/";
                baseUrl = "http://park.service-t.mallcoo.cn/";
            }
            else if (WebConfig.ParkMPEnvironmentType == "2")
            {
                baseUrl = "http://park.service.mallcoo.cn/";
            } 
            return baseUrl;
        }

        private string Post(string baseUrl, string method, string postdata)
        {
            // 构造Http头
            HttpHelper httpHelper = new HttpHelper();
            HttpItem httpItem = new HttpItem();

            httpItem.URL = baseUrl + method;
            httpItem.ContentType = "application/json";
            httpItem.Timeout = 5000;
            httpItem.Encoding = Encoding.UTF8;
            httpItem.PostEncoding = httpItem.Encoding;
            httpItem.Method = "Post";
            httpItem.Postdata = postdata;

            // http请求
            HttpResult response = httpHelper.GetHtml(httpItem);
            return response.Html;
        }

        class ResultModel
        {
            public long m { get; set; }

            public List<OrderStatisticData> d { get; set; }
        }
        class OrderStatisticData
        {
            public int ParkOrderStatus { get; set; }
            public string Time { get; set; }

            public long Count { get; set; }
        }
    }
}