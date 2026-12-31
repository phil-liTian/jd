using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ShoppingMall.Entity
{
    /// <summary>
    /// 区域
    /// </summary>
    [BsonIgnoreExtraElements]
    public class Region : Repository.IEntity.IEntity<int>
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
        /// 省份级别，1表示直辖市，0表示省份
        /// </summary>
        public int ProvinceLevel { get; set; }
                
        /// <summary>
        /// 父ID
        /// </summary>
        public int ParentID { get; set; }

        /// <summary>
        /// JD对应ID
        /// </summary>
        public int JDRegionID { get; set; }

        /// <summary>
        /// 级|省=1，市=2，区=3
        /// </summary>
        public int Depth { get; set; }

        /// <summary>
        /// 邮编
        /// </summary>
        public string ZipCode { get; set; }

        /// <summary>
        /// 拼音首字母
        /// </summary>
        public string Initial { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public Region()
        {
            CreateTime = DateTime.Now;
        }
    }
}
