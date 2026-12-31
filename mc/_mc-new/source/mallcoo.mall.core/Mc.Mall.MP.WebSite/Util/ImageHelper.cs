using SkiaSharp;

namespace Mc.Mall.MP.WebSite.Util
{
    public class ImageHelper
    {
        private static readonly HttpClient client = new HttpClient();

        public static async Task<SKBitmap> GetImageFromUrlAsync(string url)
        {
            // 使用 HttpClient 发送异步请求
            using (HttpResponseMessage response = await client.GetAsync(url))
            {
                response.EnsureSuccessStatusCode();
                using (Stream responseStream = await response.Content.ReadAsStreamAsync())
                {
                    // 从流中创建图像
                    return SKBitmap.Decode(responseStream);
                }
            }
        }

        public static SKBitmap MergeQrImg(SKBitmap qrImg, SKBitmap headerImg, double n = 0.23)
        {
            int num = 10;
            int num2 = (int)((10 * qrImg.Width - 46 * num) * 1f / 46f);

            // 缩放 headerImg
            SKBitmap resizedHeaderImg = headerImg.Resize(new SKImageInfo(num2, num2 * headerImg.Height / headerImg.Width), SKFilterQuality.High);
            if (resizedHeaderImg == null)
            {
                throw new InvalidOperationException("Failed to resize header image");
            }

            int num3 = resizedHeaderImg.Width + num;

            // 创建透明背景的 bitmap
            SKBitmap bitmap = new SKBitmap(num3, num3);
            using (var canvas = new SKCanvas(bitmap))
            {
                canvas.Clear(SKColors.Transparent);

                // 绘制白色圆角矩形背景
                var paint = new SKPaint
                {
                    Color = SKColors.White,
                    IsAntialias = true
                };
                var rect = new SKRect(0, 0, num3 - 1, num3 - 1);
                var path = CreateRoundedRectanglePath(rect, 7);
                canvas.DrawPath(path, paint);

                // 绘制 header 图像
                var headerRect = new SKRect((num3 - resizedHeaderImg.Width) / 2, (num3 - resizedHeaderImg.Height) / 2,
                                            (num3 + resizedHeaderImg.Width) / 2, (num3 + resizedHeaderImg.Height) / 2);
                canvas.DrawBitmap(resizedHeaderImg, headerRect);
            }

            // 创建最终合并的 bitmap
            SKBitmap mergedBitmap = new SKBitmap(qrImg.Width, qrImg.Height);
            using (var canvas = new SKCanvas(mergedBitmap))
            {
                canvas.Clear(SKColors.Transparent);

                // 绘制 QR 图像
                canvas.DrawBitmap(qrImg, 0, 0);

                // 绘制中间的白色圆角矩形和 header 图像
                var finalRect = new SKRect((qrImg.Width - bitmap.Width) / 2, (qrImg.Height - bitmap.Height) / 2,
                                           (qrImg.Width + bitmap.Width) / 2, (qrImg.Height + bitmap.Height) / 2);
                canvas.DrawBitmap(bitmap, finalRect);
            }

            // 释放资源
            resizedHeaderImg.Dispose();
            bitmap.Dispose();

            return mergedBitmap;
        }

        private static SKPath CreateRoundedRectanglePath(SKRect rect, float radius)
        {
            var path = new SKPath();
            path.AddRoundRect(rect, radius, radius);
            return path;
        }
        private static SKBitmap ZoomPic(SKBitmap initImage, double n)
        {
            int newWidth = (int)(initImage.Width * n);
            int newHeight = (int)(initImage.Height * n);

            // 创建一个新的 SKBitmap 以存储缩放后的图像
            var resizedImage = new SKBitmap(newWidth, newHeight);

            using (var canvas = new SKCanvas(resizedImage))
            {
                // 设置高质量插值模式
                var paint = new SKPaint
                {
                    FilterQuality = SKFilterQuality.High,
                    IsAntialias = true
                };

                // 绘制缩放后的图像
                var destRect = new SKRect(0, 0, newWidth, newHeight);
                var srcRect = new SKRect(0, 0, initImage.Width, initImage.Height);
                canvas.DrawBitmap(initImage, srcRect, destRect, paint);
            }

            return resizedImage;
        }
    }
}
