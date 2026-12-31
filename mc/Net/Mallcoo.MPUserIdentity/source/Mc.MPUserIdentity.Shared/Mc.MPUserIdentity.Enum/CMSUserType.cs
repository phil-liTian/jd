using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MPUserIdentity.Enum
{
    /// <summary>
    /// 用户类型
    /// </summary>
    public enum CMSUserType
    {
        /// <summary>
        /// 内部用户|1
        /// </summary>
        InnerUser = 1,

        /// <summary>
        /// 单商场用户|2
        /// </summary>
        MallUser = 2,

        /// <summary>
        /// 单商户用户|3
        /// </summary>
        ShopUser = 3,

        /// <summary>
        /// 多商场用户|4
        /// </summary>
        GroupMallUser = 4,

        /// <summary>
        /// 连锁商户用户|5
        /// </summary>
        GroupShopUser = 5,

        /// <summary>
        /// 运营用户|6
        /// </summary>
        OperatingUser=6,

        /// <summary>
        /// 供应商|7
        /// </summary>
        SupplierUser = 7,
        /// <summary>
        /// 集团用户|8
        /// </summary>
        MallGroupUser=8,
    }

}
