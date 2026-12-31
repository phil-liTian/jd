using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.THGC
{
    /// <summary>
    /// 试用商品订单
    /// </summary>
    public class OnTrialProductOrder : LAPIMallCardAndUserEntity
    {
        /// <summary>
        /// 试用商品id
        /// </summary>
        public long OnTrialProductId { get; set; }
        /// <summary>
        /// 试用品名
        /// </summary>
        [SubDisplayName("试用品名", 0)]
        public string OnTrialProductName { get; set; }

        /// <summary>
        /// 试用数量
        /// </summary>
        [SubDisplayName("试用数量", 1)]
        public int Number { get; set; }

        /// <summary>
        /// 试用品编号
        /// </summary>
        [SubDisplayName("试用品编号", 2)]
        public string OnTrialProductNo { get; set; }

        /// <summary>
        /// 订单编号
        /// </summary>
        [SubDisplayName("订单编号", 3)]
        public string OrderNO { get; set; }

        /// <summary>
        /// 兑换时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        [SubDisplayName("兑换时间", 4)]
        public DateTime ExchangeTime { get; set; }

        /// <summary>
        /// 试用的积分值
        /// </summary>
        [SubDisplayName("试用的积分值", 5)]
        public double PayPoints { get; set; }

        /// <summary>
        /// 是否扣除成功
        /// </summary>
        public bool IsDeduction { get; set; }
        [BsonIgnore]
        public string txtIsDeduction
        {
            get
            {
                if (IsDeduction)
                {
                    return "扣减成功";
                }
                else
                {
                    return "扣减失败";
                }
            }
        }

        /// <summary>
        /// 试用券发放状态
        /// 0：未发放
        /// 1：已发放
        /// 2：已作废
        /// </summary>
        public int OnTrialCouponStatus { get; set; }

        [BsonIgnore]
        public string txtOnTrialCouponStatus
        {
            get
            {
                switch (OnTrialCouponStatus)
                {
                    case 0:
                        return "未发放";
                    case 1:
                        return "已发放";
                    case 2:
                        return "已作废";
                    default:
                        return "";
                }
            }
        }


        /// <summary>
        /// 订单状态
        /// -1：已退货
        /// 1：待使用
        /// 2：待评价
        /// 3：已完成
        /// 4:订单券已过期
        /// </summary>
        //[SubDisplayName("订单状态", 6)]
        public int OrderStatus { get; set; }

        [BsonIgnore]
        [SubDisplayName("订单状态", 7)]
        public string txtOrderStatus
        {
            get
            {
                switch (OrderStatus)
                {
                    case -1:
                        return "已退货";
                    case 1:
                        return "待使用";
                    case 2:
                        return "待评价";
                    case 3:
                        return "已完成";
                    case 4:
                        return "订单券已过期";
                    default:
                        return "";
                }
            }
        }
        /// <summary>
        /// 是否允许提交试用报告
        /// </summary>
        public bool NeedReport { get; set; }
        /// <summary>
        /// 是否提交了试用报告
        /// </summary>
        [SubDisplayName("是否提交了试用报告", 8)]
        public bool IsSubmitReport { get; set; }

        [BsonIgnore]
        public string txtIsSubmitReport
        {
            get
            {
                if (IsSubmitReport)
                {
                    return "已提交";
                }
                else
                {
                    return "未提交";
                }
            }
        }

        /// <summary>
        /// 略缩图
        /// </summary>
        public string Sketch { get; set; }
        /// <summary>
        /// 使用券编码
        /// </summary>
        public List<OnTrialCoupon> OnTrialCoupons { get; set; } = new List<OnTrialCoupon>();

        /// <summary>
        /// 券试用状态
        /// 0：未使用
        /// 1：已使用
        /// </summary>
        [BsonIgnore]
        public string txtUseStatus
        {
            get
            {
                if (UseStatus==1)
                {
                    return "已使用";
                }
                else
                {
                    return "未使用";
                }
            }
        }
        /// <summary>
        /// 券试用状态
        /// </summary>
        [BsonIgnore]
        public int UseStatus
        {
            get {

                if (OnTrialCoupons.Count(x => x.UseStatus == 1) > 0)
                {
                    return 1;
                }
                else
                {
                    return 0;
                }
            }
        }
        /// <summary>
        /// 用户名称
        /// </summary>
        [SubDisplayName("用户名称", 9)]
        [BsonIgnore]
        public string userName { get { return base.UserName; } }
        /// <summary>
        /// 会员卡
        /// </summary>
        [SubDisplayName("会员卡", 10)]
        [BsonIgnore]
        public string cardNo { get { return base.CardNo; } }
        /// <summary>
        /// 手机号
        /// </summary>
        [SubDisplayName("手机号", 11)]
        [BsonIgnore]
        public string mobile { get { return base.Mobile; } }
    }

    public class OnTrialCoupon
    {
        public long MallID { get; set; }
        public string BussinessID { get; set; }
        public string TraceID { get; set; }
        public long PICMID { get; set; }
        public int Code { get; set; }
        public string CodeMsg { get; set; }
        public long CVIID { get; set; }
        public long CVRID { get; set; }
        public int ShowType { get; set; }
        public string VCode { get; set; }
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime EnableTime { get; set; }
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime OverdueTime { get; set; }
        /// <summary>
        /// 券试用状态
        /// 0：未使用
        /// 1：已使用
        /// 2: 已过期
        /// </summary>
        public int UseStatus { get; set; }
    }
}
