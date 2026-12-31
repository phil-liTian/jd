using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.Enum
{
    /// <summary>
    /// 订单处理状态（多种处理状态用“|”和“&”表示）
    /// </summary>
    public enum OrderProcessStatus : int
    {
        /// <summary>
        /// 处理中 | 1
        /// </summary>
        Processing = 1,

        /// <summary>
        /// 处理完成（只有处理完成的订单，才可被其他服务处理） | 2
        /// </summary>
        Processed = 2,

        /// <summary>
        /// 未成功订单 | 4
        /// </summary>
        UnSucces = 4,

        /// <summary>
        /// 已成功订单 | 8
        /// </summary>
        Succes = 8,
    }
}
