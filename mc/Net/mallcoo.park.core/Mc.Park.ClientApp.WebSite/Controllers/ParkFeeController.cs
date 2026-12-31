using Mc.Park.Enum;
using Mc.Mobile.WebSite.Util;
using Mc.Mobile.WebSite.Util.Filters;
using Mc.Park.ClientApp.WebSite.Filters;
using Microsoft.AspNetCore.Mvc;
using Mc.Park.Code;

namespace Mc.Park.ClientApp.WebSite.Controllers
{
    public class ParkFeeController : BaseController
    {
        /// <summary>
        /// 老的缴费页面，直接跳转到首页
        /// </summary>
        /// <param name="pid"></param>
        /// <returns></returns>
        public async Task<ActionResult> PayByPlate(long pid = 0, string plateNo = "")
        {
            string url = Url.RelativeAction("Index", "Home", new
            {
                pid = pid
            }, Request);

            ////现改为跳详情页
            //string url = Url.RelativeAction("FeeDetails", "ParkFee", new
            //{
            //    pid = pid,
            //    plate = plateNo,
            //    barcode = ""
            //}, Request);

            return Redirect(url);
        }

        /// <summary>
        /// 首次进入缴费页，进行页面初始化
        /// </summary>
        /// <param name="pid"></param>
        /// <param name="plate"></param>
        /// <param name="barcode"></param>
        /// <returns></returns>
        public async Task<ActionResult> GetParkFeeInit(long pid, string plate, string barcode)
        {
            var uid = await GetUID();
            var parkfeeRequest = new Service.ContractModel.GetParkFeeRequest()
            {
                UID = uid,
                MallID = MallID,
                ParkID = pid,
                PlateNo = plate,
                Barcode = barcode,
                IsVerifyWaitPay = true
            };

            try
            {
                var parkFee = await Client.APIClient.GetInstance.GetParkFeeInitAsync(parkfeeRequest);
                if (parkFee.Code != 1 && parkFee.Code != 1157 && parkFee.Code != -1)
                {
                    string url = "";
                    string msg = "未查询到该车牌的停车信息";
                    if (!string.IsNullOrEmpty(parkFee.Message))
                    {
                        string strText = System.Text.RegularExpressions.Regex.Replace(parkFee.Message, "<[^>]+>", "");
                        msg = System.Text.RegularExpressions.Regex.Replace(strText, "&[^;]+;", "").Replace("\n", "").Replace("\t", "");
                    }
                    url = Util.Redirect.CreateRedirectUrl(MallID, "Error", "Error", new
                    {
                        msg = msg.Contains("线下停车场缴费/查询接口异常，重试后仍有疑问，请咨询服务人员") ?msg:($"{(parkFee.Data != null ? parkFee.Data.ParkName : "")}查询结果：" + msg),
                        pid = pid
                    });
                    string objStr = string.Empty;
                    long orderid = 0;
                    if (parkFee.Code == 1129)
                    {
                        url = Url.RelativeAction("FeeSnapShot", "ParkFee", new
                        {
                            orderid = parkFee.Data.WaitPayOrderId,
                            pid = pid
                        }, Request);
                        orderid = parkFee.Data.WaitPayOrderId;
                        var objTemp = new
                        {
                            FreeAmount = (parkFee.Data.FreeAmount / 100.0).ToString("0.##"),
                            PlateNo = parkFee.Data.PlateNo,
                            ParkingFee = (parkFee.Data.ParkingFee / 100.0).ToString("0.##"),
                        };
                        objStr = Newtonsoft.Json.JsonConvert.SerializeObject(objTemp, setting);
                    }

                    return JsonResult(new { success = false, url = url, code = parkFee.Code, resObj = objStr, orderid = orderid });
                }
                return JsonResult(new { success = true, ParkFee = Newtonsoft.Json.JsonConvert.SerializeObject(parkFee, setting) });
            }
            catch (Exception ex)
            {
                return JsonResult(new { success = false, e = ex.Message, timeout = 1 });
            }

        }


        /// <summary>
        /// 支付页详情
        /// </summary>
        /// <returns></returns>
        [IsLogin(Order = 6)]
        [ThirdPlatformAuthID(Order = 7)]
        [WXOCheck(Order = 5)]
        public async Task<ActionResult> FeeDetails(long pid, string plate, string barcode)
        {
            var UID = await GetUID();
            ViewBag.UID = UID;
            return View();
        }

