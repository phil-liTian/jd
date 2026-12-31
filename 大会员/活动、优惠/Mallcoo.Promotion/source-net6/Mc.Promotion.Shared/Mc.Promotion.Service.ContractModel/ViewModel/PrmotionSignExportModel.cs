using Mc.Mall.Enum;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Promotion.Service.ContractModel.ViewModel
{
    /// <summary>
    /// 导出报名记录条件Model
    /// </summary>
    public class PrmotionSignExportModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 活动优惠ID
        /// </summary>
        public long PromotionID { get; set; }

        /// <summary>
        /// 报名开始时间
        /// </summary>
        public DateTime? StartTime { get; set; }

        /// <summary>
        /// 报名结束时间
        /// </summary>
        public DateTime? EndTime { get; set; }

        /// <summary>
        /// 场次开始时间
        /// </summary>
        public DateTime? SessionStartTime { get; set; }

        /// <summary>
        /// 报名结束时间
        /// </summary>
        public DateTime? SessionEndTime { get; set; }

        /// <summary>
        /// 报名审核状态
        /// </summary>
        public AuditStatus? AuditStatus { get; set; }

        /// <summary>
        /// 报名券是否已核销
        /// </summary>
        public bool? IsConsumed { get; set; }

        /// <summary>
        /// 是否需要审核状态
        /// </summary>
        public bool IsAudit { get; set; }

        /// <summary>
        /// 排序字段 (_id[默认])
        /// </summary>
        public string SF { get; set; }

        /// <summary>
        /// 排序方式 desc(倒序)[默认] asc(正序)
        /// </summary>
        public string SD { get; set; }

        /// <summary>
        /// 是否只查询正常数据
        /// </summary>
        public bool? IsNormal { get; set; }
    }

    /// <summary>
    /// 优惠领取记录条件Model
    /// </summary>
    public class PromotionReceiveExportModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 活动优惠ID
        /// </summary>
        public long PromotionID { get; set; }
        /// <summary>
        /// 报名开始时间
        /// </summary>
        public DateTime? ReceiveStartTime { get; set; }
        /// <summary>
        /// 报名结束时间
        /// </summary>
        public DateTime? ReceiveEndTime { get; set; }
        /// <summary>
        /// 用户名称
        /// </summary>
        public string UserName { get; set; }
        /// <summary>
        /// 用户手机号
        /// </summary>
        public string UserMobile { get; set; }
        /// <summary>
        /// 领取状态
        /// </summary>
        public int ReceiveStatus { get; set; }
    }

    /// <summary>
    /// 活动报名订单导出
    /// </summary>
    public class ActivityOrderExportModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 开始时间
        /// </summary>
        public DateTime? StartTime { get; set; }
        /// <summary>
        /// 结束时间
        /// </summary>
        public DateTime? EndTime { get; set; }
        /// <summary>
        /// 订单号
        /// </summary>
        public string OrderNo { get; set; }
        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        /// 活动ID
        /// </summary>
        public long? PromotionID { get; set; }
        /// <summary>
        /// 支付渠道
        /// </summary>
        public int PayChannel { get; set; }
        /// <summary>
        /// 订单状态
        /// </summary>
        public PromotionOrderStatus? PromotionOrderStatus { get; set; }
        /// <summary>
        /// 报名状态
        /// </summary>
        public PromotionSignStatus? PromotionSignStatus { get; set; }
        /// <summary>
        /// 活动名称
        /// </summary>
        public string PromotionName { get; set; }
        /// <summary>
        /// 发券状态
        /// </summary>
        public PromotionCouponStatus? PromotionCouponStatus { get; set; }
        /// <summary>
        /// 退款状态
        /// </summary>
        public PromotionRefundStatus? PromotionRefundStatus { get; set; }

    }

    /// <summary>
    /// 活动列表导出
    /// </summary>
    public class ActivityExportModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 一级分类名称
        /// </summary>
        public long CategoryID { get; set; }
        /// <summary>
        /// 二级分类名称
        /// </summary>
        public long SubCategoryID { get; set; }
        /// <summary>
        /// 是否列表展示
        /// </summary>
        public bool? ShowList { get; set; }
        /// <summary>
        /// 开始时间
        /// </summary>
        public DateTime? StartTime { get; set; }
        /// <summary>
        /// 结束时间
        /// </summary>
        public DateTime? EndTime { get; set; }
        /// <summary>
        /// 活动ID
        /// </summary>
        public long ActID { get; set; }
        /// <summary>
        /// 活动名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 查询状态
        /// </summary>
        public int Status { get; set; }
        /// <summary>
        /// 活动阶段
        /// </summary>
        public int Plane { get; set; }
        /// <summary>
        /// 场次类型
        /// </summary>
        public int SessionType { get; set; }
        /// <summary>
        /// 排序字段
        /// </summary>
        public string SortFiled { get; set; }
        /// <summary>
        /// 排序方式
        /// </summary>
        public string SortType { get; set; }
    }
}
