using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum.Custom
{
    /// <summary>
    /// 我的祝福类型
    /// </summary>
    public enum MyBlessType
    {
        /// <summary>
        /// 收到的
        /// </summary>
        [Description("收到的")]
        Accept = 1,
        /// <summary>
        /// 送出的
        /// </summary>
        [Description("送出的")]
        Send = 2,
    }
}
