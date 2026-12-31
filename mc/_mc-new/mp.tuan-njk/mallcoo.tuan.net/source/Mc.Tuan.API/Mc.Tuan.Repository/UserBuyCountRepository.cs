using Mc.Tuan.Config;
using Mc.Tuan.Enum;
using Mc.Tuan.Repository.Abstract;
using Mc.Tuan.Util;
using StackExchange.Redis;

namespace Mc.Tuan.Repository
{
    //todo add expire old datas job
    [DependencyIoc(typeof(IUserBuyCountRepository))]
    public class UserBuyCountRepository : IUserBuyCountRepository
    {
        ConnectionMultiplexer _redis = null;
        string _hashName = "tuan_buycount_";

        string _hashCircleName = "buycount:circle:tuanId_";

        int _db = 0;
        readonly Log _log = new Log("UserBuyCountRepository");

        public UserBuyCountRepository() : this(ConfigContainer.Tuan_Redis, ConfigContainer.Tuan_RedisDB) { }

        public UserBuyCountRepository(string connectStr, int db)
        {
            _db = db;
            try
            {
                _redis = ConnectionMultiplexer.Connect(connectStr);
            }
            catch (Exception ex)
            {
                _log.Error(ex);
            }
        }

        public async Task<int> DecreBuyCountAsync(long tuanId, long userId, int buyCount)
        {
            var db = GetDB();
            long count = await db.HashDecrementAsync(GetHashName(tuanId), GetHashField(tuanId, userId), buyCount);
            return (int)count;
        }

        public int DecreBuyCount(long tuanId, long userId, int buyCount)
        {
            var db = GetDB();
            long count = db.HashDecrement(GetHashName(tuanId), GetHashField(tuanId, userId), buyCount);
            return (int)count;
        }

        public async Task<int> GetBuyCountAsync(long tuanId, long userId)
        {
            var db = GetDB();
            string countStr = await db.HashGetAsync(GetHashName(tuanId), GetHashField(tuanId, userId));
            int count = 0;
            if (!string.IsNullOrEmpty(countStr))
            {
                int.TryParse(countStr, out count);
            }
            return count;
        }

        /// <summary>
        /// 获取周期性限购用户购买数量
        /// </summary>
        /// <param name="tuanOffer"></param>
        /// <param name="userId"></param>
        /// <param name="buyLimitType"></param>
        /// <returns></returns>
        public async Task<int> GetTuanUserBuyCountAsync(long tuanId, long userId, int buyLimit, BuyLimitType buyLimitType)
        {
            var db = GetDB();

            string hashName = _hashCircleName+tuanId;
            string hashField = "";
            //获取今天是一年当中的第几天
            int currentDay = DateTime.Today.DayOfYear;
            //判断周期性限购
            if (buyLimitType == BuyLimitType.Day)
            {
                hashField = userId.ToString() + "_day_" + DateTime.Now.Year.ToString() + currentDay.ToString();
            }
            else if (buyLimitType == BuyLimitType.Week)
            {
                //获取公历对象
                System.Globalization.GregorianCalendar gc = new System.Globalization.GregorianCalendar();
                // 获取今天是一年当中的第几周
                int weekOfYear = gc.GetWeekOfYear(DateTime.Now, System.Globalization.CalendarWeekRule.FirstDay, DayOfWeek.Monday);
                hashField = userId.ToString() + "_week_" + DateTime.Now.Year.ToString() + weekOfYear.ToString();
            }
            else if (buyLimitType == BuyLimitType.Month)
            {
                //获取今天是一年当中的第几个月
                int currentMonth = DateTime.Now.Month;
                hashField = userId.ToString() + "_month_" + DateTime.Now.Year.ToString() + currentMonth.ToString();
            }
            else
            {
                hashName = GetHashName(tuanId);
                hashField = GetHashField(tuanId, userId);
            }
            string countStr = await db.HashGetAsync(hashName, hashField);
            int count = 0;
            if (!string.IsNullOrEmpty(countStr))
            {
                int.TryParse(countStr, out count);
            }
            return count;
        }

