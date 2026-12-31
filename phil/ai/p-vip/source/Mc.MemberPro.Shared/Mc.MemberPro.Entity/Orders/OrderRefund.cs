using Mc.MemberPro.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.Entity
{
    /// <summary>
    /// 退单表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class OrderRefund : IEntity<string>
    {
        /// <summary>
        /// ID（按一定规则生成的退单编号）
        /// </summary>
        [BsonId]
        public string ID { get; set; }

        /// <summary>
        /// 支付中心返回退款单ID【调用支付中心退款接口成功后此列有值】
        /// </summary>
        public string PayRefundId { get; set; }

        /// <summary>
        /// 支付中心退款回调的第三方退款单号【支付中心退款回调成功后此列有值】
        /// </summary>
        public string PayTransactionId { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 订单ID（Order.ID）
        /// </summary>
        public long OrderID { get; set; }

        /// <summary>
        /// 订单编号（Order.OrderNo）
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 退款金额
        /// </summary>
        public double RefundPrice { get; set; }

        /// <summary>
        /// 退款时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime RefundTime { get; set; }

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
        /// 注：当一条权益对应多张券时，如果选择了多张券要作废，则此处可能有多个相同ID（有几个相同则表示有几张券需要作废）
        /// </summary>
        public List<long> PrivilegeIDList { get; set; }

        /// <summary>
        /// 退款状态
        /// </summary>
        public RefundState RefundState { get; set; }

        /// <summary>
        /// 审核驳回原因
        /// </summary>
        public string RejectReason { get; set; }

        /// <summary>
        /// 审核状态
        /// </summary>
        public AuditState AuditState { get; set; }

        /// <summary>
        /// 审核时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime AuditTime { get; set; }

        #region 通用字段
        /// <summary>
        /// 状态（冻结或禁用|0，正常或启用|1）
        /// </summary>
        public int Status { get; set; }

        /// <summary>
        /// 逻辑删除
        /// </summary>
        public bool Del { get; set; }

        /// <summary>
        ///记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        ///记录创建人ID
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        ///创建人
        /// </summary>
        public string Creator { get; set; }

        /// <summary>
        ///最后一次修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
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
    }
}
