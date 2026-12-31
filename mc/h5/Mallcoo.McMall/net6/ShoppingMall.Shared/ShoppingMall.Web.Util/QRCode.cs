using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
//using com.google.zxing;
//using COMMON = com.google.zxing.common;
using System.Drawing;
using System.Web;
//using Gma.QrCodeNet.Encoding;
using System.IO;
using System.Drawing.Imaging;
namespace ShoppingMall.Web.Util
{
    /// <summary>
    /// 二维码图片类
    /// </summary>
    public class QRCode
    {
        ///// <summary>
        ///// 生成一个二维码
        ///// </summary>
        ///// <param name="inputText"></param>
        ///// <param name="width"></param>
        ///// <param name="height"></param>
        //public QRCode(string inputText, int width, int height)
        //{
        //    OutputImgStream(inputText, width, height);
        //}

        ///// <summary>
        ///// 解码
        ///// </summary>
        ///// <returns></returns>
        //public static string DecodeRQCode(string filefullname)
        //{
        //    Image img = Image.FromFile(filefullname);
        //    Bitmap bmap;
        //    try
        //    {
        //        bmap = new Bitmap(img);
        //    }
        //    catch
        //    {
        //        return "";
        //    }
        //    if (bmap == null)
        //    {
        //        return "";
        //    }
        //    LuminanceSource source = new RGBLuminanceSource(bmap, bmap.Width, bmap.Height);
        //    com.google.zxing.BinaryBitmap bitmap = new com.google.zxing.BinaryBitmap(new COMMON.HybridBinarizer(source));
        //    Result result;
        //    try
        //    {
        //        result = new MultiFormatReader().decode(bitmap);
        //    }
        //    catch
        //    {

        //        return "";
        //    }

        //    return result.Text;
        //}


        ///// <summary>
        ///// 生产二维码图片
        ///// </summary>
        ///// <param name="matrix"></param>
        ///// <returns></returns>
        //public static Bitmap toBitmap(com.google.zxing.common.ByteMatrix matrix)
        //{
        //    int width = matrix.Width;
        //    int height = matrix.Height;
        //    Bitmap bmap = new Bitmap(width, height, System.Drawing.Imaging.PixelFormat.Format32bppArgb);
        //    for (int x = 0; x < width; x++)
        //    {
        //        for (int y = 0; y < height; y++)
        //        {
        //            bmap.SetPixel(x, y, matrix.get_Renamed(x, y) != -1 ? ColorTranslator.FromHtml("0xFF000000") : ColorTranslator.FromHtml("0xFFFFFFFF"));
        //        }
        //    }
        //    return bmap;
        //}

        ///// <summary>
        ///// 输出图片流
        ///// </summary>
        ///// <param name="inputText"></param>
        ///// <param name="width"></param>
        ///// <param name="height"></param>
        //public void OutputImgStream(string inputText,int width,int height)
        //{
        //    COMMON.ByteMatrix byteMatrix = new MultiFormatWriter().encode(inputText, BarcodeFormat.QR_CODE, width, height);
        //    Bitmap bmap = toBitmap(byteMatrix);
        //    bmap.Save(HttpContext.Current.Response.OutputStream, System.Drawing.Imaging.ImageFormat.Png);
        //    HttpContext.Current.Response.ContentType = "image/png";
        //}

        ///// <summary>
        ///// 生成二维码图片
        ///// </summary>
        ///// <param name="qrContent"></param>
        ///// <param name="point"></param>
        ///// <param name="level"></param>
        ///// <returns></returns>
        //public static Bitmap CreateQrCodeImg(string qrContent, Point point, ErrorCorrectionLevel level = ErrorCorrectionLevel.H)
        //{
        //    using (Bitmap objBitmap = new Bitmap(point.X, point.Y))
        //    {
        //        using (Graphics g = Graphics.FromImage(objBitmap))
        //        {
        //            //打印二维码
        //            QrEncoder qrEncoder = new QrEncoder(level);
        //            QrCode qrCode = qrEncoder.Encode(qrContent);
        //            Gma.QrCodeNet.Encoding.Windows.Render.GraphicsRenderer renderer = new Gma.QrCodeNet.Encoding.Windows.Render.GraphicsRenderer(new Gma.QrCodeNet.Encoding.Windows.Render.FixedModuleSize(5, Gma.QrCodeNet.Encoding.Windows.Render.QuietZoneModules.Two), new SolidBrush(Color.Black), new SolidBrush(Color.White));

        //            renderer.Draw(g, qrCode.Matrix, point);

        //            return objBitmap;
        //        }
        //    }
        //}

        ///// <summary>
        ///// 
        ///// </summary>
        ///// <param name="qrContent"></param>
        ///// <param name="level"></param>
        ///// <returns></returns>
        //public static byte[] CreateQrBytes(string qrContent, ErrorCorrectionLevel level = ErrorCorrectionLevel.H)
        //{
        //    QrEncoder qrEncoder = new QrEncoder(level);
        //    QrCode qrCode = new QrCode();
        //    qrEncoder.TryEncode(qrContent, out qrCode);

        //    Gma.QrCodeNet.Encoding.Windows.Render.GraphicsRenderer renderer = new Gma.QrCodeNet.Encoding.Windows.Render.GraphicsRenderer(new Gma.QrCodeNet.Encoding.Windows.Render.FixedModuleSize(5, Gma.QrCodeNet.Encoding.Windows.Render.QuietZoneModules.Two), new SolidBrush(Color.Black), new SolidBrush(Color.White));

        //    MemoryStream ms = new MemoryStream();
        //    renderer.WriteToStream(qrCode.Matrix, ImageFormat.Png, ms);

        //    byte[] bytes = ms.ToArray();
        //    ms.Close();
        //    return bytes;
        //}

        ///// <summary>
        ///// 
        ///// </summary>
        ///// <param name="qrContent"></param>
        ///// <param name="point"></param>
        ///// <param name="level"></param>
        ///// <returns></returns>
        //public static MemoryStream CreateQrStream(string qrContent, Point? point = null, ErrorCorrectionLevel level = ErrorCorrectionLevel.H)
        //{
        //    int qrCodeWidth = point.HasValue ? point.Value.X : 110;
        //    QrEncoder qrEncoder = new QrEncoder(level);
        //    QrCode qrCode = new QrCode();
        //    qrEncoder.TryEncode(qrContent, out qrCode);

        //    Gma.QrCodeNet.Encoding.Windows.Render.GraphicsRenderer renderer = new Gma.QrCodeNet.Encoding.Windows.Render.GraphicsRenderer(
        //        new Gma.QrCodeNet.Encoding.Windows.Render.FixedCodeSize(qrCodeWidth, Gma.QrCodeNet.Encoding.Windows.Render.QuietZoneModules.Two), new SolidBrush(Color.Black), new SolidBrush(Color.White));

        //    MemoryStream ms = new MemoryStream();
        //    if (point.HasValue)
        //    {
        //        renderer.WriteToStream(qrCode.Matrix, ImageFormat.Png, ms, point.Value);
        //    }
        //    else
        //    {
        //        renderer.WriteToStream(qrCode.Matrix, ImageFormat.Png, ms);
        //    }

        //    return ms;
        //}
    }
}
