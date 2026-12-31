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
    /// 模版
    /// </summary>
    [BsonIgnoreExtraElements]
    public class Template : BaseClass, IAutoIncr<long>
    {
        /// <summary>
        /// 主键ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 模版ID【模版ID唯一】【通过模版ID读取内容数据】
        /// </summary>
        public string TemplateID { get; set; }

        /// <summary>
        /// 名称【描述这个是干什么用的】
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// 原始模版内容
        /// </summary>
        public string TempContent { get; set; }

        /// <summary>
        /// 内容
        /// </summary>
        public string Content { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; }

        public Template()
        {
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            Status = Enum.Status.Normal;
        }

    }
}
