using MongoDB.Driver;
using ShoppingMall.Entity;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Service.Repository.Mongo
{
    /// <summary>
    /// 满减活动
    /// </summary>
    public class MoneyOffRepository : ShoppingMallBaseRepository_Mongo<MoneyOff, long>
    {
        /// <summary>
        /// 获取商场当前满减活动
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public List<MoneyOff> GetList(long mallId)
        {
            var currentTime = DateTime.Now.ToUniversalTime();
            var filter = Filter.Where(o => o.MallID == mallId && o.IsOnline && o.Status == Mallcoo.Lib.Enum.Status.Normal && o.BeginTime <= currentTime && o.EndTime >= currentTime);
            var project = Projection.Exclude(x => x.CreateTime).Exclude(x => x.Creator).Exclude(x => x.CreatorID)
              .Exclude(x => x.UpdateTime).Exclude(x => x.Updator).Exclude(x => x.UpdatorID)
              .Exclude(x=>x.Status).Exclude(x=>x.IsOnline);
            return GetList(filter: filter,projection: project);
        }
    }
}
