using Mc.Mall.Enum;
using Mc.PayCenter.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.Service.ContractModel.Activity
{
    /// <summary>
    /// 订单实体
    /// </summary>
    public class PromotionOrderModel
    {
       /// <summary>
       /// ID
       /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 订单号
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 报名表ID
        /// </summary>
        public long SignID { get; set; }

        /// <summary>
        /// 支付中心订单ID
        /// </summary>
        public string PayCenterOrderID { get; set; }

        /// <summary>
        /// 活动ID
        /// </summary>
        public long PromotionID { get; set; }

        /// <summary>
        /// 活动名称
        /// </summary>
        public string PromotionName { get; set; }

        /// <summary>
        /// 场次ID
        /// </summary>
        public long SessionID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 用户名
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        /// 用户手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 订单积分
        /// </summary>
        public double Bonus { get; set; }
        /// <summary>
        /// 优惠积分
        /// </summary>
        public double BenefitBouns { get; set; }
        /// <summary>
        /// 订单金额
        /// </summary>
        public decimal Amount { get; set; }
        /// <summary>
        /// 优惠金额
        /// </summary>
        public decimal BenefitAmout { get; set; }
        /// <summary>
        /// 支付类型
        /// </summary>
        public PromotionPayType PayType { get; set; }

        /// <summary>
        /// 支付渠道
        /// </summary>
        public PayChannel PayChannel { get; set; }

        #region 状态 差券状态、报名状态

        //如果中途某一项失败回滚逻辑

        /// <summary>
        /// 订单状态
        /// </summary>
        public PromotionOrderStatus OrderStatus { get; set; }

        /// <summary>
        /// 支付状态
        /// </summary>
        public PromotionPayState PayStatus { get; set; }

        /// <summary> 
        /// 积分状态
        /// </summary>
        public PromotionBonusStatus BonusStatus { get; set; }

        /// <summary>
        /// 发券状态
        /// </summary>
        public PromotionCouponStatus CouponStatus { get; set; }

        /// <summary>
        /// 报名状态
        /// </summary>
        public PromotionSignStatus SignStatus { get; set; }

        #endregion

        /// <summary>
        /// 数据来源[]
        /// </summary>
        public int DataSource { get; set; }

        /// <summary>
        /// 运行状态[0:初始；1:处理中；]
        /// </summary>
        public int RunStatus { get; set; }

        /// <summary>
        /// 未支付手动取消
        /// </summary>
        public bool IsNotPayToCancel { get; set; }

        /// <summary>
        /// 待审核手动取消
        /// </summary>
        public bool IsUnAuditedToCancel { get; set; }

        #region 时间相关

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 支付时间
        /// </summary>
        public DateTime? PayTime { get; set; }

        /// <summary>
        /// 过期时间（支付时才有过期时间，15分钟+10秒）
        /// </summary>
        public DateTime ExpireTime { get; set; }

        /// <summary>
        /// 退款时间
        /// </summary>
        public DateTime? RefundTime { get; set; }

        /// <summary>
        /// 修改时间
        /// </summary>
        public DateTime UpdateTime { get; set; }

        #endregion

        #region 
        /// <summary>
        /// 修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        /// 描述
        /// </summary>
        public string Desc { get; set; }
        /// <summary>
        /// 是否付费会员订单
        /// </summary>
        public bool IsSvip { get; set; }

        #endregion

    }
}
