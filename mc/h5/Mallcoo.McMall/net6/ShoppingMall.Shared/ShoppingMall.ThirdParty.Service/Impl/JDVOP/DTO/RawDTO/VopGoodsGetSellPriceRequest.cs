using Jd.Api;
using ShoppingMall.ThirdParty.Service.Impl.JDVOP.DTO.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.JDVOP.DTO.RawDTO
{
    public class VopGoodsGetSellPriceRequest : JdRequestBase<VopGoodsGetSellPriceResponse>
    {
        public string skuId { get; set; }

        public override string ApiName => "jingdong.vop.goods.getSellPrice";

        protected override void PrepareParam(IDictionary<string, object> parameters)
        {
            parameters.Add("skuId", skuId);
        }
    }
}
