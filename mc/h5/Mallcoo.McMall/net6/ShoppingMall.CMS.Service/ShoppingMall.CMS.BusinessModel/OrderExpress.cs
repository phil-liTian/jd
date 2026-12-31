using ShoppingMall.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel
{
    public class OrderExpress
    {
        public List<OrderExpressModel> OrderExpressModelList { get; set; }

        public bool IsThirdPartyOrder { get; set; }

        public OrderExpress()
        {
            this.OrderExpressModelList = new List<OrderExpressModel>();
        }
    }
    public class OrderExpressModel
    {
        public Express Express { get; set; }

        public List<ExpressFollow> ExpressFollows { get; set; }

        public OrderExpressModel()
        {
            this.ExpressFollows = new List<ExpressFollow>();
        }
    }
}
