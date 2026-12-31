using MongoDB.Bson.Serialization.Attributes;
using Mc.Mall.Enum;
using System;
using Repository.IEntity;
using System.Collections.Generic;

namespace Mc.Custom.Entity.Article
{


    /// <summary>
    /// 自定义会员权益——静安大悦城
    /// add by fmf@2018-07-05
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class CustomMemberRights : IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 标题
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// 列表显示标题
        /// </summary>
        public string LSubTitle { get; set; }
        /// <summary>
        /// 列表显示图片
        /// </summary>
        public string LTitleImage { get; set; }

        /// <summary>
        /// 副标题
        /// </summary>
        public string SubTitle { get; set; }

        /// <summary>
        /// 头图
        /// </summary>
        public string TitleImage { get; set; }

        /// <summary>
        /// 内容标题
        /// </summary>
        public string ContentTitle { get; set; }

        /// <summary>
        /// 内容图标
        /// </summary>
        public string ContentImage { get; set; }


        /// <summary>
        /// 权重
        /// </summary>
        public int Rank { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; } = Status.Normal;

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
        /// 二级分类ID列表
        /// </summary>
        public List<int> SubCategoryIDs { get; set; } = new List<int>();
        /// <summary>
        /// 二级分类
        /// </summary>
        public string SubCategoryName { get; set; }
        ///// <summary>
        ///// 作者
        ///// </summary>
        //public string Author { get; set; }
        ///// <summary>
        ///// 内容概要
        ///// </summary>
        //public string Summary { get; set; }
        ///// <summary>
        ///// 列表页图片
        ///// </summary>
        //public string Photo { get; set; }
        ///// <summary>
        ///// 中图图片（于内容展示模式4）
        ///// </summary>
        //public string PhotoMiddle { get; set; }
        ///// <summary>
        ///// 小图图片（于内容展示模式3）
        ///// </summary>
        //public string PhotoSmall { get; set; }
        /// <summary>
        /// 是否使用外部页面
        /// </summary>
        public bool IsOuterLink { get; set; }
        /// <summary>
        /// 外部页面地址
        /// </summary>
        public string OuterLinkUrl { get; set; }
        /// <summary>
        /// 页面模式
        /// </summary>
        public int ViewType { get; set; } = 2;
        /// <summary>
        /// 在文章列表中显示
        /// </summary>
        public bool IsDisplayOnList { get; set; } = true;


        /// <summary>
        /// 富文本内容
        /// </summary>
        public string Content { get; set; }

        /// <summary>
        /// 是否有扩展按钮
        /// </summary>
        public bool HaveExtButton { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string ExtButtonTitle { get; set; }

        /// <summary>
        /// 扩展
        /// </summary>
        public string ExtButtonUrl { get; set; }

        /// <summary>
        /// 是否删除
        /// </summary>
        public bool IsDel { get; set; } = false;

        /// <summary>
        ///记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 创建人ID
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        /// 创建人
        /// </summary>
        public string Creator { get; set; }

        /// <summary>
        /// 最后一次修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        /// 修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        /// 修改人
        /// </summary>
        public string Updator { get; set; }

    }


}
