using Jd.Api;
using Jd.Api.Domain;
using Newtonsoft.Json;

namespace ShoppingMall.ThirdParty.Service.Impl.JDVOP.DTO.Response
{
    public class VopGoodsGetSimilarSkuListResponse : JdResponse
    {
        [JsonProperty("openRpcResult")]
        public OpenRpcResult openRpcResult { get; set; }
    }
}
