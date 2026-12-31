//using Gma.QrCodeNet.Encoding;
//using System;
//using System.Collections.Generic;
//using System.Drawing;
//using System.Drawing.Imaging;
//using System.IO;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace Mc.ClientUser.Util
//{
//    public class QRCode
//    {
//        /// <summary>
//        /// 
//        /// </summary>
//        /// <param name="qrContent"></param>
//        /// <param name="point"></param>
//        /// <param name="level"></param>
//        /// <returns></returns>
//        public static MemoryStream CreateQrStream(string qrContent, Point? point = null, ErrorCorrectionLevel level = ErrorCorrectionLevel.H)
//        {
//            int qrCodeWidth = point.HasValue ? point.Value.X : 110;
//            QrEncoder qrEncoder = new QrEncoder(level);
//            QrCode qrCode = new QrCode();
//            qrEncoder.TryEncode(qrContent, out qrCode);

//            Gma.QrCodeNet.Encoding.Windows.Render.GraphicsRenderer renderer = new Gma.QrCodeNet.Encoding.Windows.Render.GraphicsRenderer(
//                new Gma.QrCodeNet.Encoding.Windows.Render.FixedCodeSize(qrCodeWidth, Gma.QrCodeNet.Encoding.Windows.Render.QuietZoneModules.Two), new SolidBrush(Color.Black), new SolidBrush(Color.White));

//            MemoryStream ms = new MemoryStream();
//            if (point.HasValue)
//            {
//                renderer.WriteToStream(qrCode.Matrix, ImageFormat.Png, ms, point.Value);
//            }
//            else
//            {
//                renderer.WriteToStream(qrCode.Matrix, ImageFormat.Png, ms);
//            }

//            return ms;
//        }
//    }
//}
