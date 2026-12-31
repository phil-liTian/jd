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
    /// 拼团活动
    /// </summary>
    public class GroupActivityRepository : ShoppingMallBaseRepository_Mongo<GroupActivity, long>
    {

        /// <summary>
        /// 获取商场当前拼团活动
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public List<GroupActivity> GetList(long mallId) {
            var now = DateTime.Now;
            var filter = Filter.Where(t => t.MallID == mallId && t.Status == Mallcoo.Lib.Enum.Status.Normal && t.IsOnLine == true);
            filter = Filter.And(filter, Filter.Where(t => t.STime < now && t.ETime > now));
            var project = Projection.Include(x => x.ID);
            return GetList(filter: filter, projection: project);
        }
    }
}
