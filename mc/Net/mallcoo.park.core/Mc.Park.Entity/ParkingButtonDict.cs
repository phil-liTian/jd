using Mc.Park.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Entity
{
    [Serializable]
    [BsonIgnoreExtraElements]
    public class ParkingButtonDict : IAutoIncr<long>
    {
        /// <summary>
        /// ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 编号
        /// </summary>
        public string Code;

        /// <summary>
        /// 名称
        /// </summary>
        public string Name;

        /// <summary>
        /// 父节点ID
        /// </summary>
        public long ParentID;

        /// <summary>
        /// 关联ID
        /// </summary>
        public long RefID;

        /// <summary>
        /// 排序编号
        /// </summary>
        public long SortNum;

        /// <summary>
        /// 状态
        /// </summary>
        public Status Status;

        /// <summary>
        /// 描述
        /// </summary>
        public string Desc;

        /// <summary>
        /// 默认Icon
        /// </summary>
        public string DefaultIcon;

        /// <summary>
        /// 默认链接
        /// </summary>
        public string DefaultLink;

        /// <summary>
        ///记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime;

        /// <summary>
        /// 构造
        /// </summary>
        public ParkingButtonDict()
        {
            Status = Status.Normal;
            CreateTime = DateTime.Now;
        }
    }
}
