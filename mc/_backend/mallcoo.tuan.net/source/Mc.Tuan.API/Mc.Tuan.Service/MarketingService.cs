using Mc.Market.Client;
using Mc.Market.Client.Contract.Request;
using Mc.Tuan.API.ContractModel.Markting;
using Mc.Tuan.Entity;
using Mc.Tuan.Repository.Abstract;
using Mc.Tuan.Util;
using Mc.Tuan.Util.Cache;
using Microsoft.Extensions.DependencyInjection;

namespace Mc.Tuan.Service
{
    /// <summary>
    /// 新版本营销活动，提供相关能力整合旧版的营销活动
    /// </summary>
    [DependencyIoc(typeof(MarketingService))]
    public class MarketingService
    {
        private readonly McMarketServiceClient marketingServiceClient = McMarketServiceClient.GetInstance;
        private readonly ITuanActivityRuleRepository _activityRuleRep = GlobalAppContext.ServiceProvider.GetRequiredService<ITuanActivityRuleRepository>();
        private readonly ITuanActivityRepository _tuanActivityRep = GlobalAppContext.ServiceProvider.GetRequiredService<ITuanActivityRepository>();


        /// <summary>
        /// 查询多个团购的营销活动数据
        /// </summary>
        public async Task<List<GoodsMarktingInfo>> GetActivityRuleByTuanIds(long mallId, List<long> tuanIds)
        {

            //在查询新版本的营销活动
            List<GoodsMarktingInfo> newMarktingData = await getNewMarktingInfoList(mallId, tuanIds);

            //进行两个营销活动的整理
            List<GoodsMarktingInfo> goodsMarktingInfos = new List<GoodsMarktingInfo>();
            tuanIds.ForEach(l =>
            {
                GoodsMarktingInfo goodsMarktingInfo = new GoodsMarktingInfo()
                {
                    TuanId = l,
                    ActivityDetailList = new List<GoodsMarktingInfo.ActivityDetail>()
                };
                var newData = newMarktingData.Where(k => k.TuanId == l);
                if (newData?.Count() > 0 && newData.First().ActivityDetailList?.Count() > 0)
                {
                    goodsMarktingInfo.EndDateTime = newData.First().EndDateTime;
                    goodsMarktingInfo.StartDateTime = newData.First().StartDateTime;
                    goodsMarktingInfo.Stock = newData.First().Stock;
                    goodsMarktingInfo.ActivityDetailList.AddRange(newData.First().ActivityDetailList);
                }
                goodsMarktingInfos.Add(goodsMarktingInfo);
            });
            return goodsMarktingInfos;
        }

        /// <summary>
        /// 获取单条营销活动数据
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="tuanId"></param>
        /// <returns></returns>
        public async Task<GoodsMarktingInfo> GetActivityRuleByTuanId(long mallId, long tuanId)
        {

            //在查询新版本的营销活动
            GoodsMarktingInfo newMarktingData = await getNewMarktingInfo(mallId, tuanId);

            //进行两个营销活动的整理
            List<GoodsMarktingInfo> goodsMarktingInfos = new List<GoodsMarktingInfo>();

            GoodsMarktingInfo goodsMarktingInfo = new GoodsMarktingInfo()
            {
                TuanId = tuanId,
                ActivityDetailList = new List<GoodsMarktingInfo.ActivityDetail>()
            };

            if (newMarktingData != null && newMarktingData.ActivityDetailList?.Count() > 0)
            {
                goodsMarktingInfo.EndDateTime = newMarktingData.EndDateTime;
                goodsMarktingInfo.StartDateTime = newMarktingData.StartDateTime;
                goodsMarktingInfo.Stock = newMarktingData.Stock;
                goodsMarktingInfo.ActivityDetailList.AddRange(newMarktingData.ActivityDetailList);
            }
            return goodsMarktingInfo;
        }

        #region private

        /// <summary>
        /// 获取旧版本的营销活动数据
        /// 旧版本数据，单个团购只能有一个营销活动
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="tuanIds"></param>
        /// <returns></returns>
        private async Task<GoodsMarktingInfo> getOldMarktingInfo(long mallId, long tuanId)
        {
            GoodsMarktingInfo result = new GoodsMarktingInfo();
            List<TuanActivityRule> oldMarketingData = await _activityRuleRep.GetActivityRuleByTuanIds(mallId, new List<long>() { tuanId });
            if (oldMarketingData != null)
            {
                var activityList = await _tuanActivityRep.GetActivityByIds(mallId, oldMarketingData.Select(l => l.ActivityId).Distinct());

                //进行数据处理
                var activityId = oldMarketingData.Where(k => k.TuanId == tuanId)?.FirstOrDefault()?.ActivityId;
                if (activityId != null)//如果可以取出来数据
                {
                    var activityInfo = activityList?.FirstOrDefault(k => k.ID == activityId);
                    GoodsMarktingInfo goodsMarktingInfo = new GoodsMarktingInfo()
                    {
                        TuanId = tuanId,
                        ActivityDetailList = new List<GoodsMarktingInfo.ActivityDetail>()
                        {
                            new GoodsMarktingInfo.ActivityDetail()
                            {
                                ActivityDesciption = activityInfo.GetDescription(),
                                ActivityTagName = activityInfo.TagName
                            }
                        }
                    };
                    result = goodsMarktingInfo;
                }
            }
            return result;
        }

