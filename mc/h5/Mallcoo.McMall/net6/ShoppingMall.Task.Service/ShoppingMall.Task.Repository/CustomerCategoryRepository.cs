using Mallcoo.Lib.Enum;
using MongoDB.Driver;
using ShoppingMall.Entity;
using ShoppingMall.Entity.Record;
using ShoppingMall.Enum;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.Repository
{
    public class CustomerCategoryRepository : ShoppingMallBaseRepository_Mongo<CustomerCategory, long>
    {
        public List<CustomerCategory> GetListByIds(long mallId,List<long> ids) {
            var filter = Filter.Where(x => ids.Contains(x.ID) && x.MallID == mallId);
            var project = Projection.Include(x => x.ID).Include(x => x.Name);
            return GetList(filter: filter, projection: project);
        }
    }
}
