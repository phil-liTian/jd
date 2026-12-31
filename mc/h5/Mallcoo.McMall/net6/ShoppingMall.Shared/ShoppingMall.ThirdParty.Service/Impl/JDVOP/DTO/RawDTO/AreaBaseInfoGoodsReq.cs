using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.JDVOP.DTO.RawDTO
{
    public class AreaBaseInfoGoodsReq
    {
        public long provinceId { get; set; }

        public long cityId { get; set; }

        public long countyId { get; set; }

        public long townId { get; set; }
    }
}
