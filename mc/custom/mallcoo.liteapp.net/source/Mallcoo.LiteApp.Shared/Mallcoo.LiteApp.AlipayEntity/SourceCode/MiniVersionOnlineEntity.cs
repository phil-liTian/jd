using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.AlipayEntity.SourceCode
{
    /// <summary>
    /// 小程序上架
    /// </summary>
    public class MiniVersionOnlineEntity : BaseAlipayMiniRequest
    {
        public string app_version { get; set; }
        public string bundle_id { get; set; }
        public MiniVersionOnlineEntity()
        {
            bundle_id = "com.alipay.alipaywallet";
        }
    }
}
