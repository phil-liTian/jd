using Mc.Mall.Enum;
using Newtonsoft.Json;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Gift.ClientApp.Service.ContractModel
{
    public class GiftCategoryModel
    {
        /// <summary>
        /// 自增ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 分类名称
        /// </summary>
        [JsonProperty("n")]
        public string Name { get; set; }

        /// <summary>
        /// 分类图片
        /// </summary>
        [JsonProperty("p")]
        public string Photo { get; set; }

        /// <summary>
        /// 分类排序
        /// </summary>
        [JsonProperty("s")]
        public int Sort { get; set; }
    }

    public class GiftCategoryRequest : RequestModel
    {
        [JsonProperty("mid")]
        public long MallID { get; set; }
        [JsonProperty("pi")]
        public int PageIndex { get; set; } = 1;
        [JsonProperty("ps")]
        public int PageSize { get; set; } = 50;
    }

    [DataContract]
    public class GiftCategoryResponse : ResponseModel<List<GiftCategoryModel>>
    {
        [DataMember(Name = "c")]
        public long Count { get; set; }

        /// <summary>
        /// 是否显示图片
        /// </summary>
        [DataMember(Name = "isp")]
        public bool IsShowPic { get; set; }

        [DataMember(Name = "cn")]
        public string CoinName { get; set; }
    }

    public class GiftCategoryDetailRequest : RequestModel
    {
        public long ID { get; set; }
    }

    public class ModifyGiftCategoryRequest : RequestModel
    {
        /// <summary>
        /// 分类ID
        /// </summary>
        public long? ID { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long? MallID { get; set; }

        /// <summary>
        /// 分类名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 分类图片
        /// </summary>
        public string Photo { get; set; }

        /// <summary>
        /// 分类排序
        /// </summary>
        public int Sort { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; }

        /// <summary>
        /// 分类描述
        /// </summary>
        public string Desc { get; set; }
    }

    
}
