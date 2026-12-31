using ShoppingMall.OpenEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel
{
    public class OrderRecordedDomain
    {
        public List<OrderRecorded> OrderRecordeds { get; set; }

        public int Count { get; set; }

        public OrderRecordedDomain()
        {
            this.OrderRecordeds = new List<OrderRecorded>();
        }
    }
}
