using Mc.ClientUser.Service.ContractModel;
using Mc.Coupon.API.ContractModel;
using Mc.Mall.Code;
using Mc.Mall.Enum;
using Mc.Promotion.ActivityEntity;
using Mc.Promotion.Repository;
using Mc.Promotion.Service.CacheUtil;
using Mc.Promotion.Service.ContractModel.Activity.Model;
using Mc.Promotion.Service.ContractModel.Activity.Param;
using Mc.PromotionMQ.Client.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ActPromotion = Mc.Promotion.ActivityEntity.Promotion;

namespace Mc.Promotion.Service
{
    /// <summary>
    /// 促销业务
    /// </summary>
    public class MarketService
    {
        #region 仓储与构造
        /// <summary>
        /// 活动仓储
        /// </summary>
        private readonly ActivityRepo activityRepo;
        private readonly PromotionCategoryRepo ptRepo;
        private readonly PromotionOrderRepo orderRepo;
        public MarketService(ActivityRepo activityRepo, PromotionCategoryRepo ptRepo, PromotionOrderRepo orderRepo)
        {
            this.activityRepo = activityRepo;
            this.ptRepo = ptRepo;
            this.orderRepo = orderRepo;
        }
        #endregion

        #region 根据商场ID或商户ID集合 查询开启了适用范围的有效活动优惠数据
        /// <summary>
        /// 根据商场ID或商户ID集合 查询开启了适用范围的有效活动优惠数据
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="usedForType">促销类型[1、活动；2、优惠]</param>
        /// <param name="shopIdList">商户集合</param>
        /// <param name="sortType">排序</param>
        /// <param name="pageIndex">第几页</param>
        /// <param name="pageSize">每页</param>
        /// <returns></returns>
        public async Task<MarketResponse> GetMarketList(GetMarketRequest request, string doMain)
        {
            var result = new MarketResponse();
            var marketList = new List<MarketModel>();
            var tupleItem = await activityRepo.GetMarketList(mallID: request.MallID, marketType: request.MarketType,name:request.Name, shopIdList: request.ShopIdList,
                                                        sortType: 0, pageIndex: request.PageIndex, pageSize: request.PageSize);
            var list = tupleItem.Item1;
            var dataModel = new MarketModelItem();
            dataModel.TotalCount = 0;
            if (list == null || list.Count < 1)
            {
                result.Data = dataModel;
                return result;
            }
            foreach (var item in list)
            {
                marketList.Add(ChangePromotion(promotion: item, actType: request.MarketType, doMain: doMain));
            }
            dataModel.MarketModels = marketList;
            dataModel.TotalCount = tupleItem.Item2;
            result.Data = dataModel;
            return result;
        }

        private MarketModel ChangePromotion(ActPromotion promotion, int actType, string doMain)
        {
            if (promotion.UsedForType == PromotionUsedForType.Activity)
            {
                var memberLimitStr = GetMemberLimit(promotion);
                return new MarketModel()
                {
                    ActType = actType,
                    ActID = promotion.ID,
                    Name = promotion.Name,
                    PayType = actType == 1 ? ((int)promotion.PayType) : 0,
                    Amount = actType == 1 ? promotion.PayAmount : 0,
                    Bonus = actType == 1 ? promotion.DeductionBonus : 0,
                    StartTime = promotion.StartTime.ToString("yyyy-MM-dd HH:mm:ss"),
                    EndTime = promotion.EndTime.ToString("yyyy-MM-dd HH:mm:ss"),
                    Url = GetUrl(actType: actType, mallID: promotion.MallID, doMain: doMain, marketID: promotion.ID),
                    Photo = promotion.Photo,
                    ActStatus = (!promotion.IsNeedSign && promotion.StartTime > DateTime.Now || (promotion.IsNeedSign && promotion.StartTime > DateTime.Now && promotion.SignStartTime > DateTime.Now)) ? 1 : 2,
                    ScopeType = promotion.ScopeType,
                    ShopIdList = promotion.ShopIDList,
                    TotalCount = promotion.RewardPlanList!=null && promotion.RewardPlanList.Count == 1 ? promotion.RewardPlanList[0].UseNumber : 0,
                    MemberLimitStr = memberLimitStr,
                    PhotoForList = promotion.PhotoForList
                };
            }
            else
            {
                return new MarketModel()
                {
                    ActType = actType,
                    ActID = promotion.ID,
                    Name = promotion.Name,
                    PayType = 0,
                    Amount = 0,
                    Bonus = 0,
                    StartTime = promotion.StartTime.ToString("yyyy-MM-dd HH:mm:ss"),
                    EndTime = promotion.EndTime.ToString("yyyy-MM-dd HH:mm:ss"),
                    Url = GetUrl(actType: actType, mallID: promotion.MallID, doMain: doMain, marketID: promotion.ID),
                    Photo = promotion.Photo,
                    ActStatus = promotion.StartTime > DateTime.Now ? 1 : 2,
                    ScopeType = promotion.ScopeType,
                    ShopIdList = promotion.ShopIDList,
                    PhotoForList = promotion.PhotoForList
                };
            }
        }

