using Mc.MPUserIdentity.Enum;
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
    /// 商场
    /// </summary>
    [BsonIgnoreExtraElements]
    public class Mall : IAutoIncr<long>
    {
        /// <summary>
        /// ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 版本判断
        /// </summary>
        public int Product_Ver { get; set; }
        
        /// <summary>
        ///名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        ///拼音
        /// </summary>
        public string PinYin { get; set; }

        /// <summary>
        ///英文名称
        /// </summary>
        public string ENName { get; set; }

        /// <summary>
        ///所在城市
        /// </summary>
        public string City { get; set; }

        /// <summary>
        ///LOGO
        /// </summary>
        public string Logo { get; set; }

        /// <summary>
        ///状态
        /// </summary>
        public Status Status { get; set; }
        /// <summary>
        /// 构造
        /// </summary>
        public Mall()
        { 
        }
    }
}
