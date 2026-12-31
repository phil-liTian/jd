using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.BI.Library.Entity
{
    /// <summary>
    /// 团购
    /// </summary>
    [BsonIgnoreExtraElements]
    public class GrouponDailyCountV2 : BaseEntity
    {
        /// <summary>
        /// 团购购买笔数
        /// </summary>
        public int? SaleCount { get; set; }

        /// <summary>
        /// 团购购买金额
        /// </summary>
        public double? SaleAmount { get; set; }

        /// <summary>
        /// 团购ID
        /// </summary>
        public long? GrouponID { get; set; }
    }
}
