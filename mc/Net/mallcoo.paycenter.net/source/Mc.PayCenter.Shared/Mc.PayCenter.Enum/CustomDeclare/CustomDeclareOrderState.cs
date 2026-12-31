using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Enum.CustomDeclare
{
    /// <summary>
    /// 报关状态：未报关、报关中、报关成功、报关失败
    /// </summary>
    public enum CustomDeclareOrderState
    {
        /// <summary>
        /// 无意义
        /// </summary>
        [Description("无意义")]
        None=0,

        /// <summary>
        /// 未报关
        /// </summary>
        [Description("未报关")]
        NotDeclare=1,

        /// <summary>
        /// 报关中
        /// </summary>
        [Description("报关中")]
        Declaring=2,

        /// <summary>
        /// 报关成功
        /// </summary>
        [Description("报关成功")]
        DeclareSuccess=3,

        /// <summary>
        /// 报关失败
        /// </summary>
        [Description("报关失败")]
        DeclareFail=4
    }
}