        /// <summary>
        /// 获取详情地址
        /// </summary>
        /// <param name="actType"></param>
        /// <param name="mallID"></param>
        /// <param name="doMain"></param>
        /// <param name="marketID"></param>
        /// <returns></returns>
        private string GetUrl(int actType, long mallID, string doMain, long marketID)
        {
            if (actType == 1)
            {
                return $"https://m{doMain}.mallcoo.cn/a/hui/{mallID}/activity/detailV2?id={marketID}";
            }
            else
            {
                return $"https://m{doMain}.mallcoo.cn/a/hui/{mallID}/promotion/detail?id={marketID}";
            }
        }

        #endregion

        #region 查询是否存在有效活动
        /// <summary>
        /// 查询是否存在有效活动
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<HasMarketResponse> GetIsHasMarket(GetIsHasMarketRequest request)
        {
            var result = new HasMarketResponse();
            var model = new MarketItem();
            var isExists = await activityRepo.GetIsHasMarket(mallID: request.MallID, marketType: request.MarketType, shopIdList: request.ShopIdList);
            model.IsHasMarket = isExists;
            result.Data = model;
            return result;
        }

        #endregion

        #region 根据优惠发放口令查询优惠
        /// <summary>
        /// 根据优惠发放口令查询优惠基本信息列表（最多10条）
        /// </summary>
        /// <param name="request">入参（商场ID + 优惠发放口令）</param>
        /// <returns>优惠基本信息列表</returns>
        public async Task<GetPromotionByGrantCodeResponse> GetPromotionByGrantCode(GetPromotionByGrantCodeRequest request)
        {
            var result = new GetPromotionByGrantCodeResponse();
            if (request == null || request.MallID < 1 || string.IsNullOrWhiteSpace(request.GrantCode))
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            var list = await activityRepo.GetPromotionListByGrantCode(mallID: request.MallID, grantCode: request.GrantCode.Trim(), limit: 10);
            var data = new List<GetPromotionByGrantCodeItem>();
            if (list != null && list.Count > 0)
            {
                foreach (var p in list)
                {
                    data.Add(new GetPromotionByGrantCodeItem
                    {
                        ID = p.ID,
                        Name = p.Name,
                        Photo = p.Photo,
                        StartTime = p.StartTime.ToString("yyyy-MM-dd HH:mm:ss"),
                        EndTime = p.EndTime.ToString("yyyy-MM-dd HH:mm:ss"),
                        CategoryID = p.CategoryID,
                        CategoryName = p.CategoryName,
                        SubCategoryID = p.SubCategoryID,
                        SubCategoryName = p.SubCategoryName
                    });
                }
            }
            result.Data = data;
            return result;
        }
        #endregion


        #region 查询卡片列表
        /// <summary>
        /// 查询卡片列表
        /// </summary>
        /// <param name="request">入参</param>
        /// <param name="doMain"></param>
        /// <returns></returns>
        public async Task<GetConsumeCardListResponse> GetConsumeCardList(GetMarketRequest request, string doMain)
        {
            var result = new GetConsumeCardListResponse();
            var marketList = new List<GetConsumeCardListModel>();
            /*var list = await activityRepo.GetConsumeCardList(mallID: request.MallID, marketType: request.MarketType, shopIdList: request.ShopIdList,
                                                             sortType: 0, pageIndex: request.PageIndex, pageSize: request.PageSize);*/
            var tupItem = await HuiLocalCache<Tuple<List<long>, List<long>>>.Instance().GetCache($"{request.MallID}_{request.MarketType}_GetCategoryList", async () =>
            {
                return await GetCategoryList(mallId: request.MallID, type: request.MarketType);
            }, seconds: 120);

            var shopKey = request.ShopIdList.Count > 0 ? string.Join(',', request.ShopIdList) : "0";
            var list = await HuiLocalCache<List<ActPromotion>>.Instance().GetCache($"{request.MallID}_{request.MarketType}_{shopKey}_getstatisticslist", async () =>
            {
                return await GetStatisticsList(request: request,categoryIdList:tupItem.Item1,subCategoryIdList:tupItem.Item2);
            },600);
            foreach (var item in list)
            {
                marketList.Add(GetModel(promotion: item, actType: request.MarketType, doMain: doMain));
            }
            result.Data = marketList;
            return result;
        }
        private async Task<Tuple<List<long>, List<long>>> GetCategoryList(long mallId, int type)
        {
            var categoryList = await ptRepo.GetCategoryList(mallId: mallId, type: type);
            var categoryIdList = new List<long>();
            var subCategoryIdList = new List<long>();
            if (categoryList != null && categoryList.Count > 0)
            {
                categoryIdList = categoryList.FindAll(x => x.Level == 1).Select(o => o.ID).ToList();
                var subList = categoryList.FindAll(x => x.Level == 2);
                if (subList != null && subList.Count > 0)
                {
                    subCategoryIdList = subList.Select(o => o.ID).ToList();
                }
            }
            categoryIdList.Add(0); // 未选择时
            subCategoryIdList.Add(0); // 未选择时
            return new Tuple<List<long>, List<long>>(categoryIdList, subCategoryIdList);
        }

