using Mc.CatCoupon.API.ClientCode;
using Mc.CatCoupon.ClientApp.ContractModel.DTO;
using Mc.CatCoupon.ClientApp.Service;
using Mc.CatCoupon.Enum;
using Mc.ClientUser.Service.ContractModel;
using Mc.Mobile.WebSite.Util;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Web;
using Mc.CatCoupon.ClientApp.WebSite.Core;

namespace Mc.CatCoupon.ClientApp.WebSite.Controllers
{
    /// <summary>
    /// 券包(我的优惠券)
    /// </summary>
    // [CheckLogin]
    public class MyCouponController : BaseController
    {
        private static MyCouponService myCouponService = new MyCouponService();

        #region 券详情页面

        /// <summary>
        /// 券详情页面
        /// </summary>
        /// <param name="couponID">券详情ID</param>
        /// <returns></returns>
        public async Task<ActionResult> Details(long couponID)
        {
            //TODO，临时处理，应该要直接用ajax调api的，但之前将逻辑直接写在了此处，我虽然将逻辑放入API了，但ajax之后再写

            var userID = await GetUID();
            var request = new ContractModel.DTO.GetDetailByIDParam() { CouponID = couponID, MallID = MallID };
            LappResponse<ContractModel.DTO.GetDetailByIDModel> response =
                await myCouponService.GetDetailByID(userID, request);
            if (response.Code != Code.Success)
            {
                return GotoError(response.Message);
            }

            ViewBag.JsonData = JsonConvert.SerializeObject(response.Data);
            ViewBag.Data = response.Data;
            return View();
        }

        #endregion

        //#region API
        ///// <summary>
        ///// 获取用户手机号码是否通过验证
        ///// </summary>
        ///// <returns></returns>
        //private async Task<bool> GetMobileNumberAuth(long mallID = 0)
        //{
        //    var uid = await GetUID();
        //    mallID = mallID == 0 ? MallID : mallID;
        //    var data = await ClientUser.Service.Client.APIClient.GetInstance.GetAuthStatusByOauthIDAsync(new ClientUser.Service.ContractModel.GetAuthStatusByOauthIDRequest() { MallID = mallID, UserID = uid });
        //    if (data.Code == 1)
        //    {
        //        return data.Data == ClientUser.Enum.AuthStatus.Authenticated ? true : false;
        //    }
        //    return false;

        //    // ClientUser.Service.Client.APIClient.GetInstance.GetMallCard(new MallCardGetRequest() { });
        //}
        //#endregion

        #region 方法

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

            if (PartTimeList.Count == 7 && PartTimeList.Contains(1) && PartTimeList.Contains(2) &&
                PartTimeList.Contains(3) && PartTimeList.Contains(4) && PartTimeList.Contains(5) &&
                PartTimeList.Contains(6) && PartTimeList.Contains(7))
            {
                msg = "周一至周日";
            }

            if (PartTimeList.Count == 6 && PartTimeList.Contains(1) && PartTimeList.Contains(2) &&
                PartTimeList.Contains(3) && PartTimeList.Contains(4) && PartTimeList.Contains(5) &&
                PartTimeList.Contains(6))
            {
                msg = "周一至周六";
            }

            if (PartTimeList.Count == 5 && PartTimeList.Contains(1) && PartTimeList.Contains(2) &&
                PartTimeList.Contains(3) && PartTimeList.Contains(4) && PartTimeList.Contains(5))
            {
                msg = "周一至周五";
            }

            if (PartTimeList.Count == 4 && PartTimeList.Contains(1) && PartTimeList.Contains(2) &&
                PartTimeList.Contains(3) && PartTimeList.Contains(4))
            {
                msg = "周一至周四";
            }


            if (PartTimeList.Count == 3 && PartTimeList.Contains(1) && PartTimeList.Contains(2) &&
                PartTimeList.Contains(3))
            {
                msg = "周一至周三";
            }

            if (DPTList.Count > 0 && !string.IsNullOrEmpty(msg))
            {
                foreach (var item in DPTList.FindAll(x => x.Week == 1))
                {
                    msg += string.Format("  {0}:{1} - {2}:{3}、", TimeConvertToZero(item.TimeBegin.Hours),
                        TimeConvertToZero(item.TimeBegin.Minutes), TimeConvertToZero(item.TimeEnd.Hours),
                        TimeConvertToZero(item.TimeEnd.Minutes));
                }

                return msg.Substring(0, msg.Length - 1);
            }

