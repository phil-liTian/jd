using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.XKCUN.Request
{
    /// <summary>
    /// 获取商品详情
    /// </summary>
    public class GetProductDetailRequest:BaseRequest
    {
        public string goods_id { get; set; }
    }
}
