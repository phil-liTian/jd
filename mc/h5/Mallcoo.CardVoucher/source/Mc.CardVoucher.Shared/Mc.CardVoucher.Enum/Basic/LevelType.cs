using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.Enum
{
    /// <summary>
    /// 券所属层级
    /// </summary>
    [Description("券所属层级")]
    public enum LevelType : int
    {
        /// <summary>
        /// 无意义的，防止某些序列化工具在序列化时报错
        /// </summary>
        [Description("")]
        None = 0,

        /// <summary>
        /// 项目券 | 1
        /// </summary>
        [Description("项目券")]
        Mall = 1,

        /// <summary>
        /// 集团券 | 2
        /// </summary>
        [Description("集团券")]
        Group = 2,

        /// <summary>
        /// 商户券 | 3
        /// </summary>
        [Description("商户券")]
        Shop = 3,
    }
}
