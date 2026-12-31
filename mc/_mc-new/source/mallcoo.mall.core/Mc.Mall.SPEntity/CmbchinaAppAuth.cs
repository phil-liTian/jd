using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Entity
{
    /// <summary>
    /// 招商银行app授权
    /// </summary>
    [BsonIgnoreExtraElements]
    public class CmbchinaAppAuth : BaseCommonEntity
    {
        /// <summary>
        /// 
        /// </summary>
        public string AppID { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string AppSecrect { get; set; }
    }
}
