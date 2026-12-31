using Mc.Mobile.WebSite.Util;
using Mc.Mobile.WebSite.Util.Filters;
using Mc.Park.ClientApp.WebSite.Filters;
using Microsoft.AspNetCore.Mvc;
namespace Mc.Park.ClientApp.WebSite.Controllers
{
    public class HomeController : BaseController
    {
        /// <summary>
        /// 车场首页
        /// </summary>
        /// <returns></returns>
        [IsLogin(Order = 6)]
        [ThirdPlatformAuthID(Order = 7)]
        [WXOCheck(Order = 5)]
        public async Task<ActionResult> Index(long pid = 0)
        {
            try
            {
                //停车场列表
                
                var parkList = await Client.APIClient.GetInstance.GetParkIndexListAsync(new Service.ContractModel.GetParkListRequest() { MallID = MallID });

                ViewBag.parklist = Newtonsoft.Json.JsonConvert.SerializeObject(parkList, setting);

                if (parkList.Code == 1 && parkList != null && parkList.Data.Count > 0)
                {
                    var park = parkList.Data[0];
                    if (pid > 0)
                    {
                        park = parkList.Data.Find(x => x.ID == pid);
                        if (park == null)
                        {
                            pid = parkList.Data[0].ID;
                            ViewBag.pid = pid;
                            ViewBag.parkName = parkList.Data[0].ParkName + (!parkList.Data[0].IsHideVacancy ? $"（剩余车位{parkList.Data[0].RemainCount}个）" : "");
                            ViewBag.mallName = parkList.Data[0].MallName;
                        }
                        else
                        {
                            pid = park.ID;
                            ViewBag.pid = pid;
                            ViewBag.parkName = park.ParkName + (!park.IsHideVacancy ? $"（剩余车位{park.RemainCount}个）" : "");
                            ViewBag.mallName = park.MallName;
                        }
                    }
                    else
                    {
                        pid = parkList.Data[0].ID;
                        ViewBag.pid = pid;
                        ViewBag.parkName = parkList.Data[0].ParkName + (!parkList.Data[0].IsHideVacancy ? $"（剩余车位{parkList.Data[0].RemainCount}个）" : "");
                        ViewBag.mallName = parkList.Data[0].MallName;
                    }

                    //首次进3.0也要判断一下是否需要跳转
                    //var buttonlist= park.ParkingButtonList.Where(x => x.IsUsed == true).First();
                    //if (park.ParkingButtonList.Find(x => x.ButtonUrl.IndexOf("ParkFee/PayByPlate") >= 0) != null)
                    //{
                    //    return View();
                    //}
                    //else if(buttonlist.ButtonUrl.IndexOf("ParkFee/PayByPlate")< 0)//如果不是缴费，则需要跳转
                    //{
                    //    string url = buttonlist.ButtonUrl;
                    //    return Redirect(url);
                    //}

                }

                //string openId = SiteCommon.GetCookie(SiteCommon.Cookie_WxAuthID);
                //if (!string.IsNullOrEmpty(openId))
                //{//常用车牌号列表
                //    var data = await Client.APIClient.GetInstance.GetCommonPlateListAsync(new Service.ContractModel.CommonPlateListRequest() { MallID = MallID, ParkID = pid, OpenId = openId });
                //    ViewBag.Data = Newtonsoft.Json.JsonConvert.SerializeObject(data, setting);
                //}

                //long uid = await GetUID();
                //if (uid > 0)
                //{//取绑定车辆列表
                //    var carlist = await Client.APIClient.GetInstance.GetBindCarListAsync(new Service.ContractModel.GetBindCarRequest() { MallID = MallID, ParkID = pid, UID = uid });
                //    ViewBag.carlist = Newtonsoft.Json.JsonConvert.SerializeObject(carlist, setting);
                //}

                ////获取车场高级配置
                //var config = await Client.APIClient.GetInstance.GetParkAuthConfigAsync(new Service.ContractModel.ParkAuthConfigRequest() { MallID = MallID, ParkID = pid });
                //ViewBag.config = Newtonsoft.Json.JsonConvert.SerializeObject(config, setting);

                return View();
            }
            catch (Exception ex) { }
            return View();
        }


