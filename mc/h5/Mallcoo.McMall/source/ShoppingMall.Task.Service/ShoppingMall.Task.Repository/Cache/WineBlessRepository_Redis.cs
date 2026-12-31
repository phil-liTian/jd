using ShoppingMall.Repository.Redis;
using ShoppingMall.Web.Util;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.Repository
{
    /// <summary>
    /// 酉无忌送祝福活动Redis
    /// </summary>
    public class WineBlessRepository_Redis : ShoppingMallBaseRepository_Redis
    {
        private readonly string blesssortsetkey = "BlessSortSetRank_{0}";
        #region 送祝福排名
        /// <summary>
        /// 更新祝福榜排名
        /// </summary>
        /// <param name="actConfigID">活动期数</param>
        /// <param name="uid">用户ID</param>
        /// <param name="acceptSum">祝福成功数</param>
        /// <param name="lastAcceptTime">最后祝福成功时间</param>
        /// <returns></returns>
        public long UpdateBlessSortedSetRank(long actConfigID, long uid, int acceptSum, DateTime lastAcceptTime)
        {
            string sortedsetkey = String.Format(blesssortsetkey, actConfigID);
            //计算Score
            var timeStamp = 9999999999 - TimeStampHelper.GetTimeStampByDT(lastAcceptTime);
            long score = long.Parse(acceptSum.ToString() + timeStamp.ToString());
            base.Database.SortedSetAdd(sortedsetkey, uid, score);
            var rank = base.Database.SortedSetRank(sortedsetkey, uid, Order.Descending);
            if (rank.HasValue)
            {
                return rank.Value + 1;
            }
            return 0;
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
        #endregion
    }
}