        /// <summary>
        /// 获取新版本的营销活动
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="tuanIds"></param>
        /// <returns></returns>
        private async Task<GoodsMarktingInfo> getNewMarktingInfo(long mallId, long tuanId)
        {
            GoodsMarktingInfo result = new GoodsMarktingInfo();
            string marketingInfoCacheKey = $"marketingInfo_cache_{mallId}_{tuanId}";
            var activityInfo = await TradeCache.Instance().GetCache(marketingInfoCacheKey, async () =>
             {
                 return await marketingServiceClient.GetGoodsActivityInfoListToC(new GetGoodsActivityInfoListToCRequest()
                 {
                     businessType = 1,
                     goodsId = tuanId,
                     mallId = mallId
                 });
             }, 5);

            if (activityInfo.Code == 1)
            {
                result = new GoodsMarktingInfo()
                {
                    TuanId = tuanId,
                    ActivityDetailList = new List<GoodsMarktingInfo.ActivityDetail>()
                };
                if (activityInfo?.Data.activityDetail?.startTime != null)
                {
                    result.StartDateTime = DateTime.Parse(activityInfo?.Data.activityDetail?.startTime);
                }
                if (activityInfo?.Data.activityDetail?.endTime != null)
                {
                    result.EndDateTime = DateTime.Parse(activityInfo?.Data.activityDetail?.endTime);
                }
                if (activityInfo?.Data.activityDetail?.stockLimit != null && activityInfo?.Data.activityDetail?.stockLimit != 0)
                {
                    result.Stock = activityInfo?.Data.activityDetail?.stock;
                }
                result.IsActive = activityInfo?.Data.currentActive == true;
                result.ActivityDetailList = activityInfo?.Data.activityInfoList?.Select(k => new GoodsMarktingInfo.ActivityDetail()
                {
                    ActivityDesciption = k.description,
                    ActivityTagName = k.label
                }).ToList();
            }
            return result;
        }

        /// <summary>
        /// 获取旧版本的营销活动数据
        /// 旧版本数据，单个团购只能有一个营销活动
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="tuanIds"></param>
        /// <returns></returns>
        private async Task<List<GoodsMarktingInfo>> getOldMarktingInfoList(long mallId, List<long> tuanIds)
        {
            List<GoodsMarktingInfo> result = new List<GoodsMarktingInfo>();
            List<TuanActivityRule> oldMarketingData = await _activityRuleRep.GetActivityRuleByTuanIds(mallId, tuanIds);
            if (oldMarketingData != null)
            {
                var activityList = await _tuanActivityRep.GetActivityByIds(mallId, oldMarketingData.Select(l => l.ActivityId).Distinct());
                //进行数据处理
                tuanIds.ForEach(l =>
                {
                    var activityId = oldMarketingData.Where(k => k.TuanId == l)?.FirstOrDefault()?.ActivityId;
                    if (activityId != null)//如果可以取出来数据
                    {
                        var activityInfo = activityList?.FirstOrDefault(k => k.ID == activityId);

                        GoodsMarktingInfo goodsMarktingInfo = new GoodsMarktingInfo()
                        {
                            TuanId = l,
                            ActivityDetailList = new List<GoodsMarktingInfo.ActivityDetail>()
                            {
                                new GoodsMarktingInfo.ActivityDetail()
                                {
                                    ActivityDesciption =activityInfo.GetDescription() ,
                                    ActivityTagName = activityInfo?.TagName
                                }
                            }
                        };
                        result.Add(goodsMarktingInfo);
                    }
                });
            }
            return result;
        }

        /// <summary>
        /// 获取新版本的营销活动
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="tuanIds"></param>
        /// <returns></returns>
        private async Task<List<GoodsMarktingInfo>> getNewMarktingInfoList(long mallId, List<long> tuanIds)
        {
            List<GoodsMarktingInfo> result = new List<GoodsMarktingInfo>();
            string cacheKey = $"marketingCache_goodsInfo_List_{mallId}_" + string.Join("_", tuanIds);
            var activityInfoList = await TradeCache.Instance().GetCache(cacheKey, async () =>
              {
                  return await marketingServiceClient.GetActivityGoodsListToc(new GetActivityGoodsListTocRequest()
                  {
                      mallId = mallId,
                      businessType = 1,
                      goodsIdList = tuanIds,
                  });
              }, 5);
            if (activityInfoList.Code == 1)
            {
                tuanIds.ForEach(l =>
                {
                    GoodsMarktingInfo goodsMarktingInfo = new GoodsMarktingInfo()
                    {
                        TuanId = l,
                        ActivityDetailList = new List<GoodsMarktingInfo.ActivityDetail>()
                    };
                    var activityInfo = activityInfoList.Data?.goodsDetailList?.FirstOrDefault(k => k.goodsId == l);
                    if (activityInfo?.activityDetail?.StartTime != null)
                    {
                        goodsMarktingInfo.StartDateTime = DateTime.Parse(activityInfo?.activityDetail.StartTime);
                    }

                    if (activityInfo?.activityDetail?.EndTime != null)
                    {
                        goodsMarktingInfo.EndDateTime = DateTime.Parse(activityInfo?.activityDetail.EndTime);
                    }

                    if (activityInfo?.activityDetail?.StockLimit != null && activityInfo?.activityDetail?.StockLimit != 0)
                    {
                        goodsMarktingInfo.Stock = activityInfo?.activityDetail.StockLimit == 0 ? null : activityInfo?.activityDetail.Stock;
                    }
                    goodsMarktingInfo.IsActive = activityInfo?.currentActive == true;
                    goodsMarktingInfo.ActivityDetailList = activityInfo.activityInfos?.Select(k => new GoodsMarktingInfo.ActivityDetail()
                    {
                        ActivityDesciption = k.description,
                        ActivityTagName = k.activityLabel
                    }).ToList();
                    result.Add(goodsMarktingInfo);
                });
            }
            return result;
        }
        #endregion

    }
}
