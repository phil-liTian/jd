using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.JDVOP.DTO.Response
{
    /// <summary>
    /// 商品可校验接口回参Model
    /// </summary>
    public class GetSkuCanSaleModel
    {
        public string SkuId { get; set; }

        public bool CanPurchase { get; set; }

        public string Message { get; set; }
    }
}
