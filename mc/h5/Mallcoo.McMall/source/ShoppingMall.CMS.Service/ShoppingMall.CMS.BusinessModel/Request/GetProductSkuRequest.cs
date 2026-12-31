using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Request
{
    /// <summary>
    /// 获取商品SKu 列表
    /// </summary>
   public  class GetProductSkuRequest
    {
        public long MallID { get; set; }

        public long ProductId { get; set; }
    }
}
