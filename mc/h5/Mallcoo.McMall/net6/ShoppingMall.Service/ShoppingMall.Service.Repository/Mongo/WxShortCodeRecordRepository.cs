using MongoDB.Driver;
using ShoppingMall.Entity.Record;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Service.Repository
{
    public class WxShortCodeRecordRepository : ShoppingMallBaseRepository_Mongo<WxShortCodeRecord, long>
    {
        public WxShortCodeRecord GetByUniqueId(string uniqueId)
        {
            var filter = Filter.Where(x => x.UniqueId == uniqueId&& x.ExpireTime>DateTime.Now);
            var project = Projection.Include(x => x.MallId).Include(x => x.ImgUrl).Include(x=>x.UniqueId);
            return Get(filter,project);
        }
    }
}
