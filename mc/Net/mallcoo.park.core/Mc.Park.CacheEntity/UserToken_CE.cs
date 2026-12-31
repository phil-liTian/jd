using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CacheEntity
{
    /// <summary>
    /// 
    /// </summary>
    /// <remarks>注：DataMember的Order不可调整</remarks>
    [DataContract]
    public class UserToken_CE
    {
        /// <summary>
        /// 用户ID
        /// </summary>
        [DataMember]
        public long UID { get; set; }

        /// <summary>
        /// ProjectType 
        /// </summary>  
        [DataMember]
        public long ProjectType { get; set; }

        /// <summary>
        /// token
        /// </summary>
        [DataMember]
        public string Token { get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        [DataMember]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 过期时间（秒）
        /// </summary>
        [DataMember]
        public long Timeout { get; set; }

        ///// <summary>
        ///// 
        ///// </summary>
        ///// <returns></returns>
        //public string GetKey()
        //{
        //    return string.Format("{0}{1}", Prefix, Token);
        //}

        /// <summary>
        /// 
        /// </summary>
        public UserToken_CE()
        {
            Timeout = Convert.ToInt64(TimeSpan.FromDays(60).TotalSeconds);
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
            return string.Format("{0}{1}", Mc.CacheEntity.Util.UserToken, token);
        }
    }
}
