using Mc.Content.Enum;
using Mc.Content.Enum.Article;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;

namespace Mc.Content.Entity
{
    /// <summary>
    /// 文章
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class Article : IAutoIncr<long>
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
        /// 作者
        /// </summary>
        public string Author { get; set; }
        /// <summary>
        /// 内容概要
        /// </summary>
        public string Summary { get; set; }
        /// <summary>
        /// 列表页图片
        /// </summary>
        public string Photo { get; set; }
        /// <summary>
        /// 正文
        /// </summary>
        public string Content { get; set; }
        /// <summary>
        /// 显示评论模块
        /// </summary>
        public bool EnableComment { get; set; }
        /// <summary>
        /// 在文章列表中显示
        /// </summary>
        public bool IsDisplayOnList { get; set; }
        /// <summary>
        /// 不显示底部栏
        /// </summary>
        public bool IsNotDisplayBottom { get; set; }
        /// <summary>
        ///  不显示发表时间
        /// </summary>
        public bool IsNotDisplayPublishTime { get; set; }

        /// <summary>
        ///  在小程序环境中禁止分享
        /// </summary>
        public bool IsNotShare { get; set; }
        /// <summary>
        /// 一级分类ID
        /// </summary>
        public long CategoryID { get; set; }
        /// <summary>
        /// 一级分类
        /// </summary>
        public string CategoryName { get; set; }
        /// <summary>
        /// 二级分类ID
        /// </summary>
        public long? SubCategoryID { get; set; }
        /// <summary>
        /// 二级分类
        /// </summary>
        public string SubCategoryName { get; set; }
        /// <summary>
        /// 排序权重
        /// </summary>
        public int Rank { get; set; }
        /// <summary>
        /// 阅读数
        /// </summary>
        public int ReadCount { get; set; }
        /// <summary>
        /// 评论数
        /// </summary>
        public int CommentCount { get; set; }
        /// <summary>
        /// 点赞数
        /// </summary>
        public int LikeCount { get; set; }


        /// <summary>
        /// 中图图片（于内容展示模式4）
        /// </summary>
        public string PhotoMiddle { get; set; }

        /// <summary>
        /// 小图图片（于内容展示模式3）
        /// </summary>
        public string PhotoSmall { get; set; }

        /// <summary>
        /// 内容展示方式
        /// </summary>
        public ContentModelType ContentModel { get; set; }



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
        public ArticleStatus Status { get; set; }
        /// <summary>
        /// 发表时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? PublishTime { get; set; }
        /// <summary>
        /// 创建人ID（上传者）
        /// </summary>
        public long CreatorID { get; set; }
        /// <summary>
        /// 创建人（上传者）
        /// </summary>
        public string Creator { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }
        /// <summary>
        ///  修改人ID 
        /// </summary>
        public long UpdatorID { get; set; }
        /// <summary>
        /// 修改人
        /// </summary>
        public string Updator { get; set; }
        /// <summary>
        /// 修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        /// 分享图片
        /// </summary>
        public string SharePicture { get; set; }
        /// <summary>
        /// 分享标题
        /// </summary>
        public string ShareTitle { get; set; }
        /// <summary>
        /// 分享内容
        /// </summary>
        public string ShareContent { get; set; }

        /// <summary>
        /// 页面模式
        /// </summary>
        public ViewType ViewType { get; set; }

        /// <summary>
        /// 是否使用外部页面
        /// </summary>
        public bool IsOuterLink { get; set; }

        /// <summary>
        /// 外部页面地址
        /// </summary>
        public string OuterLinkUrl { get; set; }
        /// <summary>
        /// 富文本是否全屏展示
        /// </summary>
        public bool IsFullScreen { get; set; } = false;
        /// <summary>
        /// 构造
        /// </summary>
        public Article()
        {
            ContentModel = ContentModelType.BigPhotoTitleOn;
        }

    }
}
