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
    /// 项目APP信息配置
    /// </summary>
    [BsonIgnoreExtraElements]
    public class ProjectApp : IAutoIncr<long>
    {
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// ProjectConfig(集团商场)ID
        /// </summary>
        public long ProjectConfigID { get; set; }

        public List<long> MallIDs { get; set; }

        /// <summary>
        /// App 下载标题
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// App下载描述
        /// </summary>
        public string Desc { get; set; }

        /// <summary>
        /// App下载图标
        /// </summary>
        public string Icon { get; set; }

        public Status Status { get; set; }

        /// <summary>
        ///记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        ///记录创建人ID
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        ///创建人
        /// </summary>
        public string Creator { get; set; }

        /// <summary>
        ///最后一次修改时间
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

        /// <summary>
        /// 构造
        /// </summary>
        public ProjectApp()
        {
            CreateTime = UpdateTime = DateTime.Now;
            Status = Status.Normal;
        }
    }
}