        /// <summary>
        /// 减少团购购买次数
        /// </summary>
        /// <param name="tuanId"></param>
        /// <param name="userId"></param>
        /// <param name="buyCount"></param>
        /// <param name="buyLimitType"></param>
        /// <param name="createTime"></param>
        /// <returns></returns>
        public async Task<int> DecreTuanBuyCountAsync(long tuanId, long userId, int buyCount, BuyLimitType buyLimitType,DateTime createTime)
        {
            var db = GetDB();

            string hashName = _hashCircleName + tuanId;
            string hashField = "";
            //获取今天是一年当中的第几天
            int currentDay = createTime.DayOfYear;
            //判断周期性限购
            if (buyLimitType == BuyLimitType.Day)
            {
                hashField = userId.ToString() + "_day_" + createTime.Year.ToString() + currentDay.ToString();
            }
            else if (buyLimitType == BuyLimitType.Week)
            {
                //获取公历对象
                System.Globalization.GregorianCalendar gc = new System.Globalization.GregorianCalendar();
                // 获取今天是一年当中的第几周
                int weekOfYear = gc.GetWeekOfYear(createTime, System.Globalization.CalendarWeekRule.FirstDay, DayOfWeek.Monday);
                hashField = userId.ToString() + "_week_" + createTime.Year.ToString() + weekOfYear.ToString();
            }
            else if (buyLimitType == BuyLimitType.Month)
            {
                //获取今天是一年当中的第几个月
                int currentMonth = createTime.Month;
                hashField = userId.ToString() + "_month_" + createTime.Year.ToString() + currentMonth.ToString();
            }
            else
            {
                hashName = GetHashName(tuanId);
                hashField = GetHashField(tuanId, userId);
            }
            long count = await db.HashDecrementAsync(hashName, hashField, buyCount);
            return (int)count;
        }


        /// <summary>
        /// 增加团购购买数量
        /// </summary>
        /// <param name="tuanId"></param>
        /// <param name="userId"></param>
        /// <param name="buyCount"></param>
        /// <param name="buyLimitType"></param>
        /// <returns></returns>
        public async Task<int> IncreTuanBuyCountAsync(long tuanId, long userId, int buyCount, BuyLimitType buyLimitType,DateTime createTime)
        {
            var db = GetDB();
            string hashName = _hashCircleName + tuanId;
            string hashField = "";
            //获取今天是一年当中的第几天
            int currentDay = createTime.DayOfYear;
            //判断周期性限购
            if (buyLimitType == BuyLimitType.Day)
            {
                hashField = userId.ToString() + "_day_" + createTime.Year.ToString() + currentDay.ToString();
            }
            else if (buyLimitType == BuyLimitType.Week)
            {
                //获取公历对象
                System.Globalization.GregorianCalendar gc = new System.Globalization.GregorianCalendar();
                // 获取今天是一年当中的第几周
                int weekOfYear = gc.GetWeekOfYear(createTime, System.Globalization.CalendarWeekRule.FirstDay, DayOfWeek.Monday);
                hashField = userId.ToString() + "_week_" + createTime.Year.ToString() + weekOfYear.ToString();
            }
            else if (buyLimitType == BuyLimitType.Month)
            {
                //获取今天是一年当中的第几个月
                int currentMonth = createTime.Month;
                hashField = userId.ToString() + "_month_" + createTime.Year.ToString() + currentMonth.ToString();
            }
            else
            {
                hashName = GetHashName(tuanId);
                hashField = GetHashField(tuanId, userId);
            }

            long count = await db.HashIncrementAsync(hashName, hashField, buyCount);
            return (int)count;
        }




        public async Task<int> IncreBuyCountAsync(long tuanId, long userId, int buyCount)
        {
            var db = GetDB();
            long count = await db.HashIncrementAsync(GetHashName(tuanId), GetHashField(tuanId, userId), buyCount);
            return (int)count;
        }

        IDatabase GetDB()
        {
            return _redis.GetDatabase(_db);
        }

        string GetHashField(long tuanId, long userId)
        {
            return userId.ToString();
        }

        string GetHashName(long tuanId)
        {
            return _hashName + tuanId;
        }
    }
}
