using Mc.Mall.Enum;
using Mc.Mobile.WebSite.Util;
using Mc.Park.ClientApp.WebSite.Filters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Mallcoo.XmlConfigHelper;

namespace Mc.Park.ClientApp.WebSite.Controllers
{
    //[TracingLog]
    public class QrController : BaseController
    {
        public async Task<ActionResult> F()
        {
            var userAgent = HttpContext.Request.Headers["User-Agent"].ToString();
            if (userAgent.Contains("MicroMessenger", StringComparison.CurrentCultureIgnoreCase) || userAgent.Contains("AliPay", StringComparison.CurrentCultureIgnoreCase))
            {
                ViewBag.CanPay = true;

                long pid = 0;
                string plate = string.Empty;
                string entryTime = string.Empty;
                string feeId = string.Empty;
                string ts = string.Empty;
                string sig = string.Empty;
                int parkMinutes = 0;
                double parkingFee = 0;

                try
                {
                    pid = Convert.ToInt64(HttpContext.Request.Query["pid"][0]);
                    plate = HttpContext.Request.Query["plate"][0];
                    entryTime = HttpContext.Request.Query["et"][0];
                    feeId = HttpContext.Request.Query["fid"][0];
                    ts = HttpContext.Request.Query["ts"][0];
                    sig = HttpContext.Request.Query["sig"][0];
                    parkMinutes = Convert.ToInt32(HttpContext.Request.Query["pm"][0]);
                    parkingFee = Convert.ToDouble(HttpContext.Request.Query["pf"][0]);
                }
                catch
                {
                    return RedirectToAction("Error", "Error", new { msg = "参数错误", pid = pid, isneedhead = 0 });
                }

                try
                {
                    if (!sig.Equals(Mc.Util.EncryptHelper.MD5EncryptTo32(string.Format("{0}{1}{2}{3}", MallID.GetDefaultConfig("ParkOfflineSecretKey", " !@qdwx# "), ts, parkingFee, feeId)), StringComparison.CurrentCultureIgnoreCase))
                    {
                        return RedirectToAction("Error", "Error", new { msg = "签名错误", pid = pid, isneedhead = 0 });
                    }
                }
                catch
                {
                    return RedirectToAction("Error", "Error", new { msg = "签名错误", pid = pid, isneedhead = 0 });
                }

                try
                {
                    double timeStamp = double.Parse(ts);
                    DateTime converted = new DateTime(1970, 1, 1, 0, 0, 0, 0);
                    DateTime newdatetime = converted.AddSeconds(timeStamp);
                    if ((DateTime.Now - newdatetime.ToLocalTime()).TotalMinutes > 5)
                    {
                        return RedirectToAction("Error", "Error", new { msg = "小票已过期", pid = pid, isneedhead = 0 });
                    }
                }
                catch
                {
                    return RedirectToAction("Error", "Error", new { msg = "小票已过期", pid = pid, isneedhead = 0 });
                }

                string openId = string.Empty;
                if (Mc.Util.Version.IsSPMall(MallID))
                {
                    openId = SiteCommon.GetCookie(SiteCommon.Cookie_WxAuthID);
                }
                else
                {
                    openId = SiteCommon.GetCookie("_openId");
                }

                var orderDetail = await Client.APIClient.GetInstance.SetParkFeeAsync(new Service.ContractModel.SetParkFeeRequest()
                {
                    MallID = MallID,
                    ParkID = pid,
                    PlateNo = plate,
                    Barcode = "",
                    FeeID = feeId,
                    EntryTime = entryTime,
                    OrderPrice = parkingFee,
                    ParkingMinutes = parkMinutes,
                    OpenId = openId,
                    PayType = userAgent.Contains("MicroMessenger", StringComparison.CurrentCultureIgnoreCase) ? 8 : 10,
                    Extensions = HttpContext.Request.GetAbsoluteUri()
                });

                ViewBag.FeeData = Newtonsoft.Json.JsonConvert.SerializeObject(orderDetail.Data, setting);
                if (orderDetail.Code == 1)
                    return View();
                else
                {
                    //return RedirectToAction("Error", "Error", new { msg = orderDetail.Message, pid = pid, isneedhead = 0 });
                    var url = Url.RelativeAction("Error", "Error", new
                    {
                        msg = orderDetail.Message,
                        pid = pid,
                        isneedhead = 0
                    }, Request);
                    return Redirect(url);
                }
            }
            ViewBag.FeeData = "\"\"";
            ViewBag.CanPay = false;
            return View();
        }

        public ActionResult Notify()
        {
            return View();
        }

        /// <summary>
        /// 支付
        /// </summary>
        /// <param name="paytype"></param>
        /// <param name="parkid"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        public async Task<ActionResult> PayParkFee(PayType paytype, long parkid, long poid, string queryString)
        {
            var curUrl = SiteCommon.GetCurrentDomain(Request);
            var uid = await GetUID();
            var callbackUrl = curUrl + MallID + "/Order/Details"; /*+ parkid*/
            var merchantUrl = curUrl + MallID + "/Qr_Notify";
            var resultURL = Uri.EscapeDataString("/");

            if (paytype == PayType.MpPay)    //微信公众平台支付|8
            {
                var redicturl = curUrl + MallID + "/Order/Details";
                var payUrl = Mc.Util.Version.IsSPMall(MallID) ? BasicWebConfig.SiteDomain_Home + "pay/ParkPay" : WebConfig.SiteDomain_Lapp + "pay/MallcooParkPay";
                return JsonResult(new { success = true, url = payUrl + "?_mid=" + MallID + "&plate=&pid=" + parkid + "&url=" + System.Web.HttpUtility.HtmlEncode(redicturl) + "&uid=" + uid + "&isusebonus=" + false + "&couponid=&isusemallallowance=" + false + "&poid=" + poid });
            }

            var request = new Service.ContractModel.PayOrderSPRequest()
            {
                mid = MallID,
                m = uid,
                pid = parkid,
                cph = "",
                barcode = "",
                openid = "",
                couponId = "",
                isUseBonus = false,
                isUseMallAllowance = false,
                pt = (int)paytype,
                curl = callbackUrl,
                murl = merchantUrl,
                resultURL = resultURL,
                poid = poid
            };

            var info = await Util.McApi.GetInstance.PayOrderSP(request);
            if (info.Code == 1)
            {
                return JsonResult(new { success = true, url = "http://wappaygw.alipay.com/service/rest.htm?" + info.Data.sn });
            }
            else
            {
                return JsonResult(new { success = false, message = info.Message1 });
            }
        }

        public ActionResult Other(long id, string key)
        {
            string barcode = key.Split(',')[2];
            return RedirectToAction("FeeDetails", "ParkFee", new { pid = id, barcode = barcode });
        }
    }
}