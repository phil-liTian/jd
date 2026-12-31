using Mc.CardVoucher.Enum;
using Mc.CardVoucher.MP.Service.Manual;
using Mc.CardVoucher.MP.WebSite.Core;
using Mc.CardVoucher.MP.WebSite.Filters;
using Microsoft.AspNetCore.Mvc;

namespace Mc.CardVoucher.MP.WebSite.Controllers
{
    /// <summary>
    /// 手动处理数据 Controller
    /// </summary>
    public class ManualController : BaseController
    {
        /// <summary>
        /// 券批量作废
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.cv_Manual_CouponInvalid)]
        public ActionResult CouponInvalid()
        {
            return View();
        }

        #region 券批量作废操作
        /// <summary>
        /// 券批量作废操作
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.cv_Manual_CouponInvalid)]
        [HttpPost]
        public async Task<JsonResult> CouponInvalidUpload()
        {
            var file = Request.Form.Files["FileData"];

            #region 上传Excel文件类型校验
            var excelTypeCheckResult = ExcelUtil.ExcelTypeCheck(file);
            if (excelTypeCheckResult.Code != Code.Success)
            {
                if (excelTypeCheckResult.Code == Code.FileNotSpecifiedFormat) { excelTypeCheckResult.Message = "上传的文件格式有误，需第一列为“VCode”的excel文件"; }
                return Json(excelTypeCheckResult);
            }
            #endregion

            System.Data.DataTable dt = ExcelUtil.ConvertDataTable(file, System.Web.HttpContext.Current.Server, "upload/CouponInvalid");

            //作废券
            var response = await CouponService.GetInstance.CouponInvalid(MallID, dt, currentUser.ID, currentUser.Name);
            return Json(response);
        }
        #endregion
    }
}