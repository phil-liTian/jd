using Mc.Gift.Enum;
using Mc.Gift.Repository;
using MongoDB.Driver;
using NLog;
 
namespace Mc.Gift.Service.API.Job
{
    public class LimitStockCountJob
    {
        private Logger _log;
        private GiftInfoRepo _giftInfoRepo;
        private GiftOrderRepo _giftOrderRepo;

        public LimitStockCountJob(GiftInfoRepo giftInfoRepo, GiftOrderRepo giftOrderRepo)
        {
            this._log = Mallcoo.Extensions.NLogFactory.Instance;
            this._giftInfoRepo = giftInfoRepo;
            this._giftOrderRepo = giftOrderRepo;
        }
        /// <summary>
        /// 计算库存时间
        /// </summary>
        /// <returns></returns>
        public async Task DoLimitStockCountJob()
        {
            var filter = GiftInfoRepo.Filter.Where(x => x.Status != GiftStatus.Deleted && x.Status != GiftStatus.Freezed);
            var firstTime = checkFirstTime();
            var limitStockTypefilter = GiftInfoRepo.Filter.Where(x => x.LimitStockType == LimitStockType.Everyday);
            if (firstTime.Item2)
            {
                limitStockTypefilter = GiftInfoRepo.Filter.Or(limitStockTypefilter, GiftInfoRepo.Filter.Where(x => x.LimitStockType == LimitStockType.Weekly));
            }
            if (firstTime.Item3)
            {
                limitStockTypefilter = GiftInfoRepo.Filter.Or(limitStockTypefilter, GiftInfoRepo.Filter.Where(x => x.LimitStockType == LimitStockType.Monthly));
            }
            filter = GiftInfoRepo.Filter.And(filter, limitStockTypefilter);
            var list = await _giftInfoRepo.GetListAsync(filter);
            Dictionary<LimitStockType, Tuple<DateTime?, DateTime?>> times = new Dictionary<LimitStockType, Tuple<DateTime?, DateTime?>>()
            {
                { LimitStockType.Everyday,GiftUtil.GenerateDateTime(LimitStockType.Everyday)},
                { LimitStockType.Weekly, GiftUtil.GenerateDateTime(LimitStockType.Weekly)},
                { LimitStockType.Monthly,GiftUtil.GenerateDateTime(LimitStockType.Monthly)}
            };

            foreach (var gift in list)
            {
                gift.LimitStockCount = gift.LimitCount - (await GetLimitStockCount(gift.ID, times[gift.LimitStockType]));
                gift.LimitStockCount = gift.LimitStockCount < 0 ? 0 : gift.LimitStockCount;
                gift.UpdateLimitStockCountTime = DateTime.Now;
                await _giftInfoRepo.FindOneAndUpdateAsync(GiftInfoRepo.Filter.Where(x => x.ID == gift.ID&&(x.UpdateLimitStockCountTime < times[gift.LimitStockType].Item1 || x.UpdateLimitStockCountTime >= times[gift.LimitStockType].Item2)), GiftInfoRepo.Update.Set(x => x.LimitStockCount, gift.LimitStockCount).Set(x => x.UpdateLimitStockCountTime, gift.UpdateLimitStockCountTime));
            }
        }
        /// <summary>
        /// 获取限制库存
        /// </summary>
        /// <returns></returns>
        public async Task<int> GetLimitStockCount(long id, Tuple<DateTime?, DateTime?> time)
        {
            var count = await _giftOrderRepo.GetLimitCount(id, time);
            return (int)count;
        }
        /// <summary>
        /// 判断是否是一周第一天，一个月第一天
        /// </summary>
        /// <returns></returns>
        private Tuple<bool, bool, bool> checkFirstTime()
        {
            return new Tuple<bool, bool, bool>(true, DateTime.Now.DayOfWeek == DayOfWeek.Monday, DateTime.Now.Day == 1);
        }
        public async Task Execute()
        {
            try
            {
                await DoLimitStockCountJob();
            }
            catch (Exception ex)
            {
                _log.Error(ex.Message);
            }
        }
    }
}
