using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace Mc.ClientUser.Enum.OcrTemplate
{
    /// <summary>
    /// 取用模版方式
    /// </summary>
   public enum TemplateType
    {
        /// <summary>
        /// 线上
        /// </summary>
        [Description("线上")]
        Online = 1,
        /// <summary>
        /// 指定模版
        /// </summary>
        [Description("指定模版")]
        ImportTemplate = 2,
    }
}
