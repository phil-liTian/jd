using ShoppingMall.Repository.Redis;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Repository.Redis
{
    /// <summary>
    /// 酉无忌送祝福活动Redis
    /// </summary>
    public class WineBlessRepository_Redis : ShoppingMallBaseRepository_Redis
    {
        private readonly string blesssortsetkey = "BlessSortSetRank_{0}";



        /// <summary>
        /// 查询指定区间的排名的UID集合
        /// </summary>
        /// <param name="actConfigID">活动配置ID</param>
        /// <param name="start">区间起始</param>
        /// <param name="stop">区间结束</param>
        /// <returns></returns>
        public Dictionary<long, long> GetBlessSortedSetRankList(long actConfigID, List<long> uidlist)
        {
            Dictionary<long, long> dic = new Dictionary<long, long>();
            string sortedsetkey = String.Format(blesssortsetkey, actConfigID);
            //var ranklist = base.Database.SortedSetRangeByRank(sortedsetkey, start, stop, Order.Descending);
            //if (ranklist != null)
            //{
            //    foreach (var item in ranklist)
            //    {
            //        list.Add(long.Parse(item));
            //    }
            //}
            return dic;
        }

        /// <summary>
        /// 查询用户祝福榜排名
        /// </summary>
        /// <param name="actConfigID">活动期数</param>
        /// <param name="uid">用户ID</param>
        /// <returns></returns>
        public long GetBlessSortedSetRank(long actConfigID, long uid)
        {
            string sortedsetkey = String.Format(blesssortsetkey, actConfigID);
            var rank = base.Database.SortedSetRank(sortedsetkey, uid, Order.Descending);
            if (rank.HasValue)
            {
                return rank.Value + 1;
            }
            return 0;
        }
    }
}
