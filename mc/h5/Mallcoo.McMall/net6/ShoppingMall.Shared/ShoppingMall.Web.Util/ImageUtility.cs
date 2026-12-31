using System.Collections.Generic;
using System.Configuration;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Web.Util
{
    public class ImageUtility
    {
        #region 切图
        /// <summary>
        /// 切图
        /// </summary>
        /// <param name="original_image"></param>
        /// <param name="final_image"></param>
        /// <param name="graphic"></param>
        /// <param name="target_width"></param>
        /// <param name="target_height"></param>
        //public static void CutImageMethod(System.Drawing.Image original_image, ref System.Drawing.Bitmap final_image, ref System.Drawing.Graphics graphic, int target_width, int target_height)
        //{
        //    int width = original_image.Width;
        //    int height = original_image.Height;
        //    int new_width, new_height;
        //    if ((double)original_image.Width / (double)original_image.Height > (double)target_width / (double)target_height)
        //    {
        //        height = original_image.Height;
        //        width = original_image.Height * target_width / target_height;
        //        new_height = 0;
        //        new_width = (original_image.Width - width) / 2;
        //    }
        //    else
        //    {
        //        width = original_image.Width;
        //        height = original_image.Width * target_height / target_width;
        //        new_width = 0;
        //        new_height = (original_image.Height - height) / 2;
        //    }
        //    //新建一个bmp图片
        //    final_image = new System.Drawing.Bitmap(target_width, target_height);

        //    //新建一个画板
        //    graphic = System.Drawing.Graphics.FromImage(final_image);

        //    //设置高质量插值法
        //    graphic.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;

        //    //设置高质量,低速度呈现平滑程度
        //    graphic.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;

        //    //清空画布并以透明背景色填充
        //    graphic.Clear(System.Drawing.Color.Transparent);

        //    //在指定位置并且按指定大小绘制原图片的指定部分
        //    graphic.DrawImage(original_image, new System.Drawing.Rectangle(0, 0, target_width, target_height),
        //        new System.Drawing.Rectangle(new_width, new_height, width, height),
        //        System.Drawing.GraphicsUnit.Pixel);
        //}
        #endregion

        #region 获取图片字节数组
        /// <summary>
        /// 获取图片字节数组
        /// </summary>
        /// <param name="imageData"></param>
        /// <returns></returns>
        //public static byte[] ToByte(Image imageData)
        //{
        //    MemoryStream Ms = new MemoryStream();
        //    imageData.Save(Ms, System.Drawing.Imaging.ImageFormat.Bmp);//把图像数据序列化到内存
        //    byte[] imgByte = new byte[Ms.Length];
        //    Ms.Position = 0;
        //    Ms.Read(imgByte, 0, Convert.ToInt32(Ms.Length));//反序列，存放在字节数组里
        //    Ms.Close();
        //    return imgByte;

        //}
        #endregion

        #region 生成图片时，获取图片类型
        /// <summary>
        /// 生成图片时，获取图片类型
        /// </summary>
        /// <param name="mimeType">包含编码解码器的多用途网际邮件扩充协议 (MIME) 类型的字符串</param>
        /// <returns></returns>
        //public static ImageCodecInfo GetImageCodecInfo(string mimeType)
        //{
        //    ImageCodecInfo[] imageCodeInfos = ImageCodecInfo.GetImageEncoders();
        //    foreach (ImageCodecInfo imageCode in imageCodeInfos)
        //    {
        //        if (imageCode.MimeType == mimeType) return imageCode;
        //    }
        //    return null;
        //}

        #endregion

        #region 获取图片编码参数(用于控制图片生成的大小)
        /// <summary>
        /// 获取图片编码参数(用于控制图片生成的大小)
        /// </summary>
        /// <param name="quality">压缩质量比(1-100)</param>
        /// <returns></returns>
        //public static EncoderParameters GetImageEncoderParameters(long quality)
        //{
        //    EncoderParameter ep = new EncoderParameter(System.Drawing.Imaging.Encoder.Quality, quality);
        //    EncoderParameters eps = new EncoderParameters(1);
        //    eps.Param[0] = ep;
        //    return eps;
        //}
        #endregion

        #region 获取数据中心图片自定义分辨率URL路径

        /// <summary>
        /// 获取图片自定义分辨率URL路径
        /// </summary>
        /// <param name="rootFolder">图片保存根文件夹</param>
        /// <param name="photoUrl">图片保存路径</param>
        /// <param name="watermarkType">水印类型枚举</param>
        /// <param name="watermark">水印枚举</param>
        /// <returns></returns>
        public static string GetDCPhotoUrl(string rootFolder, string photoUrl, WatermarkTypeEnum watermarkType, WatermarkEnum watermark)
        {
            return GetDCPhotoUrl(rootFolder, photoUrl, 1, 1, PhotoResizeTypeEnum.Scaling, watermarkType, watermark);
        }

        /// <summary>
        /// 获取图片自定义分辨率URL路径
        /// </summary>
        /// <param name="rootFolder">图片保存根文件夹</param>
        /// <param name="photoUrl">图片保存路径</param>
        /// <param name="width">图片宽度</param>
        /// <param name="height">图片高度</param>
        /// <param name="watermark">水印枚举</param>
        /// <returns></returns>
        public static string GetDCPhotoUrl(string rootFolder, string photoUrl, int width, int height, WatermarkEnum watermark)
        {
            return GetDCPhotoUrl(rootFolder, photoUrl, width, height, PhotoResizeTypeEnum.Scaling, watermark);
        }

        /// <summary>
        /// 获取图片自定义分辨率URL路径
        /// </summary>
        /// <param name="rootFolder">图片保存根文件夹</param>
        /// <param name="photoUrl">图片保存路径</param>
        /// <param name="width">图片宽度</param>
        /// <param name="height">图片高度</param>
        /// <param name="type">图片自定义类型枚举</param>
        /// <param name="watermark">水印枚举</param>
        /// <returns>图片URL</returns>
        /// <remarks>add by bideliang on 2011/1/10</remarks>
        public static string GetDCPhotoUrl(string rootFolder, string photoUrl, int width, int height, PhotoResizeTypeEnum type, WatermarkEnum watermark)
        {
            return GetDCPhotoUrl(rootFolder, photoUrl, width, height, type, WatermarkTypeEnum.Transversely, watermark);
        }


        /// <summary>
        /// 获取图片自定义分辨率URL路径
        /// </summary>
        /// <param name="rootFolder">图片保存根文件夹</param>
        /// <param name="photoUrl">图片保存路径</param>
        /// <param name="width">图片宽度</param>
        /// <param name="height">图片高度</param>
        /// <param name="type">图片自定义类型枚举</param>
        /// <param name="watermarkType">图片水印类型</param>
        /// <param name="watermark">水印类型</param>
        /// <returns>图片URL</returns>
        /// <remarks>add by bideliang on 2011/1/10</remarks>
        public static string GetDCPhotoUrl(string rootFolder, string photoUrl, int width, int height, PhotoResizeTypeEnum type, WatermarkTypeEnum watermarkType, WatermarkEnum watermark)
        {
            string newUrl = string.Empty;

            try
            {
                if (!string.IsNullOrEmpty(photoUrl))
                {
                    string extName = System.IO.Path.GetExtension(photoUrl);
                    photoUrl = photoUrl.Replace("/", string.Empty).Replace(extName, string.Empty);

                    newUrl = string.Format("http://get.file.dc.cric.com/SHLV{0}_{1}X{2}_{3}_{4}_{5}.jpg", photoUrl, width, height, (int)watermark, GetDataCenterWatermarkType(watermarkType), GetDataCenterResizeType(type));
                }
            }
            catch
            { }

            return newUrl;
        }

        #endregion

        #region 获取数据中心裁剪方式

        /// <summary>
        /// 获取数据中心裁剪方式
        /// </summary>
        /// <param name="resizeType">自定义裁剪方式</param>
        /// <returns></returns>
        private static int GetDataCenterResizeType(PhotoResizeTypeEnum resizeType)
        {
            switch (resizeType)
            {
                case PhotoResizeTypeEnum.Scaling:
                    return 5;
                case PhotoResizeTypeEnum.FillUp:
                    return 4;
                case PhotoResizeTypeEnum.Cut:
                    return 3;
                default:
                    return 3;
            }
        }

        #endregion

        #region 获取数据中心水印位置

        /// <summary>
        /// 获取数据中心水印位置
        /// </summary>
        /// <param name="watermarkType"></param>
        /// <returns></returns>
        private static int GetDataCenterWatermarkType(WatermarkTypeEnum watermarkType)
        {
            switch (watermarkType)
            {
                case WatermarkTypeEnum.Middle:
                    return 5;
                case WatermarkTypeEnum.Transversely:
                    return 7;
                case WatermarkTypeEnum.BottomRight:
                    return 8;
                default:
                    return 7;
            }
        }

        #endregion

        #region 获取数据中心水印图片

        /// <summary>
        /// 获取数据中心水印图片
        /// </summary>
        /// <param name="width">图片宽度</param>
        /// <param name="rootFolder">文件夹</param>
        /// <returns></returns>
        private static WatermarkEnum GetDataCenterWatermark(int width, string rootFolder)
        {
            if (width == 1 || width > 300)
            {
                switch (rootFolder.ToLower())
                {
                    case "album":
                        return WatermarkEnum.Xiezilou;//写字楼水印
                    case "shaitu":
                        return WatermarkEnum.Xiezilou;//写字楼水印
                    case "travel":
                        return WatermarkEnum.Travel;//旅游地产水印
                    case "zupu":
                        return WatermarkEnum.Commercial;//商业地产水印
                    case "overseas":
                        return WatermarkEnum.Haiwai;//海外地产水印
                    default:
                        return 0;
                }
            }
            else
            {
                return 0;
            }
        }

        #endregion

        #region 获取图片自定义分辨率URL路径

        #region 图片跟路径

        private static string _photoResizePath = string.Empty;

        /// <summary>
        /// 图片跟路径
        /// </summary>
        private static string PhotoResizePath
        {
            get
            {
                if (string.IsNullOrEmpty(_photoResizePath))
                {
                    _photoResizePath = DynamicImagePath;
                    //_photoResizePath = System.Configuration.ConfigurationManager.AppSettings["DynamicImagePath"];
                }

                return _photoResizePath;
            }
        }

        #endregion

        #region 图片来源

        private static bool? _isDataCenter = null;

        /// <summary>
        /// 图片来源，true：数据中心 false：res10
        /// </summary>
        public static bool IsDataCenter
        {
            get
            {
                if (!_isDataCenter.HasValue)
                {
                    string photoSource = ConfigurationManager.AppSettings["PhotoSource"];
                    _isDataCenter = string.Compare(photoSource, "2") == 0;
                }

                return _isDataCenter.Value;
            }
        }

        #endregion

        #region 获取上传图片原始名称
        /// <summary>
        /// 获取上传图片原始名称
        /// </summary>
        /// <returns></returns>
        public static string GetOriginalPhoto(string photo)
        {
            if (photo.IndexOf("//") >= 0) { return photo; }
            var str = string.Empty;
            if (!string.IsNullOrEmpty(photo))
            {
                var index = photo.IndexOf('/', 8);
                if (index > 0)
                {
                    str = photo.Substring(index + 1);
                }
            }
            return str;
        }
        #endregion

        /// <summary>
        /// 获取图片自定义分辨率URL路径
        /// </summary>
        /// <param name="rootFolder">图片保存根文件夹</param>
        /// <param name="photoUrl">图片保存路径</param>
        /// <returns></returns>
        public static string GetPhotoUrl(string rootFolder, string photoUrl)
        {
            return GetPhotoUrl(rootFolder, photoUrl, 0, 0, PhotoResizeTypeEnum.Scaling);
        }

        /// <summary>
        /// 获取图片自定义分辨率URL路径
        /// </summary>
        /// <param name="rootFolder">图片保存根文件夹</param>
        /// <param name="photoUrl">图片保存路径</param>
        /// <param name="watermarkType">水印枚举</param>
        /// <returns></returns>
        public static string GetPhotoUrl(string rootFolder, string photoUrl, WatermarkTypeEnum watermarkType)
        {
            return GetPhotoUrl(rootFolder, photoUrl, 0, 0, PhotoResizeTypeEnum.Scaling, watermarkType, 0);
        }

        /// <summary>
        /// 获取图片自定义分辨率URL路径
        /// </summary>
        /// <param name="rootFolder">图片保存根文件夹</param>
        /// <param name="photoUrl">图片保存路径</param>
        /// <param name="width">图片宽度</param>
        /// <param name="height">图片高度</param>
        /// <returns>图片URL</returns>
        /// <remarks>add by bideliang on 2011/1/10</remarks>
        public static string GetPhotoUrl(string rootFolder, string photoUrl, int width, int height)
        {
            return GetPhotoUrl(rootFolder, photoUrl, width, height, PhotoResizeTypeEnum.Scaling);
        }

        /// <summary>
        /// 获取图片自定义分辨率URL路径
        /// </summary>
        /// <param name="rootFolder">图片保存根文件夹</param>
        /// <param name="photoUrl">图片保存路径</param>
        /// <param name="width">图片宽度</param>
        /// <param name="height">图片高度</param>
        /// <param name="type">图片自定义类型枚举</param>
        /// <returns>图片URL</returns>
        /// <remarks>add by bideliang on 2011/1/10</remarks>
        public static string GetPhotoUrl(string rootFolder, string photoUrl, int width, int height, PhotoResizeTypeEnum type)
        {
            return GetPhotoUrl(rootFolder, photoUrl, width, height, type, WatermarkTypeEnum.Transversely, 0);
        }

        /// <summary>
        /// 获取图片自定义分辨率URL路径
        /// </summary>
        /// <param name="rootFolder">图片保存根文件夹</param>
        /// <param name="photoUrl">图片保存路径</param>
        /// <param name="width">图片宽度</param>
        /// <param name="height">图片高度</param>
        /// <param name="type">图片自定义类型枚举</param>
        /// <param name="watermarkType">图片水印类型</param>
        /// <returns>图片URL</returns>
        /// <remarks>add by bideliang on 2011/1/10</remarks>
        public static string GetPhotoUrl(string rootFolder, string photoUrl, int width, int height, PhotoResizeTypeEnum type, WatermarkTypeEnum watermarkType)
        {
            return GetPhotoUrl(rootFolder, photoUrl, width, height, type, watermarkType, 90);
        }

        /// <summary>
        /// 获取图片自定义分辨率URL路径
        /// </summary>
        /// <param name="rootFolder">图片保存根文件夹</param>
        /// <param name="photoUrl">图片保存路径</param>
        /// <param name="width">图片宽度</param>
        /// <param name="height">图片高度</param>
        /// <param name="type">图片自定义类型枚举</param>
        /// <param name="watermarkType">图片水印类型</param>
        /// <param name="imageQuality">图片质量0--100</param>
        /// <returns>图片URL</returns>
        /// <remarks>add by bideliang on 2011/1/10</remarks>
        public static string GetPhotoUrl(string rootFolder, string photoUrl, int width, int height, PhotoResizeTypeEnum type, WatermarkTypeEnum watermarkType, long imageQuality)
        {
            if (IsDataCenter)
            {
                WatermarkEnum watermark = GetDataCenterWatermark(1, rootFolder);
                return GetDCPhotoUrl(rootFolder, photoUrl, width, height, type, watermarkType, watermark);
            }

            string newUrl = string.Empty;

            try
            {
                photoUrl = GetOriginalPhoto(photoUrl);
                if (!string.IsNullOrEmpty(photoUrl) && !string.IsNullOrEmpty(PhotoResizePath))
                {
                    bool resize = width > 0 && height > 0;
                    string extName = System.IO.Path.GetExtension(photoUrl);
                    var headFolder = photoUrl.Substring(0, photoUrl.IndexOf("/"));
                    var footUrl = photoUrl.Remove(0, photoUrl.IndexOf("/"));
                    footUrl = footUrl.Replace("/", string.Empty).Replace(extName, string.Empty);

                    if (resize)
                    {
                        newUrl = string.Format("{0}{1}/{2}_{3}x{4}_{5}_{6}_{7}{8}", PhotoResizePath, headFolder, footUrl, width, height, (int)type, (int)watermarkType, imageQuality, extName);
                    }
                    else
                    {
                        newUrl = string.Format("{0}{1}/{2}_{3}{4}", PhotoResizePath, headFolder, footUrl, (int)watermarkType, extName);
                    }
                }

            }
            catch
            { }

            var defaultSrc = DynamicImagePath + "mc/35cab87c-dd16-4cca-8890-1d3f12ccd7f8_" + width.ToString() + "x" + height.ToString() + "_" + (int)type + "_0_0.jpg";
            if (string.IsNullOrWhiteSpace(newUrl))
            {
                newUrl = defaultSrc;
            }
            return newUrl;
        }

        /// <summary>
        /// 获取图片自定义分辨率URL路径
        /// </summary>
        /// <param name="photoUrl">图片保存路径</param>
        /// <param name="width">图片宽度</param>
        /// <param name="height">图片高度</param>
        /// <param name="type">图片自定义类型枚举</param>
        /// <param name="watermarkType">图片水印类型</param>
        /// <param name="imageQuality">图片质量0--100</param>
        /// <returns>图片URL</returns>
        public static string GetPhotoByUrl(string photoUrl, double width = 0, double height = 0, PhotoResizeTypeEnum type = PhotoResizeTypeEnum.Scaling, WatermarkTypeEnum watermarkType = WatermarkTypeEnum.Transversely, long imageQuality = 0)
        {
            string photoResizePath = PhotoResizePath;
            string newUrl = string.Empty;

            if (!string.IsNullOrEmpty(photoUrl) && !string.IsNullOrEmpty(photoResizePath))
            {
                try
                {
                    bool resize = width > 0 && height > 0;
                    string extName = System.IO.Path.GetExtension(photoUrl);
                    int index = photoUrl.IndexOf("/");
                    if (index > 0)
                    {
                        var headUrl = photoUrl.Substring(0, photoUrl.IndexOf("/"));
                        var footUrl = photoUrl.Remove(0, photoUrl.IndexOf("/"));
                        footUrl = footUrl.Replace("/", string.Empty).Replace(extName, string.Empty);

                        if (resize)
                        {
                            newUrl = string.Format("{0}{1}/{2}_{3}x{4}_{5}_{6}_{7}{8}", photoResizePath, headUrl, footUrl, width, height, (int)type, (int)watermarkType, imageQuality, extName);
                        }
                        else
                        {
                            newUrl = string.Format("{0}{1}/{2}_{3}{4}", photoResizePath, headUrl, footUrl, (int)watermarkType, extName);
                        }
                    }
                }
                catch (Exception ex)
                {


                }


            }
            return newUrl;
        }
        #endregion

        #region 根据Url获取图片
        /// <summary>
        /// 根据Url获取图片
        /// </summary>
        /// <param name="url"></param>
        /// <returns></returns>
        //public static Image GetImage(string url)
        //{
        //    System.Net.WebRequest webRequest = System.Net.WebRequest.Create(url);
        //    System.Net.WebResponse webResponse = webRequest.GetResponse();
        //    System.IO.Stream stream = webResponse.GetResponseStream();
        //    Image image = Image.FromStream(stream);
        //    stream.Close();
        //    return image;
        //}

        #endregion

        //private static readonly string DynamicImagePath = Mc.Mobile.WebSite.Util.BasicWebConfig.DynamicImagePath;
        private static readonly string DynamicImagePath = System.Configuration.ConfigurationManager.AppSettings["DynamicImagePath"];
        /// <summary>
        /// 根据图片虚拟路径拼接图片的全路径
        /// </summary>
        /// <param name="url">图片虚拟路径</param>
        /// <returns></returns>
        public static string GetPhotoUrl(string url)
        {
            if (string.IsNullOrEmpty(url))
            {
                return string.Empty;
            }
            if (url.Contains("http://"))
            {
                return url;
            }
            return string.Format("{0}{1}", DynamicImagePath, url);
        }

        #region 将base64转换为图片文件并保存到本地
        /// <summary>
        /// 将base64转换为图片文件并保存到本地
        /// </summary>
        /// <param name="base64Source">base64值</param>
        /// <param name="filePath">需要保存到的完整文件夹</param>
        /// <param name="fileName">要保存的文件名（带后缀，例：abc.jpg）</param>
        /// <returns></returns>
        public static string SaveBase64Image(string base64Source, string filePath, string fileName)
        {
            var now = DateTime.Now;
            string strbase64 = base64Source.Substring(base64Source.IndexOf(',') + 1).Trim('\0');
            byte[] arr = Convert.FromBase64String(strbase64);
            using (MemoryStream ms = new MemoryStream(arr))
            {
                Bitmap bmp = new Bitmap(ms);
                if (!Directory.Exists(filePath))
                {
                    Directory.CreateDirectory(filePath);
                }
                //新建第二个bitmap类型的bmp2变量。
                Bitmap bmp2 = new Bitmap(bmp, bmp.Width, bmp.Height);
                //将第一个bmp拷贝到bmp2中
                Graphics draw = Graphics.FromImage(bmp2);
                draw.DrawImage(bmp, 0, 0);
                draw.Dispose();
                string fullPath = filePath + fileName;
                bmp2.Save(fullPath, System.Drawing.Imaging.ImageFormat.Jpeg);
                //bmp.Save("test.bmp", ImageFormat.Bmp);
                //bmp.Save("test.gif", ImageFormat.Gif);
                //bmp.Save("test.png", ImageFormat.Png);
                ms.Close();
                return fullPath;
            }
        }
        #endregion

    }
}