        /// <summary>
        /// 支付中间页
        /// </summary>
        /// <returns></returns>
        public async Task<ActionResult> FeeTemp(string url)
        {
            ViewBag.url = url;
            return View();
        }

        [HttpPost]
        public async Task<ActionResult> PayParkFeeV3(long MallID, long ParkID, string PlateNo, string Barcode = "", int FreeMinutes = 0
            , long FreeAmount = 0, long orderId = 0, double OrderPrice = 0, List<DiscountService.ContractModel.RightsModel> RightsModelList = null, string ParkName = "")
        {
            var curUrl = SiteCommon.GetCurrentDomain(Request);
            var uid = await GetUID();
            var callbackUrl = curUrl + MallID + "/Order/PayResult";// WebConfig.SiteDomain_WebSite + MallID + "/Order/Details"; /*+ parkid*/
            var feeType = string.IsNullOrEmpty(PlateNo) ? "B" : "P";
            var merchantUrl = curUrl + MallID + "/ParkFee/BackFeeDetails/" + ParkID + "_" + feeType + "_";
            var resultURL = Uri.EscapeDataString("/");
            #region 多选处理

            List<DiscountService.ContractModel.RightsModel> list = new List<DiscountService.ContractModel.RightsModel>();
            if (RightsModelList != null && RightsModelList.Count > 0)
            {
                foreach (var item in RightsModelList)
                {
                    if (list.Where(x => x.RightsName == item.RightsName).FirstOrDefault() == null)
                    {
                        var tempList = RightsModelList.Where(x => x.RightsName == item.RightsName);
                        if (tempList.Count() == 1)
                        {
                            list.Add(tempList.First());
                        }
                        else
                        {
                            DiscountService.ContractModel.RightsModel temp = new DiscountService.ContractModel.RightsModel();

                            var Minutes = tempList.Sum(x => x.Minutes);
                            var Amount = tempList.Sum(x => x.Amount);
                            var ids = string.Join(",", tempList.Select(x => x.RightsID).ToArray());
                            temp.RightsName = item.RightsName;
                            temp.OrderRecord = item.OrderRecord;
                            temp.Minutes = Minutes;
                            temp.Amount = Amount;
                            temp.RightsID = ids;
                            list.Add(temp);
                        }
                    }
                }
            }
            #endregion

            string openId = string.Empty;
            if (Mc.Util.Version.IsSPMall(MallID))
            {
                openId = SiteCommon.GetCookie(SiteCommon.Cookie_WxAuthID);
            }
            else
            {
                openId = SiteCommon.GetCookie("_openId");
            }
            string MCOpenId = SiteCommon.GetCookie(WebConfig.MCOpendID) ?? "";
            var createPayOrder = await Park.Client.APIClient.GetInstance.PayParkFeeV3Async(new DiscountService.ContractModel.PayParkFeeV3Request()
            {
                MallID = MallID,
                ParkID = ParkID,
                UID = uid,
                OpenId = openId,
                PlateNo = PlateNo,
                Barcode = Barcode,
                OrderID = orderId,
                FreeMinutes = FreeMinutes,
                FreeAmount = FreeAmount,
                OrderPrice = OrderPrice,
                RightsModelList = list,
                ReturnUrl = callbackUrl + "?orderid=",
                MCOpenId = MCOpenId
            });

            if (createPayOrder.Code != 1)
            {
                var message = createPayOrder.Message;
                if (createPayOrder.Code == (int)CodeEnum.PermissionDenied)
                {
                    message = ($"{ParkName}支付结果：" + (string.IsNullOrEmpty(createPayOrder.Message) ? "该车牌支付信息有误，请重试" : createPayOrder.Message.Replace("\n", "").Replace("\t", "")));
                }
                return JsonResult(new { success = false, message = message, Code = createPayOrder.Code, oid = createPayOrder.Data?.OrderID });
            }

            if (string.IsNullOrWhiteSpace(createPayOrder.Data.PayOrderId))
            {
                return JsonResult(new { success = true, pf = "1", oid = createPayOrder.Data.OrderID });
            }
            else
            {
                string route = uid > 0 ? "/Pay/PayOrder?id=" : "/Pay/PayOrderNoLogin?id=";
                string payUrl = WebConfig.SiteDomain_PayCenter + MallID + route + createPayOrder.Data.PayOrderId;
                return JsonResult(new { success = true, url = payUrl });
            }
        }


