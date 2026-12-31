using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;

namespace Mc.CatCoupon.Entity
{
    [BsonIgnoreExtraElements]
    public class CatMenuGroup : IAutoIncr<long>
    {
        /// <summary>
        /// 主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 名称
        /// </summary>
        public string GroupName { get; set; }

        /// <summary>
        /// 权重
        /// </summary>
        public int Weight { get; set; }

        public string LastUpdator { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        public bool IsDelete { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public CatMenuGroup()
        {
            var nowTime = DateTime.Now;
            CreateTime = nowTime;
            UpdateTime = nowTime;
        }
    }
}