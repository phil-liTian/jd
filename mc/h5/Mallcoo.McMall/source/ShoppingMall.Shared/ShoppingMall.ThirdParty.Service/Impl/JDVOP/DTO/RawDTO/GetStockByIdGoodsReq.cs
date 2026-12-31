using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.JDVOP.DTO.RawDTO
{
    public class GetStockByIdGoodsReq
    {
        public List<SkuNumBaseGoodsReq> skuNumInfoList { get; set; }

        public AreaBaseInfoGoodsReq areaInfo { get; set; }
    }
}
