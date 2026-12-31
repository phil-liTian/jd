using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Enum
{
    /// <summary>
    /// 资金操作类型，冗余结算中心那边的资金占用类型
    /// </summary>
    public enum SettlementOperateType
    {
        //
        // 摘要:
        //     占用
        Occupy = 1,
        //
        // 摘要:
        //     返还
        Return = 2,
        //
        // 摘要:
        //     使用
        Use = 3,
        //
        // 摘要:
        //     使用返还
        UseReturn = 4
    }
}