        private GetConsumeCardListModel GetModel(ActPromotion promotion, int actType, string doMain)
        {
            var article = "";
            if (actType == 1)
            {
                #region 拼接会员等级
                if (promotion.IsNeedCardType)
                {
                    article += $"本活动仅限:{promotion.MallCardTypeName}";
                    if (article.EndsWith(","))
                    {
                        article = article.Substring(0, article.Length - 1);
                    }
                }
                if (promotion.IsIncludeVipCard)
                {
                    try
                    {
                        var vipResponse = Mc.MemberPro.Service.Client.APIClient.GetInstance.GetConfigByMallID(
                            new MemberPro.ContractModel.Service.V1.MemberPlus.GetConfigByMallIDRequest()
                            {
                                MallID = promotion.MallID
                            });
                        if (vipResponse.Code == 1)
                        {
                            if (string.IsNullOrEmpty(article))
                            {
                                article = $"本活动限:{vipResponse.Data.Name}";
                            }
                            else
                            {
                                article += $";:{vipResponse.Data.Name}";
                            }
                        }
                    }
                    catch
                    {

                    }
                }
                if (!string.IsNullOrEmpty(article))
                {
                    article += "可报名参与";
                }
                if(promotion.IsNeedSign && promotion.SessionType == PromotionSessionType.Multi && promotion.IsSignLimit.HasValue && promotion.IsSignLimit.Value)
                {
                    if (string.IsNullOrEmpty(article))
                    {
                        article = $"每位用户最多可报名{(promotion.SignLimitCount.HasValue? promotion.SignLimitCount.Value:999)}人次";
                    }
                    else
                    {
                        article += $",每位用户最多可报名{(promotion.SignLimitCount.HasValue ? promotion.SignLimitCount.Value : 999)}人次";
                    }

                    if(promotion.SingleSignCount.HasValue && promotion.SingleSignCount.Value > 0)
                    {
                        article += $",每位用户单个场次最多可报名{promotion.SingleSignCount.Value}人次";
                    }
                    else
                    {
                        var signLimitCount = promotion.SignLimitCount.HasValue ? promotion.SignLimitCount.Value : 999;
                        var singleCount = Math.Min(signLimitCount, 99);
                        article += $",每位用户单个场次最多可报名{singleCount}人次";
                    }
                }
                #endregion

                var memberLimitStr = GetMemberLimit(promotion);
                return new GetConsumeCardListModel()
                {
                    ActType = actType,
                    ActID = promotion.ID,
                    Name = promotion.Name,
                    PayType = actType == 1 ? ((int)promotion.PayType) : 0,
                    Amount = actType == 1 ? promotion.PayAmount : 0,
                    Bonus = actType == 1 ? promotion.DeductionBonus : 0,
                    ActStatus = (!promotion.IsNeedSign && promotion.StartTime > DateTime.Now || (promotion.IsNeedSign && promotion.StartTime > DateTime.Now && promotion.SignStartTime > DateTime.Now)) ? 1 : 2,
                    StartTime = promotion.StartTime.ToString("yyyy-MM-dd HH:mm:ss"),
                    EndTime = promotion.EndTime.ToString("yyyy-MM-dd HH:mm:ss"),
                    Url = GetUrl(actType: actType, mallID: promotion.MallID, doMain: doMain, marketID: promotion.ID),
                    Article = article,//promotion.Article,
                    Pact = "",// promotion.Pact,
                    Photo = promotion.Photo,
                    PhotoForList = promotion.PhotoForList,
                    ScopeType = promotion.ScopeType,
                    ShopIdList = promotion.ShopIDList,
                    PromotionGroup = promotion.CategoryName,
                    Sort = promotion.Rank,
                    MemberLimitStr = memberLimitStr,
                    TotalCount = (promotion.UsedForType == PromotionUsedForType.Activity && promotion.RewardPlanList != null && promotion.RewardPlanList.Count == 1) ? promotion.RewardPlanList[0].UseNumber : 0
                };
            }
            else
            {
                #region 拼接会员等级数据
                if (promotion.IsNeedCardType && promotion.MemberLimit != null)
                {
                    article += $"本优惠仅限:{promotion.MemberLimit.MallCardTypeName}";
                    if (article.EndsWith(","))
                    {
                        article = article.Substring(0, article.Length - 1);
                    }
                }
                if (promotion.VipCardTypeIDList != null && promotion.VipCardTypeIDList.Count > 0)
                {
                    if (string.IsNullOrEmpty(article))
                    {
                        article = $"本优惠仅限:{promotion.VipCardTypeName}";
                    }
                    else
                    {
                        article += $";付费会员:{promotion.VipCardTypeName}";
                    }
                }
                if (article.EndsWith(","))
                {
                    article = article.Substring(0, article.Length - 1);
                }
                if (!string.IsNullOrEmpty(article))
                {
                    article += "会员领取";
                }
                #endregion
                return new GetConsumeCardListModel()
                {
                    ActType = actType,
                    ActID = promotion.ID,
                    Name = promotion.Name,
                    PayType = 0,
                    Amount = 0,
                    Bonus = 0,
                    ActStatus = promotion.StartTime > DateTime.Now ? 1 : 2,
                    StartTime = promotion.StartTime.ToString("yyyy-MM-dd HH:mm:ss"),
                    EndTime = promotion.EndTime.ToString("yyyy-MM-dd HH:mm:ss"),
                    Url = GetUrl(actType: actType, mallID: promotion.MallID, doMain: doMain, marketID: promotion.ID),
                    Article = article,//promotion.Article,
                    Pact = "",// promotion.Pact,
                    Photo = promotion.Photo,
                    PhotoForList = promotion.PhotoForList,
                    ScopeType = promotion.ScopeType,
                    ShopIdList = promotion.ShopIDList,
                    PromotionGroup = promotion.CategoryName,
                    Sort = promotion.Rank
                };
            }
        }
        #endregion

