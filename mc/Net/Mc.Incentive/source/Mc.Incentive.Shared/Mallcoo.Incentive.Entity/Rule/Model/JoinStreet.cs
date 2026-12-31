using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Incentive.Entity
{
    /// <summary>
    ///参与街区
    /// </summary>
    [BsonIgnoreExtraElements]
    public class JoinStreet
    {
        /// <summary>
        /// 商场ID(SP_Mall.Mall._id)
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 街区ID(SP_Mall.Mall.Block._id)
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 街区名称(SP_Mall.Mall.Block.Name)
        /// </summary>
        public string Name { get; set; }
    }
}
