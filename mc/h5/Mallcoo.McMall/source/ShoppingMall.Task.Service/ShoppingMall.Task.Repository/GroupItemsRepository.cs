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
    public class GroupItemsRepository : ShoppingMallBaseRepository_Mongo<GroupItems, long>
    {
        public List<GroupItems> GetList(List<long> gAIds)
        {
            var projection = Projection.Include(x => x.ID);
            var filter = Filter.Where(x =>x.Status == Mallcoo.Lib.Enum.Status.Normal&& gAIds.Contains(x.GAID));
            return this.GetList(filter: filter, projection: projection);
        }
    }
}
