using Mc.Content.Enum;
using Newtonsoft.Json;
using Raven.Rpc.IContractModel;
using System.Collections.Generic;

namespace Mc.Content.ClientApp.Service.ContractModel
{
    /// <summary>
    /// 按二级分类分组查询文章列表 入参
    /// </summary>
    public class ArticleGroupBySubCategoryRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 二级分类ID集合
        /// </summary>
        public List<long> SubCategoryIDs { get; set; }

        /// <summary>
        /// 是否列表展示（默认 true）
        /// </summary>
        public bool IsDisplayOnList { get; set; } = true;

    /// <summary>
        /// 每个分组最多返回的文章数（默认 10）
        /// </summary>
        public int PageSize { get; set; } = 10;
    }

    /// <summary>
    /// 单篇文章简要信息
    /// </summary>
    public class ArticleGroupItem
    {
        /// <summary>文章ID</summary>
        [JsonProperty("id")]
        public long ID { get; set; }

        /// <summary>文章标题</summary>
        [JsonProperty("t")]
        public string Title { get; set; }

        /// <summary>内容概要</summary>
        [JsonProperty("s")]
        public string Summary { get; set; }

        /// <summary>文章详情图片（大图）</summary>
        [JsonProperty("p")]
        public string Photo { get; set; }

        /// <summary>列表小图</summary>
        [JsonProperty("ps")]
        public string PhotoSmall { get; set; }

        /// <summary>列表中图</summary>
        [JsonProperty("pm")]
        public string PhotoMiddle { get; set; }
    }

    /// <summary>
    /// 二级分类分组数据
    /// </summary>
    public class ArticleGroupBySubCategoryItem
    {
        /// <summary>二级分类ID</summary>
        [JsonProperty("scid")]
        public long SubCategoryID { get; set; }

        /// <summary>二级分类名称</summary>
        [JsonProperty("scn")]
        public string SubCategoryName { get; set; }

        /// <summary>分类列表大图</summary>
        [JsonProperty("p")]
        public string Photo { get; set; }

        /// <summary>分类列表小图</summary>
        [JsonProperty("ps")]
        public string PhotoSmall { get; set; }

        /// <summary>是否在文章分类列表中隐藏</summary>
        [JsonProperty("ih")]
        public bool IsHide { get; set; }

        /// <summary>内容展示方式</summary>
        [JsonProperty("com")]
        public ContentModelType ContentModel { get; set; }

        /// <summary>该分类下的文章集合</summary>
        [JsonProperty("al")]
        public List<ArticleGroupItem> Articles { get; set; }
    }

    /// <summary>
    /// 按二级分类分组查询文章列表 响应
    /// </summary>
    public class ArticleGroupBySubCategoryResponse : ResponseModel<List<ArticleGroupBySubCategoryItem>>
    {
    }
}