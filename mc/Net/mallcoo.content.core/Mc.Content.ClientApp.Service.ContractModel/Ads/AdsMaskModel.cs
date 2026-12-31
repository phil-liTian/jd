using Mc.Content.Enum;
using Newtonsoft.Json;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Content.ClientApp.Service.ContractModel
{

    public class AdsMaskModel
    {
        /// <summary>
        /// 标题
        /// </summary>
        [JsonProperty("id")]
        public long ID { get; set; }

        /// <summary>
        /// 标题
        /// </summary>
        [JsonProperty("t")]
        public string Title { get; set; }

        /// <summary>
        /// 展示位置ID
        /// </summary>
        [JsonProperty("pid")]
        public long RefPageID { get; set; }

        /// <summary>
        /// 页面名称
        /// </summary>
        [JsonProperty("pn")]
        public string PageName { get; set; }

        /// <summary>
        /// 页面地址
        /// </summary>
        [JsonProperty("purl")]
        public string Url { get; set; }

        /// <summary>
        /// 适用人群
        /// </summary>
        [JsonProperty("ug")]
        public UserGroupType UserGroup { get; set; }

        /// <summary>
        /// 触发条件
        /// </summary>
        [JsonProperty("tt")]
        public TriggerType Trigger { get; set; }

        /// <summary>
        /// 展示开始时间
        /// </summary>
        [JsonProperty("st")]
        public DateTime StartTime { get; set; }

        /// <summary>
        /// 展示结束时间
        /// </summary>
        [JsonProperty("et")]
        public DateTime EndTime { get; set; }

        /// <summary>
        /// 遮罩图片
        /// </summary>
        [JsonProperty("p")]
        public string Photo { get; set; }

        /// <summary>
        /// 遮罩图片List
        /// </summary>
        [JsonProperty("spl")]
        public List<ScrollPicture> ScrollPictureList { get; set; }

        /// <summary>
        /// 跳转链接ID
        /// </summary>
        [JsonProperty("sfid")]
        public long SysfunctionResID { get; set; }

        /// <summary>
        /// 跳转链接描述
        /// </summary>
        [JsonProperty("des")]
        public string ResDesc { get; set; }

        /// <summary>
        /// 跳转链接
        /// </summary>
        [JsonProperty("rurl")]
        public string ResUrl { get; set; }

    }

    /// <summary>
    /// 轮播图片
    /// </summary>
    public class ScrollPicture
    {

        /// <summary>
        /// 图片
        /// </summary>
        [JsonProperty("p")]
        public string Picture { get; set; }

        /// <summary>
        /// 标题
        /// </summary>
        [JsonProperty("t")]
        public string Title { get; set; }

        /// <summary>
        /// 跳转链接ID
        /// </summary>
        [JsonProperty("sfid")]
        public long SysfunctionResID { get; set; }

        /// <summary>
        /// 跳转链接
        /// </summary>
        [JsonProperty("rurl")]
        public string ResUrl { get; set; }

        /// <summary>
        /// 描述
        /// </summary>
        [JsonProperty("des")]
        public string ResDesc { get; set; }

        /// <summary>
        /// 排序
        /// </summary>
        [JsonProperty("sort")]
        public int Sort { get; set; }
    }


    public class AdsMaskRequest : RequestModel
    {
        public long Mid { get; set; }

        /// <summary>
        /// 页面ID
        /// </summary>
        public long Pid { get; set; }

        public string Token { get; set; }

        public long? UID { get; set; }

        public string uuid { get; set; }
    }

    public class AdsMaskResponse : ResponseModel<AdsMaskModel>
    {

    }
}
