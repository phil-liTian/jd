using Newtonsoft.Json;
using Raven.Rpc.IContractModel;

namespace Mc.ClientUser.Service.ContractModel
{
    public class AliPayOpenCardRequest : RequestModel
    {
        public long MallID { get; set; }
        public string AuthAppID { get; set; }
        public string ISVAppID { get; set; }

        [JsonProperty("template_id")]
        public string TemplateId { get; set; }

        [JsonProperty("out_serial_no")]
        public string OutSerialNo { get; set; }

        [JsonProperty("biz_card_no")]
        public string BizCardNo { get; set; }

        [JsonProperty("user_id")]
        public string UserId { get; set; }

        [JsonProperty("open_id")]
        public string OpenId { get; set; }

        [JsonProperty("union_id")]
        public string UnionId { get; set; }

        [JsonProperty("user_info")]
        public string UserInfo { get; set; }

        [JsonProperty("scene_code")]
        public string SceneCode { get; set; }

        [JsonProperty("out_string")]
        public string OutString { get; set; }

        [JsonProperty("ext_info")]
        public object ExtInfo { get; set; }
    }

    public class AliPayOpenCardResponse
    {
        [JsonProperty("card_info")]
        public AliPayOpenCardInfo CardInfo { get; set; }

        [JsonProperty("open_card_ext_info")]
        public AliPayOpenCardExtInfo OpenCardExtInfo { get; set; }
    }

    public class AliPayOpenCardInfo
    {
        [JsonProperty("biz_card_no")]
        public string BizCardNo { get; set; }

        [JsonProperty("external_card_no")]
        public string ExternalCardNo { get; set; }

        [JsonProperty("open_date")]
        public string OpenDate { get; set; }

        [JsonProperty("valid_date")]
        public string ValidDate { get; set; }

        [JsonProperty("level")]
        public string Level { get; set; }

        [JsonProperty("point")]
        public string Point { get; set; }

        [JsonProperty("template_id")]
        public string TemplateId { get; set; }
    }

    public class AliPayOpenCardExtInfo
    {
        [JsonProperty("is_new_member")]
        public bool IsNewMember { get; set; }
    }
}
