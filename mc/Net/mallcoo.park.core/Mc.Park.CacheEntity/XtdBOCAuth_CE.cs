using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CacheEntity
{
    /// <summary>
    /// 新天地中行授权信息(默认有效期12小时)
    /// </summary>
    public class XtdBOCAuth_CE
    {
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 授权URl
        /// </summary>
        public string AuthUrl { get; set; }


        /// <summary>
        /// redis KEY
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public static string GetKey(string key)
        {
            return string.Format("{0}{1}", Mc.CacheEntity.Util.Prefix_XtdBOCAuth, key);
        }
    }
}
