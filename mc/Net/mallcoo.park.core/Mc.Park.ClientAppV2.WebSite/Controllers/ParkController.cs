using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.AspNetCore.Mvc;
using Mc.Mall.Enum;
using Mc.Park.ClientApp.WebSite.Filters;
using System.Threading.Tasks;
using Mc.Mobile.WebSite.Util;
using Mc.ClientUser.Service.ContractModel;

namespace Mc.Park.ClientApp.WebSite.Controllers
{
    //[TracingLog]
    public class ParkController : BaseController
    {
        /// <summary>
        /// 停车场列表
        /// </summary>
        /// <returns></returns>
        //[Raven.AspNet.MvcExtensions.Tracing.NonTracing]
        public async Task<ActionResult> List()
        {
            var parkList = await Client.APIClient.GetInstance.GetParkIndexListAsync(new Service.ContractModel.GetParkListRequest() { MallID = MallID });
            if (parkList.Data != null && parkList.Data.Count == 1)
            {
                //return RedirectToAction("Details", new { pid = parkList.Data[0].ID });
                var url = Url.RelativeAction("Details", "Park", new
                {
                    pid = parkList.Data[0].ID
                }, Request);
                return Redirect(url);
            }

            ViewBag.ParkList = Newtonsoft.Json.JsonConvert.SerializeObject(parkList, setting);//.Replace("/r/n", "</br>");

            var verSionNumber = await Client.APIClient.GetInstance.GetVerSionNumberAsync(new Service.ContractModel.GetVerSionRequest() { MallID = MallID });
            if (verSionNumber.Data.VerSion == Enum.VerSionNumber.VerSion_3)
            {
                string url = WebConfig.SiteDomain_Park_WebSite.Replace("/a/park/", "/a/parking/") + MallID + "/home/index";
                return Redirect(url);
            }
            return View();
        }

        /// <summary>
        /// 停车场详情
        /// </summary>
        /// <returns></returns>
        public async Task<ActionResult> Details(long pid)
        {
            var parkDetail = await Client.APIClient.GetInstance.GetParkDetailAsync(new Service.ContractModel.GetParkRequest() { ParkID = pid });
            ViewBag.Title = parkDetail.Code == 1 ? parkDetail.Data.ParkName : "智能停车";
            ViewBag.ParkDetail = Newtonsoft.Json.JsonConvert.SerializeObject(parkDetail, setting);

            var verSionNumber = await Client.APIClient.GetInstance.GetVerSionNumberAsync(new Service.ContractModel.GetVerSionRequest() { MallID = MallID });
            if (verSionNumber.Data.VerSion == Enum.VerSionNumber.VerSion_3)
            {
                string url = WebConfig.SiteDomain_Park_WebSite.Replace("/a/park/", "/a/parking/") + MallID + "/home/index";
                return Redirect(url);
            }

            return View();
        }

        /// <summary>
        /// 视频寻车页
        /// </summary>
        /// <returns></returns>
        public ActionResult FindCar()
        {
            return View();
        }

        /// <summary>
        /// 获取推荐的空车位列表
        /// </summary>
        /// <param name="pid"></param>
        /// <returns></returns>
        public async Task<ActionResult> CarPlaceList(long pid)
        {
            var CarPlaceList = await Client.APIClient.GetInstance.GetCarPlaceListAsync(new Service.ContractModel.GetCarPlaceListRequest() { mallID = MallID, parkCode = pid, carPlaceNum = 1 });
            if (CarPlaceList.Code != 1)
            {
                var url = Url.RelativeAction("Error", "Error", new
                {
                    msg = string.IsNullOrEmpty(CarPlaceList.Message) ? "请求失败" : CarPlaceList.Message,
                }, Request);
                return Redirect(url);
            }
            if (CarPlaceList.Data == null || CarPlaceList.Data.Count == 0)
            {
                var url = Url.RelativeAction("Error", "Error", new
                {
                    msg = "已没有剩余空车位可预约",
                }, Request);
                return Redirect(url);
            }
            ViewBag.SpaceNo = string.Format("{0}{1}{2}", CarPlaceList.Data[0].FloorName, CarPlaceList.Data[0].AreaName, CarPlaceList.Data[0].SpaceNo);
            return View();
        }

        /// <summary>
        /// 车位预定
        /// </summary>
        /// <param name="spaceNo"></param>
        /// <param name="beginTime"></param>
        /// <param name="endTime"></param>
        /// <returns></returns>
        public ActionResult BookCarPlace(string spaceNo, string beginTime, string endTime)
        {
            ViewBag.BeginTime = beginTime;
            ViewBag.EndTime = endTime;
            ViewBag.SpaceNo = spaceNo;
            return View();
        }

        #region 车位预定（天河城定制）
        public async Task<ActionResult> CarPlaceListV2(long pid)
        {
            DateTime date = DateTime.Now;
            string openId = string.Empty;
            if (Mc.Util.Version.IsSPMall(MallID))
            {
                openId = SiteCommon.GetCookie(SiteCommon.Cookie_WxAuthID);
            }
            else
            {
                openId = SiteCommon.GetCookie("_openId");
            }
            var data = await Client.APIClient.GetInstance.GetCommonPlateListAsync(new Service.ContractModel.CommonPlateListRequest() { MallID = MallID, ParkID = pid, OpenId = openId });
            ViewBag.Data = Newtonsoft.Json.JsonConvert.SerializeObject(data, setting);
            ViewBag.UID = await GetUID();
            ViewBag.date = date.AddMinutes(75).ToString("HH:mm");
            return View();
        }

        /// <summary>
        /// 车位预定
        /// </summary>
        /// <param name="orderNo"></param>
        /// <returns></returns>
        public async Task<ActionResult> BookCarPlaceV2()
        {
            return View();
        }

        public async Task<ActionResult> BookCar(long pid, string plateNo)
        {
            var CarPlaceList = await Client.APIClient.GetInstance.GetCarPlaceListV2Async(new Service.ContractModel.GetCarPlaceListRequest() { mallID = MallID, parkCode = pid, plateNo = plateNo });
            if (CarPlaceList.Message == "此车牌尚有生效预定")
            {
                return JsonResult(new { success = false, message = CarPlaceList.Message, spaceno = CarPlaceList.Data.SpaceNo, time = CarPlaceList.Data.ObligateTime.ToString("HH:mm") });
            }
            if (CarPlaceList.Message == "可供预定车位已满，请稍后再预订，谢谢！")
            {
                return JsonResult(new { success = false, message = CarPlaceList.Message });
            }
            if (CarPlaceList.Code != 1)
            {
                return JsonResult(new { success = false, message = string.IsNullOrEmpty(CarPlaceList.Message) ? "请求失败" : CarPlaceList.Message });
            }

            return JsonResult(new { success = true, message = "", spaceno = CarPlaceList.Data.SpaceNo, time = CarPlaceList.Data.BookTime.AddMinutes(15).AddMinutes(CarPlaceList.Data.TimeLength).ToString("HH:mm") });
        }
        #endregion
    }
}