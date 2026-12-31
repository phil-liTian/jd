using Mc.MemberPro.ContractModel.MP.Order;
using Mc.MemberPro.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.ContractModel.MP.OrderRefund
{
    /// <summary>
    /// 获取退单详情 接口回参
    /// </summary>
    public class GetRefundDetailModel
    {
        /// <summary>
        /// 退款是否需要审核
        /// </summary>
        public bool IsRefundAudit { get; set; }

        #region 订单详情
        /// <summary>
        /// 订单ID
        /// </summary>
        public long OrderID { get; set; }
        /// <summary>
        /// 订单编号（创建订单时按照一定规则生成）
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 订单总价格（用户实际支付的价格）
        /// </summary>
        public double TotalPrice { get; set; }

        /// <summary>
        /// 购买方式
        /// </summary>
        public BuyTheWayType BuyTheWayType { get; set; }

        /// <summary>
        /// 购买方式描述
        /// </summary>
        public string BuyTheWayTypeDesc { get; set; }

        /// <summary>
        /// 购买的付费会员规格ID
        /// </summary>
        public long SkuID { get; set; }

        /// <summary>
        /// 生效时间
        /// </summary>
        public DateTime EnableTime { get; set; }

        /// <summary>
        /// 到期时间
        /// </summary>
        public DateTime ExpireTime { get; set; }

        /// <summary>
        /// 购买时间
        /// </summary>
        public DateTime BuyTime { get; set; }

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
        /// 卡级名称
        /// </summary>
        public string CardLevelName { get; set; }

        /// <summary>
        /// 规格名称
        /// </summary>
        public string SkuName { get; set; }
        #endregion

        /// <summary>
        /// 订单状态
        /// </summary>
        public OrderStatus OrderStatus { get; set; }
        #endregion

        #region 退单
        /// <summary>
        /// 退单ID（OrderRefund.ID）
        /// </summary>
        public string RefundID { get; set; }

        /// <summary>
        /// 退款金额
        /// </summary>
        public double RefundPrice { get; set; }

        /// <summary>
        /// 退款原因
        /// </summary>
        public string RefundReason { get; set; }

        /// <summary>
        /// 申请时间
        /// </summary>
        public DateTime RefundApplyTime { get; set; }

        /// <summary>
        /// 退款时间
        /// </summary>
        public DateTime RefundTime { get; set; }

        /// <summary>
        /// 退款状态
        /// </summary>
        public RefundState RefundState { get; set; }

        /// <summary>
        /// 退款状态描述
        /// </summary>
        public string RefundStateDesc { get; set; }

        /// <summary>
        /// 退款失败原因
        /// </summary>
        public string RefundFailReason { get; set; }

        /// <summary>
        /// 审核状态
        /// </summary>
        public AuditState AuditState { get; set; }

        /// <summary>
        /// 审核状态描述
        /// </summary>
        public string AuditStateDesc { get; set; }

        /// <summary>
        /// 审核驳回原因
        /// </summary>
        public string RejectReason { get; set; }
        #endregion

        /// <summary>
        /// 退款步骤（1|待处理，2|待退款，3|已处理）
        /// </summary>
        public int RefundActive { get; set; }

        /// <summary>
        /// 是否能重新退款（true：可以）
        /// </summary>
        public bool CanReRefund { get; set; }

        #region 权益作废结果
        /// <summary>
        /// 权益作废结果集合
        /// </summary>
        public List<PrivilegeResultModel> PrivilegeResultList { get; set; }

        /// <summary>
        /// 合计券数量
        /// </summary>
        public int CouponCount { get; set; }

        /// <summary>
        /// 合计积分数量
        /// </summary>
        public int SumBonus { get; set; }
        #endregion

        /// <summary>
        /// 退单操作记录集合
        /// </summary>
        public List<OrderFlowLogModel> RefundLogList { get; set; }
    }
}
