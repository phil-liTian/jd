using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.PayCenter.Entity.Models;
using Mc.PayCenter.Entity.OffLineModels;
using Mc.PayCenter.Repository.OffLine;

namespace Mc.PayCenter.Service
{
    public class OfflineService
    {
        static readonly OfflineOrderRepository _orderRep=new OfflineOrderRepository();
        static readonly OfflineRefundRepository _refundRep=new OfflineRefundRepository();
        public  Task<Tuple<List<OffLineOrder>, long>> GetOrders(OfflineOrderSearchModel model,int pageIndex,int pageSize)
        {
            return _orderRep.GetOrders(model, pageIndex, pageSize);
        }

        public Task<OffLineOrder> GetOrder(string id)
        {
            return _orderRep.GetAsync(id);
        }

        public Task<Tuple<List<OffLineRefundOrder>, long>> GetRefunds(OfflineRefundSearchModel model, int pageIndex,
            int pageSize)
        {
            return _refundRep.GetOrders(model, pageIndex, pageSize);
        }
    }
}
