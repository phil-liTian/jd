using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.JDVOP.DTO.RawDTO
{
    public class FreightQueryOpenReq
    {
        public int paymentType { get; set; }

        public List<SkuInfoOrderOpenReq> skuInfoList { get; set; }

        public AreaBaseInfoGoodsReq areaInfo { get; set; }
    }
}
