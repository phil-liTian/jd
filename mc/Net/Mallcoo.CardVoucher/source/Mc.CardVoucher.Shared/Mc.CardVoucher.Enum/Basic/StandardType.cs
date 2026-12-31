using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.Enum
{
    /// <summary>
    /// 标准类型
    /// </summary>
    [Description("标准类型")]
    public enum StandardType
    {
        /// <summary>
        /// 无意义的，防止某些序列化工具在序列化时报错
        /// </summary>
        [Description("")]
        None = 0,

        /// <summary>
        /// 标准（标准业务）
        /// </summary>
        [Description("标准")]
        Standard = 1,

        /// <summary>
        /// 定制（定制业务）
        /// </summary>
        [Description("定制")]
        Custom = 2,
    }
}
