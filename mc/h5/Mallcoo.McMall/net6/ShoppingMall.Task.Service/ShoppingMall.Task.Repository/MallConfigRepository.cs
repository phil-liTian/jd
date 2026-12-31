using MongoDB.Driver;
using ShoppingMall.Entity;
using ShoppingMall.Entity.Record;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.Repository
{
    public class MallConfigRepository : ShoppingMallBaseRepository_Mongo<MallConfig, long>
    {
        public MallConfig GetByMallID(long mid)
        {
            return base.Get(x => x.MallID == mid);
        }
    }
}
