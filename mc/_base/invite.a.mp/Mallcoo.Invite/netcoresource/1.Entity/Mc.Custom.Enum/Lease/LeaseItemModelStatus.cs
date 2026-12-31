using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Enum.Lease
{
    public enum LeaseItemModelStatus
    {
        Other = 0,
        /// <summary>
        /// 正常
        /// </summary>
        Normal = 1,
        /// <summary>
        /// 库存不足
        /// </summary>
        NoInventory = 2,
        /// <summary>
        /// 临近租借期限
        /// </summary>
        NearLeaseTimeLimit = 3,
        /// <summary>
        /// 达到租借数量上限
        /// </summary>
        ReachLeaseLimit = 4,
        /// <summary>
        /// 超过租借期限
        /// </summary>
        OutLeaseTimeLimit = 5,
    }
}
