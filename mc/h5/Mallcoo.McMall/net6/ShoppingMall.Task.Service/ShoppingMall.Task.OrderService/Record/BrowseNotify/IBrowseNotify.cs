using ShoppingMall.Entity;
using ShoppingMall.Task.OrderService.Record;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService.Record.BrowseNotify
{
    public interface IBrowseNotify
    {
        bool Notify(BaseBrowseMQBody record);
    }
}
