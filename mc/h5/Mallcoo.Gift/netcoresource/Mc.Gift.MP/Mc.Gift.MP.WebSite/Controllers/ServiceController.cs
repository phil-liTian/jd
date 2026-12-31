using Gma.QrCodeNet.Encoding;
using Mc.Gift.MP.WebSite.Util;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Web;

namespace Mc.Gift.MP.WebSite.Controllers
{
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
            string UploadBasePath = CommonBLL.UploadBasePath;
            string DynamicImagePath = CommonBLL.DynamicImagePath;

            return Json(new { UploadBasePath = UploadBasePath, DynamicImagePath = DynamicImagePath });
        }
        #endregion


        /// <summary>
        /// 生成二维码
        /// </summary>
        /// <param name="queryString"></param>
        /// <param name="width"></param>
        /// <param name="height"></param>
        /// <returns></returns>
        public FileContentResult GeneralQrCode(string queryString, int width, int height)
        {
            using (MemoryStream strem = Web.Util.QRCode.CreateQrStream(queryString, new Point(width, height), ErrorCorrectionLevel.H))
            {
                return File(strem.ToArray(), "image/png");
            }
        }


    }
}