        /// <summary>
        /// 支付
        /// </summary>
        /// <param name="paytype"></param>
        /// <param name="parkid"></param>
        /// <param name="plate"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ActionResult> PayParkFee(PayType paytype, long parkid, string plate, string barcode = "", string openid = "", string couponId = "", string couponName = "", bool isUseBonus = false, double chooseBonus = 0, bool isUseMallAllowance = false, bool isUseVipRights = false, bool isUseOtherRights = false, long orderId = 0, bool isAccessPC = false)
        {
            var curUrl = SiteCommon.GetCurrentDomain(Request);
            var uid = await GetUID();
            var callbackUrl = curUrl + MallID + "/Order/PayResult";// WebConfig.SiteDomain_WebSite + MallID + "/Order/Details"; /*+ parkid*/
            var feeType = string.IsNullOrEmpty(plate) ? "B" : "P";
            var merchantUrl = curUrl + MallID + "/ParkFee/BackFeeDetails/" + parkid + "_" + feeType + "_";
            var resultURL = Uri.EscapeDataString("/");

            var createPayOrder = await Park.Client.APIClient.GetInstance.PayParkFeeV2Async(new Service.ContractModel.PayParkFeeRequest()
            {
                MallID = MallID,
                ParkID = parkid,
                UID = uid,
                OpenId = openid,
                PlateNo = plate,
                Barcode = barcode,
                CouponID = couponId,
                CouponName = couponName,
                IsUseBonus = isUseBonus,
                ChooseBonus = chooseBonus,
                IsUseMallAllowance = isUseMallAllowance,
                IsUseVipRights = isUseVipRights,
                IsUseOtherRights = isUseOtherRights,
                PayType = (int)paytype,
                OrderID = orderId,
                ReturnUrl = callbackUrl + "?orderid=",
            });

            if (createPayOrder.Code != 1)
                return JsonResult(new { success = false, message = createPayOrder.Message });
            if (string.IsNullOrWhiteSpace(createPayOrder.Data.PayOrderId))
            {
                return JsonResult(new { success = true, pf = "1", oid = createPayOrder.Data.OrderID });
            }
            else
            {
                string route = uid > 0 ? "/Pay/PayOrder?id=" : "/Pay/PayOrderNoLogin?id=";
                string payUrl = WebConfig.SiteDomain_PayCenter + MallID + route + createPayOrder.Data.PayOrderId;
                return JsonResult(new { success = true, url = payUrl });
            }
        }


        [HttpPost]
        public async Task<ActionResult> GetFeeSnapShot(long pid, long orderid)
        {
            var feeSnapShotRequest = new DiscountService.ContractModel.GetParkFeeV3Request()
            {
                MallID = MallID,
                ParkID = pid,
                OrderID = orderid
            };
            var parkFee = await Client.APIClient.GetInstance.GetParkFeeSnapShotV3tAsync(feeSnapShotRequest);
            if (parkFee.Code != 1)
            {
                //var url = Url.RelativeAction("Error", "Error", new
                //{
                //    msg = string.IsNullOrEmpty(parkFee.Message) ? "请求失败" : parkFee.Message,
                //    pid = pid
                //}, Request);

                string msg = "请求失败";
                if (string.IsNullOrWhiteSpace(parkFee.Message))
                {
                    string strText = System.Text.RegularExpressions.Regex.Replace(parkFee.Message, "<[^>]+>", "");
                    msg = System.Text.RegularExpressions.Regex.Replace(strText, "&[^;]+;", "").Replace("\n", "").Replace("\t", "");
                }
                string url = Util.Redirect.CreateRedirectUrl(MallID, "Error", "Error", new { msg = msg, pid = pid });

                return JsonResult(new { success = false, url = url, e = parkFee.Message });
            }
            var UID = await GetUID();
            return JsonResult(new
            {
                success = true,
                ParkFee = Newtonsoft.Json.JsonConvert.SerializeObject(parkFee.Data, setting),
                uid = UID,
                e = parkFee.Message
            });
        }


