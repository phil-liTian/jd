using Mc.Settlement.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;

namespace Mc.Settlement.Entity
{
    /// <summary>
    /// 业务资金使用明细
    /// </summary>
    [BsonIgnoreExtraElements]
    public class BusinessUseDetail : IAutoIncr<long>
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
        /// 金额
        /// </summary>
        public double Amount { get; set; }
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
        /// 资金池业务ID
        /// </summary>
        public long CashBusinessID { get; set; }
        /// <summary>
        /// 服务商帐号
        /// </summary>
        public string MchNo { get; set; }
        /// <summary>
        /// 业务资金池占用明细ID
        /// </summary>
        //public long BusinessCashDetailID { get; set; }
        /// <summary>
        /// 业务资金操作类型
        /// </summary>
        public UseType UseType { get; set; }
        /// <summary>
        /// Mallcoo业务资金使用关联ID【资金池业务ID+RefID唯一】
        /// </summary>
        public string RefID { get; set; }
        /// <summary>
        /// 业务一级ID
        /// </summary>
        public string OneBusRefID { get; set; }
        /// <summary>
        /// 业务二级ID
        /// </summary>
        public string TwoBusRefID { get; set; }
        /// <summary>
        /// 业务一级单号
        /// </summary>
        public string OneBusRefNO { get; set; }
        /// <summary>
        /// 业务二级单号
        /// </summary>
        public string TwoBusRefNO { get; set; }
        /// <summary>
        ///操作时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime OptionTime { get; set; }
        /// <summary>
        ///  商场资金池账号当前可用资金
        /// </summary>
        public double CurrentPoolingAvailableMoney { get; set; }
        /// <summary>
        /// 商场资金池账号当前使用资金
        /// </summary>
        public double CurrentPoolingUseMoney { get; set; }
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
        /// 事务操作
        /// </summary>
        public TransactionStatus TransactionStatus { get; set; }
        /// <summary>
        /// 数量
        /// </summary>
        public int Count { get; set; }
        /// <summary>
        /// 单价/单位
        /// </summary>
        public double Unit { get; set; }
        /// <summary>
        /// 抵扣来源模式配置
        /// </summary>
        public DeductSourceType DeductSource { get; set; }
        /// <summary>
        /// 推送状态
        /// </summary>
        public PushStatus PushStatus { get; set; }
        /// <summary>
        ///消息队列推送时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime PushTime { get; set; }
        /// <summary>
        /// 初始化数据
        /// </summary>
        public BusinessUseDetail()
        {
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            Status = Status.Normal;
            //TransactionStatus = TransactionStatus.Commit;
        }
    }
}
