using System.Runtime.Serialization;

namespace Mc.MallService.ContractModel.Pojo
{
    /// <summary>
    /// 微信分享
    /// </summary>
    [DataContract]
    public class WeixinRelay
    {
        /// <summary>
        /// 分享图片
        /// </summary>
        [DataMember(Name = "photo")]
        public string Photo { get; set; }

        /// <summary>
        ///  转发标题
        /// </summary>
        [DataMember(Name = "title")]
        public string title { get; set; }

        /// <summary>
        ///  转发内容
        /// </summary>
        [DataMember(Name = "content")]
        public string Content { get; set; }
    }
}
