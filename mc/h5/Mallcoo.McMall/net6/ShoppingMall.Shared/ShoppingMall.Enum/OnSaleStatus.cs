using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum
{
    /// <summary>
    /// 商品上架状态
    /// </summary>
    public enum OnSaleStatus
    {
        /// <summary>
        /// 已上架|1
        /// </summary>
        [Description("已上架")]
        OnSale = 1,
      
        /// <summary>
        /// 设定时间|2
        /// </summary>
        //TobeOnSale = 2,

        /// <summary>
        /// 下架|3
        /// </summary>
        [Description("下架")]
        Offline = 3,

        /// <summary>
        /// 申请审核|4
        /// </summary>
        [Description("上架待审核")]
        ApplyOnSale = 4,

        /// <summary>
        /// 驳回审核|5
        /// </summary>
        [Description("上架驳回")]
        RejectOnSale = 5,

        /// <summary>
        /// 已审核|5
        /// </summary>
        //Audited = 5
    }

    /// <summary>
    /// 批量上下架状态
    /// </summary>
    public enum BatchOnSaleStatus
    {
        /// <summary>
        /// 批量上架|1
        /// </summary>
        [Description("批量上架")]
        OnSaleBatch = 1,

        /// <summary>
        /// 批量上架|2
        /// </summary>
        [Description("批量下架")]
        OfflineBatch = 2,
    }
}
