using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Business.BusinessCommon
{
    /// <summary>
    /// 公共
    /// </summary>
    public class CommonBLL
    {
        /// <summary>
        /// 猫酷des密钥
        /// </summary>
        public readonly static string MallcooDesPrivateKey = "maoku!@#";

        /// <summary>
        /// 默认头像地址
        /// </summary>
        public static string DefaultAvatar = System.Configuration.ConfigurationManager.AppSettings["DefaultAvatar"];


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
            return string.Format("{0}{1}", AppConfig.DynamicImagePath, url);
        }

        #endregion
    }
}
