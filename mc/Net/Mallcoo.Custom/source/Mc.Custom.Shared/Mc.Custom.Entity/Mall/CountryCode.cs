using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.Mall
{
    /// <summary>
    /// 国家代码
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class CountryCode : IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 编号
        /// </summary>
        public string Code { get; set; }

        /// <summary>
        /// 国家名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 国家名称 繁体
        /// </summary>
        public string FName { get; set; }

        /// <summary>
        /// 国家名称 英文
        /// </summary>
        public string EName { get; set; }

        /// <summary>
        /// 电话代码
        /// </summary>
        public string PhoneCode { get; set; }
        

    }
}
