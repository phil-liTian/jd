using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.JDVOP.DTO.Response.Msg
{
    public class ProductSaleStatusChangeModel
    {
        /// <summary>
        /// 商品编号
        /// </summary>
        public string SkuID { get; set; }

        /// <summary>
        /// 上下架状态（1代表在主站（jd.com）上架，0代表下架）
        /// </summary>
        public int State { get; set; }
    }
}
