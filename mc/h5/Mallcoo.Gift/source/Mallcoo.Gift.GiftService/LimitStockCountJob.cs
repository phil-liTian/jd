using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Quartz;
using MongoDB.Repository;
using Mc.Gift.MP.Repository;
using Mc.Gift.Enum;
using MongoDB.Driver;
using Mc.Gift.MP.Business;
using Mc.Gift.Entity;

namespace Mallcoo.Gift.GiftService
{
    [DisallowConcurrentExecutionAttribute]
    public class LimitStockCountJob : IJob
    {
        log4net.ILog log = log4net.LogManager.GetLogger("");
        private GiftInfoRepo giftInfoRepo = RepositoryContainer.Resolve<GiftInfoRepo>();
        private  GiftOrderRepo giftOrderRepo= RepositoryContainer.Resolve<GiftOrderRepo>();
        /// <summary>
        /// 就算库存时间
        /// </summary>
        /// <returns></returns>
        public async Task DoLimitStockCountJob()
        {
            var filter = GiftInfoRepo.Filter.Where(x => x.Status != GiftStatus.Deleted && x.Status != GiftStatus.Freezed);
            var firstTime = checkFirstTime();
            var limitStockTypefilter = GiftInfoRepo.Filter.Where(x => x.LimitStockType == LimitStockType.Everyday);
            if (firstTime.Item2) {
                limitStockTypefilter = GiftInfoRepo.Filter.Or(limitStockTypefilter, GiftInfoRepo.Filter.Where(x => x.LimitStockType == LimitStockType.Weekly));
            }
            if (firstTime.Item3) {
                limitStockTypefilter = GiftInfoRepo.Filter.Or(limitStockTypefilter, GiftInfoRepo.Filter.Where(x => x.LimitStockType == LimitStockType.Monthly));
            }
            filter = GiftInfoRepo.Filter.And(filter, limitStockTypefilter);
            var list = await giftInfoRepo.GetListAsync(filter);
            Dictionary<LimitStockType, Tuple<DateTime?, DateTime?>> times = new Dictionary<LimitStockType, Tuple<DateTime?, DateTime?>>()
        {
                { LimitStockType.Everyday, GenerateDateTime(LimitStockType.Everyday)},
                { LimitStockType.Weekly, GenerateDateTime(LimitStockType.Weekly)},
                { LimitStockType.Monthly,GenerateDateTime(LimitStockType.Monthly)}
            };
            
            foreach (var gift in list)
            {
                gift.LimitStockCount = gift.LimitCount - (await GetLimitStockCount(gift.ID, times[gift.LimitStockType]));
                gift.LimitStockCount = gift.LimitStockCount < 0 ? 0 : gift.LimitStockCount;
                gift.UpdateLimitStockCountTime = DateTime.Now;
                await giftInfoRepo.FindOneAndUpdateAsync(GiftInfoRepo.Filter.Where(x => x.ID == gift.ID && (x.UpdateLimitStockCountTime < times[gift.LimitStockType].Item1 || x.UpdateLimitStockCountTime >= times[gift.LimitStockType].Item2)), GiftInfoRepo.Update.Set(x => x.LimitStockCount, gift.LimitStockCount).Set(x => x.UpdateLimitStockCountTime, gift.UpdateLimitStockCountTime));
            }
        }
        /// <summary>
        /// 获取限制库存
        /// </summary>
        /// <returns></returns>
        public  async Task<int> GetLimitStockCount(long id, Tuple<DateTime?, DateTime?> time)
        {
            var count = await giftOrderRepo.GetLimitCount(id, time);
            return (int)count;
        }
        /// <summary>
        /// 判断是否是一周第一天，一个月第一天
        /// </summary>
        /// <returns></returns>
        private Tuple<bool, bool, bool> checkFirstTime() 
        {
            return new Tuple<bool, bool, bool>(true, DateTime.Now.DayOfWeek== DayOfWeek.Monday, DateTime.Now.Day==1);
        }
        /// <summary>
        /// 生成高级限购日期区间
        /// </summary>
        /// <param name="giftInfo"></param>
        /// <returns></returns>
        private  Tuple<DateTime?, DateTime?> GenerateDateTime(LimitStockType limitStockType)
        {
            DateTime? startTime = null;// 00:00:00
            DateTime? endTime = null;// 23:59:59
            startTime = DateTime.Now.Date;// 00:00:00
            endTime = startTime.Value.AddDays(1);// 23:59:59
            if (limitStockType == LimitStockType.Weekly)
            {
                int weekNow = getWeekNow(startTime.Value.DayOfWeek);//从周日始至周六止[0-6]) 
                endTime = startTime.Value.AddDays(8 - weekNow);
                startTime = endTime.Value.AddDays(-7);
            }
            else if (limitStockType == LimitStockType.Monthly)
            {
                startTime = startTime.Value.AddDays(1 - startTime.Value.Day);
                endTime = startTime.Value.AddMonths(1);
            }
            // 已领取数量
            return new Tuple<DateTime?, DateTime?>(startTime, endTime);
        }

        private int getWeekNow(DayOfWeek DayOfWeek)
        {
            switch (DayOfWeek)
            {
                case DayOfWeek.Sunday:
                    return 7;
                case DayOfWeek.Monday:
                    return 1;
                case DayOfWeek.Tuesday:
                    return 2;
                case DayOfWeek.Wednesday:
                    return 3;
                case DayOfWeek.Thursday:
                    return 4;
                case DayOfWeek.Friday:
                    return 5;
                case DayOfWeek.Saturday:
                    return 6;
                default:
                    return 0;
            }

        }
        public async void Execute(IJobExecutionContext context)
        {
            try
            {
                await DoLimitStockCountJob();
            }
            catch (Exception ex)
            {
                log.Error(ex.Message);
            }
        }
    }
}
