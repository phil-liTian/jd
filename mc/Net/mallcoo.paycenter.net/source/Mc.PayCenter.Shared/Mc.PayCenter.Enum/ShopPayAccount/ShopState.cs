using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Enum.ShopPayAccount
{
    /// <summary>
    /// 商户状态
    /// </summary>
    public enum ShopState
    {
        //
        // 摘要:
        //     删除|-1
        [Description("删除")]
        Deleted = -1,
        //
        // 摘要:
        //     冻结|0
        [Description("冻结")]
        Freezed = 0,
        //
        // 摘要:
        //     正常|1
        [Description("正常")]
        Normal = 1
    }
}
