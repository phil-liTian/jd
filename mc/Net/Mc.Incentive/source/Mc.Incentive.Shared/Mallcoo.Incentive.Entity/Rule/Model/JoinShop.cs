using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Incentive.Entity
{
    /// <summary>
    /// 参与商家
    /// </summary>
    [BsonIgnoreExtraElements]
    public class JoinShop
    {
        /// <summary>
        /// 商场ID(SP_Mall.Mall._id)
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        ///商家ID(SP_Mall.Shop._id)
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        ///商家名称(SP_Mall.Shop.Name)
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        ///商家Logo(SP_Mall.Shop.Logo)
        /// </summary>
        public string Logo { get; set; }
    }
}
