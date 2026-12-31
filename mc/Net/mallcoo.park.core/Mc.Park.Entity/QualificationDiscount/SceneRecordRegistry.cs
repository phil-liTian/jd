using Mc.Park.Enum.QualificationDiscount;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Entity.QualificationDiscount
{
    /// <summary>
    /// 业务场景记录表
    /// </summary>
    public class SceneRecordRegistry : IEntity<string>
    {
        /// <summary>
        /// 唯一标识
        /// </summary>
        [BsonId]
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        public string ID { get; set; }

        /// <summary>
        /// 业务类型
        /// </summary>
        public BusiType BusiType { get; set; }

        /// <summary>
        /// 场景类型
        /// </summary>
        public SceneType SceneType { get; set; }

        /// <summary>
        /// 是否逻辑删除
        /// </summary>
        public bool IsDel { get; set; }

        /// <summary>
        /// 绑定时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        ///修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        ///修改人
        /// </summary>
        public string Updator { get; set; }
    }
}
