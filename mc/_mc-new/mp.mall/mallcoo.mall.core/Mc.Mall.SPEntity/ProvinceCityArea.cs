using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Entity
{
    /// <summary>
    /// 省市区字典表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class ProvinceCityArea: IEntity<string>
    {
        /// <summary>
        /// ID
        /// </summary>
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        public string ID { get; set; }

        /// <summary>
        /// 行政区划代号
        /// </summary>
        public int Code { get; set; }

        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 上级行政区划代号，省的上级为零
        /// </summary>
        public int ParentCode { get; set; }

        /// <summary>
        /// 商场ID (多商场使用一套用逗号隔开)
        /// </summary>
        public string MallID { get; set; }

        /// <summary>
        /// 层级
        /// </summary>
        public string Level { get; set; }

        /// <summary>
        /// 排序 默认都是0
        /// </summary>
        public int Sort { get; set; }

    }
}
