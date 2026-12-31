using Mc.Mall.Enum;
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
    /// 基础数据字典
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class BasicDict : IAutoIncr<long>
    {
        /// <summary>
        /// ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        public long? MallID { get; set; }

        /// <summary>
        /// 编号
        /// </summary>
        public string Code;

        /// <summary>
        /// 名称
        /// </summary>
        public string Name;

        /// <summary>
        ///图标
        /// </summary>
        public string Icon;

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
        /// 状态 (1|正常，-1|删除)
        /// </summary>
        public Status Status;

        /// <summary>
        /// 描述
        /// </summary>
        public string Desc;


        /// <summary>
        ///记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime;

        /// <summary>
        ///记录创建人ID
        /// </summary>
        public long CreatorID;

        /// <summary>
        ///创建人
        /// </summary>
        public string Creator;

        /// <summary>
        ///最后一次修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime;

        /// <summary>
        ///修改人ID
        /// </summary>
        public long UpdatorID;

        /// <summary>
        ///修改人
        /// </summary>
        public string Updator;


        /// <summary>
        /// 构造
        /// </summary>
        public BasicDict()
        {
            Status = Status.Normal;
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
        }

    }
}
