using System.Runtime.Serialization;
using Newtonsoft.Json;

namespace Mc.ClientUser.API.HostCore.Models.Alipay
{
    [DataContract]
    public sealed class AlipayActivateFromQueryBizContent
    {
        
        public static AlipayActivateFromQueryBizContent Of(string templateID, string requestID) => new AlipayActivateFromQueryBizContent()
        {
            RequestID = requestID,
            TemplateID = templateID
        };

        /// <summary>
        /// 开放表单信息查询业务类型，可选类型如下：
        /// MEMBER_CARD -- 会员卡开卡 MEMBER_CARD
        /// </summary>
        [DataMember(Name = "biz_type")]
        public string BizType { get; set; } = "MEMBER_CARD";
        /// <summary>
        /// 会员卡模板id。使用会员卡模板创建接口(alipay.marketing.card.template.create)
        /// </summary>
        [DataMember(Name = "template_id")]
        public string TemplateID { get; set; }
        /// <summary>
        /// 查询用户表单提交信息的请求id，在用户授权表单确认提交后跳转商户页面url时返回此参数。
        /// </summary>
        [DataMember(Name = "request_id")]
        public string RequestID { get; set; }


        public string ToJson() => this == null ? string.Empty : JsonConvert.SerializeObject(this);
    }
}