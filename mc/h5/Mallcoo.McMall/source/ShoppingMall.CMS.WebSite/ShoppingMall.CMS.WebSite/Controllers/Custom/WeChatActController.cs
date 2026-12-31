using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.BatchCustom.Dto;
using ShoppingMall.CMS.BusinessModel.BatchCustom.Request;
using ShoppingMall.CMS.BusinessModel.Custom.Request;
using ShoppingMall.CMS.BusinessModel.Custom.Response;
using ShoppingMall.CMS.WebSite.Core;
using ShoppingMall.CMS.WebSite.Core.APIClient;
using ShoppingMall.CMS.WebSite.Filters;
using ShoppingMall.CMS.WebSite.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ShoppingMall.CMS.WebSite.Controllers.Custom
{
    public class WeChatActController : BaseController
    {
        // GET: WeChatAct
        public ActionResult Index()
        {
            ViewBag.MallID = MallID;
            return View();
        }

        /// <summary>
        /// 导入参与用户
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult ImportExcel()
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
            result = FileStreamUitl.PostFileStream(WebConfig.SiteDomain_CMSService + "WeChatAct/ImportExcelData?mallId=" + MallID,
                files, name, Request.Cookies);
            return Json(result);
        }

        /// <summary>
        /// 获取列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public JsonResult GetList(GetWeChatActRequest request) {
            var result = CMSAPIClient._client.Post<GetWeChatActRequest, PageResult<List<GetWeChatActModel>>>("WeChatAct/GetList", request);
            return Json(result);
        }
    }
}