using MongoDB.Driver;
using ShoppingMall.Entity;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.Repository
{
    public class OrderDetailPickUpRepository : ShoppingMallBaseRepository_Mongo<OrderDetailPickUp, long>
    {
        public OrderDetailPickUp GetInfo()
        {
            List<FilterDefinition<OrderDetailPickUp>> filterList = new List<FilterDefinition<OrderDetailPickUp>>();
            filterList.Add(Filter.Where(x => x.PickUpStatus == Enum.PickUpStatusEnum.UnUse || x.PickUpStatus == Enum.PickUpStatusEnum.PartUsed));
            filterList.Add(Filter.Ne(x => x.StorePickUpConfigID, 0));
            filterList.Add(Filter.Where(x => x.Time != 0 || x.TimeType == Enum.PickUpTimeType.FixedInterval));
            filterList.Add(Filter.Where(x => x.PickUpExpire.HasValue && x.PickUpExpire.Value < DateTime.Now.ToUniversalTime()));
            var filter = Filter.And(filterList);
            return Get(filter: filter);

        }
    }
}
