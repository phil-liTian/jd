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
    public class MallHidePCLProductTaskRepository : ShoppingMallBaseRepository_Mongo<MallHidePCLProductTask, long>
    {
        public MallHidePCLProductTask GetTask() {
            var filter = Filter.Where(x => x.Status == Mallcoo.Lib.Enum.Status.Normal);
            var sort = Sort.Ascending(x => x.CreateTime);
            var project = Projection.Include(x => x.ID).Include(x => x.HidePCL).Include(x=>x.MallId);
            return Get(filter, sort: sort);
        
        }
    }
}
