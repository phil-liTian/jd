using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.AlipayEntity.SourceCode
{
    /// <summary>
    /// 小程序退回开发
    /// </summary>
    public class MiniVersionAuditedCancelEntity : BaseAlipayMiniRequest
    {
        public string app_version { get; set; }
        public string bundle_id { get; set; }

        public MiniVersionAuditedCancelEntity()
        {
            bundle_id = "com.alipay.alipaywallet";
        }
    }
}
