using Mc.Mall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.MP.Business
{
    public static class DataDict
    {
        /// <summary>
        /// 状态字典
        /// </summary>
        public readonly static Dictionary<Status, string> StatusDict = new Dictionary<Status, string>()
        {
            {Status.Normal, "启用"},
            {Status.Freezed,"禁用"},
            {Status.Deleted,"删除"}
        };
        /// <summary>
        /// 活动支付渠道
        /// </summary>
        public static readonly Dictionary<PayType, string> PromotionPayChannelDict = new Dictionary<PayType, string>()
        {           
            {PayType.AliAppPay, "支付宝App支付" },
            {PayType.AliWapPay, "支付宝收银台支付" },
            {PayType.UnionPay, "银联全渠道" },
            {PayType.UmsWxPay, "银联商务" },
            {PayType.WxMin, "微信小程序" },
            {PayType.AliMinPay, "支付宝小程序" },
            {PayType.YunShanFuMinPay, "云闪付小程序" },

        };
        /// <summary>
        /// 活动支付方式
        /// </summary>
        public static readonly Dictionary<PromotionPayType, string> PromotionPayTypeDict = new Dictionary<PromotionPayType, string>()
        {
            {PromotionPayType.Free, "免费" },
            {PromotionPayType.AllBonus, "全积分" },
            {PromotionPayType.AllMoney, "全金额" },
            {PromotionPayType.Mixed, "混支" }
        };
        /// <summary>
        /// 活动订单状态
        /// </summary>
        public static readonly Dictionary<PromotionOrderStatus, string> PromotionOrderStatusDict = new Dictionary<PromotionOrderStatus, string>()
        {
            {PromotionOrderStatus.Unpay, "待支付" },
            {PromotionOrderStatus.Payed, "已支付" },
            {PromotionOrderStatus.Expired, "订单关闭" },
            {PromotionOrderStatus.AuditSuccess, "交易成功" },
            {PromotionOrderStatus.AuditFaile, "交易失败" },
            //{PromotionOrderStatus.SubmitSuccess, "提交成功" },
        };
        /// <summary>
        /// 活动报名状态
        /// </summary>
        public static readonly Dictionary<PromotionSignStatus, string> PromotionSignStatusDict = new Dictionary<PromotionSignStatus, string>()
        {
            {PromotionSignStatus.UnAudited, "待审核" },
            {PromotionSignStatus.SignSuccess, "报名成功" },
            {PromotionSignStatus.SignFaile, "报名失败" },
        };
        /// <summary>
        /// 发券状态
        /// </summary>
        public static readonly Dictionary<PromotionCouponStatus, string> PromotionCouponStatusDict = new Dictionary<PromotionCouponStatus, string>()
        {
            {PromotionCouponStatus.SendSuccess, "发券成功" },
            {PromotionCouponStatus.SendFaile, "发券失败" },
            {PromotionCouponStatus.Sending, "发券中" },
        };
        #region 订单退款状态 
        /// <summary>
        /// 订单退款状态
        /// </summary>
        public static readonly Dictionary<PromotionRefundStatus, string> PromotionRefundStatusDict = new Dictionary<PromotionRefundStatus, string>()
        {
            {PromotionRefundStatus.NotRefund, "未退款" },
            {PromotionRefundStatus.RefundAudit, "退款审核中" },
            {PromotionRefundStatus.Refunding, "退款中" },
            {PromotionRefundStatus.Refunded, "已退款" },
        };
        #endregion
        /// <summary>
        /// 退单状态
        /// </summary>
        public static readonly Dictionary<PromotionRefundOrderStatus, string> PromotionRefundOrderStatusDict = new Dictionary<PromotionRefundOrderStatus, string>()
        {
            {PromotionRefundOrderStatus.Refunding, "退还中" },
            {PromotionRefundOrderStatus.RefundSuccess, "退还成功" },
            {PromotionRefundOrderStatus.RefundFaile, "退还失败" },
            {PromotionRefundOrderStatus.RefundAudit, "退款待审核" },
            {PromotionRefundOrderStatus.CancelRefund, "取消退款" },
            {PromotionRefundOrderStatus.RefundAuditing, "退款中" },
            {PromotionRefundOrderStatus.RefundAuditReject, "退款审核驳回" },
        };
        /// <summary>
        /// 活动审核状态
        /// </summary>
        public static readonly Dictionary<AuditStatus, string> AuditStatusTypeDict = new Dictionary<AuditStatus, string>()
        {
            {AuditStatus.NotAudit, "待审核" },
            {AuditStatus.AuditYes, "已通过" },
            {AuditStatus.AuditNo, "未通过" },
            {AuditStatus.Cancelled, "已取消" }
        };
        #region 商户活动审核状态
        public static readonly Dictionary<MerchantReviewStatus, string> MerchantReviewStatusDict = new Dictionary<MerchantReviewStatus, string>()
        {
            {MerchantReviewStatus.None, "全部" },
            /*{MerchantReviewStatus.Staging, "暂存" },*/
            {MerchantReviewStatus.UnAudited, "待审核" },
            {MerchantReviewStatus.AuditReject, "审核驳回" },
            {MerchantReviewStatus.OnLine, "已上线" },
            {MerchantReviewStatus.OffLine, "已下线" },
        };
        #endregion

        /// <summary>
        /// 活动报名字段类型
        /// </summary>
        public static readonly Dictionary<MallCardFieldsType, string> SignFieldTypeDict = new Dictionary<MallCardFieldsType, string>()
        {
            {MallCardFieldsType.Text, "文本类" },
            {MallCardFieldsType.Number, "数字类" },
            {MallCardFieldsType.Dropdownbox, "单选类" },
            {MallCardFieldsType.Checkbox, "多选类" },
            {MallCardFieldsType.Linkeddropdownbox, "省市区" },
            {MallCardFieldsType.Datepicker, "年月日" },
            {MallCardFieldsType.Photo, "图片类" },
            {MallCardFieldsType.Video, "视频类" },
            {MallCardFieldsType.Area, "文本类【多行】" },
            {MallCardFieldsType.Radiobutton, "单选类【Radio button】" },
            {MallCardFieldsType.ManyCheckBox, "多选类【CheckBox】" },
        };
    }
}
