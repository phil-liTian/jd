using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum.Custom
{
    /// <summary>
    /// 酉无忌 订单来源
    /// </summary>
    public enum CustomSourceType
    {

        /// <summary>
        /// 无意义
        /// </summary>
        None=0,

        /// <summary>
        /// 分享官
        /// </summary>
        Distribution=1,

        /// <summary>
        /// 经销商
        /// </summary>
        Agent=2,

        /// <summary>
        /// ai外呼（老用户）
        /// </summary>
        Outbound_OldUser=3,

        /// <summary>
        /// ai外呼（酒鬼京东）
        /// </summary>
        Outbound_JD=4,

        /// <summary>
        /// 送酒拉新活动
        /// </summary>
        LaXinAct=5,

        /// <summary>
        /// 员工开单作业
        /// </summary>
        StaffOrder=6,

        /// <summary>
        /// 其他
        /// </summary>
        Other=99,

    }
}
