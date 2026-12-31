using Mc.MemberPro.ContractModel.ClientApp.Public;
using Mc.MemberPro.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.ContractModel.MP.Order
{
    /// <summary>
    /// 订单Model
    /// </summary>
    public class OrderModel
    {
        /// <summary>
        ///自增主键
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        ///所在商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 订单编号（创建订单时按照一定规则生成）
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 市场价 / 原价
        /// </summary>
        public double MarketPrice { get; set; }

        /// <summary>
        /// 折扣单价(通过某些优化活动，打折掉的金额)
        /// </summary>
        public double DiscountPrice { get; set; }

        /// <summary>
        /// 订单总价格（用户实际支付的价格）
        /// </summary>
        public double TotalPrice { get; set; }

        /// <summary>
        /// 券优惠
        /// </summary>
        public double CouponDiscountPrice { get; set; }

        /// <summary>
        /// 订单总积分（用户实际扣除的积分）
        /// </summary>
        public double TotalPoint { get; set; }

        /// <summary>
        /// 购买方式
        /// </summary>
        public BuyTheWayType BuyTheWayType { get; set; }

        /// <summary>
        /// 支付方式
        /// </summary>
        public PaymentType PaymentType { get; set; }

        /// <summary>
        /// 订单支付时间
        /// </summary>
        public DateTime? PaymentTime { get; set; }

        /// <summary>
        /// 生效时间
        /// </summary>
        public DateTime EnableTime { get; set; }

        /// <summary>
        /// 到期时间
        /// </summary>
        public DateTime ExpireTime { get; set; }

        /// <summary>
        /// 购买时的卡级ID
        /// </summary>
        public long CardLevelID { get; set; }

        /// <summary>
        /// 购买时的卡级名称
        /// </summary>
        public string CardLevelName { get; set; }

        /// <summary>
        /// 购买的付费会员规格ID
        /// </summary>
        public long SkuID { get; set; }

        #region 有效期
        /// <summary>
        /// 有效期类别
        /// </summary>
        public IndateType IndateType { get; set; }

        #region 相对有效期【IndateType.RelativeCycle】
        /// <summary>
        /// 有效期（周期）
        /// </summary>
        public ValidDate ValidDate { get; set; }
        #endregion

        #region 固定日期【IndateType.Fixed】
        /// <summary>
        /// 固定日期[开始]
        /// </summary>
        public DateTime FixedDateBegin { get; set; }

        /// <summary>
        /// 固定日期[结束]
        /// </summary>
        public DateTime FixedDateEnd { get; set; }
        #endregion

        /// <summary>
        /// 有效期描述
        /// </summary>
        public string ValidDateDesc { get; set; }
        #endregion

        #region 用户会员基本信息
        /// <summary>
        /// 用户ID / 下单人ID
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 用户姓名 / 下单人姓名
        /// </summary>
        public string NickName { get; set; }

        /// <summary>
        /// 用户手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 会员卡号
        /// </summary>
        public string CardNo { get; set; }

        /// <summary>
        /// 身份证号
        /// </summary>
        public string IDNumber { get; set; }

        /// <summary>
        /// 真实姓名（与“身份证号”对应）
        /// </summary>
        public string RealName { get; set; }
        #endregion

        /// <summary>
        /// 订单状态
        /// </summary>
        public OrderStatus OrderStatus { get; set; }

        /// <summary>
        /// 兑换码明细ID
        /// </summary>
        public long RedeemCodeDetailID { get; set; }

        /// <summary>
        /// 业务来源ID
        /// 【非必填】
        /// </summary>
        public int BusinessSourceID { get; set; }

        /// <summary>
        /// 业务来源自定义数据
        /// 【非必填】
        /// </summary>
        public string BusinessSourceData { get; set; }

        /// <summary>
        /// 回调地址
        /// </summary>
        public string RedirectURL { get; set; }

        /// <summary>
        /// 付费会员操作类型
        /// </summary>
        public MemberPlusOperateType OperateType { get; set; }

        #region 退款相关字段
        /// <summary>
        /// 退款金额
        /// </summary>
        public double RefundPrice { get; set; }

        /// <summary>
        /// 退款状态
        /// </summary>
        public RefundState RefundState { get; set; }

        /// <summary>
        /// 审核状态
        /// </summary>
        public AuditState AuditState { get; set; }

        /// <summary>
        /// 是否能退款
        /// </summary>
        public bool CanRefund { get; set; }

        /// <summary>
        /// 是否能查看退单
        /// </summary>
        public bool CanViewRefund { get; set; }
        #endregion

        #region 通用字段
        /// <summary>
        ///记录创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }

        /// <summary>
        ///最后一次修改时间
        /// </summary>
        public DateTime UpdateTime { get; set; }

        /// <summary>
        ///修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        ///修改人
        /// </summary>
        public string Updator { get; set; }
        #endregion

        /// <summary>
        /// 订单使用的兑换码
        /// </summary>
        public string RedeemCode { get; set; }
    }
}
