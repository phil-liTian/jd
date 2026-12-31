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
    public class MiniExperienceQueryEntity : BaseAlipayMiniRequest
    {
        /// <summary>
        /// 商家小程序版本号
        /// </summary>
        public string app_version { get; set; }
    }
}
