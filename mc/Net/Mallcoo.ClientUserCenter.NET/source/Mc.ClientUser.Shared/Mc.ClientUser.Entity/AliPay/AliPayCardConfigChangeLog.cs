using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;

namespace Mc.ClientUser.Entity.AliPay
{
    /// <summary>
    /// 支付宝会员卡配置字段级变更日志
    /// </summary>
    [BsonIgnoreExtraElements]
    public class AliPayCardConfigChangeLog : IAutoIncr<long>
    {
        [BsonId]
        public long ID { get; set; }

        public long MallID { get; set; }

        /// <summary>
        /// 1 开卡配置，2 卡详情配置，3 高级配置
        /// </summary>
        public int ConfigType { get; set; }

        public long OperatorID { get; set; }

        public string Operator { get; set; }

        public List<AliPayConfigFieldChange> Changes { get; set; }

        /// <summary>
        /// 1 成功，2 失败
        /// </summary>
        public int Result { get; set; }

        public string FailReason { get; set; }

        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }
    }

    public class AliPayConfigFieldChange
    {
        public string Field { get; set; }

        public string FieldLabel { get; set; }

        public string Before { get; set; }

        public string After { get; set; }
    }
}
