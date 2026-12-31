using Mc.Settlement.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;

namespace Mc.Settlement.Entity
{
    /// <summary>
    /// 商场资金池账号
    /// </summary>
    [BsonIgnoreExtraElements]
    public class CashPooling : IAutoIncr<long>
    {
        [BsonId]
        public long ID { get; set; }
        ///// <summary>
        ///// 服务商账号
        ///// </summary>
        //public string ISPNO { get; set; }
        /// <summary>
        /// 资金池平台ID
        /// </summary>
        public long CashPlatformID { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 账号
        /// </summary>
        public string MallCashNo { get; set; }
        /// <summary>
        /// 可用资金
        /// </summary>
        public double AvailableMoney { get; set; }
        /// <summary>
        /// 占用资金
        /// </summary>
        public double OccupyMoney { get; set; }
        /// <summary>
        /// 使用资金
        /// </summary>
        public double UseMoney { get; set; }
        /// <summary>
        /// 占用锁定资金
        /// </summary>
        public double LockMoney { get; set; }
        /// <summary>
        /// 使用锁定资金
        /// </summary>
        public double UseLockMoney { get; set; }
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
        public CashPooling()
        {
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            Status = Status.Normal;
        }
    }
}
