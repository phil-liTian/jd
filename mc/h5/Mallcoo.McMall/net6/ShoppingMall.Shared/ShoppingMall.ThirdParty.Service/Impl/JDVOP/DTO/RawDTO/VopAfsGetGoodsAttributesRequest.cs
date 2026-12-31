using Jd.Api;
using ShoppingMall.ThirdParty.Service.Impl.JDVOP.DTO.Response;

namespace ShoppingMall.ThirdParty.Service.Impl.JDVOP.DTO.RawDTO
{
    public class VopAfsGetGoodsAttributesRequest : JdRequestBase<VopAfsGetGoodsAttributesResponse>
    {
        public string thirdApplyId { get; set; }

        public string wareId { get; set; }

        public long? orderId { get; set; }

        public override string ApiName => "jingdong.vop.afs.getGoodsAttributes";

        protected override void PrepareParam(IDictionary<string, object> parameters)
        {
            parameters.Add("thirdApplyId", thirdApplyId);
            parameters.Add("wareId", wareId);
            parameters.Add("orderId", orderId);
        }
    }
}
