using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Net.Http;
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
        /// <param name="l">生成图片质量</param>
        /// <returns></returns>
        [HttpGet]
        public FileContentResult CreateQrCode(string code, int w, int h,int l=4)
        {
            ErrorCorrectionLevel errorCorrectionLevel = ErrorCorrectionLevel.H;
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
                    errorCorrectionLevel = ErrorCorrectionLevel.H;
                    break;

            }
            var bitmap = Mc.Web.Util.GenerateCode.CreateQrCodeImg(code, w, h, errorCorrectionLevel);
            return File(Mc.Web.Util.GenerateCode.BitmapToByte(bitmap, ImageFormat.Png), "image/png");
        }
        #region 生成二维码
        /// <summary>
        /// 生成二维码
        /// </summary>
        /// <param name="code">带生成内容</param>
        /// <param name="w">生成图片的宽度</param>
        /// <param name="h">生成图片的高度</param>
        /// <param name="l">生成图片质量</param>
        /// <returns></returns>
        [HttpGet]
        public FileContentResult CreateColorQrCode(string code, int w, int h, int l = 4, string foreColor = "#000000", string backColor = "#FFFFFF")
        {
            ErrorCorrectionLevel errorCorrectionLevel = ErrorCorrectionLevel.H;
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
                    errorCorrectionLevel = ErrorCorrectionLevel.H;
                    break;

            }
            var bitmap = Mc.Web.Util.GenerateCode.CreateQrCodeImg(code, w, h, foreColor, backColor, errorCorrectionLevel);
            return File(Mc.Web.Util.GenerateCode.BitmapToByte(bitmap, ImageFormat.Png), "image/png");
        }
        #endregion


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