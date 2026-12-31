using Mc.Mall.Code;
using Mc.Mall.Service.ContractModel;
using Mc.Tuan.API.ContractModel;
using Mc.Tuan.API.ContractModel.TuanMarket;
using Mc.Tuan.Code;
using Mc.Tuan.Config;
using Mc.Tuan.Entity;
using Mc.Tuan.Repository.Abstract;
using Mc.Tuan.Service.Abstract;
using Mc.Tuan.Service.CacheUtil;
using Mc.Tuan.Util;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.Service
{
    /// <summary>
    /// 团购促销相关查询
    /// </summary>
    [DependencyIoc(typeof(ITuanMarketService))]
    public class TuanMarketService: ITuanMarketService
    {
        ITuanRepository _tuanRepository = null;
        ITuanDetailRepository _tuanDetailRepository = null;
        ICategoryRepository _categoryRepository = null;
        public TuanMarketService()
        {
            _tuanRepository = GlobalAppContext.ServiceProvider.GetRequiredService<ITuanRepository>();
            _tuanDetailRepository = GlobalAppContext.ServiceProvider.GetRequiredService<ITuanDetailRepository>();
            _categoryRepository = GlobalAppContext.ServiceProvider.GetRequiredService<ICategoryRepository>();
        }

        #region 获取促销的活动列表
        /// <summary>
        /// 获取促销的活动列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<MarketResponse> GetMarketList(GetMarketRequest request)
        {
            if (request == null || request.MarketType != 3 || request.MarketType < 1 || request.MallID < 1)
            {
                return new MarketResponse
                {
                    Code = APIResponseCode.ParamsError.GetValue(),
                    Message = APIResponseCode.ParamsError.GetDesc()
                };
            }
            var result = new MarketResponse();
            var marketList = new List<MarketModel>();
            var tuanItem = await _tuanRepository.GetMarketList(mallID:request.MallID,name:request.Name,shopIdList:request.ShopIdList,0,pageIndex:request.PageIndex,pageSize:request.PageSize);
            if(tuanItem.Item2 > 0)
            {
                var tuanList = tuanItem.Item1;
                if (tuanList != null && tuanList.Count > 0)
                {
                    foreach (var item in tuanList)
                    {
                        marketList.Add(ChangeTuan(item));
                    }
                }
            }
            result.Data = new MarketModelItem();
            result.Data.TotalCount = tuanItem.Item2;
            result.Data.MarketModels = marketList;
            return result;
        }
        #endregion

        #region 判断是否存在促销团购
        /// <summary>
        /// 判断是否存在促销团购
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<HasMarketResponse> GetIsHasMarket(GetIsHasMarketRequest request)
        {
            if (request == null || request.MallID < 1)
            {
                return new HasMarketResponse
                {
                    Code = APIResponseCode.ParamsError.GetValue(),
                    Message = APIResponseCode.ParamsError.GetDesc()
                };
            }
            var result = new HasMarketResponse();
            var model = new MarketItem();
            var isExists = await _tuanRepository.GetIsHasMarket(mallID: request.MallID, shopIdList: request.ShopIdList);
            model.IsHasMarket = isExists;
            result.Data = model;
            return result;
        }
        #endregion

        #region 私有方法

        private MarketModel ChangeTuan(TuanOffer tuan)
        {
            return new MarketModel()
            {
                ActType = 3,
                ActID = tuan.ID,
                TuanType = tuan.Type.GetValue(),
                Name = tuan.Name,
                PayType = 2,// tuan.IsAllowScoreDeduct?3:2,
                ScribePrice =double.Parse(tuan.MarketPrice.ToString()),
                Amount = GetTuanAmount(tuan),
                Bonus = GetTuanBonus(tuan),
                StartTime = tuan.BeginTime.ToString("yyyy-MM-dd HH:mm:ss"),
                EndTime = tuan.EndTime.ToString("yyyy-MM-dd HH:mm:ss"),
                Photo = tuan.BigImage,
                PhotoForList = tuan.SmallImage,
                Url = GetTuanDetailUrl(tuan)
            };
        }
        private string GetTuanDetailUrl(TuanOffer tuan)
        {
            return $"https://m{GetDomain()}.mallcoo.cn/a/tuan/{tuan.MallId}/tuan/detail?tid={tuan.ID}";
        }
        private string GetDomain()
        {
            if (ConfigContainer.Enviroment.Equals("0") || ConfigContainer.Enviroment.Equals("10"))
            {
                return "-t";
            }
            else if (ConfigContainer.Enviroment.Equals("1"))
            {
                return "-p";
            }
            else
            {
                return "";
            }
        }
        /// <summary>
        /// 获取价格
        /// </summary>
        /// <param name="tuan"></param>
        /// <returns></returns>
        private double GetTuanAmount(TuanOffer tuan)
        {
            double amount = 0;
            if(tuan.Type == Enum.TuanType.Group)
            {
                amount = double.Parse(tuan.GroupPrice.ToString()); // tuan.IsAllowScoreDeduct ? double.Parse(tuan.GroupPayAmount.ToString()) : double.Parse(tuan.GroupPrice.ToString());
            }
            else if(tuan.Type == Enum.TuanType.Flash) {
                amount = double.Parse(tuan.Price.ToString());
            }
            else
            {
                amount = double.Parse(tuan.Price.ToString());// tuan.IsAllowScoreDeduct ? double.Parse(tuan.MaxDeductAmount.ToString()) : double.Parse(tuan.Price.ToString());
            }

            return amount;
        }
        /// <summary>
        /// 获取积分
        /// </summary>
        /// <param name="tuan"></param>
        /// <returns></returns>
        private double GetTuanBonus(TuanOffer tuan)
        {
            double bonus = 0;
            if(tuan.Type == Enum.TuanType.Group)
            {
                bonus = tuan.IsAllowScoreDeduct? tuan.GroupPayScore: 0;
            }else if (tuan.Type == Enum.TuanType.Flash)
            {
                bonus = tuan.IsAllowScoreDeduct ? double.Parse(tuan.TuanPayAmount.ToString()) : 0;
            }
            else
            {
                bonus = tuan.IsAllowScoreDeduct ? tuan.MinDeductScore : 0;
            }

            return bonus;
        }

        #endregion

        #region 获取列表
        /// <summary>
        /// 获取列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetConsumeCardListResponse> GetConsumeCardListResponse(GetMarketRequest request)
        {
            var result = new GetConsumeCardListResponse();
            if (request == null || request.MarketType != 3 || request.MarketType < 1 || request.MallID < 1)
            {
                return new GetConsumeCardListResponse
                {
                    Code = APIResponseCode.ParamsError.GetValue(),
                    Message = APIResponseCode.ParamsError.GetDesc()
                };
            }
            // 查询商场分类
            var categoryList = await _categoryRepository.GetCategoryList(request.MallID);
            var list = new List<GetConsumeCardListModel>();
            var shopKey = request.ShopIdList.Count > 0 ? string.Join(',', request.ShopIdList) : "0";
            //var tuanList = await _tuanRepository.GetConsumeCardList(mallID: request.MallID, shopIdList: request.ShopIdList, 0, pageIndex: request.PageIndex, pageSize: request.PageSize);
            var tuanList = await TuanLocalCache<List<TuanOffer>>.Instance().GetCache($"{request.MallID}_{shopKey}_0_{request.PageIndex}_{request.PageSize}_getstatisticslist", async () =>
            {
                return await GetStatisticsList(request);
            }, seconds: 600);
            if(tuanList != null & tuanList.Count > 0)
            {
                // 由于TuanOff与TuanDetail主键一致
                var tuanIdList = tuanList.Select(o => o.ID).ToList();
                //var detailList = await _tuanDetailRepository.GetTuanDetailByIds(tuanIdList);
                foreach (var item in tuanList)
                {
                    //var detail = detailList.Find(x => x.ID == item.ID);
                    list.Add(GetConsumeModel(item, categoryList));
                }
            }
            result.Data = list;
            return result;
        }


        

        #region 私有查询 TuanLocalCache



        #region 综合处理
        /// <summary>
        /// 综合处理
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        private async Task<List<TuanOffer>> GetStatisticsList(GetMarketRequest request)
        {
            var list = new List<TuanOffer>();
            var shopKey = request.ShopIdList.Count > 0 ? string.Join(',', request.ShopIdList) : "0";
            var gtWeightList = await TuanLocalCache<List<TuanOffer>>.Instance().GetCache($"{request.MallID}_{shopKey}_gettuanlistbygtweight", async () =>
            {
                return await GetTuanListByGtWeight(request);
            }, seconds: 300);
            if(gtWeightList != null && gtWeightList.Count > 0)
            {
                list.AddRange(gtWeightList);
            }
            if(list.Count >= request.PageSize)
            {
                return list;
            }
            // 若是不够 则查询权重等于0的数据 查询3被数据，用于随机返回
            var searchCount = (request.PageSize - list.Count) * 3;
            var eqWeightList = await TuanLocalCache<List<TuanOffer>>.Instance().GetCache($"{request.MallID}_{shopKey}_{searchCount}_gettuanlistbyeqweight", async () =>
            {
                return await GetTuanListByEqWeight(request,maxPageSize: searchCount);
            }, seconds: 300);
            if(eqWeightList != null && eqWeightList.Count > 0)
            {
                var needCount = request.PageSize - list.Count;
                var tuanList = GetRadomTuanList(list:eqWeightList,count:needCount);
                list.AddRange(tuanList);
            }

            return list;
        }
        #endregion

        #region 查询排序大于0的
        private async Task<List<TuanOffer>> GetTuanListByGtWeight(GetMarketRequest request)
        {
            return await _tuanRepository.GetConsumeCardList(mallID: request.MallID, shopIdList: request.ShopIdList, 0, pageIndex: request.PageIndex, pageSize: request.PageSize, isSearchWeight: 1);
        }
        #endregion

        #region 查询排序等于0的
        private async Task<List<TuanOffer>> GetTuanListByEqWeight(GetMarketRequest request,int maxPageSize)
        {
            return await _tuanRepository.GetConsumeCardList(mallID: request.MallID, shopIdList: request.ShopIdList, 0, pageIndex: request.PageIndex, pageSize: maxPageSize, isSearchWeight: 2);
        }
        #endregion

        #region 随机
        private List<TuanOffer> GetRadomTuanList(List<TuanOffer> list,int count)
        {
            if(count >= list.Count)
            {
                return list;
            }
            var tuanList = new List<TuanOffer>();
            Random random = new Random();
            while(tuanList.Count < count)
            {
                int index = random.Next(list.Count);
                tuanList.Add(list[index]);
                list.RemoveAt(index);
            }
            return tuanList;
        }
        #endregion

        #endregion

        private bool IsCanAdd(string article)
        {
            return article.Equals("本团购");
        }

        private GetConsumeCardListModel GetConsumeModel(TuanOffer tuan,List<Category> categories)
        {
            var article = "本团购";
            if (tuan.NeedMallCard)
            {
                if (tuan.MallCardTypes != null && tuan.MallCardTypes.Count > 0)
                    article += $"仅限:{string.Join(",", tuan.MallCardTypes.Select(o => o.Name).ToList())}会员领取";
            }
            if(tuan.BuyLimit>0)
            {
                article += (IsCanAdd(article)?"":"," + $"每位用户最多可购买{tuan.BuyLimit}份");
            }
            if (tuan.BuyLimitParams != null)
            {
                if(tuan.BuyLimitParams.DayBuyLimit > 0)
                {
                    article+= (IsCanAdd(article) ? "" : "," +$"每日可购买{tuan.BuyLimitParams.DayBuyLimit}份");
                }else if(tuan.BuyLimitParams.WeekBuyLimit > 0)
                {
                    article += (IsCanAdd(article) ? "" : "," +$"每周可购买{tuan.BuyLimitParams.WeekBuyLimit}份");
                }
                else if (tuan.BuyLimitParams.MonthBuyLimit > 0)
                {
                    article += (IsCanAdd(article) ? "" : "," +$"每月可购买{tuan.BuyLimitParams.MonthBuyLimit}份");
                }

                if (tuan.BuyLimitParams.SingleBuyLimit > 0)
                {
                    article += (IsCanAdd(article) ? "" : "," + $"单笔订单限购{tuan.BuyLimitParams.SingleBuyLimit}份");
                }
            }
            
            var categoryName = "";
            if(categories != null && categories.Count > 0)
            {
                var categoryEn = categories.Find(x => x.ID == tuan.CategoryId);
                if(categoryEn != null)
                {
                    categoryName = categoryEn.Name;
                }
            }
            return new GetConsumeCardListModel()
            {
                ActType = 3,
                ActID = tuan.ID,
                ActStatus = tuan.BeginTime > DateTime.Now ? 1 : 2,
                TuanType = tuan.Type.GetValue(),
                Name = tuan.Name,
                PayType = 2,// tuan.IsAllowScoreDeduct ? 3 : 2,
                ScribePrice = double.Parse(tuan.MarketPrice.ToString()),
                Amount = GetTuanAmount(tuan),
                Bonus = GetTuanBonus(tuan),
                StartTime = tuan.BeginTime.ToString("yyyy-MM-dd HH:mm:ss"),
                EndTime = tuan.EndTime.ToString("yyyy-MM-dd HH:mm:ss"),
                Url = GetTuanDetailUrl(tuan),
                Article = article,// tuanDetail != null ? tuanDetail.Detail : "",
                Pact = "",// tuanDetail != null ? tuanDetail.Readme : "",
                Photo = tuan.BigImage,
                PhotoForList = tuan.SmallImage,
                ScopeType = tuan.ScopeType,
                ShopIDList = tuan.ShopIDList,
                PromotionGroup = categoryName,
                Sort = tuan.Weight
            };
        }
        #endregion

        #region 名称+类型
        public async Task<GetRecommendPageListResponse> GetRecommendList(GetRecommendRequest request)
        {
            var result = new GetRecommendPageListResponse();
            if (request == null || request.MarketType < 3 || request.MarketType > 5 || request.MallID < 1)
            {
                return new GetRecommendPageListResponse
                {
                    Code = APIResponseCode.ParamsError.GetValue(),
                    Message = APIResponseCode.ParamsError.GetDesc()
                };
            }

            var requestKey = $"{request.MallID}_{request.MarketType}_{request.Name}_{request.PageIndex}_{request.PageSize}_getrecommendlist";
            var getRecommendListTuple = await TuanLocalCache<Tuple<List<TuanOffer>,long>>.Instance().GetCache(requestKey, async () =>
            {
                return await _tuanRepository.GetRecommendList(request.MallID, request.Name, request.MarketType, request.PageIndex, request.PageSize);
            }, seconds: 300);

            var list = new List<GetRecommendListItem>();
            if (getRecommendListTuple != null && getRecommendListTuple.Item1 != null && getRecommendListTuple.Item1.Count > 0)
            {
                foreach (var item in getRecommendListTuple.Item1)
                {
                    list.Add(new GetRecommendListItem()
                    {
                        ID = item.ID,
                        Name = item.Name,
                        MarketType = request.MarketType,
                        EffectTime = item.BeginTime.ToString("yyyy-MM-dd HH:mm:ss") + "~" + item.EndTime.ToString("yyyy-MM-dd HH:mm:ss")
                    });
                }
            }
            result.Data = new GetRecommendListResponse()
            {
                TotalCount=getRecommendListTuple.Item2,
                Items = list
            };
            return result;
        }
        #endregion

        #region Id集合查询
        public async Task<GetMarketListByIdListResponse> GetMarketListByIdList(GetMarketListByIdListRequest request)
        {
            var result = new GetMarketListByIdListResponse();
            var requestKey = $"{request.MallID}_{request.MarketType}_{request.Status}_{string.Join(",",request.IdList)}_getmarketlistbyidlist";
            var tuanList = await TuanLocalCache<List<TuanOffer>>.Instance().GetCache(requestKey, async () =>
            {
                return await _tuanRepository.GetListIdList(request.MallID, request.MarketType, request.IdList, request.Status);
            },300);
            var categoryList = await _categoryRepository.GetCategoryList(request.MallID);
            List<GetMarketListByIdListItem> list = new List<GetMarketListByIdListItem>();
            if (tuanList != null & tuanList.Count > 0)
            {
                // 由于TuanOff与TuanDetail主键一致
                var tuanIdList = tuanList.Select(o => o.ID).ToList();
                //var detailList = await _tuanDetailRepository.GetTuanDetailByIds(tuanIdList);
                foreach (var item in tuanList)
                {
                    //var detail = detailList.Find(x => x.ID == item.ID);
                    list.Add(GetTuanListByIdModel(item, categoryList));
                }
            }
            result.Data = list;
            return result;
        }

        private GetMarketListByIdListItem GetTuanListByIdModel(TuanOffer tuan, List<Category> categories)
        {
            var article = "本团购";
            if (tuan.NeedMallCard)
            {
                if (tuan.MallCardTypes != null && tuan.MallCardTypes.Count > 0)
                    article += $"仅限:{string.Join(",", tuan.MallCardTypes.Select(o => o.Name).ToList())}会员领取";
            }
            if (tuan.BuyLimit > 0)
            {
                article += (IsCanAdd(article) ? "" : "," + $"每位用户最多可购买{tuan.BuyLimit}份");
            }
            if (tuan.BuyLimitParams != null)
            {
                if (tuan.BuyLimitParams.DayBuyLimit > 0)
                {
                    article += (IsCanAdd(article) ? "" : "," + $"每日可购买{tuan.BuyLimitParams.DayBuyLimit}份");
                }
                else if (tuan.BuyLimitParams.WeekBuyLimit > 0)
                {
                    article += (IsCanAdd(article) ? "" : "," + $"每周可购买{tuan.BuyLimitParams.WeekBuyLimit}份");
                }
                else if (tuan.BuyLimitParams.MonthBuyLimit > 0)
                {
                    article += (IsCanAdd(article) ? "" : "," + $"每月可购买{tuan.BuyLimitParams.MonthBuyLimit}份");
                }

                if (tuan.BuyLimitParams.SingleBuyLimit > 0)
                {
                    article += (IsCanAdd(article) ? "" : "," + $"单笔订单限购{tuan.BuyLimitParams.SingleBuyLimit}份");
                }
            }

            var categoryName = "";
            if (categories != null && categories.Count > 0)
            {
                var categoryEn = categories.Find(x => x.ID == tuan.CategoryId);
                if (categoryEn != null)
                {
                    categoryName = categoryEn.Name;
                }
            }
            return new GetMarketListByIdListItem()
            {
                ActType = 3,
                ActID = tuan.ID,
                ActStatus = tuan.BeginTime > DateTime.Now ? 1 : 2,
                TuanType = tuan.Type.GetValue(),
                Name = tuan.Name,
                PayType = 2,// tuan.IsAllowScoreDeduct ? 3 : 2,
                ScribePrice = double.Parse(tuan.MarketPrice.ToString()),
                Amount = GetTuanAmount(tuan),
                Bonus = GetTuanBonus(tuan),
                StartTime = tuan.BeginTime.ToString("yyyy-MM-dd HH:mm:ss"),
                EndTime = tuan.EndTime.ToString("yyyy-MM-dd HH:mm:ss"),
                Url = GetTuanDetailUrl(tuan),
                Article = article,// tuanDetail != null ? tuanDetail.Detail : "",
                Pact = "",// tuanDetail != null ? tuanDetail.Readme : "",
                Photo = tuan.BigImage,
                PhotoForList = tuan.SmallImage,
                ScopeType = tuan.ScopeType,
                ShopIDList = tuan.ShopIDList,
                PromotionGroup = categoryName,
                Sort = tuan.Weight,
                Status = tuan.Status.GetValue()
            };
        }
        #endregion
    }
}
