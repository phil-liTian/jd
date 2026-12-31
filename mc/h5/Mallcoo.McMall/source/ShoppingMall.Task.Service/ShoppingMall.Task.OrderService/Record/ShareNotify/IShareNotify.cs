using ShoppingMall.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService.Record.ShareNotify
{
    public interface IShareNotify
    {
        bool Notify(BaseShareMQBody record);
    }
}
