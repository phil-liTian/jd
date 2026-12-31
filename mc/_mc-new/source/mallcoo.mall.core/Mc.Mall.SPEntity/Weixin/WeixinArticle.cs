using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Mc.Mall.Entity
{
    /// <summary>
    /// 微信文本
    /// </summary>
    [BsonIgnoreExtraElements]
    public class WeixinArticle
    {
        /// <summary>
        /// 关联表的id
        /// </summary>
        public long? RefID;

        /// <summary>
        /// 目标也类型
        /// </summary>
        public TargetPageType TargetPageType;

        /// <summary>
        /// 活动类型
        /// </summary>
        public ActivityType Type;
        /// <summary>
        /// 活动优惠一级分类ID
        /// </summary>
        public long? CategoryID { get; set; }
        /// <summary>
        /// 活动优惠二级分类ID
        /// </summary>
        public long? SubCategoryID { get; set; }

        /// <summary>
        /// 缩略图
        /// </summary>
        public string Thumb;

        /// <summary>
        ///商家ID
        /// </summary>
        public long MallID;

        /// <summary>
        /// 内容
        /// </summary>
        public string Content;

        /// <summary>
        /// 微信素材id
        /// </summary>
        public string MpArticleID;

        /// <summary>
        /// 微信地址
        /// </summary>
        public string MpArticleUrl;

        /// <summary>
        /// 摘要（微信素材管理）
        /// </summary>
        public string Abstract;

        #region 微信api保留字段
        /// <summary>
        /// 标题
        /// </summary>
        public string Title;
        /// <summary>
        /// 摘要
        /// </summary>
        public string Description;
        /// <summary>
        /// 图片地址
        /// </summary>
        public string PicUrl;
        /// <summary>
        /// 跳转到url
        /// </summary>
        public string Url;
        #endregion

        #region Mallcoo保留字段
        /// <summary>
        /// 创建时间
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

        
        #endregion

        /// <summary>
        /// 构造函数
        /// </summary>
        public WeixinArticle()
        {
            CreateTime = DateTime.Now;
        }
    }
}
