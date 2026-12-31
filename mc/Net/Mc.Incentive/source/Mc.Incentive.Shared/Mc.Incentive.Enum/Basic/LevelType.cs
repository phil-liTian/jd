using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Incentive.Enum
{
    /// <summary>
    /// 所属层级
    /// </summary>
    [Description("所属层级")]
    public enum LevelType : int
    {
        /// <summary>
        /// 无意义的，防止某些序列化工具在序列化时报错 | 0
        /// </summary>
        [Description("")]
        None = 0,

        /// <summary>
        /// 商场 | 1
        /// </summary>
        [Description("商场")]
        Mall = 1,

        /// <summary>
        /// 集团 | 2
        /// </summary>
        [Description("集团")]
        Group = 2,
    }
}
