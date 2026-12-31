using Jd.Api;
using ShoppingMall.ThirdParty.Service.Impl.JDVOP.DTO.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.JDVOP.DTO.RawDTO
{
    public class VopGoodsGetSkuDetailInfoRequest : JdRequestBase<VopGoodsGetSkuDetailInfoResponse>
    {
        public string skuId { get; set; }

        public string queryExtSet { get; set; }

        public override string ApiName => "jingdong.vop.goods.getSkuDetailInfo";

        protected override void PrepareParam(IDictionary<string, object> parameters)
        {
            parameters.Add("skuId", skuId);
            parameters.Add("queryExtSet", queryExtSet);
        }
    }
}
