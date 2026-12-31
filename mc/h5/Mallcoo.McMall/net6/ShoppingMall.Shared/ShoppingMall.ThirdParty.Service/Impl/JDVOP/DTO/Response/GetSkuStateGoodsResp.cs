using Jd.Api;
using Newtonsoft.Json;

namespace ShoppingMall.ThirdParty.Service.Impl.JDVOP.DTO.Response
{
    [Serializable]
    public class GetSkuStateGoodsResp : JdObject
    {
        [JsonProperty("skuId")]
        public long skuId { get; set; }

        [JsonProperty("skuState")]
        public int skuState { get; set; }
    }
}