        #region 拼接活动会员限制
        private string GetMemberLimit(ActPromotion promotion)
        {
            var article = "";
            #region 拼接会员等级
            if (promotion.IsNeedCardType)
            {
                article += $"{promotion.MallCardTypeName}";
                if (article.EndsWith(","))
                {
                    article = article.Substring(0, article.Length - 1);
                }
            }
            if (promotion.IsIncludeVipCard)
            {
                try
                {
                    var vipResponse = Mc.MemberPro.Service.Client.APIClient.GetInstance.GetConfigByMallID(
                        new MemberPro.ContractModel.Service.V1.MemberPlus.GetConfigByMallIDRequest()
                        {
                            MallID = promotion.MallID
                        });
                    if (vipResponse.Code == 1)
                    {
                        if (string.IsNullOrEmpty(article))
                        {
                            article = $"{vipResponse.Data.Name}";
                        }
                        else
                        {
                            article += $";{vipResponse.Data.Name}";
                        }
                    }
                }
                catch
                {

                }
            }
           
            #endregion
            return article;
        }
        #endregion 

        #region 查询推荐活动
        public async Task<GetRecommendPageListResponse> GetRecommendList(GetRecommendRequest request)
        {
            var tupItem = await HuiLocalCache<Tuple<List<long>, List<long>>>.Instance().GetCache($"{request.MallID}_{request.MarketType}_GetCategoryList", async () =>
            {
                return await GetCategoryList(mallId: request.MallID, type: request.MarketType);
            }, seconds: 120);
            var listTuple = await GetCacheRecommentList(request: request, categoryIdList: tupItem.Item1, subCategoryIdList: tupItem.Item2);
            var result = new GetRecommendPageListResponse();
            var recommendList = new List<GetRecommendListItem>();
            if (listTuple != null && listTuple.Item1!= null && listTuple.Item1.Count > 0)
            {
                foreach(var item in listTuple.Item1)
                {
                    var model = new GetRecommendListItem()
                    {
                       MarketType = request.MarketType,
                       ID = item.ID,
                       Name = item.Name,
                       EffectTime = item.StartTime.ToString("yyyy-MM-dd HH:mm:ss")+"~"+item.EndTime.ToString("yyyy-MM-dd HH:mm:ss")
                    };
                    recommendList.Add(model);
                }
            }
            result.Data = new GetRecommendListResponse()
            {
                TotalCount = listTuple.Item2,
                Items = recommendList
            };
            return result;
        }
        #endregion

