using ShoppingMall.Entity.Other;
using ShoppingMall.Entity.Task;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService.MPMessage.SDK.Service
{
    public interface IServiceBase
    {
        void GetParam(MPMessageTask task, List<long> userIds);

        void Send();

        void TaskFinish(string msg);
    }
}
