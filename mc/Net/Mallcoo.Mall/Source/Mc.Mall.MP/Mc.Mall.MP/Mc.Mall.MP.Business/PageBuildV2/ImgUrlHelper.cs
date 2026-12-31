using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.MP.Business.PageBuildV2
{
    public static class ImgUrlHelper
    {
        /// <summary>
        /// 格式化图片
        /// </summary>
        /// <param name="photoUrl">图片地址：sp_mall/5b/0e/ba/dd-ffa6-4b30-8645-0153739431e9.png</param>
        /// <param name="width">宽（展示图片的2倍）</param>
        /// <param name="height">高（展示图片的2倍）</param>
        /// <param name="type">图片自定义类型（0：等比缩放；1：裁剪；2：补白；3：以宽度为准进行等比缩放；4、以高度为准进行等比缩放</param>
        /// <returns></returns>
        public static string FormatImgUrl(string imageDomain, string photoUrl, double width = 0, double height = 0, int type = 0)
        {
            var noimage = "//res.mallcoo.net/img/noimage1.png";
            string newUrl = noimage;
            string photoResizePath = imageDomain;
            if (string.IsNullOrEmpty(photoUrl) || string.IsNullOrEmpty(photoResizePath))
            {
                return noimage;
            }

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
                    newUrl = string.Format("{0}{1}/{2}_{3}x{4}_{5}_{6}_{7}{8}", photoResizePath, headUrl, footUrl, width, height, (int)type, 0, 80, extName);
                }
                else
                {
                    newUrl = string.Format("{0}{1}/{2}_{3}{4}", photoResizePath, headUrl, footUrl, 0, extName);
                }
            }
            return newUrl;
        }
    }
}
