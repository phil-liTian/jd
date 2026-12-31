using Mc.CatCoupon.ContractModel;
using Mc.CatCoupon.Enum;
using Mc.CatCoupon.MP.Business;
using Mc.CatCoupon.MP.Service;
using Mc.CatCoupon.MP.WebSite.Core;
using Mc.CatCoupon.MP.WebSite.Filters;
using Mc.CatCoupon.Util;
using Microsoft.AspNetCore.Mvc;
using ZXing.QrCode.Internal;

namespace Mc.CatCoupon.MP.WebSite.Controllers
{
    public class ServiceController : BaseController
    {

        /// <summary>
        /// CMS相关服务
        /// </summary>
        private static CMSService cmsService = new CMSService();

        /// <summary>
        /// 根据ID查询商家
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.cv_CatSendVoucherEdit)]
        public async Task<JsonResult> GetShopList(long mallID)
        {
            var ShopList = await cmsService.GetShopVerificationData(mallID);
            if (ShopList.Item1 != null && ShopList.Item2 != null && ShopList.Item3 != null)
            {
                return Json(new { success = true, data = ShopList.Item1, data2 = ShopList.Item2, HaveCustCommercial = Convert.ToBoolean(ShopList.Item3) });
            }
            else
            {
                return Json(new { success = false, data = "无数据" });
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.cv_CatSendVoucherEdit)]
        public JsonResult GetMallUserList(long mallID)
        {
            var userList = Core.CheckLoginUtil.GetMallUserByMID(mid: mallID, perName: "");
            if (userList != null)
            {
                return Json(new { success = true, data = userList });
            }
            else
            {
                return Json(new { success = false, data = "无数据" });
            }
        }

        #region QR生成二维码图片

        /// <summary>
        /// 生成二维码图片
        /// </summary>
        /// <param name="qr"></param>
        /// <param name="w"></param>
        /// <param name="h"></param>
        /// <param name="l"></param>
        /// <returns></returns>
        public FileContentResult QrCode(string qr, int w, int h, int l)
        {
            ErrorCorrectionLevel errorCorrectionLevel = ErrorCorrectionLevel.M;
            switch (l)
            {
                case 1:
                    errorCorrectionLevel = ErrorCorrectionLevel.L;
                    break;
                case 2:
                    errorCorrectionLevel = ErrorCorrectionLevel.M;
                    break;
                case 3:
                    errorCorrectionLevel = ErrorCorrectionLevel.Q;
                    break;
                case 4:
                    errorCorrectionLevel = ErrorCorrectionLevel.H;
                    break;
                default:
                    errorCorrectionLevel = ErrorCorrectionLevel.M;
                    break;

            }
            string foreColor = "#000000";
            string backColor = "#FFFFFF";
            var bitmap = QRCodeUtil.CreateQrCodeImg(qr, w, h, foreColor, backColor, errorCorrectionLevel);
            return File(bitmap, "image/png");
        }
        #endregion

        /// <summary>
        /// 获取自动完成的提示内容
        /// </summary>
        /// <param name="fieldName">字段名</param>
        /// <param name="fieldValue">字段值</param>
        /// <param name="maxSelectSize">显示最长</param>
        /// <returns></returns>
        //[CheckPermission(PermissionList.cv_CouponList)]
        [HttpPost]
        public async Task<JsonResult> AutoCompleteSuggestForCVR(long mallID, string fieldName, string fieldValue, int maxSelectSize)
        {
            var _client = APIClientProvider.Instance.GetClient(WebConfig.Site_Coupon_Whole);
            //var request = new SuggestForCVRParam()
            //{
            //    MallID = mallID,
            //    FieldName = fieldName,
            //    FieldValue = fieldValue,
            //    MaxSelectSize = maxSelectSize
            //};
            IDictionary<string, string> urlParameters = new Dictionary<string, string>();
            urlParameters.Add("MallID", mallID.ToString());
            urlParameters.Add("FieldName", fieldName);
            urlParameters.Add("FieldValue", fieldValue);
            urlParameters.Add("MaxSelectSize", maxSelectSize.ToString());
            var result = await _client.PostAsync<SuggestForCVRParam, SuggestForCVRModel>("service/AutoCompleteSuggestForCVR", data: null, urlParameters: urlParameters);
            return Json(new { code = result.code, data = result.data });
        }

        /// <summary>
        /// 获取发券方自动完成的提示内容
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="fieldName">字段名</param>
        /// <param name="fieldValue">字段值</param>
        /// <param name="maxSelectSize">显示最长</param>
        /// <returns></returns>
        //[CheckPermission(PermissionList.cv_CouponList)]
        [HttpPost]
        public async Task<JsonResult> AutoCompleteShopName(long mallID, string fieldName, string fieldValue, int maxSelectSize)
        {
            var userList = Core.CheckLoginUtil.GetMallUserByMID(mid: mallID, perName: "");
            var userNameList = new List<string>();
            if (userList != null && userList.Count > 0)
            {
                userNameList = userList.Select(x => x.Name).ToList();
            }
            var shopList = await cmsService.GetAutoCompleteShopNameData(mallID, fieldName, fieldValue, maxSelectSize, userNameList);
            return Json(new { code = Code.Success, data = shopList });
        }
    }
}