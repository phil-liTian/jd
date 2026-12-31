using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.BatchCustom.Request;
using ShoppingMall.CMS.BusinessModel.Custom.Request;
using ShoppingMall.CMS.WebSite.Core;
using ShoppingMall.CMS.WebSite.Core.APIClient;
using ShoppingMall.CMS.WebSite.Filters;
using ShoppingMall.CMS.WebSite.Util;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.ModelBinding;
using System.Web.Mvc;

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
        public ActionResult ImportExcel(AddShoppingCartBatctRequest request)
        {
            var result = new Result();
            HttpPostedFileBase files = Request.Files["cusFile"];
            if (files == null)
            {
                result.Code = CodeEnum.Error;
                result.Message = "请选择文件";
                return Json(result);
            }
            string name = files.FileName;
            //判断是不是Excel文件
            string currFileExtension = name.Substring(name.LastIndexOf("."));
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
            result = FileStreamUitl.PostFileStream(WebConfig.SiteDomain_CMSService + "CustomBatchOrder/AddShoppingCartBatch",
                files, name, Request.Cookies, param);
            return Json(result);
        }


    }
}