        #region 根据Id集合查询有效的活动
        private async Task<List<GetMarketListByIdListItem>> GetMarketListByIdList(long mallID, int status, MarketListItem marketItem, string doMain)
        {
            var cardListModelList = new List<GetMarketListByIdListItem>();
            var tupItem = await HuiLocalCache<Tuple<List<long>, List<long>>>.Instance().GetCache($"{mallID}_{marketItem.MarketType}_GetCategoryList", async () =>
            {
                return await GetCategoryList(mallId: mallID, type: marketItem.MarketType);
            }, seconds: 120);
            var list = await GetMarketListByIdModelList(mallID:mallID,status:status,idList:marketItem.IdList,marketItem:marketItem, categoryIdList: tupItem.Item1, subCategoryIdList: tupItem.Item2);
            if(list != null && list.Count > 0)
            {
                foreach(var item in list)
                {
                    cardListModelList.Add(GetIdListModel(promotion: item, actType: marketItem.MarketType, doMain: doMain));
                }
            }
            return cardListModelList;
        }
        #endregion

        #region 拆分查询
        public async Task<GetMarketListByIdListResponse> GetGetMarketItemList(GetMarketListByIdListRequest request, string doMain)
        {
            var result = new GetMarketListByIdListResponse();
            var cardListModelList = new List<GetMarketListByIdListItem>();
            if (request.MarketItemList.Count > 0)
            {
                foreach(var item in request.MarketItemList)
                {
                    var list = await GetMarketListByIdList(mallID: request.MallID, status: request.Status, marketItem: item, doMain: doMain);
                    if(list!=null && list.Count > 0)
                    {
                        cardListModelList.AddRange(list);
                    }
                }
            }
            result.Data = cardListModelList;
            return result;
        }
        #endregion

        #region 查询报名记录
        /// <summary>
        /// 查询用户报名记录列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetSignListResponse> GetSignList(GetSignListRequest request)
        {
            var result = new GetSignListResponse();
            if(request == null || request.MallID < 1 || request.UserID < 1)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            var orderList = await orderRepo.GetOrderListV2(mallId: request.MallID, userId: request.UserID, searchType: request.SearchType, pageIndex: request.PageIndex, pageSize: request.PageSize);
            List<ActPromotion> actList = new List<ActPromotion>();
            if(orderList != null && orderList.Count > 0)
            {
                var actIdList = orderList.Select(x => x.PromotionID).ToList();
                actList = await activityRepo.GetByIDList(mallID: request.MallID, idList: actIdList);
            }
            result.Data = GetSignModelList(orderList: orderList, promotionList: actList);
            return result;
        }

        #endregion

        #region 

