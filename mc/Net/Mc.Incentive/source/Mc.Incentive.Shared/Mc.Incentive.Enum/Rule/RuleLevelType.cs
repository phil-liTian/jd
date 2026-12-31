using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Incentive.Enum
{
    /// <summary>
    /// 规则层级类型
    /// </summary>
    [Description("规则层级类型")]
    public enum RuleLevelType : int
    {
        /// <summary>
        /// 无意义的，防止某些序列化工具在序列化时报错
        /// </summary>
        [Description("无意义的，防止某些序列化工具在序列化时报错")]
        None = 0,

        /// <summary>
        /// 商场层
        /// </summary>
        [Description("商场层")]
        Mall = 1,

        /// <summary>
        /// 商户层
        /// </summary>
        [Description("商户层")]
        Shop = 2,

        /// <summary>
        /// 业态层
        /// </summary>
        [Description("业态层")]
        YeTai = 3,

        /// <summary>
        /// 街区层
        /// </summary>
        [Description("街区层")]
        Street=4,
    }
}
