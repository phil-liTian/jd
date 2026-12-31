using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Enum.Taikoo
{
    /// <summary>
    /// 权益类型
    /// </summary>
    public enum RightsType
    {
        /// <summary>
        /// 现金补贴
        /// </summary>
        [Description("现金补贴")]
        Cash = 1,

        /// <summary>
        /// 停车时长
        /// </summary>
        [Description("停车时长")]
        Times = 2,
    }
}
