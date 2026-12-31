using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.OpenPlatform
{
    /// <summary>
    /// 开放平台应用配置
    /// </summary>
    public class AppSetting
    {
        public string AppId { get; set; }
        public string PublicKey { get; set; }
        public string PrivateKey { get; set; }
        public long DevId { get; set; }
    }
}
