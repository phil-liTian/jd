using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CacheEntity
{
    /// <summary>
    /// 第三方车场登录token缓存
    /// </summary>
    public class ParkLoginToken_CE
    {
        /// <summary>
        ///所在商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 代码
        /// </summary>
        public string Key { get; set; }

        /// <summary>
        /// Token
        /// </summary>
        public string Token { get; set; }

        /// <summary>
        /// UserCode
        /// </summary>
        public string UserCode { get; set; }

        /// <summary>
        /// 构造
        /// </summary>
        public ParkLoginToken_CE()
        {

        }

        /// <summary>
        /// 构造
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="key"></param>
        /// <param name="token"></param>
        public ParkLoginToken_CE(long mallID, string key, string token)
        {
            MallID = mallID;
            Key = key;
            Token = token;
        }

        /// <summary>
        /// 构造
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="key"></param>
        /// <param name="token"></param>
        /// <param name="userCode"></param>
        public ParkLoginToken_CE(long mallID, string key, string token, string userCode)
        {
            MallID = mallID;
            Key = key;
            Token = token;
            UserCode = userCode;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public static string GetKey(string key)
        {
            return string.Format("{0}{1}", Mc.CacheEntity.Util.Park_LoginToken, key);
        }
    }
}