        /// <summary>
        /// 获取费用快照
        /// </summary>
        /// <param name="pid"></param>
        /// <param name="orderid"></param>
        /// <returns></returns>
        public async Task<ActionResult> FeeSnapShot(long pid, long orderid)
        {
            //// 获取停车券
            //var parkCouponList = await Client.APIClient.GetInstance.GetParkCouponAsync(new Service.ContractModel.GetParkCouponRequest() { MallID = MallID, ParkID = pid });
            //ViewBag.ParkCoupon = Newtonsoft.Json.JsonConvert.SerializeObject(parkCouponList, setting);
            // var feeSnapShotRequest = new Service.ContractModel.GetParkOrderRequest()
            //{
            //    MallID = MallID,
            //    ParkID = pid,
            //    OrderID = orderid
            //};
            //var feeSnapShotRequest = new DiscountService.ContractModel.GetParkFeeV3Request()
            //{
            //    MallID = MallID,
            //    ParkID = pid,
            //    OrderID = orderid
            //};
            //var parkFee = await Client.APIClient.GetInstance.GetParkFeeSnapShotV3tAsync(feeSnapShotRequest);
            //if (parkFee.Code != 1)
            //{
            //    //var url = Url.RelativeAction("Error", "Error", new
            //    //{
            //    //    msg = string.IsNullOrEmpty(parkFee.Message) ? "请求失败" : parkFee.Message,
            //    //    pid = pid
            //    //}, Request);

            //    string url = Util.Redirect.CreateRedirectUrl(MallID, "Error", "Error", new { msg = string.IsNullOrEmpty(parkFee.Message) ? "请求失败" : parkFee.Message.Replace("\n", "").Replace("\t", ""), pid = pid });

            //    return Redirect(url);
            //}
            //ViewBag.ParkFee = Newtonsoft.Json.JsonConvert.SerializeObject(parkFee, setting);

            //var request = new Service.ContractModel.GetPayTypesRequest()
            //{
            //    mid = MallID,
            //    sid = pid,      // 支持多个车场配多种支付配置
            //    pt = "ParkFee",
            //    isweb = SiteCommon.IsFromApp() ? 0 : 1,
            //    _s = (int)DataSource
            //};

            //var ptList = await Util.McApi.GetInstance.GetPayTypes(request);
            //if (ptList.Code != 1)
            //{
            //    //出错
            //}

            //ptList.Data.RemoveAll(m => m.pt == PayType.MemberPoint);
            //ViewBag.PayTypeList = ptList.Data;
            //ViewBag.UID = await GetUID();
            return View();
        }


        /// <summary>
        /// 扫描一维码缴费
        /// </summary>
        /// <returns></returns>
        //[NeedCheckLogin(Order = 4)]
        [IsLogin(Order = 6)]
        [ThirdPlatformAuthID(Order = 7)]
        [WXOCheck(Order = 5)]
        public async Task<ActionResult> PayByBarcode(long pid)
        {
            string openId = string.Empty;
            if (Mc.Util.Version.IsSPMall(MallID))
            {
                openId = SiteCommon.GetCookie(SiteCommon.Cookie_WxAuthID);
            }
            else
            {
                openId = SiteCommon.GetCookie("_openId");
            }

            //var verSionNumber = await Client.APIClient.GetInstance.GetVerSionNumberAsync(new Service.ContractModel.GetVerSionRequest() { MallID = MallID });
            //ViewBag.VerSionNumber = verSionNumber.Data != null ? (int)verSionNumber.Data.VerSion : (int)Enum.VerSionNumber.VerSion_2;


            //var parkDetail = await Client.APIClient.GetInstance.GetParkDetailAsync(new Service.ContractModel.GetParkRequest() { ParkID = pid });
            //ViewBag.ParkDetail = Newtonsoft.Json.JsonConvert.SerializeObject(parkDetail, setting);

            //停车场列表
            var parkList = await Client.APIClient.GetInstance.GetParkListAsync(new Service.ContractModel.GetParkListRequest() { MallID = MallID });

            if (parkList.Code == 1 && parkList != null && parkList.Data.Count > 0)
            {
                //过滤出含有“扫码支付”的车场  扫码支付id为7 
                // parkList.Data = parkList.Data.Where(x => x.ParkingButtonList.Any(l => l.SubFunction.ID == 7)).ToList();

                //获取具有“扫码支付”车场的剩余车位信息
                var hasBarcode = parkList.Data.Where(x => x.ParkingButtonList.Any(l => l.SubFunction.ID == 7)).ToList();
                var remainCount = hasBarcode.ToDictionary(x => x.ID, y => (!y.IsHideVacancy ? $"（剩余车位{y.RemainCount}个）" : ""));
                ViewBag.remainCount = Newtonsoft.Json.JsonConvert.SerializeObject(remainCount, setting);

                if (parkList.Data.Count > 0)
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
                }
            }

            ViewBag.parklist = Newtonsoft.Json.JsonConvert.SerializeObject(parkList, setting);
            return View();
        }
    }
}