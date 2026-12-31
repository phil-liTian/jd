using Microsoft.AspNetCore.Mvc;
using ZXing.QrCode.Internal;

namespace Mc.Custom.ClientApp.WebSite.Controllers
{
    public class CommonController : Controller
    {
        public FileContentResult QrCode(string qr,int w = 270, int h = 270)
        {
            var bytes = Mc.Web.Util.QRCode.CreateQrCodeImg(qr, w, h, errorCorrectionLevel: ErrorCorrectionLevel.M);
            return File(bytes, "image/png");
        }

    }
}
