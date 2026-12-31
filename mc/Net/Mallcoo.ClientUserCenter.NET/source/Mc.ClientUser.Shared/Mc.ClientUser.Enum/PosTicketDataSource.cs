using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Mc.ClientUser.Enum
{
    /// <summary>
    /// 拍照积分(小票)数据来源
    /// </summary>
    public enum PosTicketDataSource
    {
        /// <summary>
        /// 其他
        /// </summary>
        Other = 0,
        /// <summary>
        /// 微信小程序
        /// </summary>
        MiniWeixin = 1,
        /// <summary>
        /// AIM(拍照积分一体机)
        /// </summary>
        AIM = 2,
        /// <summary>
        /// 猫管家代传
        /// </summary>
        MLG = 3
    }
}
