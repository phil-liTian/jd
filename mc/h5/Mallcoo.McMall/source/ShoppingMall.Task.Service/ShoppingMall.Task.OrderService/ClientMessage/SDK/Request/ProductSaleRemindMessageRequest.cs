using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService.ClientMessage.SDK.Request
{
    public class ProductSaleRemindMessageRequest: RequestBase
    {
        public long productid { get; set; }

        public string productname { get; set; }

        public long mallid { get; set; }

        public string saletime { get; set; }
        public ProductSaleRemindMessageRequest()
        {
            this.BusinessModuleId = "shoppingmall";
            this.BusinessNodeId = "productsaleremind";
        }

    }
}
