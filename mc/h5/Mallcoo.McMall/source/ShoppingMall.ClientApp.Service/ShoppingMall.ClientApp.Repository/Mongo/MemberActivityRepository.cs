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
    /// 勋章活动
    /// </summary>
    public class MemberActivityRepository : ShoppingMallBaseRepository_Mongo<MemberActivity, long>
    {
       

        /// <summary>
        /// 获取有效活动id集合
        /// </summary>
        /// <param name="refIds"></param>
        /// <returns></returns>
        public List<MemberActivity> GetMedalIds(List<long> refIds)
        {
            var filter = Filter.Where(x => refIds.Contains(x.ID)&& x.IsOnline && x.Status == Mallcoo.Lib.Enum.Status.Normal&&x.ActivityType==Enum.MemberActivityType.Medal &&  x.BeginTime < DateTime.Now && x.EndTime>DateTime.Now);
            var project = Projection.Include(x => x.ID).Include(x=>x.JoinType).Include(x=>x.JoinItems);
            return GetList(filter: filter, projection: project);
        }

        /// <summary>
        /// 获取商户参与的勋章活动
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="shopIds"></param>
        /// <returns></returns>
        public List<MemberActivity> GetList(long mallID, List<long> shopIds)
        {
            var now = DateTime.Now;
            var filter = Filter.Where(t => t.MallID == mallID && t.Status == Status.Normal && t.IsOnline == true);
            filter = Filter.And(filter, Filter.Where(t => now >= t.BeginTime && now < t.EndTime));
            filter = Filter.And(filter, Filter.Where(t => t.JoinItems != null));
            filter = Filter.And(filter, Filter.ElemMatch(t => t.JoinItems, s => shopIds.Contains(s.ShopId)));
            var project = Projection.Include(x => x.JoinItems).Include(x => x.ID).Include(x => x.MallID);
            return GetList(filter: filter, projection: project);
        }
    }
}
