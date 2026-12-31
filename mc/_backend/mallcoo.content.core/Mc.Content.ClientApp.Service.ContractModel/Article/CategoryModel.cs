using Mc.Content.Enum;
using Newtonsoft.Json;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Content.ClientApp.Service.ContractModel
{
    public class CategoryContractModel
    {
        /// <summary>
        /// 标题
        /// </summary>
        [JsonProperty("t")]
        public string Title { get; set; }
        /// <summary>
        /// 副标题
        /// </summary>
        [JsonProperty("st")]
        public string SubTitle { get; set; }
        /// <summary>
        /// 图片
        /// </summary>
        [JsonProperty("p")]
        public string Photo { get; set; }
        /// <summary>
        /// 小图片
        /// </summary>
        [JsonProperty("ps")]
        public string PhotoSmall { get; set; }
        /// <summary>
        /// 在图片上加载分类标题及副标题
        /// </summary>
        [JsonProperty("isdt")]
        public bool ISDisplayTitle { get; set; }

        /// <summary>
        /// 自增ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 父级ID
        /// </summary>
        [JsonProperty("pid")]
        public long ParentID { get; set; }

        /// <summary>
        /// 是否有子分类
        /// </summary>
        [JsonProperty("scc")]
        public long SubCategoryCount { get; set; }

        /// <summary>
        /// 是否有文章
        /// </summary>
        [JsonProperty("ac")]
        public long ArticleCount { get; set; }

        /// <summary>
        /// 分类展示方式
        /// </summary>
        [JsonProperty("cam")]
        public CategoryModelType CategoryModel { get; set; }
        /// <summary>
        /// 内容展示方式
        /// </summary>
        [JsonProperty("com")]
        public ContentModelType ContentModel{ get; set; }
    }

    public class CategoryListRequest : RequestModel
    {
        public long MallID { get; set; }

        public long? PID { get; set; }

        public int PI { get; set; } = 0;

        public int PS { get; set; } = 5;
    }


    public class CategoryListRes
    {
        [JsonProperty("l")]
        public List<CategoryContractModel> List;
        [JsonProperty("n")]
        public string PName;
        [JsonProperty("cam")]
        public int CategoryModel;
        /// <summary>
        /// 在图片上加载分类标题及副标题
        /// </summary>
        [JsonProperty("isdt")]
        public bool ISDisplayTitle { get; set; }
    }

    public class CategoryListResponse : ResponseModel<CategoryListRes>
    {
    }

    public class CategoryDetailRequest : RequestModel
    {
        public long MallID { get; set; }

        public long ID { get; set; }
    }

    public class CategoryDetailResponse : ResponseModel<CategoryContractModel>
    {

    }
}
