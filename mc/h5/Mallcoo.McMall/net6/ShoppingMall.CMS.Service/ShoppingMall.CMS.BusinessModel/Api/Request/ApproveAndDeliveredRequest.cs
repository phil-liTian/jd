using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Api.Request
{
    public class ApproveAndDeliveredRequest
    {
        public long id { get; set; }

        public bool isForce { get; set; }
    }
}
