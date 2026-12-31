using Mc.PayCenter.Enum;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Entity
{
    /// <summary>
    /// 线下支付账号积累
    /// </summary>
    [BsonIgnoreExtraElements]
    public abstract class BaseOfflinePayAccount
    {
        /// <summary>
        /// 线下支付渠道
        /// </summary>
        public OffLinePayChannel OffLinePayChannel { get; set; }
    }
}
