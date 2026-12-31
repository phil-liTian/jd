using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.BI
{
    /// <summary>
    /// 
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class BICommercialType : LBaseMPEntity
    {
        /// <summary>
        /// 业态层级
        /// </summary>
        public string Level { get; set; }
        /// <summary>
        /// 业态名称
        /// </summary>
        public string Name { get; set; }
        public long ParentId { get; set; }
        public string ParentName { get; set; }
    }
}
