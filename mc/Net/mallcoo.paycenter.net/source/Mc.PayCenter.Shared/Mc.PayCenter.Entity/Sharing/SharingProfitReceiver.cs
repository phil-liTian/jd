using Mc.PayCenter.Enum;
using Mc.PayCenter.Enum.Apply;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Entity
{
    /// <summary>
    /// 分账接收方列表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class SharingProfitReceiver : IAutoIncr<long>
    {
        /// <summary>
        /// Key
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        /// 商场Id
        /// </summary>
        public long MallId { get; set; }
        /// <summary>
        /// 电商平台账号Id
        /// </summary>
        public long PAccountId { get; set; }
        /// <summary>
        /// 平台商户号
        /// </summary>
        public string PMchNo { get; set; }

        /// <summary>
        /// 电商平台的appid
        /// </summary>
        public string Appid { get; set; }
        /// <summary>
        /// 分账方商户ID， 接收方账号类型是MERCHANT_ID时，是商户号。类型是PERSONAL_OPENID时，是个人openid
        /// </summary>
        public string MchNo { get; set; }
        /// <summary>
        /// 接收方名称，当type为MERCHANT_ID时，接收方名称是商户全称。
        /// </summary>
        public string MchName { get; set; }
        /// <summary>
        /// 接收方类型
        /// </summary>
        public ReceiversType Type { get; set; }

        /// <summary>
        /// 与分账方的关系类型，默认PLATFORM：平台
        /// </summary>
        public ReceiversRelationType RelationType { get; set; }
        /// <summary>
        /// 绑定状态
        /// </summary>
        public ReceiverBindState BindState { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }
        /// <summary>
        /// 变更时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }
    }
}
