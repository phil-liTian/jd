using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Util
{
    public class ImageUtility
    {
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
                    _photoResizePath = System.Configuration.ConfigurationManager.AppSettings["DynamicImagePath"];
                }

                return _photoResizePath;
            }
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
        /// <param name="isPngToJpg">是否需要把png格式转成jpg格式，默认true true：是；false：否</param>
        /// <returns>图片URL</returns>
        public static string GetPhotoByUrl(string photoUrl = "", double width = 0, double height = 0, PhotoResizeTypeEnum type = PhotoResizeTypeEnum.Scaling, WatermarkTypeEnum watermarkType = WatermarkTypeEnum.Transversely, long imageQuality = 0, bool isPngToJpg = true)
        {
            string photoResizePath = PhotoResizePath;
            string newUrl = string.Empty;

            if (!string.IsNullOrEmpty(photoUrl) && !string.IsNullOrEmpty(photoResizePath))
            {
                bool resize = width > 0 && height > 0;
                string extName = System.IO.Path.GetExtension(photoUrl);
                int index = photoUrl.IndexOf("/");
                if (index > 0)
                {
                    var headUrl = photoUrl.Substring(0, photoUrl.IndexOf("/"));
                    var footUrl = photoUrl.Remove(0, photoUrl.IndexOf("/"));
                    footUrl = footUrl.Replace("/", string.Empty).Replace(extName, string.Empty);

                    if (isPngToJpg)
                    {
                        extName = ".jpg";
                    }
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
            return newUrl;
        }
    }
}
