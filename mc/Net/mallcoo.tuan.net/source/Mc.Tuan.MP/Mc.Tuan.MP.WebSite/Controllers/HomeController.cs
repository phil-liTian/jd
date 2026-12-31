using Mc.Tuan.MP.WebSite.Util;
using Microsoft.AspNetCore.Mvc;

namespace Mc.Tuan.MP.WebSite.Controllers
{
    public class HomeController : BaseController
    {
        // GET: Home
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult Error()
        {
            return View();
        }

        #region 获取图片上传配置路径
        /// <summary>
        /// 获取图片上传配置路径
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public JsonResult GetPicUploadConfig()
        {
            //2015-04图片上传地址整合
            string UploadBasePath = WebConfig.Site_Upload;
            string DynamicImagePath = WebConfig.Site_i1;

            return Json(new { UploadBasePath = UploadBasePath, DynamicImagePath = DynamicImagePath });
        }
        #endregion
    }
}