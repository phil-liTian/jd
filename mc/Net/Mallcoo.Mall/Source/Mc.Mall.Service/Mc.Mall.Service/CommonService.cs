using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Service
{
    public class CommonService
    {
        /// <summary>
        /// 图片目录地址
        /// </summary>
        public static string DynamicImagePath = System.Configuration.ConfigurationManager.AppSettings["DynamicImagePath"];


        /// <summary>
        /// 获取图片的全路径
        /// </summary>
        /// <param name="url"></param>
        /// <returns></returns>
        public static string GetPhotoUrl(string url)
        {
            if (string.IsNullOrEmpty(url))
            {
                return string.Empty;
            }
            return string.Format("{0}{1}", DynamicImagePath, url);
        }
    }
}
