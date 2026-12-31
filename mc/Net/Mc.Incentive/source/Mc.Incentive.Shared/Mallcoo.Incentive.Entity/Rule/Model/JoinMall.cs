using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Incentive.Entity
{
    /// <summary>
    /// 参与商场
    /// </summary>
    [BsonIgnoreExtraElements]
    public class JoinMall
    {
        /// <summary>
        ///商场ID(SP_Mall.Mall._id)
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        ///商场名称(SP_Mall.Mall.Name)
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        ///商场Logo(SP_Mall.Mall.Logo)
        /// </summary>
        public string Logo { get; set; }
    }
}
