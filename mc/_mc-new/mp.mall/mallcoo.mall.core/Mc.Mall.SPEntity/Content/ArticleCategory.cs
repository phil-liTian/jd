using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Entity.Content
{
    /// <summary>
    /// 内容管理分类
    /// </summary>
    [BsonIgnoreExtraElements]
    public class ArticleCategory : IAutoIncr<long>
    {
        /// <summary>
        /// 主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        /// 分类
        /// </summary>
        public string Title { get; set; }
        /// <summary>
        /// 分类的副标题
        /// </summary>
        public string SubTitle { get; set; }
        /// <summary>
        /// 分类图片
        /// </summary>
        public string Photo { get; set; }
        /// <summary>
        /// 是否隐藏
        /// </summary>
        public bool IsHide { get; set; }
        /// <summary>
        /// 是否显示标题
        /// </summary>
        public bool ISDisplayTitle { get; set; }
        /// <summary>
        /// 父级ID
        /// </summary>
        public long ParentID { get; set; }
        /// <summary>
        /// 排序
        /// </summary>
        public int SortNum { get; set; }

        public string PhotoSmall { get; set; }

        public int CategoryModel { get; set; }

        public int ContentModel { get; set; }

        public bool IsRoot { get; set; }

        /// <summary>
        /// 商场Id
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }
        /// <summary>
        /// 状态
        /// </summary>
        public int Status { get; set; }

        /// <summary>
        /// 发布人
        /// </summary>
        public string Creator;

        /// <summary>
        /// 发布人ID
        /// </summary>
        public long? CreatorID;

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime Createtime;

        /// <summary>
        /// 修改者
        /// </summary>
        public string UpdateUser;

        /// <summary>
        /// 修改者ID
        /// </summary>
        public long? UpdateUserID;

        /// <summary>
        /// 修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime;

    }
}
