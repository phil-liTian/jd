using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace Mc.ClientUser.Enum.OcrTemplate
{
    /// <summary>
    /// 驳回I类型输出结果正确性
    /// </summary>
    public enum OcrReplyResultType : int
    {
        /// <summary>
        /// 1-驳回I且AI标记
        /// </summary>
        [Description("1-驳回I且AI标记")]
        ReplyOcrSign = 1,
        /// <summary>
        /// 2-驳回I但AI未标记
        /// </summary>
        [Description("2-驳回I但AI未标记")]
        ReplyOcrNotSign = 2,
        /// <summary>
        /// 3-非驳回I但AI标记
        /// </summary>
        [Description("3-非驳回I但AI标记")]
        NotReplyOcrSign = 3,
        /// <summary>
        /// 4-非驳回I且AI未标记
        /// </summary>
        [Description("4-非驳回I且AI未标记")]
        NotReplyOcrNotSign = 4,
    }
}
