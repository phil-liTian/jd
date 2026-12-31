using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.CacheEntity
{
    /// <summary>
    /// 用户Token
    /// </summary>
    public class UserToken_CE
    {
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// ProjectType 
        /// </summary>  
        public long ProjectType { get; set; }

        /// <summary>
        /// token
        /// </summary>
        public string Token { get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 过期时间（秒）
        /// </summary>
        public long Timeout { get; set; }

        public UserToken_CE()
        {
            Timeout = Convert.ToInt64(TimeSpan.FromDays(90).TotalSeconds);
        }

        /// <summary>
        /// 是否超时
        /// </summary>
        /// <returns></returns>
        public bool IsTimeOut()
        {
            return CreateTime.AddSeconds(Timeout) < DateTime.Now;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="token"></param>
        /// <returns></returns>
        public static string GetKey(string token)
        {
            return string.Format("{0}{1}", Util.Prefix_UserToken, token);
        }
    }
}
