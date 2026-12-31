using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace Mc.ClientUser.Enum.OcrTemplate
{
    /// <summary>
    /// 样本范围类型
    /// </summary>
   public enum SampleRangeType
    {
        /// <summary>
        /// 线上
        /// </summary>
        [Description("线上")]
        Online = 1,
        /// <summary>
        /// 指定样本集(traceID)，复用OCR识别结果
        /// </summary>
        [Description("指定样本集(traceID)")]
        ImportTraceID = 2,
        /// <summary>
        /// 指定样本集(URL)，重新OCR识别
        /// </summary>
        [Description("指定样本集(URL)")]
        ImportUrl = 3
    }
}
