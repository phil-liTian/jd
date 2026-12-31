using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.Enum
{
    /// <summary>
    /// 0：未审核，1：审核中，2:审核通过，3审核失败
    /// </summary>
    public enum LiveGoodsAuditStatus
    {
        [Description("未审核")]
        NoAduit = 0,
        [Description("审核中")]
        Aduiting = 1,
        [Description("审核通过")]
        Success = 2,
        [Description("3审核失败")]
        Failure = 3
    }
}
