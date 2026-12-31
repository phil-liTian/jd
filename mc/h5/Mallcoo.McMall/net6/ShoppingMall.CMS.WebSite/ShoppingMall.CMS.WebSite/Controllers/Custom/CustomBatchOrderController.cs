using Microsoft.AspNetCore.Mvc;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.Custom.Request;
using ShoppingMall.CMS.WebSite.Core;
using ShoppingMall.CMS.WebSite.Filters;
using ShoppingMall.CMS.WebSite.Util;
using ShoppingMall.Enum;
using System.Web;

namespace ShoppingMall.CMS.WebSite.Controllers.Custom
{
    /// <summary>
    /// 批量下单
    /// </summary>
    public class CustomBatchOrderController : BaseController
    {
        
        public ActionResult Export()
        {
            ViewBag.MallID = MallID;
            return View();
        }

        [HttpPost]
        [CheckPermission(PermissionType.JiuCustom)]
        public async Task<ActionResult> ImportExcel(AddShoppingCartBatctRequest request, IFormFile cusFile)
        {
            var result = new Result();
            if (cusFile == null)
            {
                result.Code = CodeEnum.Error;
                result.Message = "请选择文件";
                return Json(result);
            }
            string name = cusFile.FileName;
            //判断是不是Excel文件
            string currFileExtension = Path.GetExtension(name);
            if (currFileExtension != ".xlsx" && currFileExtension != ".xls")
            {
                result.Code = CodeEnum.Error;
                result.Message = "请上传Excel文件";
                return Json(result);
            }
            if (request.UserID <= 0) {
                result.Code = CodeEnum.Error;
                result.Message = "请填写用户ID";
                return Json(result);
            }
            var param = new Dictionary<string, string>();
            param.Add(nameof(request.UserID), request.UserID.ToString());
            param.Add(nameof(request.MallID), request.MallID.ToString());
            param.Add(nameof(request.WCFont), request.WCFont.ToString());
            param.Add(nameof(request.WCFontSize), request.WCFontSize.ToString());
            param.Add(nameof(request.WTFont), request.WTFont.ToString());
            param.Add(nameof(request.WTPreImg), request.WTPreImg?.ToString()??"");
            param.Add(nameof(request.WCPreImg), request.WCPreImg?.ToString()??"");
            result =await FileStreamUitl.PostFileStreamAsync(WebConfig.SiteDomain_CMSService + "CustomBatchOrder/AddShoppingCartBatch",
                cusFile, name, Request.Cookies, param);
            return Json(result);
        }


    }
}