        /// <summary>
        /// 车场首页
        /// </summary>
        /// <returns></returns>
        [IsLogin(Order = 6)]
        [ThirdPlatformAuthID(Order = 7)]
        [WXOCheck(Order = 5)]
        public async Task<ActionResult> IndexGA(long pid = 0)
        {
            //停车场列表
            var parkList = await Client.APIClient.GetInstance.GetParkIndexListAsync(new Service.ContractModel.GetParkListRequest() { MallID = MallID });

            ViewBag.parklist = Newtonsoft.Json.JsonConvert.SerializeObject(parkList, setting);

            if (parkList.Code == 1 && parkList != null && parkList.Data.Count > 0)
            {
                var park = parkList.Data[0];
                if (pid > 0)
                {
                    park = parkList.Data.Find(x => x.ID == pid);
                    if (park == null)
                    {
                        pid = parkList.Data[0].ID;
                        ViewBag.pid = pid;
                        ViewBag.parkName = parkList.Data[0].ParkName + (!parkList.Data[0].IsHideVacancy ? $"（剩余车位{parkList.Data[0].RemainCount}个）" : "");
                        ViewBag.mallName = parkList.Data[0].MallName;
                    }
                    else
                    {
                        pid = park.ID;
                        ViewBag.pid = pid;
                        ViewBag.parkName = park.ParkName + (!park.IsHideVacancy ? $"（剩余车位{park.RemainCount}个）" : "");
                        ViewBag.mallName = park.MallName;
                    }
                }
                else
                {
                    pid = parkList.Data[0].ID;
                    ViewBag.pid = pid;
                    ViewBag.parkName = parkList.Data[0].ParkName + (!parkList.Data[0].IsHideVacancy ? $"（剩余车位{parkList.Data[0].RemainCount}个）" : "");
                    ViewBag.mallName = parkList.Data[0].MallName;
                }

                //首次进3.0也要判断一下是否需要跳转
                //var buttonlist= park.ParkingButtonList.Where(x => x.IsUsed == true).First();
                //if (park.ParkingButtonList.Find(x => x.ButtonUrl.IndexOf("ParkFee/PayByPlate") >= 0) != null)
                //{
                //    return View();
                //}
                //else if(buttonlist.ButtonUrl.IndexOf("ParkFee/PayByPlate")< 0)//如果不是缴费，则需要跳转
                //{
                //    string url = buttonlist.ButtonUrl;
                //    return Redirect(url);
                //}

            }

            //string openId = SiteCommon.GetCookie(SiteCommon.Cookie_WxAuthID);
            //if (!string.IsNullOrEmpty(openId))
            //{//常用车牌号列表
            //    var data = await Client.APIClient.GetInstance.GetCommonPlateListAsync(new Service.ContractModel.CommonPlateListRequest() { MallID = MallID, ParkID = pid, OpenId = openId });
            //    ViewBag.Data = Newtonsoft.Json.JsonConvert.SerializeObject(data, setting);
            //}

            //long uid = await GetUID();
            //if (uid > 0)
            //{//取绑定车辆列表
            //    var carlist = await Client.APIClient.GetInstance.GetBindCarListAsync(new Service.ContractModel.GetBindCarRequest() { MallID = MallID, ParkID = pid, UID = uid });
            //    ViewBag.carlist = Newtonsoft.Json.JsonConvert.SerializeObject(carlist, setting);
            //}

            ////获取车场高级配置
            //var config = await Client.APIClient.GetInstance.GetParkAuthConfigAsync(new Service.ContractModel.ParkAuthConfigRequest() { MallID = MallID, ParkID = pid });
            //ViewBag.config = Newtonsoft.Json.JsonConvert.SerializeObject(config, setting);

            return View();
        }

