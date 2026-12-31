using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.AlipayEntity.SourceCode
{
    public  class MiniVersionDeleteEntity : BaseAlipayMiniRequest
    {
        public string app_version { get; set; }
        public string bundle_id { get; set; }

        public MiniVersionDeleteEntity()
        {
            bundle_id = "com.alipay.alipaywallet";
        }
    }
}
