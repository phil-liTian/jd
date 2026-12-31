using Mc.Mall.Enum;
using Mc.Mobile.WebSite.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using Microsoft.AspNetCore.Mvc;

namespace Mc.Park.ClientApp.WebSite.Areas.ParkV3.Controllers
{
    [Area("ParkV3")]
    public class ParkFeeController : BaseController
    {
        /// <summary>
        /// 支付页详情
        /// </summary>
        /// <returns></returns>
        public async Task<ActionResult> FeeDetails(long pid, string plate, string barcode)
        {
            // 获取停车券使用信息
            var parkCouponUseInfo = await Client.APIClient.GetInstance.GetCouponUseInfoAsync(new Service.ContractModel.GetCouponUseInfoRequest() { MallID = MallID, ParkID = pid });
            ViewBag.ParkCouponUseInfo = Newtonsoft.Json.JsonConvert.SerializeObject(parkCouponUseInfo, setting);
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
                IsUseMallAllowance = true,
                IsUseVipRights = true,
                IsUseOtherRights = true,
            };
            var parkFee = await Client.APIClient.GetInstance.GetParkFeeAsync(parkfeeRequest);

            #region 此处后期更改，现为满足内嵌2.0页面
            if (parkFee.Code == 1129)
            {
                return RedirectToAction("FeeSnapShot", "ParkFee", new { area = "", orderid = parkFee.Data.WaitPayOrderId, pid = pid });
            }
            if (parkFee.Code != 1 && parkFee.Code != 1157)
            {
                return RedirectToAction("Error", "Error", new { area = "", msg = string.IsNullOrEmpty(parkFee.Message) ? "请求失败" : parkFee.Message, pid = pid });
            }
            #endregion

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

        /// <summary>
        /// 支付
        /// </summary>
        /// <param name="paytype"></param>
        /// <param name="parkid"></param>
        /// <param name="plate"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ActionResult> PayParkFee(PayType paytype, long parkid, string plate, string barcode = "", string openid = "", string couponId = "", bool isUseBonus = false, double chooseBonus = 0, bool isUseMallAllowance = false, bool isUseVipRights = false, bool isUseOtherRights = false, long orderId = 0, bool isAccessPC = false)
        {
            var curUrl = SiteCommon.GetCurrentDomain(Request);
            var uid = await GetUID();
            var callbackUrl = curUrl + MallID + "/Order/Details";// WebConfig.SiteDomain_WebSite + MallID + "/Order/Details"; /*+ parkid*/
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
    }
}