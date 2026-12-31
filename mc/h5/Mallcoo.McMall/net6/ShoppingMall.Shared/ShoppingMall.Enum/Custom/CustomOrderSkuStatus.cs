using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum.Custom
{
    /// <summary>
    /// 订单商品明细状态
    /// </summary>
    public enum CustomOrderSkuStatus
    {
        /// <summary>
        /// 出库拣货
        /// </summary>
        OutWareHouse = 1,

        /// <summary>
        /// 已拣货
        /// </summary>
        Picked = 3,

        /// <summary>
        /// 已制标
        /// </summary>
        Customized = 5,

        /// <summary>
        /// 待贴标
        /// </summary>
        PasteTag = 8,

        /// <summary>
        /// 待装配
        /// </summary>
        Assemble = 12,

        /// <summary>
        /// 待入库
        /// </summary>
        InToHouse = 13,

        /// <summary>
        /// 拣货入库
        /// </summary>
        PickingIntoWareHouse = 14,

        /// <summary>
        /// 待出库
        /// </summary>
        OutToHouse = 16,

        /// <summary>
        /// 待发货
        /// </summary>
        SendGoods = 20,

        /// <summary>
        /// 已发货
        /// </summary>
        Delivered = 25,

        /// <summary>
        /// 待转移
        /// </summary>
        Transferred = 30,

        /// <summary>
        /// 待赠予
        /// </summary>
        Grant = 40,

        /// <summary>
        /// 已退货
        /// </summary>
        GoodsRejected = 50,

        /// <summary>
        /// 已回收
        /// </summary>
        Reclaim = 60,

        /// <summary>
        /// 已完成
        /// </summary>
        Completed = 70,
    }
}
