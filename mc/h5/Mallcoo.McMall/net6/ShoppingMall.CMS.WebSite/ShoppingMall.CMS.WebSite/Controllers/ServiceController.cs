using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.AspNetCore.Mvc;
using SkyApm.Diagnostics;

namespace ShoppingMall.CMS.WebSite.Controllers
{
    [Obsolete]
    public class ServiceController : Controller
    { 
        #region 获取图片上传配置路径
        /// <summary>
        /// 获取图片上传配置路径
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public JsonResult GetPicUploadConfig()
        {
            //2015-04图片上传地址整合
            string UploadBasePath = ShoppingMall.CMS.WebSite.Core.WebConfig.UploadBasePath;
            string DynamicImagePath = ShoppingMall.CMS.WebSite.Core.WebConfig.DynamicImagePath;

            return Json(new { UploadBasePath = UploadBasePath, DynamicImagePath = DynamicImagePath });
        }
        #endregion
	}
}