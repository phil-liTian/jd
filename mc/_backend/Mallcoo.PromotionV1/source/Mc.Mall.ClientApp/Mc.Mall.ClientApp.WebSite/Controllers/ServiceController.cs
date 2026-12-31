using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using ZXing;
using ZXing.Common;
using ZXing.QrCode;
using ZXing.QrCode.Internal;

namespace Mc.Mall.ClientApp.WebSite.Controllers
{
    /// <summary>
    /// 服务类
    /// </summary>
    [Raven.AspNet.MvcExtensions.Tracing.NonTracing]
    public class ServiceController : Controller
    {
        #region 生成二维码
        /// <summary>
        /// 生成二维码
        /// </summary>
        /// <param name="code">带生成内容</param>
        /// <param name="w">生成图片的宽度</param>
        /// <param name="h">生成图片的高度</param>
        /// <returns></returns>
        [HttpGet]
        public FileContentResult CreateQrCode(string code, int w, int h)
        {
            var bitmap = Mc.Web.Util.GenerateCode.CreateQrCodeImg(code, w, h, ErrorCorrectionLevel.H);
            return File(Mc.Web.Util.GenerateCode.BitmapToByte(bitmap, ImageFormat.Png), "image/png");
        }
        #endregion

        #region 生成条形码

        /// <summary>
        /// 生成条形码
        /// </summary>
        /// <param name="str">带生成内容</param>
        /// <param name="w">生成图片的宽度</param>
        /// <param name="h">生成图片的高度</param>
        /// <returns></returns>
        [HttpGet]
        public FileContentResult CreateBarCode(string code, int w, int h)
        {
            var bitmap = Mc.Web.Util.GenerateCode.CreateBarCodeImg(code, w, h);
            return File(Mc.Web.Util.GenerateCode.BitmapToByte(bitmap, ImageFormat.Png), "image/png");
        }

        #endregion

        protected override void OnActionExecuted(ActionExecutedContext filterContext)
        {
            if (Request.UrlReferrer != null && !string.IsNullOrWhiteSpace(Request.UrlReferrer.Host) && Request.UrlReferrer.Host.EndsWith("mallcoo.cn", StringComparison.InvariantCultureIgnoreCase))
            {
                Response.Headers.Add("Access-Control-Allow-Origin", "http://" + Request.UrlReferrer.Host);
            }
            base.OnActionExecuted(filterContext);
        }
    }
}