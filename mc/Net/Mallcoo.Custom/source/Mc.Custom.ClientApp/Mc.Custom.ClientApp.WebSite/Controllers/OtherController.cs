using System.Threading.Tasks;
using System.Web.Mvc;

namespace Mc.Custom.ClientApp.WebSite.Controllers
{
    public class OtherController : BaseController
    {
        /// <summary>
        /// 中间页
        /// </summary>
        /// <returns></returns>
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public ActionResult Temp()
        {
            return View();
        }

        #region QR生成二维码图片

        /// <summary>
        /// 生成二维码图片
        /// </summary>
        /// <param name="qr"></param>
        /// <param name="w"></param>
        /// <param name="h"></param>
        /// <param name="l"></param>
        /// <returns></returns>
        public FileContentResult QrCode(string qr, int w, int h, Gma.QrCodeNet.Encoding.ErrorCorrectionLevel l = Gma.QrCodeNet.Encoding.ErrorCorrectionLevel.M)
        {
            System.IO.MemoryStream strem = Web.Util.QRCode.CreateQrStream(qr, new System.Drawing.Point(w, h), l);

            return File(strem.ToArray(), "image/png");
        }
        #endregion

        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public ActionResult Map()
        {
            return View();
        }

        /// <summary>
        /// 获取用户ID中间页面
        /// </summary>
        /// <returns></returns>
        public async Task<ActionResult> UTemp(string cb = "")
        {
            var uid = await GetUID();
            if (cb.IndexOf("?") != -1)
            {
                cb += "&uid=" + uid;
            }
            else
            {
                cb += "?uid=" + uid;
            }
            return Redirect(cb);
        }

        /// <summary>
        /// 微信/支付宝/口碑端口扫码,跳转卡包
        /// </summary>
        /// <returns></returns>
        // [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public ActionResult Scan()
        {
            ViewBag.UserAgent = Request.UserAgent;
            return View();
        }

        /// <summary>
        /// 微众中间页面
        /// </summary>
        /// <returns></returns>
        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]
        public async Task<ActionResult> WeBank()
        {
            ViewBag.UID = await GetUID();
            ViewBag.NoWeixinJS = true;
            return View();
        }

        [Mc.Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]//需要自动登录的页面
        public ActionResult Exit(string pid,string pn)
        {
            return View();
        }

    }
}