using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum.Custom
{
    /// <summary>
    /// 私定二维码记录状态
    /// </summary>
    public enum QRRecordStatus
    {
        /// <summary>
        /// 未领取
        /// </summary>
        UnReceive=1,

        /// <summary>
        /// 已领取
        /// </summary>
        Receive=10,
    }
}
