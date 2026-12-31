using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.AlipayEntity.SourceCode
{
    /// <summary>
    /// 小程序提交审核,注意当前小程序只能在境内使用
    /// </summary>
    public class MiniVersionAuditApplyEntity : BaseAlipayMiniRequest
    {
        public string version_desc { get; set; }
        public string region_type { get; set; }
        public string app_version { get; set; }
        public string service_phone { get; set; }

        public MiniVersionAuditApplyEntity()
        {
            region_type = "CHINA";
        }
    }
}
