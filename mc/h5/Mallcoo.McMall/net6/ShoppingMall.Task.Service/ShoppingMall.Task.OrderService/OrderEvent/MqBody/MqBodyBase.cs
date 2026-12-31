using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService.OrderEvent.MqBody
{
    public class MqBodyBase
    {
        public long MallId { get; set; }
        public long TargetId { get; set; }
    }
}
