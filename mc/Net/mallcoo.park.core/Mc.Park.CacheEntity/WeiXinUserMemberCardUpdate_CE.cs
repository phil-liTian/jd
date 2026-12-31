using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CacheEntity
{
    public class WeiXinUserMemberCardUpdate_CE
    {
        public string wxopenid { get; set; }
        public DateTime LastUpdateTime { get; set; }

        /// <summary>
        /// redis KEY
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public static string GetKey(string key)
        {
            return string.Format("{0}{1}", Mc.CacheEntity.Util.WX_UpdateUserMemberCard, key);
        }
    }
}
