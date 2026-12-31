using MongoDB.Driver;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Repository.MongoDB
{
    public class OrderDetailPickUpRepository : ShoppingMallBaseLogRepository_Mongo<OrderDetailPickUp, long>
    {
        public List<long> GetOrderIdsByPickUpStatus(List<PickUpStatusEnum> statusList)
        {
            var fliter = Filter.In(o => o.PickUpStatus, statusList);
            var projection = Projection.Include(o => o.OrderID);
            var list = base.GetList(fliter, projection);
            return list.Select(o => o.OrderID).Distinct().ToList();
        }


        /// <summary>
        /// 根据DeliveryCouponID获取订单提货数据 
        /// </summary>
        /// <param name="DeliveryCouponID"></param>
        /// <returns></returns>
        //public OrderDetailPickUp GetOne(long DeliveryCouponID)
        //{
        //    var fliter = Filter.Eq(o => o.DeliveryCouponID, DeliveryCouponID);
        //    var projection = Projection
        //        .Exclude(x => x.CreateTime)
        //        .Exclude(x => x.Creator)
        //        .Exclude(x => x.CreatorID)
        //        .Exclude(x => x.UpdateTime)
        //        .Exclude(x => x.Updator)
        //        .Exclude(x => x.UpdatorID)
        //        .Exclude(x => x.PickUpRecords);
        //    return base.Get(fliter, projection);
        //}
    }
}
