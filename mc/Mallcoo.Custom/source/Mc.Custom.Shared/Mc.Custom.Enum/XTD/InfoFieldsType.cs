using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Enum.XTD
{
    /// <summary>
    /// 信息收集输入类型
    /// </summary>
    public enum InfoFieldsType
    {
        /// <summary>
        /// Text单行文本输入框|1
        /// </summary>
        [Description("文本类")]
        Text = 1,
        /// <summary>
        /// Dropdownbox单选钮|5
        /// </summary>
        [Description("单选类")]
        Dropdownbox = 5,

        /// <summary>
        /// Datepicker日期类型|10
        /// </summary>
        [Description("日期类")]
        Datepicker = 10,
        /// <summary>
        /// 图片类|15
        /// </summary>
        [Description("图片类")]
        Image =15,

        /// <summary>
        /// Number数字类型|20
        /// </summary>
        [Description("数字类")]
        Number = 20,

    }
}
