using Mc.Tuan.API.ContractModel.Dto;
using Mc.Tuan.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.API.ContractModel.Refund
{
    public class ApplyDetailModel
    {
        public RefundOrderDto RefundOrder { get; set; }

        public string TuanName { get; set; }
        /// <summary>
        /// 团购大图
        /// </summary>
        public string TuanBigImage { get; set; }
        /// <summary>
        /// 团购小图
        /// </summary>
        public string TuanSmallImage { get; set; }

        public int OrderItemCount { get; set; }

        public decimal OrderTotalPrice { get; set; }

        public int RefundNum { get; set; }

        public decimal TuanPrice { get; set; }
        /// <summary>
        /// 积分抵扣金额
        /// </summary>
        public decimal ScorePrice { get; set; }
        /// <summary>
        /// 使用的积分
        /// </summary>
        public decimal UsedScore { get; set; }
        /// <summary>
        /// 拼团价
        /// </summary>
        public decimal GroupPrice { get; set; }

        /// <summary>
        /// 拼单Id
        /// </summary>
        public long GroupId { get; set; }
        /// <summary>
        /// 团购类型
        /// </summary>
        public TuanType TuanType { get; set; }

        /// <summary>
        /// 会员优惠价格
        /// </summary>
        public decimal MemberDiscountPrice { get; set; }
        /// <summary>
        /// 付费会员优惠价格
        /// </summary>
        public decimal PaidMemberDiscountPrice { get; set; }
    }
    /// <summary>
    /// 退款申请详情响应
    /// </summary>
    public class ApplyDetailResponse : ResponseModel<ApplyDetailModel>
    { }
}
