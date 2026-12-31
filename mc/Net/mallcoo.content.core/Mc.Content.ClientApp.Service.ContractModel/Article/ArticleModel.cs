using Mc.Content.Enum.Article;
using Newtonsoft.Json;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Content.ClientApp.Service.ContractModel
{
    public class ArticleModel
    {
        /// <summary>
        /// 自增ID
        /// </summary>
        public long ID { get; set; }
        /// <summary>
        /// 标题   
        /// </summary>
        [JsonProperty("t")]
        public string Title { get; set; }
        /// <summary>
        /// 作者
        /// </summary>
        [JsonProperty("a")]
        public string Author { get; set; }
        /// <summary>
        /// 内容概要
        /// </summary>
        [JsonProperty("s")]
        public string Summary { get; set; }
        /// <summary>
        /// 列表页图片
        /// </summary>
        [JsonProperty("p")]
        public string Photo { get; set; }
        /// <summary>
        /// 中图图片（于内容展示模式4）
        /// </summary>
        [JsonProperty("pm")]
        public string PhotoMiddle { get; set; }
        /// <summary>
        /// 小图图片（于内容展示模式3）
        /// </summary>
        [JsonProperty("ps")]
        public string PhotoSmall { get; set; }
        /// <summary>
        /// 正文
        /// </summary>
        [JsonProperty("c")]
        public string Content { get; set; }
        /// <summary>
        /// 显示评论模块
        /// </summary>
        [JsonProperty("ec")]
        public bool EnableComment { get; set; }
        /// <summary>
        /// 在文章列表中显示
        /// </summary>
        [JsonProperty("isdol")]
        public bool IsDisplayOnList { get; set; }
        /// <summary>
        /// 是否显示底部栏
        /// </summary>
        [JsonProperty("isndb")]
        public bool IsNotDisplayBottom { get; set; }
        /// <summary>
        /// 是否显示发表时间
        /// </summary>
        [JsonProperty("isndpt")]
        public bool IsNotDisplayPublishTime { get; set; }
        /// <summary>
        ///  在小程序环境中禁止分享
        /// </summary>
        [JsonProperty("isns")]
        public bool IsNotShare { get; set; }
        /// <summary>
        /// 一级分类ID
        /// </summary>
        [JsonProperty("cid")]
        public long CategoryID { get; set; }
        /// <summary>
        /// 二级分类ID
        /// </summary>
        [JsonProperty("scid")]
        public long? SubCategoryID { get; set; }
        /// <summary>
        /// 阅读数
        /// </summary>
        [JsonProperty("rc")]
        public int ReadCount { get; set; }
        /// <summary>
        /// 评论数
        /// </summary>
        [JsonProperty("cc")]
        public int CommentCount { get; set; }
        /// <summary>
        /// 点赞数
        /// </summary>
        [JsonProperty("lc")]
        public int LikeCount { get; set; }

        /// <summary>
        /// 发表时间
        /// </summary>
        [JsonProperty("pt")]
        public DateTime? PublishTime { get; set; }
        /// <summary>
        /// 分享图片
        /// </summary>
        [JsonProperty("sp")]
        public string SharePicture { get; set; }
        /// <summary>
        /// 分享标题
        /// </summary>
        [JsonProperty("st")]
        public string ShareTitle { get; set; }
        /// <summary>
        /// 分享内容
        /// </summary>
        [JsonProperty("sc")]
        public string ShareContent { get; set; }

        /// <summary>
        /// 页面模式
        /// </summary>
        [JsonProperty("vt")]
        public ViewType ViewType { get; set; }

        /// <summary>
        /// 是否使用外部页面
        /// </summary>
        [JsonProperty("iol")]
        public bool IsOuterLink { get; set; }

        /// <summary>
        /// 外部页面地址
        /// </summary>
        [JsonProperty("olu")]
        public string OuterLinkUrl { get; set; }
        /// <summary>
        /// 是否全屏展示
        /// </summary>
        [JsonProperty("isfullscreen")]
        public bool IsFullScreen { get; set; }
    }

    public class ArticleListRequest : RequestModel
    {
        public long MallID { get; set; }
        public long CID { get; set; }
        public long? SCID { get; set; } = null;

        public int PI { get; set; } = 0;

        public int PS { get; set; } = 5;
        /// <summary>
        /// 是否显示该分类下所有文章，包括二级分类下的文章，即使该分类已经隐藏
        /// </summary>
        public int showArt { get; set; }
        /// <summary>
        /// 用户模糊查询
        /// </summary>
        public string Name { get; set; }
    }


    public class ArticleListModel
    {
        [JsonProperty("l")]
        public List<ArticleModel> List { get; set; }
        [JsonProperty("c")]
        public CategoryContractModel Category { get; set; }
    }

    public class ArticleListResponse : ResponseModel<ArticleListModel>
    {

    }

    public class ArticleDetailRequest : RequestModel
    {
        public long MallID { get; set; }
        public long ID { get; set; }
        /// <summary>
        /// 是否增加阅读数
        /// </summary>
        public int IR { get; set; }
        public int ispreview { get; set; }
    }

    public class ArticleDetailResponse : ResponseModel<ArticleModel>
    {

    }

    /// <summary>
    /// 赞
    /// </summary>
    public class ArticleLikeRequest : RequestModel
    {
        public long MallID { get; set; }
        public long ID { get; set; }
    }
}