            if (!string.IsNullOrEmpty(msg))
            {
                return msg;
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
                    PartTime += string.Format("  {0}:{1} - {2}:{3}、", TimeConvertToZero(item.TimeBegin.Hours),
                        TimeConvertToZero(item.TimeBegin.Minutes), TimeConvertToZero(item.TimeEnd.Hours),
                        TimeConvertToZero(item.TimeEnd.Minutes));
                }

                PartTime = PartTime.Substring(0, PartTime.Length - 1);
            }

            return PartTime;
        }

        /// <summary>
        /// 转换
        /// </summary>
        /// <param name="tiem"></param>
        /// <returns></returns>
        private string TimeConvertToZero(int tiem)
        {
            return tiem == 0 ? "00" : tiem.ToString().PadLeft(2, '0');
        }

        #endregion

        //#region 获取用户手机号码是否通过验证
        ///// <summary>
        ///// 检查手机号码是否通过验证
        ///// </summary>
        ///// <param name="mid"></param>
        ///// <returns></returns>
        //[HttpPost]
        //[CheckLogin]
        //public async Task<JsonResult> CheckMobileAuth(long mid)
        //{
        //    var result = new ResponseModel<bool>();
        //    result.Code = (int)Mc.Mall.Code.CodeEnum.Success;
        //    result.Message = Mc.Mall.Code.CodeEnum.Success.Description();
        //    result.Data = await GetMobileNumberAuth(mid);
        //    return Json(result);
        //}


        //#endregion

        #endregion

        #region 领取全部券列表

        /// <summary>
        /// 领取全部券
        /// </summary>
        /// <returns></returns>
        public ActionResult GetCouponList()
        {
            ViewBag.MallID = MallID;
            return View();
        }

        /// <summary>
        /// 当微信二维码失效的时候，将使用猫酷使用的二维码，此二维码跳转此地址
        /// </summary>
        /// <returns></returns>
        public async Task<ActionResult> CodeRedirect()
        {
            string qrId = Request.Query["id"];
            var request = new CatCoupon.API.ContractModel.DTO.WXCallbackToCatManagerParam()
            {
                MallID = MallID,
                QrID = qrId,
                IsDemotion = true
            };
            var result =
                await Mc.CatCoupon.API.Client.CatCouponAPIClient.GetInstance.WXCallbackToCatManagerAsync(request);
            if (result.Code == APIClientCode.Success && result.Data != null)
            {
                return Redirect(result.Data.ArticleList[0].Url);
            }

            return GotoError("获取二维码失败");
        }

        #endregion

        #region 领取全部券结果列表

        /// <summary>
        /// 领取全部券结果列表
        /// </summary>
        /// <returns></returns>
        public async Task<ActionResult> GetCouponListResult(string id, string guid, string shopId)
        {
            var mallId = MallID;
            var uid = await GetUID();
            if (uid <= 0)
            {
                //如果没取到uid 可能是因为token过期，需要重新登录
                var callBackUrl = string.Format("{0}/MyCoupon/GetCouponListResult/?id={1}&guid={2}",
                    SiteCommon.GetCurrentDomain(Request) + MallID, id, guid);
                var redirectUrl = string.Format("{0}/login/?redirectUrl={1}&_ops_id={2}&_ops_data={3}",
                    BasicWebConfig.SiteDomain_UserCenter + MallID, HttpUtility.UrlEncode(callBackUrl), 6, shopId);
                return Redirect(redirectUrl);
            }

            var data = await ClientUser.Service.Client.APIClient.GetInstance.GetUserForOpenAsync(
                new GetUserForOpenRequest() { MallID = mallId, UID = uid });
            ViewBag.ResultData = transformToOldResponse(data);
            ViewBag.MallID = mallId;
            return View();
        }

        /**
         * 转换类型数据
         */
        private ApiResponseOld<T> transformToOldResponse<T>(ResponseModel<T> request)
        {
            ApiResponseOld<T> result = new ApiResponseOld<T>();
            result.Code = request.Code;
            result.Data = request.Data;
            result.Message = request.Message;
            return result;
        }

        #endregion
    }
}