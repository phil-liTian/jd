using Mc.Mall.Enum;
using Mc.Park.ClientApp.WebSite.Filters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using Microsoft.AspNetCore.Mvc;
using Mc.Mobile.WebSite.Util;

namespace Mc.Park.ClientApp.WebSite.Controllers
{
    //[TracingLog]
    public class ParkFeeController : BaseController
    {
        /// <summary>
        /// 输入车牌号缴费
        /// </summary>
        /// <returns></returns>
        public async Task<ActionResult> PayByPlate(long pid)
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

            var verSionNumber = await Client.APIClient.GetInstance.GetVerSionNumberAsync(new Service.ContractModel.GetVerSionRequest() { MallID = MallID });
            if (verSionNumber.Data?.VerSion == Enum.VerSionNumber.VerSion_3)
            {
                string url = WebConfig.SiteDomain_Park_WebSite.Replace("/a/park/", "/a/parking/") + MallID + "/ParkFee/PayByPlate?pid=" + pid;
                return Redirect(url);
            }
            var dataPlate = await Client.APIClient.GetInstance.GetCommonPlateListAsync(new Service.ContractModel.CommonPlateListRequest() { MallID = MallID, ParkID = pid, OpenId = openId });
            var dataBindCar = await Client.APIClient.GetInstance.GetBindCarListAsync(new Service.ContractModel.GetBindCarRequest() { MallID = MallID });
            List<string> bindCarList = new List<string>();
            foreach (var bindCar in dataBindCar.Data)
            {
                bindCarList.Add(bindCar.PlateNo);
            }
            dataPlate.Data.PlateNoList = dataPlate.Data.PlateNoList.Union(bindCarList).ToList();

            ViewBag.VerSionNumber = verSionNumber.Data != null ? (int)verSionNumber.Data.VerSion : (int)Enum.VerSionNumber.VerSion_2;
            ViewBag.Data = Newtonsoft.Json.JsonConvert.SerializeObject(dataPlate, setting);
            ViewBag.DataBindCar = Newtonsoft.Json.JsonConvert.SerializeObject(bindCarList, setting);
            
            return View();
        }

        /// <summary>
        /// 扫描一维码缴费
        /// </summary>
        /// <returns></returns>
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

            var verSionNumber = await Client.APIClient.GetInstance.GetVerSionNumberAsync(new Service.ContractModel.GetVerSionRequest() { MallID = MallID });
            if (verSionNumber.Data?.VerSion == Enum.VerSionNumber.VerSion_3)
            {
                string url = WebConfig.SiteDomain_Park_WebSite.Replace("/a/park/", "/a/parking/") + MallID + "/ParkFee/PayByBarcode?pid=" + pid;
                return Redirect(url);
            }
            ViewBag.VerSionNumber = verSionNumber.Data != null ? (int)verSionNumber.Data.VerSion : (int)Enum.VerSionNumber.VerSion_2;
            var parkDetail = await Client.APIClient.GetInstance.GetParkBaseInfoAsync(new Service.ContractModel.GetParkDetailRequest() { MallID = MallID, ParkID = pid });
            ViewBag.ParkDetail = Newtonsoft.Json.JsonConvert.SerializeObject(parkDetail, setting);
         
