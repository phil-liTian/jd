using MongoDB.Driver;
using ShoppingMall.Entity;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Service.Repository.Mongo
{
    public class DeliveryLogsRepository : ShoppingMallBaseRepository_Mongo<DeliveryLog, string>
    {

        /// <summary>
        /// 创建日志
        /// </summary>
        /// <param name="log"></param>
        public void CreateLog(DeliveryLog log)
        {
            log.GetRemark();
            this.Insert(log);
        }


        /// <summary>
        /// 获取日志列表
        /// </summary>
        /// <param name="orderId"></param>
        /// <param name="orderDetailId"></param>
        /// <returns></returns>
        public List<DeliveryLog> GetListByOrderDetailId(long orderId, long orderDetailId, long mallId)
        {
            var filter = Filter.Where(x => x.OrderID == orderId && x.OrderDetailID == orderDetailId && x.MallID == mallId);
            var project = Projection.Exclude(x => x.OrderDetailID)
                .Exclude(x => x.OperationType)
                .Exclude(x => x.OrderDetailID)
                .Exclude(x => x.OrderID);
            var sort = Sort.Ascending(x => x.OperationTime);
            return this.GetList(filter, projection: project, sort: sort);
        }
    }
}
