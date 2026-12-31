using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.AlipayEntity.SourceCode
{
    /// <summary>
    /// 小程序版本列表查询
    /// </summary>
    public class MiniVersionListQueryEntity : BaseAlipayMiniRequest
    {
        public string bundle_id { get; set; }
        public string version_status { get; set; }

        public MiniVersionListQueryEntity() 
        {
            bundle_id = "com.alipay.alipaywallet";
            version_status = "INIT,AUDITING,AUDIT_REJECT,WAIT_RELEASE,GRAY,RELEASE,OFFLINE,AUDIT_OFFLINE";
        }
    }
}
