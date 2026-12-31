using MongoDB.Driver;
using ShoppingMall.Entity.PointsCash;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Repository.Mongo
{
    /// <summary>
    /// 积分抵现活动
    /// </summary>
    public class PointsCashActivityRepository : ShoppingMallBaseRepository_Mongo<PointsCashActivity, long>
    {
        public List<PointsCashActivity> GetByIds(List<long> refIds)
        {
            var filter = Filter.Where(x => refIds.Contains(x.ID) && x.IsOnline && x.Status == Mc.Mall.Enum.Status.Normal && x.StartTime < DateTime.Now && x.EndTime > DateTime.Now);

            var project = Projection.Include(x => x.ID).Include(x => x.JoinType).Include(x => x.ShopIDList);
            return GetList(filter: filter, projection: project);
        }
    }
}
