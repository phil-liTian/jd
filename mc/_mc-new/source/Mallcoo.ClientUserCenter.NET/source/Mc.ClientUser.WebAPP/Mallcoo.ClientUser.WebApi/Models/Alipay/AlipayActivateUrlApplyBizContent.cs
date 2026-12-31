using System.Runtime.Serialization;
using System.Web;
using Newtonsoft.Json;

namespace Mc.ClientUser.API.HostCore.Models.Alipay
{
    [DataContract]
    public class AlipayActivateUrlApplyBizContent
    {

        public static AlipayActivateUrlApplyBizContent Of(string templateId, string callbackUrl, string outString) => new AlipayActivateUrlApplyBizContent()
        {
            Callback = callbackUrl,
            TemplateID = templateId,
            OutString = outString
        };
        
        /// <summary>
        /// 会员卡模板id。使用会员卡模板创建接口(alipay.marketing.card.template.create)
        /// </summary>
        [DataMember(Name = "template_id")]
        public string TemplateID { get; set; }
        /// <summary>
        /// 扩展信息，会员领卡完成后将此参数原样带回商户页面。
        /// </summary>
        [DataMember(Name = "out_string")]
        public string OutString { get; set; }
        
        /// <summary>
        /// 会员卡开卡表单提交后回调地址
        /// 1.该地址不可带参数，如需回传参数，可设置out_string入参。	https://alipay.com/card/demo.htm
        /// </summary>
        [DataMember(Name = "callback")]
        public string Callback { get; set; }
        
        /// <summary>
        /// 需要关注的生活号AppId。若需要在领卡页面展示“关注生活号”提示，需开通生活号并绑定会员卡。
        /// 生活号快速接入详见：https://doc.open.alipay.com/docs/doc.htm?treeId=193&articleId=105933&docType=1
        /// </summary>
        [DataMember(Name = "follow_app_id")]
        public string FollowAppID { get; set; }


        public string ToJson() => this == null ? string.Empty : JsonConvert.SerializeObject(this);
    }
}