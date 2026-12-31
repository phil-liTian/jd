using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum
{
    /// <summary>
    /// 满减 优惠参与方式
    /// </summary>
    [Description("参与方式")]
    public enum MoneyOffJoinMode
    {
        /// <summary>
        /// 按商户
        /// </summary>
        [Description("按商户")]
        Shop = 1,

        /// <summary>
        /// 按商品
        /// </summary>
        [Description("按商品")]
        Product = 2
    }


    /// <summary>
    ///参与类型
    /// </summary>
    public enum MoneyOffJoinType
    {
        /// <summary>
        /// 全部商户
        /// </summary>
        [Description("全部商户")]
        AllShop = 1,

        /// <summary>
        /// 部分商户
        /// </summary>
        [Description("部分商户")]
        PartShop = 2,


        /// <summary>
        /// 适用商品
        /// </summary>
        [Description("适用商品")]
        ApplyProduct = 3,
    }
}
