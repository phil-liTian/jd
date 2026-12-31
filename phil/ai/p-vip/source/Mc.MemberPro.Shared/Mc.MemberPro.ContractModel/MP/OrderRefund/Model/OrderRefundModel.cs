using Mc.MemberPro.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.ContractModel.MP.OrderRefund
{
    /// <summary>
    /// 退单Model
    /// </summary>
    public class OrderRefundModel
    {
        /// <summary>
        /// ID（按一定规则生成的退单编号）
        /// </summary>
        public string ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 订单ID（Order.ID）
        /// </summary>
        public long OrderID { get; set; }

        /// <summary>
        /// 订单号
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 会员卡号
        /// </summary>
        public string CardNo { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 卡级名称
        /// </summary>
        public string CardLevelName { get; set; }

        /// <summary>
        /// 规格ID
        /// </summary>
        public long SkuID { get; set; }

        /// <summary>
        /// 实际支付金额
        /// </summary>
        public double TotalPrice { get; set; }

        /// <summary>
        /// 退款金额
        /// </summary>
        public double RefundPrice { get; set; }

        /// <summary>
        /// 退款时间
        /// </summary>
        public DateTime RefundTime { get; set; }

        /// <summary>
        /// 退款时间描述
        /// </summary>
        public string RefundTimeDesc { get; set; }

        /// <summary>
        /// 退款原因
        /// </summary>
        public string RefundReason { get; set; }

        /// <summary>
        /// 退款失败原因
        /// </summary>
        public string RefundFailReason { get; set; }

        /// <summary>
        /// 作废发放权益ID集合（MemberSendPrivilege.ID）
        /// </summary>
        public List<long> PrivilegeIDList { get; set; }

        /// <summary>
        /// 退款状态
        /// </summary>
        public RefundState RefundState { get; set; }

        /// <summary>
        /// 退款状态描述
        /// </summary>
        public string RefundStateDesc { get; set; }

        /// <summary>
        /// 审核驳回原因
        /// </summary>
        public string RejectReason { get; set; }

        /// <summary>
        /// 审核状态
        /// </summary>
        public AuditState AuditState { get; set; }

        /// <summary>
        /// 审核状态描述
        /// </summary>
        public string AuditStateDesc { get; set; }

        /// <summary>
        /// 审核时间
        /// </summary>
        public DateTime AuditTime { get; set; }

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
        /// 是否能重新退款（true：可以，false：不行）
        /// </summary>
        public bool CanReRefund { get; set; }
    }
}
