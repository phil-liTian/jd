using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel
{
    public class GetSeckillProductAndSpecRequest : GetProductAndSpecRequest
    {

        public DateTime STime { get; set; }
        public DateTime ETime { get; set; }
    }
}
