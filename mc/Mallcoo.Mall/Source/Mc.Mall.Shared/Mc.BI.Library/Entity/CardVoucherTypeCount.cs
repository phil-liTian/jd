using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.BI.Library.Entity
{
    /// <summary>
    /// 券
    /// </summary>
    [BsonIgnoreExtraElements]
    public class CardVoucherTypeCount : BaseEntity
    {
        /// <summary>
        /// 领取数
        /// </summary>
        public int? RecieveCount { get; set; }

        /// <summary>
        /// 核销数
        /// </summary>
        public int? VerificateCount { get; set; }

        /// <summary>
        /// Type
        /// </summary>
        public int Type { get; set; }

        /// <summary>
        /// DateType
        /// </summary>
        public int DateType { get; set; }



    }
}
