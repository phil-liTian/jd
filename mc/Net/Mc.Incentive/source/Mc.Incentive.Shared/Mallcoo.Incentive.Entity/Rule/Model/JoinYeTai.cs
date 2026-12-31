using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Incentive.Entity
{
    /// <summary>
    /// 参与业态
    /// </summary>
    [BsonIgnoreExtraElements]
    public class JoinYeTai
    {
        /// <summary>
        /// 商场ID(SP_Mall.Mall._id)
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 业态ID(SP_Mall.MallCategory._id)
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 业态名称(SP_Mall.MallCategory.Name)
        /// </summary>
        public string Name { get; set; }
    }
}
