using Microsoft.AspNetCore.Mvc;
using System.Drawing.Imaging;
using System.Drawing;
using Gma.QrCodeNet.Encoding;

namespace Mc.Custom.ClientApp.Service.Controllers
{
    [Route("[controller]/[action]")]
    [ApiController]
    public class CommonController : ControllerBase
    {
        public FileContentResult QrCode(string qr, int w = 270, int h = 270, ErrorCorrectionLevel l = ErrorCorrectionLevel.M)
        {
            Point? point = new Point(w, h);

            int qrCodeWidth = point.HasValue ? point.Value.X : 110;
            QrEncoder qrEncoder = new QrEncoder(l);
            qrEncoder.TryEncode(qr, out QrCode qrCode);
            Gma.QrCodeNet.Encoding.Windows.Render.GraphicsRenderer renderer = new Gma.QrCodeNet.Encoding.Windows.Render.GraphicsRenderer(
            new Gma.QrCodeNet.Encoding.Windows.Render.FixedCodeSize(qrCodeWidth, Gma.QrCodeNet.Encoding.Windows.Render.QuietZoneModules.Two), new SolidBrush(Color.Black), new SolidBrush(Color.White));
            MemoryStream strem = new MemoryStream();

            renderer.WriteToStream(qrCode.Matrix, ImageFormat.Png, strem);

            return File(strem.ToArray(), "image/png");
        }
    }
}
