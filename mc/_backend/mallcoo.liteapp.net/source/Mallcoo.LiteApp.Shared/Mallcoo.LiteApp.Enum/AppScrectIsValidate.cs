using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.Enum
{
    /// <summary>
    /// AppScrect是否有效
    /// </summary>
    public enum AppScrectIsValidate
    {
        /// <summary>
        /// 未知
        /// </summary>
        [Description("")]
        None = 0,

        /// <summary>
        /// 有效
        /// </summary>
        [Description("有效")]
        Validate,

        /// <summary>
        /// 失效
        /// </summary>
        [Description("失效")]
        InValidate,

       
    }
}
