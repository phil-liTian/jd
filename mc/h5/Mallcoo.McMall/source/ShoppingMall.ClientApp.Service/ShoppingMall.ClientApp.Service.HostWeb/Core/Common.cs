using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Service.HostWeb.Core
{
    public static class Common
    {
        #region 获取图片的全路径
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
            return string.Format("{0}{1}", WebConfig.DynamicImagePath, url);
        }
        #endregion
    }
}
