using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.TiktokApplet.Model
{
    /// <summary>
    /// 抖音小程序接口返回值基础实体
    /// </summary>
    public class TiktokAppletBaseResponse<T> where T : TiktokAppletBaseModel
    {
        /// <summary>
        /// 数据
        /// </summary>
        [JsonProperty(propertyName: "data")]
        public T Data { get; set; }

        /// <summary>
        /// 请求响应
        /// </summary>
        [JsonProperty(propertyName: "message")]
        public string Message { get; set; }

        /// <summary>
        /// 获取会话密钥 专用
        /// </summary>
        [JsonProperty(propertyName: "err_no")]
        public int ErrNo { get;set; }

        /// <summary>
        /// 获取会话密钥 专用
        /// </summary>
        [JsonProperty(propertyName: "err_tips")]
        public string ErrTips{ get;set; }

        /// <summary>
        /// 开发能力构建专用
        /// </summary>
        [JsonProperty(propertyName: "publish_id")]
        public string PublishId { get; set; }

        /// <summary>
        /// 额外信息
        /// </summary>

        [JsonProperty(propertyName: "extra")]
        public ExtraModel Extra { get; set; }
    }

    /// <summary>
    /// 额外信息
    /// </summary>
    public class ExtraModel
    {

        [JsonProperty(propertyName: "error_code")]
        public string ErrorCode { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty(propertyName: "sub_error_code")]
        public string SubEerrorCode { get; set; }

        [JsonProperty(propertyName: "sub_description")]
        public string SubDescription { get; set; }

        [JsonProperty(propertyName: "logid")]
        public string LogId { get; set; }

    }

    /// <summary>
    /// 返回 data 公共参数
    /// </summary>
    public class TiktokAppletBaseModel
    {

        /// <summary>
        /// 错误码描述
        /// </summary>
        [JsonProperty(propertyName: "description")]
        public string Description { get; set; }

        /// <summary>
        /// 错误码 0 表示成功
        /// </summary>
        [JsonProperty(propertyName: "error_code")]
        public long ErrorCode { get; set; }

        public bool IsSuccess()
        {
            return ErrorCode == 0;
        }
    }
}
