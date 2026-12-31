using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Content.Enum
{
    /// <summary>
    /// 相关服务
    /// </summary>
    public enum RelateServiceType
    {
        /// <summary>
        /// 1|文本类型
        /// </summary>
        [Description("文本类型")]
        Text = 1,
        /// <summary>
        ///  2|图片类型
        /// </summary>
        [Description("图片类型")]
        Image = 2,
    }
}