        private List<GetSignListItem> GetSignModelList(List<PromotionOrder> orderList, List<ActPromotion> promotionList)
        {
            var list = new List<GetSignListItem>();
            if (promotionList == null)
            {
                promotionList = new List<ActPromotion>();
            }
            DateTime currentTime = DateTime.Now.AddSeconds(1);
            GetSignListItem signModel;
            foreach (var item in orderList)
            {
                signModel = new GetSignListItem();
                signModel.OrderID = item.ID;
                signModel.SessionID = item.SessionID;
                signModel.MallID = item.MallID;
                signModel.PromotionID = item.PromotionID;
                signModel.OrderTime = item.CreateTime;
                var promotionEn = promotionList.Find(o => o.ID == item.PromotionID);
                if (promotionEn != null)
                {
                    var choiseSessionCount = 1;
                    if (item.SignSessions != null && item.SignSessions.Count > 0)
                    {
                        choiseSessionCount = item.SignSessions.Sum(x => x.Count);
                    }
                    signModel.PromotionName = promotionEn.Name;
                    signModel.PayType = item.PayType.GetValue();
                    signModel.PayAmount = Math.Round(promotionEn.PayAmount * choiseSessionCount, 2);
                    signModel.PayBonus = promotionEn.DeductionBonus * choiseSessionCount;
                    signModel.Photo = GetSmallImg(promotionEn: promotionEn);
                }

                #region 报名状态
                if (item.OrderStatus == PromotionOrderStatus.AuditSuccess)
                {
                    signModel.SignStatus = 1;
                }
                else
                {
                    signModel.SignStatus = 2;
                }
                #endregion

                #region 订单状态

                if (item.PayStatus == PromotionPayState.Watting)
                {
                    signModel.OrderStatus = 1;
                }
                else if (item.SignStatus == PromotionSignStatus.UnAudited)
                {
                    signModel.OrderStatus = 2;
                }
                else if (item.SignStatus == PromotionSignStatus.SignSuccess)
                {
                    signModel.OrderStatus = 3;
                    if (item.IsRefundRejection)
                    {
                        signModel.OrderStatus = 8;
                    }
                }
                else if (item.IsAudit == true && item.OrderStatus == PromotionOrderStatus.AuditFaile)
                {
                    //报名不通过置为报名失败
                    signModel.OrderStatus = 4;
                }
                else if (item.OrderStatus == PromotionOrderStatus.Expired)
                {
                    signModel.OrderStatus = 6;
                }
                else if (item.OrderStatus == PromotionOrderStatus.AuditFaile)
                {
                    signModel.OrderStatus = 4;
                }
                else
                {
                    signModel.OrderStatus = 6;
                }
                if (item.RefundStatus == PromotionRefundStatus.RefundAudit)
                {
                    signModel.OrderStatus = 7;
                }
                if (item.IsNotPayToCancel)
                {
                    signModel.OrderStatus = 6;
                }
                #endregion

                list.Add(signModel);
            }

            return list;
        }
        private string GetSmallImg(ActPromotion promotionEn)
        {
            // 只要传了小图就返回小图
            return string.IsNullOrWhiteSpace(promotionEn.PhotoForList) ? promotionEn.Photo : promotionEn.PhotoForList;
        }
        #endregion


        #region 私有

