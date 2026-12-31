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
        /// 标题-id
        /// </summary>
        [JsonProperty("id")]
        public long ID { get; set; }

        /// <summary>
        /// 标题-t
        /// </summary>
        [JsonProperty("t")]
        public string Title { get; set; }

        /// <summary>
        /// 展示位置ID-pid
        /// </summary>
        [JsonProperty("pid")]
        public long RefPageID { get; set; }

        /// <summary>
        /// 页面名称-pn
        /// </summary>
        [JsonProperty("pn")]
        public string PageName { get; set; }

        /// <summary>
        /// 页面地址-purl
        /// </summary>
        [JsonProperty("purl")]
        public string Url { get; set; }

        /// <summary>
        /// 适用人群-ug
        /// </summary>
        [JsonProperty("ug")]
        public UserGroupType UserGroup { get; set; }

        /// <summary>
        /// 触发条件-tt
        /// </summary>
        [JsonProperty("tt")]
        public TriggerType Trigger { get; set; }

        /// <summary>
        /// 展示开始时间-st
        /// </summary>
        [JsonProperty("st")]
        public DateTime StartTime { get; set; }

        /// <summary>
        /// 展示结束时间-et
        /// </summary>
        [JsonProperty("et")]
        public DateTime EndTime { get; set; }

        /// <summary>
        /// 遮罩图片-p
        /// </summary>
        [JsonProperty("p")]
        public string Photo { get; set; }

        /// <summary>
        /// 遮罩图片List-spl
        /// </summary>
        [JsonProperty("spl")]
        public List<ScrollPicture> ScrollPictureList { get; set; }

        /// <summary>
        /// 跳转链接ID-sfid
        /// </summary>
        [JsonProperty("sfid")]
        public long SysfunctionResID { get; set; }

        /// <summary>
        /// 跳转链接描述-des
        /// </summary>
        [JsonProperty("des")]
        public string ResDesc { get; set; }

        /// <summary>
        /// 跳转链接-rurl
        /// </summary>
        [JsonProperty("rurl")]
        public string ResUrl { get; set; }
        /// <summary>
        /// 选择类型【0、无；1、系统；2、自定义连接；3、小程序配置】
        /// </summary>
        public int CmsType { get; set; }
        /// <summary>
        /// 小程序
        /// </summary>
        public MiniProgram MiniProgramItem { get; set; }

    }

    /// <summary>
    /// 轮播图片
    /// </summary>
    public class ScrollPicture
    {

        /// <summary>
        /// 图片-p
        /// </summary>
        [JsonProperty("p")]
        public string Picture { get; set; }

        /// <summary>
        /// 标题-t
        /// </summary>
        [JsonProperty("t")]
        public string Title { get; set; }

        /// <summary>
        /// 跳转链接ID-sfid
        /// </summary>
        [JsonProperty("sfid")]
        public long SysfunctionResID { get; set; }

        /// <summary>
        /// 跳转链接-rurl
        /// </summary>
        [JsonProperty("rurl")]
        public string ResUrl { get; set; }

        /// <summary>
        /// 描述-desc
        /// </summary>
        [JsonProperty("des")]
        public string ResDesc { get; set; }

        /// <summary>
        /// 排序-sort
        /// </summary>
        [JsonProperty("sort")]
        public int Sort { get; set; }
        /// <summary>
        /// 选择类型【0、无；1、系统；2、自定义连接；3、小程序配置】
        /// </summary>
        public int CmsType { get; set; }
        /// <summary>
        /// 小程序
        /// </summary>
        public MiniProgram MiniProgramItem { get; set; }
    }
    /// <summary>
    /// 
    /// </summary>
    public class MiniProgram
    {
        /// <summary>
        /// 小程序AppID
        /// </summary>
        public string AppID { get; set; }
        /// <summary>
        /// 小程序Path
        /// </summary>
        public string Path { get; set; }
        /// <summary>
        /// 小程序ExtraData
        /// </summary>
        public string ExtraData { get; set; }
    }

    public class AdsMaskRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long Mid { get; set; }

        /// <summary>
        /// 页面ID
        /// </summary>
        public long Pid { get; set; }

        public string Token { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long? UID { get; set; }
    }

    public class AdsMaskResponse : ResponseModel<AdsMaskModel>
    {

    }
}
