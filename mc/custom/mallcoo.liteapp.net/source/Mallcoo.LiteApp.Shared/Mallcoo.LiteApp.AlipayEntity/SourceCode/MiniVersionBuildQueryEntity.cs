using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.AlipayEntity.SourceCode
{
    /// <summary>
    /// 小程序查询版本构建状态
    /// </summary>
    public class MiniVersionBuildQueryEntity:BaseAlipayMiniRequest
    {
        /// <summary>
        /// 小程序版本号
        /// </summary>
        public string app_version { get; set; }
    }
}
