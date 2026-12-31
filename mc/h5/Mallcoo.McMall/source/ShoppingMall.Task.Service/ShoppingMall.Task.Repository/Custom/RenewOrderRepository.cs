using MongoDB.Driver;
using ShoppingMall.Entity.Custom;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.Repository.Custom
{
    /// <summary>
    /// 续费单
    /// </summary>
    public class RenewOrderRepository : ShoppingMallCustomBaseRep_Mongo<RenewOrder, long>
    {
        /// <summary>
        /// 获取超时未支付订单
        /// </summary>
        /// <param name="nowTime"></param>
        /// <returns></returns>
        public List<RenewOrder> GetRenews(DateTime nowTime,int pageSize=5) {
            var startDate = nowTime.AddDays(-1);
            var filter = Filter.Where(x => x.ReOrderStatus == Enum.Custom.ReOrderStatus.UnPay&&x.CreateTime<=nowTime && x.CreateTime>= startDate && x.Status==Mallcoo.Lib.Enum.Status.Normal);
            var project = Projection.Include(x => x.ID).Include(x => x.Quantity).Include(x=>x.CellarID).Include(x=>x.NewCellarID).Include(x=>x.OrderType);
            var sort = Sort.Ascending(x => x.CreateTime);
            return GetList(filter: filter, projection: project,sort:sort,limit: pageSize);
        }
    }
}
