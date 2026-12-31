using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum.Custom
{
    /// <summary>
    /// 寄存单状态
    /// </summary>
    public enum OrderDepositStatusEnum
    {
        /// <summary>
        /// 待制标
        /// </summary>
        [Description("待制标")]
        MakeTag=1,

        /// <summary>
        /// 制标中
        /// </summary>
        [Description("制标中")]
        MakingTag=2,

        /// <summary>
        /// 待入库
        /// </summary>
        [Description("待入库")]
        ToBeWarehoused=10,

        /// <summary>
        /// 已完成
        /// </summary>
        [Description("已完成")]
        Complete=20,

    }
}
