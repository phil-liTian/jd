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
    /// 关联商户账号基类
    /// </summary>
    [BsonIgnoreExtraElements]
    public class BaseRelateAccount
    {
        /// <summary>
        /// 进件大类
        /// </summary>
        public ApplyCategories RelateChannel { get; set; }
    }
}
