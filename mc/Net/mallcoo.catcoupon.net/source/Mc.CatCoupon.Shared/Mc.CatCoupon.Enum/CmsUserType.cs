using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CatCoupon.Enum
{
    /// <summary>
    /// 用户身份类型 1：内部用户，2：商场用户，3：商户用户，4：集团商场用户，5：连锁商户用户，6：运营用户
    /// </summary>
    public enum CmsUserType
    {
        /// <summary>
        /// 全部
        /// </summary>
        [Description("全部")]
        None = 0,

        /// <summary>
        /// 内部用户
        /// </summary>
        [Description("内部用户")]
        InnerUser = 1,

        /// <summary>
        /// 商场用户
        /// </summary>
        [Description("商场用户")]
        MallUser = 2,

        /// <summary>
        /// 商户用户
        /// </summary>
        [Description("商户用户")]
        ShopUser = 3,

        /// <summary>
        /// 集团商场用户
        /// </summary>
        [Description("集团商场用户")]
        GroupMallUser = 4,

        /// <summary>
        /// 连锁商户用户
        /// </summary>
        [Description("连锁商户用户")]
        ChainShopUser = 5,

        /// <summary>
        /// 运营用户
        /// </summary>
        [Description("运营用户")]
        BusinessUser = 6
    }
}
