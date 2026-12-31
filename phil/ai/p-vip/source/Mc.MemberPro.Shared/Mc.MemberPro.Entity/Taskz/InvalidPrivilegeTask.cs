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
    /// 会员发放权益作废任务表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class InvalidPrivilegeTask : IEntity<string>
    {
        /// <summary>
        /// ID
        /// </summary>
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        [BsonId]
        public string ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 订单ID（Order.ID）
        /// </summary>
        public long OrderID { get; set; }

        /// <summary>
        /// 退款单编号（OrderRefund.ID）
        /// </summary>
        public string RefundNo { get; set; }

        /// <summary>
        /// 作废明细集合
        /// </summary>
        public List<InvalidPrivilegeDetail> InvalidDetailList { get; set; }

        /// <summary>
        /// 任务执行状态
        /// </summary>
        public TaskExecuteStatus ExecuteStatus { get; set; }

        /// <summary>
        /// 任务执行次数
        /// </summary>
        public int Count { get; set; }

        /// <summary>
        /// 是否已被锁定
        /// </summary>
        public bool IsLock { get; set; }

        /// <summary>
        /// 退款时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime LockTime { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string Desc { get; set; }

        /// <summary>
        ///记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        ///最后一次修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }
    }

    /// <summary>
    /// 会员发放权益作废明细
    /// </summary>
    [BsonIgnoreExtraElements]
    public class InvalidPrivilegeDetail
    {
        /// <summary>
        /// 会员权益发放表主键ID（MemberSendPrivilege.ID）
        /// </summary>
        public long MSPID { get; set; }

        /// <summary>
        /// 唯一标识（用作与其它业务交互的订单号）
        /// </summary>
        public string IdentityID { get; set; }

        /// <summary>
        /// 作废结果（true：成功，false：失败）
        /// </summary>
        public bool InvalidResult { get; set; }

        /// <summary>
        /// 作废失败原因
        /// </summary>
        public string InvalidFailDesc { get; set; }

        /// <summary>
        /// 退还的奖励数量（券：1，积分：积分数）
        /// </summary>
        public double BackQuantity { get; set; }

        /// <summary>
        /// 请求描述
        /// </summary>
        public string Request { get; set; }

        /// <summary>
        /// 响应描述
        /// </summary>
        public string Response { get; set; }

        /// <summary>
        /// 变更时间
        /// </summary>
        public DateTime UpdateTime { get; set; }
    }
}
