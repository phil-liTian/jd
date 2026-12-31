using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum.Custom
{
    /// <summary>
    /// 移库单状态
    /// </summary>
    public enum TransferStatusEnum
    {

        /// <summary>
        /// <summary>
        /// 待出库
        /// </summary>
        ToBeDelivered = 10,

        /// <summary>
        /// 出库中
        /// </summary>
        InDelivery = 15,

        /// <summary>
        /// 待定制
        /// </summary>
        MakeTag = 20,

        /// <summary>
        /// 定制中
        /// </summary>
        MakingTag = 25,

        /// <summary>
        /// 待入库
        /// </summary>
        ToBeWarehoused = 30,

        /// <summary>
        /// 入库中
        /// </summary>
        Warehousing = 35,

        /// <summary>
        /// 已完成
        /// </summary>
        Complete = 40,
    }
}
