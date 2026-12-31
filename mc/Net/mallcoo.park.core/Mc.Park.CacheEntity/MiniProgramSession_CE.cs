using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.CacheEntity
{
    /// <summary>
    /// 小程序登陆后的openid及session
    /// </summary>
    public class MiniProgramSession_CE
    {
        /// <summary>
        /// openid
        /// </summary>
        public string OpenID { get; set; }

        /// <summary>
        /// SessionKey 
        /// </summary>  
        public string SessionKey { get; set; }

        /// <summary>
        /// UnionID
        /// </summary>
        public string UnionID { get; set; }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="token"></param>
        /// <returns></returns>
        public static string GetKey(string token)
        {
            return string.Format("{0}{1}", Mc.CacheEntity.Util.Prefix_MiniProgramSession, token);
        }
    }
}
