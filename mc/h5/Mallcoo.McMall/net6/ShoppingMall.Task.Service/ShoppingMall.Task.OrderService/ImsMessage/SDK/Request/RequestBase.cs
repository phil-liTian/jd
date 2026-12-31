using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService.ImsMessage.SDK.Request
{
    public class RequestBase
    {
        public long MallID { get; set; }

        public long ShopID { get; set; }

        public long UserID { get; set; }
    }
}