        #region Id集合查询
        private GetMarketListByIdListItem GetIdListModel(ActPromotion promotion, int actType, string doMain)
        {
            var article = "";
            if (actType == 1)
            {
                #region 拼接会员等级
                if (promotion.IsNeedCardType)
                {
                    article += $"本活动仅限:{promotion.MallCardTypeName}";
                    if (article.EndsWith(","))
                    {
                        article = article.Substring(0, article.Length - 1);
                    }
                }
                if (promotion.IsIncludeVipCard)
                {
                    try
                    {
                        var vipResponse = Mc.MemberPro.Service.Client.APIClient.GetInstance.GetConfigByMallID(
                            new MemberPro.ContractModel.Service.V1.MemberPlus.GetConfigByMallIDRequest()
                            {
                                MallID = promotion.MallID
                            });
                        if (vipResponse.Code == 1)
                        {
                            if (string.IsNullOrEmpty(article))
                            {
                                article = $"本活动限:{vipResponse.Data.Name}";
                            }
                            else
                            {
                                article += $";:{vipResponse.Data.Name}";
                            }
                        }
                    }
                    catch
                    {

                    }
                }
                if (!string.IsNullOrEmpty(article))
                {
                    article += "可报名参与";
                }
                if (promotion.IsNeedSign && promotion.SessionType == PromotionSessionType.Multi && promotion.IsSignLimit.HasValue && promotion.IsSignLimit.Value)
                {
                    if (string.IsNullOrEmpty(article))
                    {
                        article = $"每位用户最多可报名{(promotion.SignLimitCount.HasValue ? promotion.SignLimitCount.Value : 99)}人次";
                    }
                    else
                    {
                        article += $",每位用户最多可报名{(promotion.SignLimitCount.HasValue ? promotion.SignLimitCount.Value : 999)}人次";
                    }

                    if (promotion.SingleSignCount.HasValue && promotion.SingleSignCount.Value > 0)
                    {
                        article += $",每位用户单个场次最多可报名{promotion.SingleSignCount.Value}人次";
                    }
                    else
                    {
                        var signLimitCount = promotion.SignLimitCount.HasValue ? promotion.SignLimitCount.Value : 999;
                        var singleCount = Math.Min(signLimitCount, 99);
                        article += $",每位用户单个场次最多可报名{singleCount}人次";
                    }
                }
                #endregion

                return new GetMarketListByIdListItem()
                {
                    ActType = actType,
                    ActID = promotion.ID,
                    Name = promotion.Name,
                    PayType = actType == 1 ? ((int)promotion.PayType) : 0,
                    Amount = actType == 1 ? promotion.PayAmount : 0,
                    Bonus = actType == 1 ? promotion.DeductionBonus : 0,
                    ActStatus = (!promotion.IsNeedSign && promotion.StartTime > DateTime.Now || (promotion.IsNeedSign && promotion.StartTime > DateTime.Now && promotion.SignStartTime > DateTime.Now)) ? 1 : 2,
                    StartTime = promotion.StartTime.ToString("yyyy-MM-dd HH:mm:ss"),
                    EndTime = promotion.EndTime.ToString("yyyy-MM-dd HH:mm:ss"),
                    Url = GetUrl(actType: actType, mallID: promotion.MallID, doMain: doMain, marketID: promotion.ID),
                    Article = article,//promotion.Article,
                    Pact = "",// promotion.Pact,
                    Photo = promotion.Photo,
                    PhotoForList = promotion.PhotoForList,
                    ScopeType = promotion.ScopeType,
                    ShopIdList = promotion.ShopIDList,
                    PromotionGroup = promotion.CategoryName,
                    Sort = promotion.Rank,
                    Status = promotion.Status == Status.Normal ? 1 : (promotion.Status == Status.Freezed ? 0 : -1),
                };
            }
            else
            {
                #region 拼接会员等级数据
                if (promotion.IsNeedCardType && promotion.MemberLimit != null)
                {
                    article += $"本优惠仅限:{promotion.MemberLimit.MallCardTypeName}";
                    if (article.EndsWith(","))
                    {
                        article = article.Substring(0, article.Length - 1);
                    }
                }
                if (promotion.VipCardTypeIDList != null && promotion.VipCardTypeIDList.Count > 0)
                {
                    if (string.IsNullOrEmpty(article))
                    {
                        article = $"本优惠仅限:{promotion.VipCardTypeName}";
                    }
                    else
                    {
                        article += $";付费会员:{promotion.VipCardTypeName}";
                    }
                }
                if (article.EndsWith(","))
                {
                    article = article.Substring(0, article.Length - 1);
                }
                if (!string.IsNullOrEmpty(article))
                {
                    article += "会员领取";
                }
                #endregion

                return new GetMarketListByIdListItem()
                {
                    ActType = actType,
                    ActID = promotion.ID,
                    Name = promotion.Name,
                    PayType = 0,
                    Amount = 0,
                    Bonus = 0,
                    ActStatus = promotion.StartTime > DateTime.Now ? 1 : 2,
                    StartTime = promotion.StartTime.ToString("yyyy-MM-dd HH:mm:ss"),
                    EndTime = promotion.EndTime.ToString("yyyy-MM-dd HH:mm:ss"),
                    Url = GetUrl(actType: actType, mallID: promotion.MallID, doMain: doMain, marketID: promotion.ID),
                    Article = article,//promotion.Article,
                    Pact = "",// promotion.Pact,
                    Photo = promotion.Photo,
                    PhotoForList = promotion.PhotoForList,
                    ScopeType = promotion.ScopeType,
                    ShopIdList = promotion.ShopIDList,
                    PromotionGroup = promotion.CategoryName,
                    Sort = promotion.Rank,
                    Status = promotion.Status == Status.Normal ? 1 : (promotion.Status == Status.Freezed ? 0 : -1),
                };
            }
        }
        #endregion

        #region Id集合查询具体数据
        private async Task<List<ActPromotion>> GetMarketListByIdModelList(long mallID, int status,List<long> idList, MarketListItem marketItem, List<long> categoryIdList, List<long> subCategoryIdList)
        {
            var getRecommentListKey = $"{mallID}_{marketItem.MarketType}_{status}_{string.Join(",", idList)}_GetMarketListByIdFromCache";
            var getRecommentList = await HuiLocalCache<List<ActPromotion>>.Instance().GetCache(getRecommentListKey, async () =>
            {
                return await activityRepo.GetListIdList(mallID: mallID, marketType: marketItem.MarketType, idList: idList, categoryIdList: categoryIdList, subCategoryIdList: subCategoryIdList,status: status);
            }, seconds: 300);
            return getRecommentList;
        }
        #endregion

