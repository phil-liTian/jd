using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace Mc.ClientUser.Enum.OcrTemplate
{
    /// <summary>
    /// 是否本商场小票输出结果正确性
    /// </summary>
    public enum OcrHasMallResultType : int
    {
        /// <summary>
        /// 1-非商场小票且AI标记
        /// </summary>
        [Description("1-非商场小票且AI标记")]
        NotMallOcrSign = 1,
        /// <summary>
        /// 2-非商场小票但AI未标记
        /// </summary>
        [Description("2-非商场小票但AI未标记")]
        NotMallOcrNotSign = 2,
        /// <summary>
        /// 3-商场小票但AI标记
        /// </summary>
        [Description("3-商场小票但AI标记")]
        MallOcrSign = 3,
        /// <summary>
        /// 4-商场小票且AI未标记
        /// </summary>
        [Description("4-商场小票且AI未标记")]
        MallOcrNotSign = 4,
    }
}
