using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Enum.Lease
{
    public enum LeaseItemListSortType
    {
        /// <summary>
        /// ID倒序
        /// </summary>
        IdDesc = 0,
        /// <summary>
        /// ID正序
        /// </summary>
        IdAsc = 1,
        /// <summary>
        /// 权重倒序
        /// </summary>
        RankDesc = 2,
        /// <summary>
        /// 权重正序
        /// </summary>
        RankAsc = 3,
        /// <summary>
        /// 库存倒序
        /// </summary>
        InventoryDesc = 4,
        /// <summary>
        /// 库存正序
        /// </summary>
        InventoryAsc = 5,
        /// <summary>
        /// 日期正序
        /// </summary>
        DateAsc=6,
        /// <summary>
        /// 日期倒序
        /// </summary>
        DateDesc=7,
    }
}
