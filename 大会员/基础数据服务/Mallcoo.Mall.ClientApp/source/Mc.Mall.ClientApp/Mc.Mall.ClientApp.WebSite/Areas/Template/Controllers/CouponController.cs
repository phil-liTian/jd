using Mc.CardVoucher.ContractModel;
using Mc.Mobile.WebSite.Util;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Xml;

namespace Mc.Mall.ClientApp.WebSite.Areas.Template.Controllers
{
    public class CouponController : Controller
    {
        public ActionResult Details(Models.CouponInfoModel cim)
        {

            List<DailyPartTime> dptlist = new List<DailyPartTime>();
            if (cim.Week!=null)
            {
                for (int i = 0; i < cim.Week.Length; i++)
                {
                    if (cim.TimeBegin != null && cim.TimeBegin.Length > 0)
                    {
                        dptlist.Add(new DailyPartTime() { Week = cim.Week[i], TimeBegin = cim.TimeBegin[i], TimeEnd = cim.TimeEnd[i] });
                    }
                    else
                    {
                        dptlist.Add(new DailyPartTime() { Week = cim.Week[i] });
                    }
                }
            }
           
            cim.DPTList = dptlist;
            ViewBag.JsonData = JsonConvert.SerializeObject(cim);
            Dictionary<string, string> shoplistdic = new Dictionary<string, string>();
            if (cim.ShopListDic != null)
            {
                for (int i = 0; i < cim.ShopListDic.Length; i++)
                {
                    try
                    {
                        shoplistdic.Add(cim.ShopListDic[i].Split(':')[0], cim.ShopListDic[i].Split(':')[1]);
                    }
                    catch (Exception)
                    {
                        shoplistdic[cim.ShopListDic[i].Split(':')[0]] = shoplistdic[cim.ShopListDic[i].Split(':')[0]] + "、" + cim.ShopListDic[i].Split(':')[1];

                    }

                }
            }
            List<Mc.CardVoucher.ContractModel.DailyPartTime> dptList = new List<Mc.CardVoucher.ContractModel.DailyPartTime>();
            Mc.CardVoucher.ContractModel.DailyPartTime dpt;
            foreach (var item in cim.DPTList)
            {
                dpt = new Mc.CardVoucher.ContractModel.DailyPartTime();
                dpt.Week = item.Week;
                dpt.TimeBegin = new TimeSpan(item.TimeBegin.Hours, item.TimeBegin.Minutes, 0);
                dpt.TimeEnd = new TimeSpan(item.TimeEnd.Hours, item.TimeEnd.Minutes, 59);
                dptList.Add(dpt);
            }          
            cim.DPTList = dptList;
            cim.PartTime = GetPartTime(cim.PartTimeList, cim.DPTList);
            ViewBag.Data = cim;
            ViewBag.ShopListDic = shoplistdic;
            
            ViewBag.SiteDomain_Res = BasicWebConfig.SiteDomain_Res;
            var url = Request.Url;
            ViewBag.SiteDomain_Current = string.Format("{0}://{1}", url.Scheme, url.Host);

            //ViewBag.SiteDomain_Lapp_Standard = WebConfig.SiteDomain_Lapp_Standard;
            HttpContext.Response.AppendHeader("Access-Control-Allow-Origin", "*");
            return View();
        }

        #region 获取时段

        /// <summary>
        /// 获取时段
        /// </summary>
        /// <param name="PartTimeList">每周可用时段</param>
        /// <param name="DPTList">每日可用时段</param>
        /// <returns></returns>
        private string GetPartTime(List<int> PartTimeList, List<DailyPartTime> DPTList)
        {
            string msg = string.Empty;

            if (PartTimeList.Count == 7 && PartTimeList.Contains(1) && PartTimeList.Contains(2) && PartTimeList.Contains(3) && PartTimeList.Contains(4) && PartTimeList.Contains(5) && PartTimeList.Contains(6) && PartTimeList.Contains(7))
            {
                msg = "周一至周日";
            }

            if (PartTimeList.Count == 6 && PartTimeList.Contains(1) && PartTimeList.Contains(2) && PartTimeList.Contains(3) && PartTimeList.Contains(4) && PartTimeList.Contains(5) && PartTimeList.Contains(6))
            {
                msg = "周一至周六";
            }

            if (PartTimeList.Count == 5 && PartTimeList.Contains(1) && PartTimeList.Contains(2) && PartTimeList.Contains(3) && PartTimeList.Contains(4) && PartTimeList.Contains(5))
            {
                msg = "周一至周五";
            }

            if (PartTimeList.Count == 4 && PartTimeList.Contains(1) && PartTimeList.Contains(2) && PartTimeList.Contains(3) && PartTimeList.Contains(4))
            {
                msg = "周一至周四";
            }


            if (PartTimeList.Count == 3 && PartTimeList.Contains(1) && PartTimeList.Contains(2) && PartTimeList.Contains(3))
            {
                msg = "周一至周三";
            }

            if (DPTList.Count > 0 && !string.IsNullOrEmpty(msg))
            {
                foreach (var item in DPTList.FindAll(x => x.Week == 1))
                {
                    msg += string.Format("  {0}:{1} - {2}:{3}、", item.TimeBegin.Hours.ToString().PadLeft(2, '0'), item.TimeBegin.Minutes.ToString().PadLeft(2, '0'), item.TimeEnd.Hours.ToString().PadLeft(2, '0'), item.TimeEnd.Minutes.ToString().PadLeft(2, '0'));
                }
                return msg.Substring(0, msg.Length - 1);
            }

            string PartTime = "";
            int week = 0;

            if (PartTimeList.Contains(1))
            {
                PartTime += PartTime == "" ? "周一" : "、周一";
                week = 1;
            }
            if (PartTimeList.Contains(2))
            {
                PartTime += PartTime == "" ? "周二" : "、周二";
                week = 2;
            }
            if (PartTimeList.Contains(3))
            {
                PartTime += PartTime == "" ? "周三" : "、周三";
                week = 3;
            }
            if (PartTimeList.Contains(4))
            {
                PartTime += PartTime == "" ? "周四" : "、周四";
                week = 4;
            }
            if (PartTimeList.Contains(5))
            {
                PartTime += PartTime == "" ? "周五" : "、周五";
                week = 5;
            }
            if (PartTimeList.Contains(6))
            {
                PartTime += PartTime == "" ? "周六" : "、周六";
                week = 6;
            }
            if (PartTimeList.Contains(7))
            {
                PartTime += PartTime == "" ? "周日" : "、周日";
                week = 7;
            }

            if (DPTList.Count > 0)
            {
                foreach (var item in DPTList.FindAll(x => x.Week == week))
                {
                    PartTime += string.Format("  {0}:{1} - {2}:{3}、", item.TimeBegin.Hours.ToString().PadLeft(2, '0'), item.TimeBegin.Minutes.ToString().PadLeft(2, '0'), item.TimeEnd.Hours.ToString().PadLeft(2, '0'), item.TimeEnd.Minutes.ToString().PadLeft(2, '0'));
                }
                PartTime = PartTime.Substring(0, PartTime.Length - 1);
            }

            return PartTime;
        }

        #endregion
    }
}