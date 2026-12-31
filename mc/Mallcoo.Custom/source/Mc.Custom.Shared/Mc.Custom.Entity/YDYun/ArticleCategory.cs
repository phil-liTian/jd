using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.YDYun
{

    /// <summary>
    /// 文章-分类
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class ArticleCategory : IAutoIncr<long>
    {
        /// <summary>
        /// 自增ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        /// 标题
        /// </summary>
        public string Title { get; set; }
        /// <summary>
        /// 副标题
        /// </summary>
        public string SubTitle { get; set; }
        /// <summary>
        /// 图片
        /// </summary>
        public string Photo { get; set; }
        /// <summary>
        /// 在文章分类中隐藏
        /// </summary>
        public bool IsHide { get; set; }
        /// <summary>
        /// 在图片上加载分类标题及副标题  (只对模式1有用)
        /// </summary>
        public bool ISDisplayTitle { get; set; }
        /// <summary>
        /// 父级ID
        /// </summary>
        public long ParentID { get; set; }
        /// <summary>
        /// 排序编号
        /// </summary>
        public int SortNum { get; set; }
        /// <summary>
        /// 小图图片
        /// </summary>
        public string PhotoSmall { get; set; }
        /// <summary>
        /// 分类展示方式
        /// </summary>
        //public CategoryModelType CategoryModel { get; set; }
        /// <summary>
        /// 内容展示方式
        /// </summary>
        //public ContentModelType ContentModel { get; set; }
        /// <summary>
        /// 是否是根目录
        /// </summary>
        public bool IsRoot { get; set; } = false;


        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 商场
        /// </summary>
        public string MallName { get; set; }
        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; }
        /// <summary>
        /// 创建人ID
        /// </summary>
        public long CreatorID { get; set; }
        /// <summary>
        /// 创建人
        /// </summary>
        public string Creator { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }
        /// <summary>
        /// 修改人ID
        /// </summary>
        public long UpdatorID { get; set; }
        /// <summary>
        /// 创建人
        /// </summary>
        public string Updator { get; set; }
        /// <summary>
        /// 修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }


        /// <summary>
        /// 构造
        /// </summary>
        public ArticleCategory()
        {
            //IsHide = false;
            //ISDisplayTitle = true;
            Status = Status.Normal;
            //CategoryModel = CategoryModelType.BigPhotoTitleOn;
            //ContentModel = ContentModelType.BigPhotoTitleOn;
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
        }
    }

}
