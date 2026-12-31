using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
using SixLabors.ImageSharp.Processing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ZXing;
using ZXing.Common;
using ZXing.QrCode.Internal;

namespace ShoppingMall.Web.Util
{
    public class GenerateCode
    {
        /// <summary>
        /// 生成二维码图片
        /// </summary>
        /// <param name="str">带生成内容</param>
        /// <param name="width">生成图片的宽度</param>
        /// <param name="height">生成图片的高度</param>
        /// <param name="errorCorrectionLevel">图片质量等级</param>
        /// <returns></returns>
        public static byte[] CreateQrCodeImg(string str, int width, int height, string foreColor, string backColor, ErrorCorrectionLevel errorCorrectionLevel)
        {
            Color foreground = ParseHexColor(foreColor);
            Color background = ParseHexColor(backColor);
            var qrCodeWriter = new ZXing.BarcodeWriterPixelData()
            {
                Format = ZXing.BarcodeFormat.QR_CODE,
                Options = new ZXing.QrCode.QrCodeEncodingOptions
                {
                    DisableECI = true,
                    CharacterSet = "UTF-8",
                    Height = height,
                    Width = width,
                    Margin = 0,
                    ErrorCorrection = errorCorrectionLevel
                }
            };

            var qrCodeData = qrCodeWriter.Write(str);

            //using (Image<Rgba32> image = Image.Load(bitmap, out IImageFormat format))
            using (var qrCodeImage = Image.LoadPixelData<Rgba32>(qrCodeData.Pixels, qrCodeData.Width, qrCodeData.Height))
            {
                //不在支持背景色和前景色的设置
                qrCodeImage.Mutate(x => x.BackgroundColor(background));
                var threshold = 0.5f; // 亮度阈值
                for (int y = 0; y < qrCodeImage.Height; y++)
                {
                    for (int x = 0; x < qrCodeImage.Width; x++)
                    {
                        var pixel = qrCodeImage[x, y];

                        // 计算像素点的亮度作为比较基准
                        //var brightness = (pixel.R + pixel.G + pixel.B) / 3f / 255f;
                        var brightness = (0.2126f * pixel.R + 0.7152f * pixel.G + 0.0722f * pixel.B) / 255f;

                        // 根据亮度阈值判断像素点是否为前景色或背景色
                        var color = brightness > threshold ? background : foreground;

                        qrCodeImage[x, y] = color; // 设置像素点颜色
                    }
                }

                using (var memoryStream = new MemoryStream())
                {
                    qrCodeImage.Save(memoryStream, new SixLabors.ImageSharp.Formats.Png.PngEncoder());
                    return memoryStream.ToArray();
                }
            }
        }


        private static Rgba32 ParseHexColor(string hexColor)
        {
            hexColor = hexColor.TrimStart('#');
            if (hexColor.Length == 6)
            {
                byte r = byte.Parse(hexColor.Substring(0, 2), System.Globalization.NumberStyles.HexNumber);
                byte g = byte.Parse(hexColor.Substring(2, 2), System.Globalization.NumberStyles.HexNumber);
                byte b = byte.Parse(hexColor.Substring(4, 2), System.Globalization.NumberStyles.HexNumber);
                return Color.FromRgb(r, g, b);
            }
            else
            {
                throw new ArgumentException("Invalid hex color string.");
            }
        }

        //
        // 摘要:
        //     生成条形码图片
        //
        // 参数:
        //   str:
        //     带生成内容
        //
        //   width:
        //     生成图片的宽度
        //
        //   height:
        //     生成图片的高度
        //
        //   bf:
        //     编码方式
        public static byte[] CreateBarCodeImg(string str, int width, int height, BarcodeFormat bf = BarcodeFormat.CODE_128)
        {
            MultiFormatWriter multiFormatWriter = new MultiFormatWriter();
            BitMatrix matrix = multiFormatWriter.encode(str, bf, width, height);
            //return new ZXing.BarcodeWriterPixelData().Write(matrix);

            var qrCodeData = new ZXing.BarcodeWriterPixelData().Write(matrix);

            using (var qrCodeImage = Image.LoadPixelData<Rgba32>(qrCodeData.Pixels, qrCodeData.Width, qrCodeData.Height))
            {
                using (var memoryStream = new MemoryStream())
                {
                    qrCodeImage.Save(memoryStream, new SixLabors.ImageSharp.Formats.Png.PngEncoder());
                    return memoryStream.ToArray();
                }
            }
        }

        //
        // 摘要:
        //     BitmapToByte
        //
        // 参数:
        //   bitmap:
        //
        //   format:
        //     图片格式
        public static byte[] BitmapToByte(System.Drawing.Bitmap bitmap, System.Drawing.Imaging.ImageFormat format)
        {
            using MemoryStream memoryStream = new MemoryStream();
            bitmap.Save(memoryStream, format);
            byte[] array = new byte[memoryStream.Length];
            memoryStream.Seek(0L, SeekOrigin.Begin);
            memoryStream.Read(array, 0, Convert.ToInt32(memoryStream.Length));
            return array;
        }

    }
}
