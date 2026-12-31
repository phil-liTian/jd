using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.AlipayEntity.SourceCode
{
    /// <summary>
    /// 小程序版本详情查询
    /// </summary>
    public class MiniVersionDetailQueryEntity : BaseAlipayMiniRequest
    {
        public string app_version { get; set; }
        public string bundle_id { get; set; }

        public MiniVersionDetailQueryEntity() 
        {
            bundle_id = "com.alipay.alipaywallet";
        }
    }
}
