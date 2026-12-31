using Mc.Mall.Enum;
using ShoppingMall.Entity;
using ShoppingMall.Repository.Mongo;

namespace ShoppingMall.Task.Repository
{
    public class GroupItemsRepository : ShoppingMallBaseRepository_Mongo<GroupItems, long>
    {
        public List<GroupItems> GetList(List<long> gAIds)
        {
            var projection = Projection.Include(x => x.ID);
            var filter = Filter.Where(x =>x.Status == Status.Normal&& gAIds.Contains(x.GAID));
            return this.GetList(filter: filter, projection: projection);
        }
    }
}
