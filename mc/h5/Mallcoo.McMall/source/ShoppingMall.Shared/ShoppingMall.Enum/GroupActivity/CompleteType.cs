using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum
{
    /// <summary>
    /// 自动拼团类型
    /// </summary>
   public enum CompleteType
    {
        /// <summary>
        /// None
        /// </summary>
        [Description("未知")]
        None = 0,

        /// <summary>
        ///到期自动成团
        /// </summary>
        [Description("到期自动成团")]
        ExpiredComplete = 1,

        /// <summary>
        ///满员自动成团
        /// </summary>
        [Description("满员自动成团")]
        FullComplete = 2,

        /// <summary>
        /// 到期自动退款
        /// </summary>
        [Description("到期自动退款")]
        ExpiredRefun =3

    }
}
