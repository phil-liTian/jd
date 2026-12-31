using Jd.Api;
using ShoppingMall.ThirdParty.Service.Impl.JDVOP.DTO.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.JDVOP.DTO.RawDTO
{
    public class VopGoodsCheckSkuSaleListRequest : JdRequestBase<VopGoodsCheckSkuSaleListResponse>
    {
        public string skuId { get; set; }

        public override string ApiName => "jingdong.vop.goods.checkSkuSaleList";

        protected override void PrepareParam(IDictionary<string, object> parameters)
        {
            parameters.Add("skuId", skuId);
        }
    }
}
