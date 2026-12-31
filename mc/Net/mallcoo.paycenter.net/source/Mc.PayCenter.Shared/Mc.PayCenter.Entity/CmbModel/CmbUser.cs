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
    /// 招行签约用户
    /// </summary>
    [BsonIgnoreExtraElements]
    public class CmbUser : IAutoIncr<long>
    {
        /// <summary>
        /// key
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallId { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserId { get; set; }

        /// <summary>
        /// 签约协议号
        /// </summary>
        public string AgrNo { get; set; }

        /// <summary>
        /// 协议开通时的流水号
        /// </summary>
        public string MerchantSerialNo { get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        public DateTime UpdateTime { get; set; }
        /// <summary>
        /// 是否支持免密支付
        /// </summary>
        public bool IsAllowNoSec { get; set; }

    }


}
