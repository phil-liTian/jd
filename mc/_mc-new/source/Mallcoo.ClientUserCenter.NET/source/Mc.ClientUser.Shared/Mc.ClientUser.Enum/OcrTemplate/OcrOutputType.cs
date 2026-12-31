using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace Mc.ClientUser.Enum.OcrTemplate
{
    /// <summary>
    /// 识别输出类型(输出是否有效)
    /// </summary>
    public enum OcrOutputType : int
    {
        /// <summary>
        /// 0-未满足前提不参与判断判断
        /// </summary>
        [Description("0-未满足前提不参与判断判断")]
        NotPrecondition = 0,
        /// <summary>
        /// 1-输出有效
        /// </summary>
        [Description("1-输出有效")]
        Effective = 1,
        /// <summary>
        /// 2-输出无效
        /// </summary>
        [Description("2-输出无效")]
        Invalid = 2
    }
}
