using Jd.Api;
using ShoppingMall.ThirdParty.Service.Impl.JDVOP.DTO.RawDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.JDVOP.DTO
{
    /// <summary>
    /// 批量获取库存接口
    /// </summary>
    public class VopGoodsGetNewStockByIdRequest : JdRequestBase<VopGoodsGetNewStockByIdResponse>
    {
        public GetStockByIdGoodsReq getStockByIdGoodsReq { get; set; }

        public override string ApiName
        {
            get { return "jingdong.vop.goods.getNewStockById"; }
        }
        protected override void PrepareParam(IDictionary<String, Object> parameters)
        {
            parameters.Add("getStockByIdGoodsReq", this.getStockByIdGoodsReq);
        }
    }
}
