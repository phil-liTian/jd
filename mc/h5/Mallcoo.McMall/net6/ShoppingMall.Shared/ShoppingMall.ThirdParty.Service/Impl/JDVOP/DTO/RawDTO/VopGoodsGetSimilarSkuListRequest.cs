using Jd.Api;
using ShoppingMall.ThirdParty.Service.Impl.JDVOP.DTO.Response;

namespace ShoppingMall.ThirdParty.Service.Impl.JDVOP.DTO.RawDTO
{
    public class VopGoodsGetSimilarSkuListRequest : JdRequestBase<VopGoodsGetSimilarSkuListResponse>
    {
        public string skuId { get; set; }

        public override string ApiName => "jingdong.vop.goods.getSimilarSkuList";

        protected override void PrepareParam(IDictionary<string, object> parameters)
        {
            parameters.Add("skuId", skuId);
        }
    }
}
