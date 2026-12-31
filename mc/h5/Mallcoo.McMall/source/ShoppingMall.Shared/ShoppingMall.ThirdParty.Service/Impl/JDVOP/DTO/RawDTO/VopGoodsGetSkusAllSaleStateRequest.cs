using Jd.Api;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.JDVOP.DTO.RawDTO
{
    public class VopGoodsGetSkusAllSaleStateRequest : JdRequestBase<VopGoodsGetSkusAllSaleStateResponse>
    {
        public GetStockByIdGoodsReq getStockByIdGoodsReq { get; set; }

        public override string ApiName
        {
            get { return "jingdong.vop.goods.getSkusAllSaleState"; }
        }
        protected override void PrepareParam(IDictionary<String, Object> parameters)
        {
            parameters.Add("getStockByIdGoodsReq", this.getStockByIdGoodsReq);
        }
    }
}
