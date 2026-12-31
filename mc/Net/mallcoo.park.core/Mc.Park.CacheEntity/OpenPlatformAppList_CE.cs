using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.CacheEntity
{
    /// <summary>
    /// 商场扩展信息配置
    /// </summary>
    public class OpenPlatformAppList_CE
    {
        public List<OpenPlatformAppModel_CE> AppList { get; set; }

        /// <summary>
        /// redis KEY
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public static string GetKey(string key)
        {
            return string.Format("{0}{1}", Mc.CacheEntity.Util.Prefix_OpenPlatformAppList, key);
        }
    }

    public class OpenPlatformAppModel_CE
    {
        public string AppID { get; set; }
        /// <summary>
        /// 应用名称
        /// </summary>
        public string AppName { get; set; }
        public string PrivateKey { get; set; }
        public string PublicKey { get; set; }
    }
}
