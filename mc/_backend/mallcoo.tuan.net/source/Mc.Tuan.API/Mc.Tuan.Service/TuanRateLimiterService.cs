using Mc.Tuan.API.ContractModel;
using Mc.Tuan.Const;
using Mc.Tuan.Entity;
using Mc.Tuan.Service.Abstract;
using Mc.Tuan.Util;
using Mc.Tuan.Util.Cache;
using Microsoft.Extensions.DependencyInjection;

namespace Mc.Tuan.Service
{
    /// <summary>
    /// 团购限流操作
    /// </summary>
    [DependencyIoc(typeof(ITuanRateLimiterService))]
    public class TuanRateLimiterService : ITuanRateLimiterService
    {
        ITuanQueryService tuanQueryService = GlobalAppContext.ServiceProvider.GetRequiredService<ITuanQueryService>();

        IDistributedCache distributedCache = GlobalAppContext.ServiceProvider.GetRequiredService<IDistributedCache>();

        const double CacheSeconds = 60 * 10;//默认是1小时
        Log _log = new Log("TuanRateLimiterService");

        /// <summary>
        /// 获取限流相关数据
        /// 这边需要保证缓存执行出现问题，也要保证数据不会有太多的问题
        /// </summary>
        public async Task<DaemonsStartResult> CacheStockLimit()
        {
            DaemonsStartResult daemonsStartResult = new DaemonsStartResult()
            {
                ExcuteTimes = new List<double>()
            };
            DateTime now = DateTime.Now;
            //获取所有正在使用的团购列表
            List<TuanOffer> tuanList = await tuanQueryService.GetTodayTuanList();
            //var allTuanIds = tuanList.Select(l => l.ID).Distinct().ToList();
            //var allMallIds = tuanList.Select(l => l.MallId).Distinct().ToList();
            //Dictionary<string, object> cacheDict = new Dictionary<string, object>();
            daemonsStartResult.ExcuteTimes.Add((DateTime.Now - now).TotalSeconds);

            //缓存团购限流数量缓存
            Dictionary<string, string> tuanStock = new Dictionary<string, string>();
            foreach (var item in tuanList)
            {
                string tuanLimitKey = string.Format(CacheConst.TuanLimitCacheKey, item.ID);
                var limit = item.Stock;
                //限流数量*2
                if (limit < 100)
                {
                    limit = 100;
                }

                if (limit > 1000)
                {
                    limit = 1000;
                }

                tuanStock.Add(tuanLimitKey, (limit * 2).ToString());
            }
            distributedCache.Set(tuanStock, TimeSpan.FromSeconds(CacheSeconds));
            daemonsStartResult.ExcuteTimes.Add((DateTime.Now - now).TotalSeconds);

            ////缓存团购offer，2000条
            //Dictionary<string, TuanOffer> tuanoffers = new Dictionary<string, TuanOffer>();
            //foreach (var item in tuanList)
            //{
            //    string tuanOfferCacheKey = string.Format(CacheConst.TuanOfferCacheKey, item.ID);
            //    cacheDict.Add(tuanOfferCacheKey, item);
            //}
            //daemonsStartResult.ExcuteTimes.Add((DateTime.Now - now).TotalSeconds);

            //var globalConfigs = await tuanQueryService.GetGlobalConfigs(allMallIds);
            //Dictionary<string, GlobalConfig> globalConfigDict = new Dictionary<string, GlobalConfig>();
            //foreach (var item in globalConfigs)
            //{
            //    string globalConfigCacheKey = string.Format(CacheConst.GlobalConfigCacheKey, item.MallID);
            //    cacheDict.Add(globalConfigCacheKey, item);
            //}
            //daemonsStartResult.ExcuteTimes.Add((DateTime.Now - now).TotalSeconds);

            ////缓存tuanDetail数据
            //var tuanDetails = await tuanQueryService.GetTuanDetails(allTuanIds);
            //var tuanDetailsDict = new Dictionary<string, TuanDetail>();
            //foreach (var item in tuanDetails)
            //{
            //    string tuanDetailCacheKey = string.Format(CacheConst.TuanDetailCacheKey, item.ID);
            //    cacheDict.Add(tuanDetailCacheKey, item);
            //}
            //daemonsStartResult.ExcuteTimes.Add((DateTime.Now - now).TotalSeconds);

            ////缓存tuan Category
            //var categories = await tuanQueryService.GetCategories(allMallIds);
            //var mallCategories = categories.GroupBy(l => l.MallId);
            //var cateoryDict = new Dictionary<string, List<Category>>();
            //foreach (var item in mallCategories)
            //{
            //    string categoryCacheKey = string.Format(CacheConst.CategoriesCacheKey, item.Key);
            //    cacheDict.Add(categoryCacheKey, item.OrderByDescending(l => l.Weight).ToList());
            //}
            //daemonsStartResult.ExcuteTimes.Add((DateTime.Now - now).TotalSeconds);

            ////tuanGoods
            //var goodsInfo = new List<GoodsInfo>();
            //var goodsInfoDict = new Dictionary<string, List<GoodsInfo>>();
            //goodsInfo = await tuanQueryService.GetAllGoodsInfo(allTuanIds);
            //var tuanGoodsInfo = goodsInfo.GroupBy(l => l.TuanId);
            //foreach (var item in tuanGoodsInfo)
            //{
            //    string goodsInfoCacheKey = string.Format(CacheConst.GoodsInfoCacheKey, item.Key);
            //    cacheDict.Add(goodsInfoCacheKey, item);
            //}
            //daemonsStartResult.ExcuteTimes.Add((DateTime.Now - now).TotalSeconds);

            //var activityRules = await tuanQueryService.GetTuanActivityRules(allTuanIds);
            //var activityRulesDict = new Dictionary<string, TuanActivityRule>();
            //foreach (var item in activityRules)
            //{
            //    string activityRuleCacheKey = string.Format(CacheConst.ActivityRuleCacheKey, item.MallId, item.TuanId);
            //    cacheDict.Add(activityRuleCacheKey, item);
            //}
            //daemonsStartResult.ExcuteTimes.Add((DateTime.Now - now).TotalSeconds);

            ////营销信息
            //var tuanActivity = await tuanQueryService.GetTuanActivities(allMallIds);
            //var tuanActivityDict = new Dictionary<string, TuanActivity>();
            //foreach (var item in tuanActivity)
            //{
            //    string tuanActivityCacheKey = string.Format(CacheConst.TuanActivityCacheKey, item.MallId, item.ID);
            //    cacheDict.Add(tuanActivityCacheKey, item);
            //}

            //daemonsStartResult.ExcuteTimes.Add((DateTime.Now - now).TotalSeconds);
            //TradeCache.Instance().SetCache(cacheDict, CacheSeconds);
            //daemonsStartResult.ExcuteTimes.Add((DateTime.Now - now).TotalSeconds);

            return daemonsStartResult;
        }
    }
}
