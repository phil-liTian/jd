using Gma.QrCodeNet.Encoding;
using Mc.Custom.ClientApp.Service.ContractModel.MallExtentionConfig;
using Mc.Gift.ClientApp.WebSite.Controllers;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Mc.Gift.ClientApp.WebSite.Areas.Gift.Controllers
{
    public class GiftController : BaseController
    {

        public FileContentResult QrCode(string qr, int w = 270, int h = 270, ErrorCorrectionLevel l = ErrorCorrectionLevel.M)
        {
            Point? point = new Point(w, h);

            int qrCodeWidth = point.HasValue ? point.Value.X : 110;
            QrEncoder qrEncoder = new QrEncoder(l);
            QrCode qrCode = new QrCode();
            qrEncoder.TryEncode(qr, out qrCode);

            Gma.QrCodeNet.Encoding.Windows.Render.GraphicsRenderer renderer = new Gma.QrCodeNet.Encoding.Windows.Render.GraphicsRenderer(
                new Gma.QrCodeNet.Encoding.Windows.Render.FixedCodeSize(qrCodeWidth, Gma.QrCodeNet.Encoding.Windows.Render.QuietZoneModules.Two), new SolidBrush(Color.Black), new SolidBrush(Color.White));

            MemoryStream strem = new MemoryStream();
            if (point.HasValue)
            {
                renderer.WriteToStream(qrCode.Matrix, ImageFormat.Png, strem, point.Value);
            }
            else
            {
                renderer.WriteToStream(qrCode.Matrix, ImageFormat.Png, strem);
            }

            return File(strem.ToArray(), "image/png");
        }

        public async Task<ActionResult> List()
        {
            var config = await Mc.Custom.Client.APIClient.GetInstance.GetMallExtentionConfigAsync(new MallExtentionConfigRequest { MallID = MallID, ConfigKey = "IsUseGiftListV3" });
            var isUseListV3 = false;
            if (config.Code == 1)
            {
                isUseListV3 = config.Data.ConfigValue == "1";
            }
            if (isUseListV3)
                return View("List_V3");

            return View("List_V2");
        }

        public ActionResult Detail()
        {
            return View("Detail_V2");
        }

        public ActionResult Record()
        {
            return View("Record_V2");
            //return View();
        }

        public ActionResult RecordDetail()
        {
            return View();
        }

        public ActionResult ListV3()
        {
            return View("List_V3");
        }

        public async Task<ActionResult> Exchange()
        {
            if ((await GetUID()) == 0)
            {
                return RedirectLogin();
            }
            return View();
        }

        /// <summary>
        /// 支付结果页
        /// </summary>
        /// <returns></returns>
        public ActionResult Result()
        {

            return View();
        }

        #region 口碑网
        public ActionResult KbDetail()
        {
            return View();
        }

        public ActionResult KbExchange()
        {
            return View();
        }
        #endregion
    }
}