        #region 查询推荐列表
        private async Task<Tuple<List<ActPromotion>,long>> GetCacheRecommentList(GetRecommendRequest request, List<long> categoryIdList, List<long> subCategoryIdList)
        {
            var getRecommentListKey = $"{request.MallID}_{request.MarketType}_{request.Name}_{request.PageIndex}_{request.PageSize}_GetCacheRecommentList1";
            var getRecommentList = await HuiLocalCache<Tuple<List<ActPromotion>, long>>.Instance().GetCache(getRecommentListKey, async () =>
            {
                return await activityRepo.GetRecommendList(mallID: request.MallID, marketType: request.MarketType,name:request.Name, categoryIdList: categoryIdList, subCategoryIdList: subCategoryIdList, pageIndex: request.PageIndex, pageSize: request.PageSize);
            }, seconds: 300);
            return getRecommentList;
        }
        #endregion

        #region 综合查询
        /// <summary>
        /// 经过咨询zzw，无须关注分页
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        private async Task<List<ActPromotion>> GetStatisticsList(GetMarketRequest request, List<long> categoryIdList, List<long> subCategoryIdList)
        {
            var list = new List<ActPromotion>();
            var shopKey = request.ShopIdList.Count > 0 ? string.Join(',', request.ShopIdList) : "0";
            var gtRankList = await HuiLocalCache<List<ActPromotion>>.Instance().GetCache($"{request.MallID}_{request.MarketType}_{shopKey}_gtrankList", async () =>
            {
                return await GetActPromotionListByGtRank(request: request,categoryIdList:categoryIdList,subCategoryIdList:subCategoryIdList);
            }, seconds: 300);
            if(gtRankList != null && gtRankList.Count> 0)
            {
                list.AddRange(gtRankList);
            }
            if(list.Count >= request.PageSize)
            {
                return list;
            }
            // 若是不够 则查询权重等于0的数据 查询3被数据，用于随机返回
            var searchCount = (request.PageSize - list.Count) * 3;
            var eqRankList = await HuiLocalCache<List<ActPromotion>>.Instance().GetCache($"{request.MallID}_{request.MarketType}_{shopKey}_eqrankList", async () =>
            {
                return await GetActPromotionListByEqRank(request: request, maxPageSize: searchCount,categoryIdList:categoryIdList,subCategoryIdList:subCategoryIdList);
            }, seconds: 300);
            if(eqRankList!= null && eqRankList.Count> 0)
            {
                // 需要数量
                var needCount = request.PageSize - list.Count;
                var actList = GetRadomActList(list: eqRankList, count: needCount);
                list.AddRange(actList);
            }
            return list;
        }

        #endregion

        #region 查询权重的数据
        /// <summary>
        /// 查询权重大于0的数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        private async Task<List<ActPromotion>> GetActPromotionListByGtRank(GetMarketRequest request, List<long> categoryIdList, List<long> subCategoryIdList)
        {
            return await activityRepo.GetConsumeCardList(mallID: request.MallID, marketType: request.MarketType, categoryIdList: categoryIdList, subCategoryIdList: subCategoryIdList, shopIdList: request.ShopIdList,
                                                             sortType: 0, pageIndex: request.PageIndex, pageSize: request.PageSize, isSearchRank: 1);
        }
        #endregion

        #region 查询权重等于0的数据
        /// <summary>
        /// 查询权重等于0的数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        private async Task<List<ActPromotion>> GetActPromotionListByEqRank(GetMarketRequest request,int maxPageSize, List<long> categoryIdList, List<long> subCategoryIdList)
        {
            return await activityRepo.GetConsumeCardList(mallID: request.MallID, marketType: request.MarketType, categoryIdList: categoryIdList, subCategoryIdList: subCategoryIdList, shopIdList: request.ShopIdList,
                                                             sortType: 0, pageIndex: request.PageIndex, pageSize: maxPageSize, isSearchRank: 2);
        }
        #endregion

        /// <summary>
        /// 获取活动优惠列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        private async Task<List<ActPromotion>> GetCacheList(GetMarketRequest request, List<long> categoryIdList, List<long> subCategoryIdList)
        {
            var list = await activityRepo.GetConsumeCardList(mallID: request.MallID, marketType: request.MarketType,categoryIdList:categoryIdList,subCategoryIdList:subCategoryIdList, shopIdList: request.ShopIdList,
                                                             sortType: 0, pageIndex: request.PageIndex, pageSize: request.PageSize);

            return list;
        }
        #endregion

        #region 随机获取数据
        private List<ActPromotion> GetRadomActList(List<ActPromotion> list,int count)
        {
            if (count >= list.Count)
                return list;
            var actList = new List<ActPromotion>();
            Random random = new Random();
            while (actList.Count < count)
            {
                int index = random.Next(list.Count);
                actList.Add(list[index]);
                list.RemoveAt(index);
            }
            return actList;
        }
        #endregion

    }
}
