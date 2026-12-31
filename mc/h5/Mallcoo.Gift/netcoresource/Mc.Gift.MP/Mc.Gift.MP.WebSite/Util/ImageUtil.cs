using Mc.Web.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.Gift.MP.WebSite.Util
{
    /// <summary>
    /// 图片格式化
    /// </summary>
    public class ImageUtil
    {

        /// <summary>
        /// 获取图片地址
        /// </summary>
        /// <param name="photoUrl"></param>
        /// <param name="width"></param>
        /// <param name="height"></param>
        /// <param name="type"></param>
        /// <param name="watermarkType"></param>
        /// <param name="imageQuality"></param>
        /// <returns></returns>
        public static string GetPhotoByUrl(string photoUrl, double width = 0.0, double height = 0.0, PhotoResizeTypeEnum type = PhotoResizeTypeEnum.Scaling, WatermarkTypeEnum watermarkType = WatermarkTypeEnum.Transversely, long imageQuality = 0L)
        {
            if (string.IsNullOrEmpty(photoUrl)) {
                return "";
            }
            if (photoUrl.Equals("sp_mall/undefined")) { 
                return "https://i1.mallcoo.cn/sp_mall/7ckaf554-2fa4-499c-9775-b8fb210b5a7d.png";
            }
            return ImageUtility.GetPhotoByUrl(photoUrl, width, height, type, watermarkType, imageQuality);
        }
    }
}