using Mc.Mobile.WebSite.Util;
using Mc.Mobile.WebSite.Util.Filters;
using Mc.Park.ClientApp.WebSite.Filters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using Microsoft.AspNetCore.Mvc;

namespace Mc.Park.ClientApp.WebSite.Controllers
{
    //[TracingLog]
    [NotThirdPlatformAuthID]
    public class AlipayController : BaseController
    {
        /// <summary>
        /// 查询停车费
        /// </summary>
        /// <returns></returns>
        [GlobalConfig(ignoreMallID: true)]
        public async Task<ActionResult> Query(string car_id, string auth_code, string parking_id)
        {
            var access_token = ""; // SiteCommon.GetCookie(SiteCommon.Cookie_ALi_Access_Token);
            var plateNoResult = await Client.APIClient.GetInstance.PlateNoQueryAsync(new Service.ContractModel.PlateNoQueryRequest()
            {
                car_id = car_id,
                auth_code = auth_code,
                access_token = access_token,
                parking_id = parking_id
            });

            string url = "";
            if (plateNoResult.Code != 1)
            {
                url = Url.RelativeAction("Error", "Error", new
                {
                    msg = string.IsNullOrEmpty(plateNoResult.Message) ? "请求失败" : plateNoResult.Message
                }, Request);
            }
            else
            {
                SiteCommon.SetCookie(SiteCommon.Cookie_WxAuthID, plateNoResult.Data.user_id);
                url = Url.RelativeAction("FeeDetails", "Alipay", new
                {
                    mid = plateNoResult.Data.mallId,
                    pid = plateNoResult.Data.parkId,
                    plateNo = plateNoResult.Data.plateNo
                }, Request);
            }

            return Redirect(url);
        }

        /// <summary>
        /// 支付页详情
        /// </summary>
        /// <returns></returns>
        public async Task<ActionResult> FeeDetails(long pid, string plateNo)
        {
            // 获取停车券
            var parkCouponList = await Client.APIClient.GetInstance.GetParkCouponInAlipayAsync(new Service.ContractModel.GetParkCouponRequest() { MallID = MallID, ParkID = pid, PlateNo = plateNo });
            ViewBag.ParkCoupon = Newtonsoft.Json.JsonConvert.SerializeObject(parkCouponList, setting);

            var parkfeeRequest = new Service.ContractModel.GetParkFeeRequest()
            {
                MallID = MallID,
                ParkID = pid,
                PlateNo = plateNo,
                Barcode = "",
                IsVerifyWaitPay = true,
                IsUseVipRights = true
            };
            var parkFee = await Client.APIClient.GetInstance.GetParkFeeInAlipayAsync(parkfeeRequest);
            if (parkFee.Code != 1)
            {
                var url = Url.RelativeAction("Error", "Error", new
                {
                    msg = string.IsNullOrEmpty(parkFee.Message) ? "请求失败" : parkFee.Message,
                    pid = pid
                }, Request);

                if (parkFee.Code == 1129)
                {
                    url = Url.RelativeAction("FeeSnapShot", "Alipay", new
                    {
                        orderid = parkFee.Data.WaitPayOrderId,
                        pid = pid,
                        plateNo = plateNo
                    }, Request);
                }
                return Redirect(url);
            }
            ViewBag.ParkFee = Newtonsoft.Json.JsonConvert.SerializeObject(parkFee, setting);
            ViewBag.UID = await GetUID();

            return View();
        }

        /// <summary>
        /// 获取费用快照
        /// </summary>
        /// <param name="pid"></param>
        /// <param name="orderid"></param>
        /// <returns></returns>
        public async Task<ActionResult> FeeSnapShot(long pid, long orderid)
        {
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
            //ViewBag.UID = await GetUID();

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
        public async Task<ActionResult> PayParkFee(long parkid, string plateNo, string barcode = "", string openid = "", string couponId = "", bool isUseBonus = false, double chooseBonus = 0, bool isUseMallAllowance = false, bool isUseVipRights = false, long orderId = 0)
        {
            var curUrl = SiteCommon.GetCurrentDomain(Request);
            var uid = await GetUID();
            var callbackUrl = curUrl + MallID + "/Alipay/PayResult";
            openid = SiteCommon.GetCookie(SiteCommon.Cookie_WxAuthID);

            var createPayOrder = await Park.Client.APIClient.GetInstance.PayParkFeeV2Async(new Service.ContractModel.PayParkFeeRequest()
            {
                MallID = MallID,
                ParkID = parkid,
                UID = uid,
                OpenId = openid,
                PlateNo = plateNo,
                Barcode = barcode,
                CouponID = couponId,
                IsUseBonus = isUseBonus,
                ChooseBonus = chooseBonus,
                IsUseMallAllowance = isUseMallAllowance,
                IsUseVipRights = isUseVipRights,
                PayType = 0,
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
                return JsonResult(new { success = true, url = payUrl, oid = createPayOrder.Data.OrderID, payId = createPayOrder.Data.PayOrderId, channel = 0 });
            }
        }

        /// <summary>
        /// 支付结果
        /// </summary>
        /// <returns></returns>
        public ActionResult PayResult()
        {
            return View();
        }
    }
}