using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Enum.Lease
{
    public enum LeaseItemStatus
    {
        /// <summary>
        /// 无意义
        /// </summary>
        None = 0,
        /// <summary>
        /// 已上架
        /// </summary>
        OnShelves = 1,
        /// <summary>
        /// 已下架
        /// </summary>
        OutShelves = 2,
        /// <summary>
        /// 已删除
        /// </summary>
        Delete = 3
    }
}
