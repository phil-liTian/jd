using Mallcoo.Lib.Enum;
using MongoDB.Driver;
using ShoppingMall.Entity;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Repository.Mongo
{
    /// <summary>
    /// 拼团内容表
    /// </summary>
    public class GroupItemsRepository : ShoppingMallBaseRepository_Mongo<GroupItems, long>
    {

        public List<GroupItems> GetListByActIds(List<long> actIds) {
            var filter = Filter.Where(x => actIds.Contains(x.GAID) && x.IsOnLine && x.Status == Status.Normal);
            var project = Projection.Exclude(x => x.CreateTime).Exclude(x => x.Creator).Exclude(x => x.CreatorID)
                .Exclude(x => x.UpdateTime).Exclude(x => x.Updator).Exclude(x => x.UpdatorID).Exclude(x=>x.Status);
            return this.GetList(filter: filter, projection: project);
        }
    }
}
