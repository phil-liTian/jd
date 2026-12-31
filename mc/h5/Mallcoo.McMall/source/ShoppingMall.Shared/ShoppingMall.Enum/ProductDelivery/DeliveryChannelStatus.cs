using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum.ProductDelivery
{
    /// <summary>
    /// 投放渠道商品状态
    /// </summary>
    public enum DeliveryChannelStatus
    {

        /// <summary>
        /// 初始化
        /// </summary>
        [Description("待上架")]
        None = 0,

        /// <summary>
        /// 上架待审核
        /// </summary>
        [Description("上架待审核")]
        Delivering = 1,


        /// <summary>
        /// 审批失败
        /// </summary>
        [Description("上架驳回")]
        ApprovalFail = 2,

        /// <summary>
        /// 已上架
        /// </summary>
        [Description("已上架")]
        OnSale = 3,

        /// <summary>
        /// 下架
        /// </summary>
        [Description("下架")]
        OffSale = 4,
    }
}
