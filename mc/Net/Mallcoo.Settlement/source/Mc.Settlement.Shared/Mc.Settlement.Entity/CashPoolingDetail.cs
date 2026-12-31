using Mc.Settlement.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;

namespace Mc.Settlement.Entity
{
    /// <summary>
    /// 商场资金明细
    /// </summary>
    [BsonIgnoreExtraElements]
    public class CashPoolingDetail : IAutoIncr<long>
    {
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 账号
        /// </summary>
        public string MallCashNo { get; set; }
        /// <summary>
        ///资金操作类型
        /// </summary>
        public CashPoolingOperationType OperationType { get; set; }
        /// <summary>
        /// 金额
        /// </summary>
        public double Amount { get; set; }
        /// <summary>
        /// 商场资金池账号调整前可用资金
        /// </summary>
        public double BeforePoolingAvailableMoney { get; set; }
        /// <summary>
        /// 商场资金池账号调整后可用资金
        /// </summary>
        public double AfterPoolingAvailableMoney { get; set; }
        /// <summary>
        /// 流水单号
        /// </summary>
        public string No { get; set; }
        /// <summary>
        /// 资金池平台ID
        /// </summary>
        public long CashPlatformID { get; set; }
        /// <summary>
        /// 商场资金池ID
        /// </summary>
        public long CashPoolingID { get; set; }

        /// <summary>
        /// 合同单号
        /// </summary>
        public string AgreementNo { get; set; }
        /// <summary>
        /// 审批号
        /// </summary>
        public string ApproveNo { get; set; }
        /// <summary>
        /// 支付渠道
        /// </summary>
        public int Channel { get; set; }
        /// <summary>
        /// 服务商名称
        /// </summary>
        public string ChannelName { get; set; }
        /// <summary>
        /// 服务商帐号
        /// </summary>
        public string MchNo { get; set; }
        /// <summary>
        ///记录创建人ID
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        ///创建人
        /// </summary>
        public string Creator { get; set; }

        /// <summary>
        ///修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        ///修改人
        /// </summary>
        public string Updator { get; set; }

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
        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; }

        /// <summary>
        ///业务单号
        /// </summary>
        public string RefID { get; set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        public CashPoolingDetail()
        {
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            Status = Status.Normal;
        }
    }
}
