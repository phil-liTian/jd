using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Tuan.API.ContractModel.Coupon;
using Mc.Tuan.Enum;

namespace Mc.Tuan.API.ContractModel.Order
{
    public class PayResultResponse: ResponseModel<PayResult>
    {
    }

    public class PayResult
    {
        public bool Payed { get; set; }
        public List<CouponDetail> Coupons { get; set; }
        public long GroupId { get; set; }
        /// <summary>
        /// 团购类型
        /// </summary>
        public TuanType TuanType { get; set; }

        public long TuanId { get; set; }
        /// <summary>
        /// 积分抵扣状态
        /// </summary>
        public OrderResourceStatus ScoreStatus { get; set; }
        /// <summary>
        /// 是否使用积分
        /// </summary>
        public bool IsUsedScore { get; set; }
    }
}
