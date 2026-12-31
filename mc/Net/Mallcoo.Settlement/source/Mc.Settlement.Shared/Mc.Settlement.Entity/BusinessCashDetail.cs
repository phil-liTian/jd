using Mc.Settlement.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Settlement.Entity
{
    /// <summary>
    /// 商场业务资金明细
    /// </summary>
    [BsonIgnoreExtraElements]
    public class BusinessCashDetail : IAutoIncr<long>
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
        /// 业务资金操作类型
        /// </summary>
        public OprationType OprationType { get; set; }
        /// <summary>
        /// Mallcoo业务资金占用关联ID【资金池业务ID+RefID唯一】
        /// </summary>
        public string RefID { get; set; }

        /// <summary>
        /// 业务一级ID(券模板id)(占用)，使用及使用退还（一级ID，二级ID）
        /// </summary>
        public string OneBusRefID { get; set; }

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
        /// 商场资金池账号当前占用资金
        /// </summary>
        public double CurrentPoolingOccupyMoney { get; set; }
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
        /// ons消息消费幂等
        /// </summary>
        public string ConsumeRefID { get; set; }
        public BusinessCashDetail()
        {
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            Status = Status.Normal;
        }
    }
}
