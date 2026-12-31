//using Gma.QrCodeNet.Encoding;
using Newtonsoft.Json;
using ShoppingMall.ClientApp.ServiceModel;
using ShoppingMall.Mobile.WebSite.Core.APIClient;
using ShoppingMall.Mobile.WebSite.Filters;
using ShoppingMall.Mobile.WebSite.Results;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using ZXing.QrCode.Internal;

namespace ShoppingMall.Mobile.WebSite.Controllers
{
    /// <summary>
    /// 
    /// </summary>
    public class ServiceController : BaseController
    {
        /// <summary>
        /// 访问API
        /// </summary>
        /// <param name="url"></param>
        /// <returns></returns>
        public ActionResult GetApi(string _url, string _method = "post")
        {
            Dictionary<string, string> parameters = new Dictionary<string, string>();

            foreach (var k in Request.QueryString.AllKeys)
            {
                if (!string.IsNullOrEmpty(k))
                {
                    parameters[k] = Request.QueryString[k];
                }
            }
            foreach (var k in Request.Form.AllKeys)
            {
                if (!string.IsNullOrEmpty(k))
                {
                    parameters[k] = Request.Form[k];
                }
            }
            parameters.Remove("_url");
            parameters.Remove("_method");
            string res = null;

            //switch (_method.ToLower())
            //{
            //    case "get":
            //        res = ClientAppAPIClient.GetInstance.Invoke(_url, parameters);
            //        break;
            //    case "post":
            //        res = ClientAppAPIClient.GetInstance.Post(_url, parameters);
            //        break;
            //    case "put":
            //        res = ClientAppAPIClient.GetInstance.Put(_url, parameters);
            //        break;
            //}
            res = ClientAppAPIClient.GetInstance.Invoke<Raven.Rpc.IContractModel.RequestModel, string>(_url, new Raven.Rpc.IContractModel.RequestModel(), parameters,timeout:10*1000);

            ResponseModel responseModel = JsonConvert.DeserializeObject<ResponseModel>(res);
            if (responseModel.Code == ClientApp.Code.CodeEnum.UserTokenIsError || (int)responseModel.Code == 320)
            {
                return Json(new { m = responseModel.Code, e = responseModel.Message, d = GetLoginUrl() }, JsonRequestBehavior.AllowGet);
            }
            else
            {
                return new JsonStringResult(res);
            }
        }

        //#region 生成二维码图片
        ///// <summary>
        ///// 生成二维码图片
        ///// </summary>
        ///// <param name="qr"></param>
        ///// <param name="w"></param>
        ///// <param name="h"></param>
        ///// <param name="l"></param>
        ///// <returns></returns>
        //public FileContentResult QrCode(string qr, int w, int h, ErrorCorrectionLevel l = ErrorCorrectionLevel.M)
        //{
        //    MemoryStream strem = ShoppingMall.Web.Util.QRCode.CreateQrStream(qr, new Point(w, h), l);
        //    return File(strem.ToArray(), "image/png");
        //}
        //#endregion

        #region 生成二维码
        /// <summary>
        /// 生成二维码
        /// </summary>
        /// <param name="code">带生成内容</param>
        /// <param name="w">生成图片的宽度</param>
        /// <param name="h">生成图片的高度</param>
        /// <returns></returns>
        public FileContentResult QrCode(string code, int w, int h)
        {
            var bitmap = Mc.Web.Util.GenerateCode.CreateQrCodeImg(code, w, h, ErrorCorrectionLevel.L);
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
        public FileContentResult BarCode(string code, int w, int h)
        {
            var bitmap = Mc.Web.Util.GenerateCode.CreateBarCodeImg(code, w, h);
            return File(Mc.Web.Util.GenerateCode.BitmapToByte(bitmap, ImageFormat.Png), "image/png");
        }

        #endregion

    }
}