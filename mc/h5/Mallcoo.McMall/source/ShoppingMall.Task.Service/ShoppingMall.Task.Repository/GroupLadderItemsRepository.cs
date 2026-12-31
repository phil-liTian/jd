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
    public class GroupLadderItemsRepository : ShoppingMallBaseRepository_Mongo<GroupLadderItems, long>
    {
        public List<GroupLadderItems> GetList(List<long> gItemIds)
        {
            var projection = Projection.Include(x => x.ID).Include(x => x.GroupPrice).Include(x => x.Price).Include(x => x.Points);
            var filter = Filter.Where(x => x.Status == Mallcoo.Lib.Enum.Status.Normal && x.Points > 0 && gItemIds.Contains(x.GItemID));
            return this.GetList(filter: filter, projection: projection);
        }
    }
}
