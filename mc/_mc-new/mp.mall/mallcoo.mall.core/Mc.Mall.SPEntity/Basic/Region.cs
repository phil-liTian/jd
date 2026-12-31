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
    /// 省市区
    /// </summary>
    [BsonIgnoreExtraElements]
    public class Region : IEntity<long>
    {
        /// <summary>
        /// ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 父级ID
        /// </summary>
        public long ParentID { get; set; }

        /// <summary>
        /// 级|省=1，市=2，区=3
        /// </summary>
        public int Depth { get; set; }

        /// <summary>
        /// 邮编
        /// </summary>
        public string ZipCode { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime;

        /// <summary>
        /// 是否是否已开发（Depth=2）
        /// </summary>
        public bool HasDeveloped;

        /// <summary>
        /// 是否是热门城市（Depth=2）
        /// </summary>
        public bool IsHot;

        /// <summary>
        /// 状态【-1、删除；0、冻结；1、正常；】
        /// </summary>
        public int Status { get; set; }

        /// <summary>
        /// 城市等级【1:一线城市、2:二线城市 ...】
        /// </summary>
        public int? CityLevel { get; set; }

        /// <summary>
        /// 版本[2020-4-13 版本2]
        /// </summary>
        public int Verson { get; set; }

        /// <summary>
        /// 修改人ID   
        /// </summary>
        public long? UpdatorID { get; set; }

        /// <summary>
        /// 修改人   
        /// </summary>
        public string Updator { get; set; }

        /// <summary>
        /// 修改时间   
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? UpdateTime { get; set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        public Region()
        {
            Status = 1;
        }
    }
}
