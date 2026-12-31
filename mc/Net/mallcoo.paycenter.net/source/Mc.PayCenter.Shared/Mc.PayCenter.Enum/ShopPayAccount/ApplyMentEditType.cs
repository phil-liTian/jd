using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Enum.ShopPayAccount
{
    /// <summary>
    /// 进件修改类型
    /// </summary>
    public enum ApplyMentEditType
    {
        /// <summary>
        /// 无意义数据 防止转换失败
        /// </summary>
        [Description("")]
        None = 0,
        /// <summary>
        /// 能申请进件
        /// </summary>
        [Description("能申请进件")]
        CanApply = 1,
        /// <summary>
        /// 仅能修改结算信息
        /// </summary>
        [Description("仅能修改结算信息")]
        OnlyEditSettlement = 2,
        /// <summary>
        /// 仅查看
        /// </summary>
        [Description("仅查看")]
        OnlyLook = 3
    }
}
