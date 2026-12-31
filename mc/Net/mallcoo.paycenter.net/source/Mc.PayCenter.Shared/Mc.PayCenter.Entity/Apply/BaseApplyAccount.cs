using Mc.PayCenter.Enum;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Entity.Apply
{
    /// <summary>
    /// 进件账号基类
    /// </summary>
    [BsonIgnoreExtraElements]
    public class BaseApplyAccount
    {
        /// <summary>
        /// 进件渠道
        /// </summary>
        public ApplyChannelType ApplyChannel { get; set; }
    }
}
