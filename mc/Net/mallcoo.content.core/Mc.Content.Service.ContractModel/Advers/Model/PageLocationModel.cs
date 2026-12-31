using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Content.Service.ContractModel.Advers.Model
{
    /// <summary>
    /// 位置信息查询
    /// </summary>
    public class PageLocationModel
    {
        /// <summary>
        /// 
        /// </summary>
        [JsonProperty("id")]
        public long ID { get; set; }

        /// <summary>
        /// 页面名称
        /// </summary>
        [JsonProperty("pn")]
        public string PageName { get; set; }

        /// <summary>
        /// 跳转地址
        /// </summary>
        [JsonProperty("url")]
        public string Url { get; set; }

    }
    /// <summary>
    /// 返回数据
    /// </summary>
    public class PageLocationListRes
    {
        /// <summary>
        /// 是否开启
        /// </summary>
        public bool Enable;
        /// <summary>
        /// 位置集合
        /// </summary>
        public List<PageLocationModel> List;
    }
    /// <summary>
    /// 返回集合
    /// </summary>
    public class PageLocationListResponse : ResponseModel<PageLocationListRes>
    {
    }
}