        /// <summary>
        /// 切换停车场
        /// </summary>
        /// <param name="pid"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<JsonResult> SwitchPark(long pid = 0)
        {
            long uid = await GetUID();
            ViewBag.OnExectedUID = uid;

            string openId = SiteCommon.GetCookie(SiteCommon.Cookie_WxAuthID);
            Service.ContractModel.CommonPlateListResponse data = new Service.ContractModel.CommonPlateListResponse();

            if (pid == 0)
            {
                return Json(new
                {
                    success = false,
                    m = 1,
                    uid = uid,
                    openId = openId
                });
            }

            data = await Client.APIClient.GetInstance.GetCommonPlateListV2Async(new Service.ContractModel.CommonPlateListRequest() { MallID = MallID, ParkID = pid, OpenId = openId });
            Service.ContractModel.GetCarListResponse carlist = new Service.ContractModel.GetCarListResponse();
            if (uid > 0)
            {//取绑定车辆列表
                carlist = await Client.APIClient.GetInstance.GetCarListAsync(new Service.ContractModel.GetCarListRequest() { MallID = MallID, UID = uid, ParkID = pid });
            }

            //获取车场高级配置
            var config = await Client.APIClient.GetInstance.GetParkAuthConfigAsync(new Service.ContractModel.ParkAuthConfigRequest() { MallID = MallID, ParkID = pid });
            ////获取车场logo
            //var logo = "";
            var parkdata = await Client.APIClient.GetInstance.GetParkBaseInfoWithoutDescAsync(new Service.ContractModel.GetParkDetailRequest() { ParkID = pid });
            //if (parkdata.Code == 1 && parkdata.Data != null)
            //{
            //    logo = parkdata.Data.ParkIndexLogo;
            //}

            return Json(new
            {
                success = true,
                m = 1,
                config = Newtonsoft.Json.JsonConvert.SerializeObject(config, setting),
                carlist = Newtonsoft.Json.JsonConvert.SerializeObject(carlist, setting),
                data = Newtonsoft.Json.JsonConvert.SerializeObject(data, setting),
                //logo= logo,
                parkdata = Newtonsoft.Json.JsonConvert.SerializeObject(parkdata.Data, setting),
                uid = uid,
                openId = openId
            });
        }

        /// <summary>
        /// 缴费说明
        /// </summary>
        /// <param name="pid"></param>
        /// <returns></returns>
        public async Task<ActionResult> FeeDetails(long pid = 0)
        {
            string PayDesc = string.Empty;
            if (pid > 0)
            {
                var data = await Client.APIClient.GetInstance.GetParkBaseInfoAsync(new Service.ContractModel.GetParkDetailRequest() { ParkID = pid });
                if (data.Code == 1 && data.Data != null)
                {
                    PayDesc = data.Data.PayDesc;
                }
            }
            ViewBag.data = PayDesc;
            return View();
        }

        public async Task<ActionResult> ClearMC(int cType = 0)
        {
            if (0 == cType)
            {
                SiteCommon.SetCookie(WebConfig.MCOpendID, string.Empty, expires: -1);
                SiteCommon.SetCookie("invaild", string.Empty, expires: -1);
            }
            else if (2 == cType)
            {
                SiteCommon.SetCookie("invaild", string.Empty, expires: -1);
            }
            ViewBag.MCOpenID = SiteCommon.GetCookie(WebConfig.MCOpendID) ?? "";
            ViewBag.Invaild = SiteCommon.GetCookie("invaild") ?? "";
            return View();
        }

        /// <summary>
        /// 车场首页
        /// </summary>
        /// <returns></returns>
        [IsLogin(Order = 6)]
        [ThirdPlatformAuthID(Order = 7)]
        //[WXOCheck(Order = 5)]
        public async Task<ActionResult> EnjoyRoad()
        {
            long uid = await GetUID();
            ViewBag.uid = uid;
            return View();
        }
        
        /// <summary>
        /// 建行ETC
        /// </summary>
        /// <returns></returns>
        [IsLogin(Order = 6)]
        [ThirdPlatformAuthID(Order = 7)]
        //[WXOCheck(Order = 5)]
        public async Task<ActionResult> CCB_ETC()
        {
            long uid = await GetUID();
            ViewBag.uid = uid;
            return View();
        }

        /// <summary>
        /// 建行ETC
        /// </summary>
        /// <returns></returns>
        [IsLogin(Order = 6)]
        [ThirdPlatformAuthID(Order = 7)]
        //[WXOCheck(Order = 5)]
        public async Task<ActionResult> CCB_ETC_2()
        {
            long uid = await GetUID();
            ViewBag.uid = uid;
            return View();
        }


        /// <summary>
        /// 大宁音乐广场建行ETC 20190823
        /// </summary>
        /// <returns></returns>
        [IsLogin(Order = 6)]
        [ThirdPlatformAuthID(Order = 7)]
        //[WXOCheck(Order = 5)]
        public async Task<ActionResult> CCB_ETC_3()
        {
            long uid = await GetUID();
            ViewBag.uid = uid;
            return View();
        }

        [IsLogin(Order = 6)]
        [ThirdPlatformAuthID(Order = 7)]
        //[WXOCheck(Order = 5)]
        public async Task<ActionResult> ICBC_ETC()
        {
            long uid = await GetUID();
            ViewBag.uid = uid;
            return View();
        }

    }
    
}