using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MPUserIdentity.Entity
{
    /// <summary>
    /// 城市
    /// </summary>
    [BsonIgnoreExtraElements]
    public class Region : IEntity<int>
    {
        /// <summary>
        /// 主键
        /// </summary>
        [BsonId]
        public int ID { get; set; }

        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 级|省=1，市=2，区=3
        /// </summary>
        public int Depth { get; set; }

        /// <summary>
        /// 是否是否已开发（Depth=2）
        /// </summary>
        public bool HasDeveloped { get; set; }

        public Region()
        { 
        }
    }
}
