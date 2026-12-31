using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.Enum
{
    /// <summary>
    /// 券创建类别
    /// </summary>
    [Description("券创建类别")]
    public enum CreateLevelType : int
    {
        /// <summary>
        /// 无意义的，防止某些序列化工具在序列化时报错
        /// </summary>
        [Description("")]
        None = 0,

        /// <summary>
        /// 自建 | 1
        /// </summary>
        [Description("自建")]
        OneSelf = 1,

        /// <summary>
        /// 分配 | 2
        /// </summary>
        [Description("分配")]
        Distribution = 2,
    }
}