            return View();
        }

        /// <summary>
        /// 扫描二维码维码缴费
        /// </summary>
        /// <returns></returns>
        public async Task<ActionResult> PayByQrcode(long pid)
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

            var parkDetail = await Client.APIClient.GetInstance.GetParkBaseInfoAsync(new Service.ContractModel.GetParkDetailRequest() { MallID = MallID, ParkID = pid });
            ViewBag.ParkDetail = Newtonsoft.Json.JsonConvert.SerializeObject(parkDetail, setting);

            return View();
        }

        /// <summary>
        /// 支付页详情
        /// </summary>
        /// <returns></returns>
        public async Task<ActionResult> FeeDetails(long pid, string plate, string barcode)
        {
            var verSionNumber = await Client.APIClient.GetInstance.GetVerSionNumberAsync(new Service.ContractModel.GetVerSionRequest() { MallID = MallID });
            if (verSionNumber.Data.VerSion == Enum.VerSionNumber.VerSion_3)
            {
                string url = WebConfig.SiteDomain_Park_WebSite.Replace("/a/park/", "/a/parking/") + MallID + $"/ParkFee/FeeDetails?pid={pid}&plate={plate}&barcode={barcode}";
                return Redirect(url);
            }

            // 获取停车券
            var parkCouponList = await Client.APIClient.GetInstance.GetParkCouponAsync(new Service.ContractModel.GetParkCouponRequest() { MallID = MallID, ParkID = pid });
            ViewBag.ParkCoupon = Newtonsoft.Json.JsonConvert.SerializeObject(parkCouponList, setting);

            var parkfeeRequest = new Service.ContractModel.GetParkFeeRequest()
            {
                MallID = MallID,
                ParkID = pid,
                PlateNo = plate,
                Barcode = barcode,
                IsVerifyWaitPay = true,
                IsUseOtherRights = true,
            };
            var parkFee = await Client.APIClient.GetInstance.GetParkFeeAsync(parkfeeRequest);
            if (parkFee.Code != 1 && parkFee.Code != 1157)
            {
                var url = Url.RelativeAction("Error", "Error", new
                {
                    msg = string.IsNullOrEmpty(parkFee.Message) ? "请求失败" : parkFee.Message,
                    pid = pid
                }, Request);

                if (parkFee.Code == 1129)
                {
                    url = Url.RelativeAction("FeeSnapShot", "ParkFee", new
                    {
                        orderid = parkFee.Data.WaitPayOrderId,
                        pid = pid
                    }, Request);
                }
                return Redirect(url);
            }
            ViewBag.ParkFee = Newtonsoft.Json.JsonConvert.SerializeObject(parkFee, setting);//.Replace("/r/n", "</br>"); 

            var request = new Service.ContractModel.GetPayTypesRequest()
            {
                mid = MallID,
                sid = pid,      // 支持多个车场配多种支付配置
                pt = "ParkFee",
                isweb = SiteCommon.IsFromApp() ? 0 : 1,
                _s = (int)DataSource
            };

            var ptList = await Util.McApi.GetInstance.GetPayTypes(request);
            if (ptList.Code != 1)
            {
                //出错
            }

            ptList.Data.RemoveAll(m => m.pt == Mc.Park.Enum.PayType.MemberPoint);
            ViewBag.PayTypeList = ptList.Data;

            ViewBag.UID = await GetUID();
            return View();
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
        public async Task<ActionResult> PayParkFee(PayType paytype, long parkid, string plate, string barcode = "", string openid = "", string couponId = "", bool isUseBonus = false, double chooseBonus = 0, bool isUseMallAllowance = false, bool isUseVipRights = false, long orderId = 0, bool isAccessPC = false)
        {
            var curUrl = SiteCommon.GetCurrentDomain(Request);
            var uid = await GetUID();
            var callbackUrl = curUrl + MallID + "/Order/Details";// WebConfig.SiteDomain_WebSite + MallID + "/Order/Details"; /*+ parkid*/
            var feeType = string.IsNullOrEmpty(plate) ? "B" : "P";
            var merchantUrl = curUrl + MallID + "/ParkFee/BackFeeDetails/" + parkid + "_" + feeType + "_";
            var resultURL = Uri.EscapeDataString("/");

            if (Mc.Util.Version.IsSPMall(MallID) && isAccessPC)
            {
                var createPayOrder = await Park.Client.APIClient.GetInstance.PayParkFeeV2Async(new Service.ContractModel.PayParkFeeRequest()
                {
                    MallID = MallID,
                    ParkID = parkid,
                    UID = uid,
                    OpenId = openid,
                    PlateNo = plate,
                    Barcode = barcode,
                    CouponID = couponId,
                    IsUseBonus = isUseBonus,
                    ChooseBonus = chooseBonus,
                    IsUseMallAllowance = isUseMallAllowance,
                    IsUseVipRights = isUseVipRights,
                    IsUseOtherRights = true,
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
            else
            {
                if (paytype == PayType.AliPay || paytype == PayType.WeixinPay) //支付宝（APP）   //微信开发平台（APP）
                {
                    var appredicturl = callbackUrl;
                    var apppayurl = WebConfig.SiteDomain_API + "V2/ParkFee/PayOrder_Sp?mid=" + MallID + "&m=" + uid + "&pid=" + parkid + "&cph=" + HttpUtility.UrlEncode(plate) + "&barcode=" + barcode + "&openid=" + openid + "&couponId=" + couponId +
                       "&isUseBonus=" + isUseBonus + "&chooseBonus=" + chooseBonus + "&isUseMallAllowance=" + isUseMallAllowance + "&isUseVipRights=" + isUseVipRights + "&murl=" + merchantUrl + "&pt=" + paytype + "&curl=" + appredicturl + "&resultURL=" + resultURL + "&poid=" + 0;
                    return JsonResult(new { success = true, payUrl = apppayurl, redirectUrl = appredicturl });
                }
                else if (paytype == PayType.MpPay)    //微信公众平台支付|8
                {
                    var redicturl = curUrl + MallID + "/Order/Details";
                    var payUrl = Mc.Util.Version.IsSPMall(MallID) ? BasicWebConfig.SiteDomain_Home + "pay/ParkPay" : WebConfig.SiteDomain_Lapp + "pay/MallcooParkPay";
                    return JsonResult(new { success = true, url = payUrl + "?_mid=" + MallID + "&plate=" + plate + "&barcode=" + barcode + "&pid=" + parkid + "&url=" + HttpUtility.HtmlEncode(redicturl) + "&uid=" + uid + "&isusebonus=" + isUseBonus + "&chooseBonus=" + chooseBonus + "&couponid=" + couponId + "&isusemallallowance=" + isUseMallAllowance + "&isUseVipRights=" + isUseVipRights });
                }

                var request = new Service.ContractModel.PayOrderSPRequest()
                {
                    mid = MallID,
                    m = uid,
                    pid = parkid,
                    cph = plate,
                    barcode = barcode,
                    openid = openid,
                    couponId = couponId,
                    isUseBonus = isUseBonus,
                    chooseBonus = chooseBonus,
                    isUseMallAllowance = isUseMallAllowance,
                    isUseVipRights = isUseVipRights,
                    pt = (int)paytype,
                    curl = callbackUrl,
                    murl = merchantUrl,
                    resultURL = resultURL,
                    poid = orderId
                };

                var info = await Util.McApi.GetInstance.PayOrderSP(request);
                if (info.Code == 1)
                {
                    if (info.Data.pf == "1")
                    {
                        info.Data.success = true;
                        return JsonResult(info.Data);
                    }
                    switch (paytype)
                    {
                        case PayType.AliPayWap://支付宝Wap|10
                            return JsonResult(new { success = true, url = "http://wappaygw.alipay.com/service/rest.htm?" + info.Data.sn });
                        default:
                            return null;
                    }
                }
                else
                {
                    return JsonResult(new { success = false, message = info.Message1 });
                }
            }
        }

        /// <summary>
        /// 重新回调支付页面
        /// </summary>
        /// <param name="id">车牌号</param>
        /// <returns></returns>
        public ActionResult BackFeeDetails(string id)
        {
            string feetype = null;
            string plate = null;
            int pid = 0;

            if (!string.IsNullOrWhiteSpace(id))
            {
                var temp = id.Split('_');
                feetype = temp[1];
                plate = temp[2];
                int.TryParse(temp[0], out pid);
            }

            //return Redirect("/" + MallID + "/ParkFee/FeeDetails?pid=" + pid + "&plate=" + plate + "");
            var url = Url.RelativeAction("FeeDetails", "ParkFee", new
            {
                pid = pid,
                plate = feetype.Equals("P") ? plate : "",
                barcode = feetype.Equals("B") ? plate : "",
            }, Request);
            return Redirect(url);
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

            var feeSnapShotRequest = new Service.ContractModel.GetParkOrderRequest()
            {
                MallID = MallID,
                ParkID = pid,
                OrderID = orderid
            };
            var parkFee = await Client.APIClient.GetInstance.GetParkFeeSnapShotAsync(feeSnapShotRequest);
            if (parkFee.Code != 1)
            {
                var url = Url.RelativeAction("Error", "Error", new
                {
                    msg = string.IsNullOrEmpty(parkFee.Message) ? "请求失败" : parkFee.Message,
                    pid = pid
                }, Request);
                return Redirect(url);
            }
            ViewBag.ParkFee = Newtonsoft.Json.JsonConvert.SerializeObject(parkFee, setting);

            var request = new Service.ContractModel.GetPayTypesRequest()
            {
                mid = MallID,
                sid = pid,      // 支持多个车场配多种支付配置
                pt = "ParkFee",
                isweb = SiteCommon.IsFromApp() ? 0 : 1,
                _s = (int)DataSource
            };

            var ptList = await Util.McApi.GetInstance.GetPayTypes(request);
            if (ptList.Code != 1)
            {
                //出错
            }

            ptList.Data.RemoveAll(m => m.pt == Mc.Park.Enum.PayType.MemberPoint);
            ViewBag.PayTypeList = ptList.Data;
            ViewBag.UID = await GetUID();
            return View();
        }
    }
}