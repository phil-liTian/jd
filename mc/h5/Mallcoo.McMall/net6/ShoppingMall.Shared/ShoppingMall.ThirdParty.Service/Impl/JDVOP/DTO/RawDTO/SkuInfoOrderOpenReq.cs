using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.JDVOP.DTO.RawDTO
{
    public class SkuInfoOrderOpenReq
    {
        public int skuNum { get; set; }

        public string skuId { get; set; }

        /// <summary>
        /// 下单接口才需要传入
        /// 商品单价【注】该字段不传值将查询京东最新的售卖价下单； 传值时会校验传入价格和当前价格是否相等：如果价格不相等，下单失败。建议必传。
        /// </summary>
        public decimal? skuUnitPrice { get; set; }
    }
}
