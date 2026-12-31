using Gma.QrCodeNet.Encoding;
using Gma.QrCodeNet.Encoding.Windows.Render;
using Mc.Custom.ClientApp.WebSite.Util;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Mc.Custom.ClientApp.WebSite.Controllers
{
    public class CommonController : Controller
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

       
        public FileContentResult QrCode_Logo(string qr, int w = 270, int h = 270, ErrorCorrectionLevel l = ErrorCorrectionLevel.M)
        {
            Point? point = new Point(w, h);

            int qrCodeWidth = point.HasValue ? point.Value.X : 110;
            QrEncoder qrEncoder = new QrEncoder(l);
            QrCode qrCode = new QrCode();
            qrEncoder.TryEncode(qr, out qrCode);

            Gma.QrCodeNet.Encoding.Windows.Render.GraphicsRenderer renderer = new Gma.QrCodeNet.Encoding.Windows.Render.GraphicsRenderer(
                new Gma.QrCodeNet.Encoding.Windows.Render.FixedCodeSize(qrCodeWidth, Gma.QrCodeNet.Encoding.Windows.Render.QuietZoneModules.Two), new SolidBrush(Color.Black), new SolidBrush(Color.White));
            DrawingSize dSize = renderer.SizeCalculator.GetSize(qrCode.Matrix.Width);
            Bitmap map = new Bitmap(dSize.CodeWidth, dSize.CodeWidth);
            Graphics g = Graphics.FromImage(map);
            renderer.Draw(g, qrCode.Matrix);
            // 追加Logo图片 ,注意控制Logo图片大小和二维码大小的比例
            Image img = Image.FromFile(@"E:\zxtfc.png");
            Point imgPoint = new Point((map.Width - img.Width) / 2, (map.Height - img.Height) / 2);
            g.DrawImage(img, imgPoint.X, imgPoint.Y, img.Width, img.Height);

            MemoryStream strem = new MemoryStream();
            map.Save(strem, System.Drawing.Imaging.ImageFormat.Png);
            

            return File(strem.ToArray(), "image/png");
        }

        public FileContentResult ExQrCode(string qr, int w = 270, int h = 270, ErrorCorrectionLevel l = ErrorCorrectionLevel.M)
        {
            #region 二维码加密
            // 二维码加密规则为 qr+时间戳(30秒内的码有效)
            qr = DateTime.Now.ToSeconds() + "_" + qr;
            // 加密
            qr = qr.DES64Encrypt("@#SnM*12"); 
            #endregion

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
    }
}