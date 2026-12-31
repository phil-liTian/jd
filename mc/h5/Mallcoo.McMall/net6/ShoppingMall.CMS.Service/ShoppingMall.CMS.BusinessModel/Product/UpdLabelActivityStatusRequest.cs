using Mc.Mall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel
{
    public class UpdLabelActivityStatusRequest
    {
        public long ShopId { get; set; }
        public long Id { get; set; }

        public long MallId { get; set; }
        public Status Status { get; set; }
    }
}
