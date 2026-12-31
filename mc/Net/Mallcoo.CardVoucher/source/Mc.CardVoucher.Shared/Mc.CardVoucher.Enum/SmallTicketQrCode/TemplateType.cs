using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.Enum
{
    /// <summary>
    /// 模板类型
    /// </summary>
    [Description("模板类型")]
    public enum TemplateType : int
    {
        /// <summary>
        /// 无意义的，防止某些序列化工具在序列化时报错
        /// </summary>
        [Description("无意义的，防止某些序列化工具在序列化时报错")]
        None = 0,

        /// <summary>
        /// 横向
        /// </summary>
        [Description("横向")]
        Horizontal = 1,

        /// <summary>
        /// 纵向
        /// </summary>
        [Description("纵向")]
        Vertical = 2,
    }
}
