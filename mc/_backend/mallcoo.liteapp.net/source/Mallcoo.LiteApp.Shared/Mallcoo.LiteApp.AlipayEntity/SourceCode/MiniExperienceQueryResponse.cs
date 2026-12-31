using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.AlipayEntity.SourceCode
{
    /// <summary>
    /// 小程序体验版状态查询接口
    /// </summary>
    public class MiniExperienceQueryResponse : BaseAlipayMiniResponse
    {
        public string status { get; set; }
        public string exp_qr_code_url { get; set; }
    }
}
