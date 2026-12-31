using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.Entity
{
    /// <summary>
    /// 发券结果转换实体
    /// </summary>
    public class DeliveryCouponResultDto
    {

        public bool HasFailed { get; set; }

        /// <summary>
        /// 需要重试发券
        /// </summary>
        public bool IsNeedReDelivery { get; set; }

        /// <summary>
        /// 已发券列表
        /// </summary>
        public List<DeliveryCouponInfo> DeliveryedCoupons { get; set; }

        /// <summary>
        /// 发券失败
        /// </summary>
        public List<DeliveryErrorRecord> ErrorRecords { get; set; }
    }

    /// <summary>
    /// 发券信息
    /// </summary>
    public class DeliveryCouponInfo
    {

        //
        // 摘要:
        //     投放ID
        public long CouponPutId { get; set; }

        /// <summary>
        /// 卡券Id
        /// </summary>
        public long CouponId { get; set; }
    }
}
