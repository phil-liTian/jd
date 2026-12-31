using Jd.Api;
using Jd.Api.Domain;
using Newtonsoft.Json;

namespace ShoppingMall.ThirdParty.Service.Impl.JDVOP.DTO.RawDTO
{
    public class VopGoodsGetSkuImageListResponse : JdResponse
    {
        [JsonProperty("openRpcResult")]
        public OpenRpcResult openRpcResult { get; set; }
    }
}
