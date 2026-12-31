using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace Mc.ClientUser.Enum.OcrTemplate
{
    /// <summary>
    /// 识别结果类型(识别结果是否一致)
    /// </summary>
    public enum OcrResultType : int
    {
        /// <summary>
        /// 0-未满足前提不参与判断判断
        /// </summary>
        [Description("0-未满足前提不参与判断判断")]
        NotPrecondition = 0,
        /// <summary>
        /// 1-识别结果与主数据一致
        /// </summary>
        [Description("1-识别结果与主数据一致")]
        Equal = 1,
        /// <summary>
        /// 2-识别结果与主数据不一致
        /// </summary>
        [Description("2-识别结果与主数据不一致")]
        Unequal = 2
    }
}
