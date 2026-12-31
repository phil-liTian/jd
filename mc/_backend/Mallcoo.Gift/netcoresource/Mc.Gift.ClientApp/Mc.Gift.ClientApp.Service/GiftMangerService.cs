using EmitMapper;
using Mc.ClientUser.Service.ContractModel;
using Mc.Gift.ClientApp.ContractModel;
using Mc.Gift.Entity;
using Mc.Gift.Enum;
using Mc.Gift.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Mall.Enum;
using Mc.MallCardHelper;
using Newtonsoft.Json;
using Mc.MVip.Contract.Param;
using Mc.Mall.Code;
using MongoDB.Driver;
using Mc.PayCenter.Protocol;
using Mc.PayCenter.Client;
using Raven.Rpc.IContractModel;
using Raven.Serializer;
using Mc.Gift.ClientApp.Service.Risk;
using MongoDB.Driver.Linq;
using EmitMapper.MappingConfiguration;
using Mc.PayCenter.Protocol.Std;
using Mc.ZGDiscount.Service.ContractModel.QualificationDiscount;
using Mc.CouponCenter.Enum;
using Mc.PayCenter.Enum.Std;
using Raven.Message.RabbitMQ.Abstract;
using Raven.Message.RabbitMQ.Configuration;
using Raven.Message.RabbitMQ;
using Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon;
using Mc.Coupon.API.ContractModel;

namespace Mc.Gift.ClientApp.Service
{
    public class GiftMangerService
    {
        private GiftCategoryRepo _categoryRepo;
        private GiftInfoRepo _giftInfoRepo;
        private GiftExchangeRecordRepo _giftExchangeRecordRepo;
        private MallGiftConfigRepo _mallGiftConfigRepo;
        private FocusPhotoRepo _focusPhotoRepo;

        private GiftOrderRepo _giftOrderRepo;
        private GiftOrderLogRepo _giftOrderLogRepo;

        private IncrementedService _incrementedService;
        private GiftExchangeRecordLogRepo _giftExchangeRecordLogRepo;
        private ExchangeStatisticsRepo _exchangeStatisticsRepo;
        private ExchangeTimeoutLogRepo _exchangeTimeoutLogRepo;
        private GiftStockNoticeRepo _giftStockNoticeRepo;

        private GiftOrderItemRepo _giftOrderItemRepo;
        private ShopGiftRelationRepo _shopGiftRelationRepo;

        private GiftRefundOrderLogRepo _giftRefundOrderLogRepo;
        private GiftRefundOrderRepo _giftRefundOrderRepo;

        private ExchangeStatisticsByDayRepo _exchangeStatisticsByDayRepo;
        private readonly GiftRiskControlService _giftRiskControlService;
        private readonly GiftRiskRecordService _giftRiskRecordService;

        public GiftMangerService(GiftCategoryRepo categoryRepo,
            GiftInfoRepo giftInfoRepo, GiftExchangeRecordRepo giftExchangeRecordRepo, MallGiftConfigRepo mallGiftConfigRepo, FocusPhotoRepo focusPhotoRepo, GiftOrderRepo giftOrderRepo, GiftOrderLogRepo giftOrderLogRepo, IncrementedService incrementedService, GiftExchangeRecordLogRepo giftExchangeRecordLogRepo, ExchangeStatisticsRepo exchangeStatisticsRepo, ExchangeTimeoutLogRepo exchangeTimeoutLogRepo, GiftStockNoticeRepo giftStockNoticeRepo, GiftOrderItemRepo giftOrderItemRepo, ShopGiftRelationRepo shopGiftRelationRepo, GiftRefundOrderLogRepo giftRefundOrderLogRepo, GiftRefundOrderRepo giftRefundOrderRepo, ExchangeStatisticsByDayRepo exchangeStatisticsByDayRepo, GiftRiskControlService giftRiskControlService, GiftRiskRecordService giftRiskRecordService)
        {
            this._categoryRepo = categoryRepo;
            this._giftInfoRepo = giftInfoRepo;
            this._giftExchangeRecordRepo = giftExchangeRecordRepo;
            this._mallGiftConfigRepo = mallGiftConfigRepo;
            this._focusPhotoRepo = focusPhotoRepo;
            this._giftOrderRepo = giftOrderRepo;
            this._giftOrderLogRepo = giftOrderLogRepo;
            this._incrementedService = incrementedService;
            this._giftExchangeRecordLogRepo = giftExchangeRecordLogRepo;
            this._exchangeStatisticsRepo = exchangeStatisticsRepo;
            this._exchangeTimeoutLogRepo = exchangeTimeoutLogRepo;
            this._giftStockNoticeRepo = giftStockNoticeRepo;
            this._giftOrderItemRepo = giftOrderItemRepo;
            this._shopGiftRelationRepo = shopGiftRelationRepo;
            this._giftRefundOrderLogRepo = giftRefundOrderLogRepo;
            this._giftRefundOrderRepo = giftRefundOrderRepo;
            this._exchangeStatisticsByDayRepo = exchangeStatisticsByDayRepo;
            _giftRiskControlService = giftRiskControlService;
            _giftRiskRecordService = giftRiskRecordService;
        }

        #region 队列

        private static IRabbitClient _mqclient;
        public static IRabbitClient mqclient
        {
            get
            {
                if (_mqclient == null)
                {
                    var config = new ClientConfiguration
                    {
                        Uri = System.Configuration.ConfigurationManager.AppSettings["RabbitMQ_Data"],
                        Name = "rabbit",
                        SerializerType = SerializerType.NewtonsoftJson
                    };
                    var riskExchange = Mallcoo.AspNetCore.ConfigurationManager.AppSettings?["GiftRisk:ReportExchange"]
                        ?? new GiftRiskOptions().ReportExchange;
                    // Only the risk exchange uses topic routing and publisher confirms.
                    config.AddExchangeConfiguration(new ExchangeConfiguration(riskExchange,
                        new ProducerConfiguration(sendConfirm: true, sendConfirmTimeout: 1000), exchangeType: "topic"));
                    _mqclient = ClientFactory.Create(config);
                }
                return _mqclient;
            }
        }
        #endregion

        #region 礼品列表及详情
        /// <summary>
        /// 获取礼品基础配置
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<MallGiftConfig> GetMallGiftConfig(long mallID)
        {
            return await _mallGiftConfigRepo.GetMallGiftConfig(mallID);
        }

        /// <summary>
        /// 轮播图
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<FocusPhotoModelResponse> GetFocusPhotoList(FocusPhotoModelRequest request)
        {
            var focusPhotoList = await _focusPhotoRepo.GetList(request.MallID, pageSize: 5);
            var responseModel = Util.ModelConverter.ConvertObject<List<FocusPhoto>, List<FocusPhotoModel>>(focusPhotoList);

            // 是否需要图片
            var mallGiftConfig = await _mallGiftConfigRepo.GetMallGiftConfig(request.MallID);
            if (mallGiftConfig != null && !mallGiftConfig.IsHasCarousel)
            {
                return new FocusPhotoModelResponse
                {
                    Code = 1,
                    Count = 0,
                    Data = new List<FocusPhotoModel>()
                };
            }
            return new FocusPhotoModelResponse
            {
                Code = 1,
                Count = responseModel.Count,
                Data = responseModel
            };
        }

        /// <summary>
        /// 获取礼品分类列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GiftCategoryResponse> GetGiftCategoryList(GiftCategoryRequest request)
        {
            var list = await _categoryRepo.GetList(request.MallID, pageIndex: request.PageIndex, pageSize: request.PageSize, status: Mall.Enum.Status.Normal);
            var count = await _categoryRepo.GetListCount(request.MallID, Mall.Enum.Status.Normal);
            var ret = ObjectMapperManager.DefaultInstance.GetMapper<List<GiftCategory>, List<GiftCategoryModel>>().Map(list);
            if (ret != null && ret.Count > 0)
            {
                ret.Add(new GiftCategoryModel { ID = 0, Name = "全部", Sort = Int32.MaxValue });
            }
            // 是否需要图片
            var mallGiftConfig = await _mallGiftConfigRepo.GetMallGiftConfig(request.MallID);

            var res = new GiftCategoryResponse
            {
                Code = 1,
                Data = ret.OrderByDescending(e => e.Sort).ToList(),
                Count = count,
                IsShowPic = mallGiftConfig == null ? false : mallGiftConfig.IsGiftTypeHavePhoto,
                CoinName = (mallGiftConfig == null || mallGiftConfig.IsUseBonusCoin) ? "积分" : mallGiftConfig.CoinName
            };
            return res;
        }

        public async Task<GiftDiscountPriceResponse> GetDiscountPrices(GiftInfoDetailRequest request)
        {
            var dicountList = new List<DiscountPriceDetailModel>();
            var giftInfo = await _giftInfoRepo.GetAsync(request.GID);
            var user_hasVipid = 0L;
            var user_hasCardid = 0L;
            var newPeopleCanBuy = true;
            if (request.UID.HasValue)
            {
                // 付费会员
                var vipCard = await Mc.MemberPro.Service.Client.APIClient.GetInstance.GetInfoByUIDAsync(new MemberPro.ContractModel.Service.V1.MemberPlus.GetInfoByUIDRequest
                {
                    MallID = giftInfo.MallID.Value,
                    UserID = request.UID.Value,
                });


                if (vipCard.Code == 1 && vipCard.Data != null && vipCard.Data.MemberPlusStatus == MemberPro.Code.Common.MemberPlusStatusC.Take_Effect)
                {
                    user_hasVipid = vipCard.Data.CardLevelID;
                }


                // 会员信息
                var card = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest
                {
                    MallID = giftInfo.MallID.Value,
                    UserID = request.UID.Value
                });

                if (card.Code == 1 && card.Data != null)
                {
                    user_hasCardid = card.Data.CardTypeID ?? 0;
                }

                // 新用户专享
                newPeopleCanBuy = IsNewPeopleGift(giftInfo, card.Data);
            }
            if (giftInfo != null && giftInfo.IsOpenDiscount && giftInfo.DiscountPrices != null)
            {
                if (request.UID.HasValue)
                {
                    var vipDiscounts = giftInfo.DiscountPrices.Where(e => e.IsVipCard).OrderBy(e => e.Bonus).ThenBy(e => e.Price).ToList();
                    if (vipDiscounts.Count > 0)
                    {
                        dicountList.AddRange(vipDiscounts.Select(e => new DiscountPriceDetailModel
                        {
                            DiscountID = e.DiscountID,
                            Bonus = e.Bonus,
                            Icon = e.Icon,
                            ID = e.ID,
                            IsOpen = e.ID == user_hasVipid,
                            IsVipCard = true,
                            Name = e.Name,
                            Price = e.Price
                        }).ToList());
                    }

                    var cardDiscounts = giftInfo.DiscountPrices.Where(e => !e.IsVipCard).OrderBy(e => e.Bonus).ThenBy(e => e.Price).ToList();
                    dicountList.AddRange(cardDiscounts.Select(e => new DiscountPriceDetailModel
                    {
                        DiscountID = e.DiscountID,
                        Bonus = e.Bonus,
                        Icon = e.Icon,
                        ID = e.ID,
                        IsOpen = e.ID == user_hasCardid,
                        IsVipCard = false,
                        Name = e.Name,
                        Price = e.Price
                    }).ToList());
                }
                else
                {
                    dicountList.AddRange(giftInfo.DiscountPrices.OrderBy(e => e.Bonus).ThenBy(e => e.Price).Select(e => new DiscountPriceDetailModel
                    {
                        DiscountID = e.DiscountID,
                        Bonus = e.Bonus,
                        Icon = e.Icon,
                        ID = e.ID,
                        IsOpen = false,
                        IsVipCard = e.IsVipCard,
                        Name = e.Name,
                        Price = e.Price
                    }).ToList());
                }
            }
            return new GiftDiscountPriceResponse
            {
                Data = dicountList,
                UserCardID = user_hasCardid,
                UserVipCardID = user_hasVipid,
                NewPeopleCanBuy = newPeopleCanBuy
            };
        }

        /// <summary>
        /// 获取礼品列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GiftInfoListResponse> GetGiftInfoList(GiftInfoListRequest request, bool isExchangeStatisticsByDay = false)
        {
            var reponse = new GiftInfoListResponse();
            var userBonus = 0d;
            string userCardGrade = null;
            var vipCardLevelID = 0L;

            if (request.CanExchange == 1)
            {
                if (!request.UID.HasValue)
                {
                    reponse.Data = new List<GiftInfoModel>();
                    reponse.Count = 0;
                    return reponse;
                }

                var mallCard = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest { MallID = request.MallID, UserID = request.UID.Value, ISRealBonus = false });
                if (mallCard.Code != 1 || mallCard.Data == null)
                {
                    reponse.Data = new List<GiftInfoModel>();
                    reponse.Count = 0;
                    return reponse;
                }
                userBonus = mallCard.Data.Bonus;
                userCardGrade = mallCard.Data.CardTitle;
                // 付费会员信息
                // 付费会员
                var vipCard = await Mc.MemberPro.Service.Client.APIClient.GetInstance.GetInfoByUIDAsync(new MemberPro.ContractModel.Service.V1.MemberPlus.GetInfoByUIDRequest
                {
                    MallID = request.MallID,
                    UserID = request.UID.Value,
                });


                if (vipCard.Code == 1 && vipCard.Data != null && vipCard.Data.MemberPlusStatus == MemberPro.Code.Common.MemberPlusStatusC.Take_Effect)
                {
                    vipCardLevelID = vipCard.Data.CardLevelID;
                }
            }
            if (request.CategoryIDs != null && request.CategoryIDs.Count > 0)
            {
                request.CategoryIDs = request.CategoryIDs.Where(e => e != 0).ToList();
            }
            if (request.ShopId.HasValue && request.ShopId > 0)
            {
                var glist = await _shopGiftRelationRepo.GetSGList(request.MallID, request.ShopId.Value);
                if (glist != null && glist.Count > 0)
                {
                    request.Ids = (request.Ids == null ? new List<long>() : request.Ids);
                    if (request.Ids == null || request.Ids.Count <= 0)
                    {
                        request.Ids = glist.Select(x => x.GiftID).ToList();
                    }
                    else
                    {
                        request.Ids = request.Ids.Intersect(glist.Select(x => x.GiftID).ToList()).ToList();
                    }
                }
                else
                {
                    request.Ids = new List<long>();
                }
                if (request.Ids == null || request.Ids.Count <= 0)
                {
                    reponse.Data = new List<GiftInfoModel>();
                    reponse.Count = 0;
                    return reponse;
                }
            }
            var listGiftCategory = (await _categoryRepo.GetListAsync(x => x.MallID == request.MallID && x.NoShowInList)).Select(x => x.ID).ToList();
            // 合并调用方指定的排除分类
            if (request.ExcludeCategoryIDs != null && request.ExcludeCategoryIDs.Count > 0)
            {
                listGiftCategory = listGiftCategory.Union(request.ExcludeCategoryIDs.Where(e => e != 0)).ToList();
            }

            // ── 专享标签过滤 ──────────────────────────────────────────
            List<string> exclusiveLabels = (request.ExclusiveFilters != null && request.ExclusiveFilters.Count > 0)
                ? request.ExclusiveFilters
                : null;

            var list = await _giftInfoRepo.GetList(request.MallID, request.CategoryID, request.BonusSort, request.IsMPGift, request.KeyWord, request.GiftType, listGiftCategory, request.PageIndex, request.PageSize, request.CanExchange, userBonus, userCardGrade, request.CategoryIDs, request.SearchType, vipCardLevelID, request.NotSellOut, request.Ids, request.MaxBonus, request.MinBonus, exclusiveLabels, request.IsNew);
            var count = await _giftInfoRepo.GetListCount(request.MallID, request.CategoryID, request.IsMPGift,
                request.KeyWord, request.GiftType, listGiftCategory, request.CanExchange, userBonus, userCardGrade, request.CategoryIDs, vipCardLevelID, request.NotSellOut, request.Ids, request.MaxBonus, request.MinBonus, exclusiveLabels, request.IsNew);
            var mallConfig = await _mallGiftConfigRepo.GetAsync(x => x.MallID == request.MallID);
            var ret = ObjectMapperManager.DefaultInstance.GetMapper<List<GiftInfo>, List<GiftInfoModel>>().Map(list);
            #region 获取当天兑换量
            List<ExchangeStatisticsByDay> exchangeStatisticsByDayList = null;
            if (isExchangeStatisticsByDay && list != null && list.Count > 0)
            {
                exchangeStatisticsByDayList = await _exchangeStatisticsByDayRepo.getExchangeStatisticsByDayList(list.Select(x => x.ID).ToList());
            }
            #endregion
            foreach (var item in ret)
            {
                item.IsShowCountdown = mallConfig != null && mallConfig.IsShowCountdown ? mallConfig.IsShowCountdownByList : false;
                item.StockCount = item.LimitStockCount;
                if (exchangeStatisticsByDayList != null)
                {
                    var exchangeStatisticsByDay = exchangeStatisticsByDayList.Where(x => x.GiftID == item.ID).FirstOrDefault();
                    if (exchangeStatisticsByDay != null)
                    {
                        item.ExchangedCountByDay = exchangeStatisticsByDay.Count;
                    }
                }
            }
            reponse.Data = ret;
            reponse.Count = count;
            return reponse;
        }

        /// <summary>
        /// 获取礼品列表 V2
        /// 支持分页、排序（默认/时间/人气/积分高低）、
        /// 专享过滤（-1=业主专享, -2=办公专享, 正整数=付费会员卡等级ID，支持多传）、
        /// 我可兑换、多分类查询
        /// </summary>
        public async Task<GiftInfoListResponse> GetGiftInfoListV2(GiftInfoListV2Request request)
        {
            var response = new GiftInfoListResponse();
            var userBonus = 0d;
            string userCardGrade = null;
            var vipCardLevelID = 0L;

            // ── 我可兑换 / 用户信息 ───────────────────────────────
            if (request.CanExchange == 1)
            {
                if (!request.UID.HasValue)
                {
                    response.Data = new List<GiftInfoModel>();
                    response.Count = 0;
                    return response;
                }

                var mallCard = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(
                    new MallCardGetRequest { MallID = request.MallID, UserID = request.UID.Value, ISRealBonus = false });
                if (mallCard.Code != 1 || mallCard.Data == null)
                {
                    response.Data = new List<GiftInfoModel>();
                    response.Count = 0;
                    return response;
                }
                userBonus = mallCard.Data.Bonus;
                userCardGrade = mallCard.Data.CardTitle;

                var vipCard = await Mc.MemberPro.Service.Client.APIClient.GetInstance.GetInfoByUIDAsync(
                    new MemberPro.ContractModel.Service.V1.MemberPlus.GetInfoByUIDRequest
                    {
                        MallID = request.MallID,
                        UserID = request.UID.Value,
                    });
                if (vipCard.Code == 1 && vipCard.Data != null &&
                    vipCard.Data.MemberPlusStatus == MemberPro.Code.Common.MemberPlusStatusC.Take_Effect)
                {
                    vipCardLevelID = vipCard.Data.CardLevelID;
                }
            }

            // ── 分类过滤清理 ──────────────────────────────────────
            if (request.CategoryIDs != null && request.CategoryIDs.Count > 0)
            {
                request.CategoryIDs = request.CategoryIDs.Where(e => e != 0).ToList();
            }

            // ── 隐藏分类 ──────────────────────────────────────────
            var listGiftCategory = (await _categoryRepo.GetListAsync(
                x => x.MallID == request.MallID && x.NoShowInList)).Select(x => x.ID).ToList();

            // ── 构建 bonusSort / searchType 供 Repo 复用 ─────────
            // SortType: 0=默认, 1=时间倒序（最新）, 2=人气（权重倒序）—— 与 BonusSort 可组合
            // BonusSort: null=不按积分排, 0=积分低→高, 1=积分高→低
            int? bonusSort = request.BonusSort;
            int? searchType = null;
            switch (request.SortType)
            {
                case 1: searchType = 1; break;  // 时间倒序（最新）
                case 2: searchType = 2; break;  // 人气（权重倒序）
                // 0 = 默认，searchType 为 null
            }

            // ── 专享标签过滤 ──────────────────────────────────────────
            List<string> exclusiveLabels = (request.ExclusiveFilters != null && request.ExclusiveFilters.Count > 0)
                ? request.ExclusiveFilters
                : null;

            var list = await _giftInfoRepo.GetListV2(
                request.MallID,
                bonusSort,
                searchType,
                listGiftCategory,
                request.PageIndex,
                request.PageSize,
                request.CanExchange,
                userBonus,
                userCardGrade,
                request.CategoryIDs,
                vipCardLevelID,
                exclusiveLabels,
                request.IsNew);

            var count = await _giftInfoRepo.GetListV2Count(
                request.MallID,
                listGiftCategory,
                request.CanExchange,
                userBonus,
                userCardGrade,
                request.CategoryIDs,
                vipCardLevelID,
                exclusiveLabels,
                request.IsNew);

            var mallConfig = await _mallGiftConfigRepo.GetAsync(x => x.MallID == request.MallID);
            var ret = ObjectMapperManager.DefaultInstance.GetMapper<List<GiftInfo>, List<GiftInfoModel>>().Map(list);
            foreach (var item in ret)
            {
                item.IsShowCountdown = mallConfig != null && mallConfig.IsShowCountdown ? mallConfig.IsShowCountdownByList : false;
                item.StockCount = item.LimitStockCount;
            }
            response.Data = ret;
            response.Count = count;
            return response;
        }

        /// <summary>
        /// 获取礼品列表并计算价格
        /// </summary>
        /// <returns></returns>
        public async Task<GiftInfoListResponse> GetGiftInfoListByComputePrice(GiftInfoListRequest request)
        {
            var reponse = new GiftInfoListResponse();
            var userBonus = 0d;
            string userCardGrade = null;
            var vipCardLevelID = 0L;
            var user_hasVipid = 0L;
            var user_hasCardid = 0L;
            if (request.UID.HasValue && request.UID > 0)//获取会员信息
            {

                var mallCard = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest { MallID = request.MallID, UserID = request.UID.Value, ISRealBonus = false });
                if (mallCard.Code != 1 || mallCard.Data == null)
                {
                    reponse.Data = new List<GiftInfoModel>();
                    reponse.Count = 0;
                    return reponse;
                }
                userBonus = mallCard.Data.Bonus;
                userCardGrade = mallCard.Data.CardTitle;
                user_hasCardid = mallCard.Data.CardTypeID ?? 0L;
                // 付费会员信息
                // 付费会员
                var vipCard = await Mc.MemberPro.Service.Client.APIClient.GetInstance.GetInfoByUIDAsync(new MemberPro.ContractModel.Service.V1.MemberPlus.GetInfoByUIDRequest
                {
                    MallID = request.MallID,
                    UserID = request.UID.Value,
                });


                if (vipCard.Code == 1 && vipCard.Data != null && vipCard.Data.MemberPlusStatus == MemberPro.Code.Common.MemberPlusStatusC.Take_Effect)
                {
                    vipCardLevelID = vipCard.Data.CardLevelID;
                    user_hasVipid = vipCard.Data.CardLevelID;
                }
            }
            if (request.CanExchange == 1)
            {
                if (!request.UID.HasValue)
                {
                    reponse.Data = new List<GiftInfoModel>();
                    reponse.Count = 0;
                    return reponse;
                }
            }
            if (request.CategoryIDs != null && request.CategoryIDs.Count > 0)
            {
                request.CategoryIDs = request.CategoryIDs.Where(e => e != 0).ToList();
            }
            var listGiftCategory = (await _categoryRepo.GetListAsync(x => x.MallID == request.MallID && x.NoShowInList)).Select(x => x.ID).ToList();
            // 合并调用方指定的排除分类
            if (request.ExcludeCategoryIDs != null && request.ExcludeCategoryIDs.Count > 0)
            {
                listGiftCategory = listGiftCategory.Union(request.ExcludeCategoryIDs.Where(e => e != 0)).ToList();
            }

            var list = await _giftInfoRepo.GetList(request.MallID, request.CategoryID, request.BonusSort, request.IsMPGift, request.KeyWord, request.GiftType, listGiftCategory, request.PageIndex, request.PageSize, request.CanExchange, userBonus, userCardGrade, request.CategoryIDs, request.SearchType, vipCardLevelID, request.NotSellOut, request.Ids, request.MaxBonus, request.MinBonus);
            var count = await _giftInfoRepo.GetListCount(request.MallID, request.CategoryID, request.IsMPGift,
                request.KeyWord, request.GiftType, listGiftCategory, request.CanExchange, userBonus, userCardGrade, request.CategoryIDs, vipCardLevelID, request.NotSellOut, request.Ids, request.MaxBonus, request.MinBonus);
            foreach (var item in list)//计算会员价
            {
                #region 计算优惠价
                if (item != null && item.IsOpenDiscount && item.DiscountPrices != null && request.UID.HasValue && request.UID > 0)
                {
                    var cardDiscounts = item.DiscountPrices.Where(e => !e.IsVipCard && e.ID == user_hasCardid).OrderBy(e => e.Bonus).ThenBy(e => e.Price).ToList();
                    if (cardDiscounts != null && cardDiscounts.Count > 0)
                    {
                        item.Bonus = cardDiscounts[0].Bonus;
                        item.PayMoney = cardDiscounts[0].Price;
                    }
                    var vipDiscounts = item.DiscountPrices.Where(e => e.IsVipCard && e.ID == user_hasVipid).OrderBy(e => e.Bonus).ThenBy(e => e.Price).ToList();
                    if (vipDiscounts != null && vipDiscounts.Count > 0)
                    {
                        item.Bonus = vipDiscounts[0].Bonus;
                        item.PayMoney = vipDiscounts[0].Price;
                    }
                }
                #endregion
            }
            var ret = ObjectMapperManager.DefaultInstance.GetMapper<List<GiftInfo>, List<GiftInfoModel>>().Map(list);

            reponse.Data = ret;
            reponse.Count = count;
            return reponse;
        }


        public async Task<GiftListResponse> GetGiftList(GiftListRequest request)
        {
            var reponse = new GiftListResponse();
            if (request.CategoryIDs != null && request.CategoryIDs.Count > 0)
            {
                request.CategoryIDs = request.CategoryIDs.Where(e => e != 0).ToList();
            }
            var list = await _giftInfoRepo.GetList(request.MallID, request.Name, request.CategoryIDs, request.PageIndex, request.PageSize);
            var count = await _giftInfoRepo.GetListCount(request.MallID, request.Name, request.CategoryIDs);
            var ret = ObjectMapperManager.DefaultInstance.GetMapper<List<GiftInfo>, List<GiftModel>>().Map(list);
            reponse.Data = ret;
            reponse.Count = count;
            return reponse;
        }

        /// <summary>
        /// 礼品列表(包含券)最多展示20条
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GiftAndCouponListResponse> GetGiftAndCouponList(GiftListRequest request)
        {
            var reponse = new GiftAndCouponListResponse();
            if (request.CategoryIDs != null && request.CategoryIDs.Count > 0)
            {
                request.CategoryIDs = request.CategoryIDs.Where(e => e != 0).ToList();
            }
            var list = await _giftInfoRepo.GetList(request.MallID, request.Name, request.CategoryIDs, 1, 20, request.GiftID);
            reponse.Data = list.Select(e => new GiftAndCouponModel
            {
                ID = e.ID,
                Name = e.Name,
                Bonus = e.Bonus,
                PayMoney = e.PayMoney,
                GiftCategoryName = e.GiftCategoryName,
                GiftCategoryID = e.GiftCategoryID,
                StockCount = e.StockCount,
                Photo = e.Photo,
                Thumbnail = e.Thumbnail,
                CouponNames = (e.VoucherCoupons ?? new List<MutiVoucherCoupon>()).Select(f => f.Name).ToList()
            }).ToList();
            return reponse;
        }

        /// <summary>
        /// 获取礼品详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GiftInfoDetailResponse> GetGiftInfoDetail(GiftInfoDetailRequest request)
        {
            var reponse = new GiftInfoDetailResponse();
            var giftInfo = await _giftInfoRepo.GetAsync(x => x.ID == request.GID && x.MallID == request.MallID);
            if (giftInfo != null)
            {
                if (!giftInfo.IsNeedCard.HasValue||!giftInfo.IsNeedCard.Value) {
                    giftInfo.MallCardTypeList = new List<MallCardType>();
                }
                if (giftInfo.IsMPGift && giftInfo.IsOnlyMPGift)
                {
                    return new GiftInfoDetailResponse()
                    {
                        Code = -1000,
                        Message = "该礼品仅用户客服台兑换，详情请咨询商场客服"

                    };
                }
                //if (giftInfo.LimitStockType != LimitStockType.None)
                //{
                //    var time = GenerateDateTime(giftInfo.LimitStockType);
                //    if (!giftInfo.UpdateLimitStockCountTime.HasValue || giftInfo.UpdateLimitStockCountTime < time.Item1 || giftInfo.UpdateLimitStockCountTime >= time.Item2)
                //    {
                //        giftInfo.LimitStockCount = giftInfo.LimitCount - (await GetLimitStockCount(giftInfo.ID, time));
                //        giftInfo.LimitStockCount = giftInfo.LimitStockCount < 0 ? 0 : giftInfo.LimitStockCount;
                //        giftInfo.UpdateLimitStockCountTime = DateTime.Now;
                //        giftInfo = await giftInfoRepo.FindOneAndUpdateAsync(GiftInfoRepo.Filter.Where(x => x.ID == giftInfo.ID), GiftInfoRepo.Update.Set(x => x.LimitStockCount, giftInfo.LimitStockCount).Set(x => x.UpdateLimitStockCountTime, giftInfo.UpdateLimitStockCountTime));
                //    }
                //}
                if (!string.IsNullOrEmpty(request.DiscountID) && giftInfo.DiscountPrices != null)
                {
                    var discount = giftInfo.DiscountPrices.FirstOrDefault(e => e.DiscountID == request.DiscountID);
                    if (discount != null)
                    {
                        giftInfo.DiscountPrices = new List<DiscountPrice> { discount };
                    }
                }
                var ret = ObjectMapperManager.DefaultInstance.GetMapper<GiftInfo, GiftInfoDetailModel>().Map(giftInfo);
                // 全局配置
                var mallGiftConfig = await _mallGiftConfigRepo.GetMallGiftConfig(request.MallID);
                ret.IsShowCountdown = mallGiftConfig != null ? mallGiftConfig.IsShowCountdown : false;
                ret.SingleExchangeCount = mallGiftConfig == null ? 1 : mallGiftConfig.SigleExchangeMaxCount;//默认一次兑换一个
                if (!string.IsNullOrEmpty(giftInfo.ExchangeDesc))
                {
                    ret.Desc = giftInfo.ExchangeDesc;
                }
                else
                {
                    ret.Desc = mallGiftConfig == null ? "" : mallGiftConfig.ExchangeNotes;
                }

                ret.CoinName = (mallGiftConfig == null || mallGiftConfig.IsUseBonusCoin) ? "积分" : mallGiftConfig.CoinName;
                if (giftInfo.VoucherCoupon != null)
                {
                    giftInfo.VoucherCoupons = new List<MutiVoucherCoupon> {
                       new MutiVoucherCoupon {
                           BeginTime = giftInfo.VoucherCoupon.BeginTime,
                           CardVoucherRealID = giftInfo.CardVoucherRealID,
                           Count = 1,
                           EndTime = giftInfo.VoucherCoupon.EndTime,
                           ID = giftInfo.VoucherCoupon.ID,
                           IsPwdForVerify = giftInfo.VoucherCoupon.IsPwdForVerify,
                           JoinShopStr = giftInfo.VoucherCoupon.JoinShopStr,
                           LockCount = giftInfo.StockCount,
                           Name  = giftInfo.VoucherCoupon.Name,
                           RuleNo = giftInfo.VoucherCoupon.RuleNo,
                           StatuName =giftInfo.VoucherCoupon.StatuName,
                           StoreCount = giftInfo.VoucherCoupon.StoreCount,
                           StoreOverCount = giftInfo.VoucherCoupon.StoreOverCount,
                           TypeName = giftInfo.VoucherCoupon.TypeName,
                           Verification = giftInfo.VoucherCoupon.Verification,
                           YXQ = giftInfo.VoucherCoupon.YXQ
                       }
                    };
                }

                ret.GiftDetailStatus = GiftDetailStatus.CanExchange;
                // 高级限购类别
                if (giftInfo.IsAdvancedRestriction)
                {
                    ret.AdvancedRestrictionTypeName = giftInfo.AdvancedRestriction == AdvancedRestriction.EveryDay ? "每日" : (giftInfo.AdvancedRestriction == AdvancedRestriction.EveryMonth ? "每月" : "每周");
                }

                // 是否开启到货提醒
                ret.IsArrivalNotice = mallGiftConfig?.IsArrivalNotice ?? false;

                var discountPrices = await GetDiscountPrices(new GiftInfoDetailRequest
                {
                    GID = request.GID,
                    MallID = request.MallID,
                    UID = request.UID
                });
                ret.NewPeopleCanBuy = discountPrices.NewPeopleCanBuy;
                if (request.UID.HasValue && request.UID.Value > 0)
                {
                    ret.UserIsVipCard = discountPrices.UserVipCardID > 0;
                    // 已领取数量
                    var exchangeCount = await ExchangeedCount(request.MallID, request.UID.Value, request.GID, giftInfo);
                    if (giftInfo.MaxChangeCount > 0 && exchangeCount >= giftInfo.MaxChangeCount)
                    {
                        ret.GiftDetailStatus = GiftDetailStatus.TimesNotEnough;
                    }

                    if (giftInfo.IsNeedCard.HasValue && giftInfo.IsNeedCard.Value)// 需要对应卡级别
                    {
                        var isVipCanExchange = giftInfo.MallCardTypeList.Any(e => e.IsVipCard && e.ID == discountPrices.UserVipCardID);
                        var isCommCanExchange = giftInfo.MallCardTypeList.Any(e => !e.IsVipCard && e.ID == discountPrices.UserCardID);
                        ret.CanExchange = isVipCanExchange || isCommCanExchange;
                        // 付费会员与普通会员拆分
                        var comm_cardTypes = ret.MallCardTypeList.Where(e => !e.IsVipCard).ToList();
                        var vip_cardTypes = ret.MallCardTypeList.Where(e => e.IsVipCard).ToList();
                        ret.MallCardTypeList = comm_cardTypes;
                        // 兼容处理
                        if (isVipCanExchange && !isCommCanExchange && comm_cardTypes.Count > 0)
                        {
                            var deafult_type = comm_cardTypes[0];
                            deafult_type.ID = discountPrices.UserCardID;
                        }
                        ret.VipMallCardTypeList = vip_cardTypes;
                        if (vip_cardTypes != null && vip_cardTypes.Count > 0)
                            ret.UserIsVipCard = vip_cardTypes.Any(e => e.ID == discountPrices.UserVipCardID);
                    }
                    if (giftInfo.IsNeedVIPCard && ret.CanExchange)
                    {
                        ret.CanExchange = discountPrices.UserVipCardID > 0;
                    }
                }

                if (discountPrices.Code == 1 && discountPrices.Data != null)
                {
                    if (!string.IsNullOrEmpty(request.DiscountID))
                        discountPrices.Data = discountPrices.Data.Where(e => e.DiscountID == request.DiscountID).ToList();
                    ret.DiscountPrices = discountPrices.Data;
                    ret.DiscountPrice = discountPrices.Data.OrderBy(e => e.Bonus).ThenBy(e => e.Price).FirstOrDefault(e => e.IsOpen);
                    var vipPrices = discountPrices.Data.Where(e => e.IsVipCard).ToList();
                    if (vipPrices.Count > 0 && !vipPrices.Any(e => e.IsOpen))
                    {
                        ret.ShowVipTips = true;
                    }
                }
                if (ret.DiscountPrice == null)
                {
                    ret.DiscountPrice = new DiscountPriceModel
                    {
                        Bonus = giftInfo.Bonus,
                        IsVipCard = false,
                        Price = giftInfo.PayMoney
                    };
                }
                if (giftInfo.LimitStockType == LimitStockType.None)
                {
                    if (giftInfo.CouponCount <= 0)
                    {
                        ret.GiftDetailStatus = GiftDetailStatus.NotStock;
                    }
                }
                else
                {
                    if (giftInfo.CouponCount <= 0 || giftInfo.LimitStockCount <= 0)
                    {
                        ret.GiftDetailStatus = GiftDetailStatus.NotStock;
                        if (giftInfo.CouponCount > 0)
                        {
                            ret.IsArrivalNotice = false;
                        }
                    }
                }
                if (giftInfo.OnlineTime > DateTime.Now || giftInfo.ExchangeStartTime > DateTime.Now)
                {
                    ret.GiftDetailStatus = GiftDetailStatus.NotBegin;
                }
                if (giftInfo.OfflineTime <= DateTime.Now || giftInfo.ExchangeEndTime <= DateTime.Now || giftInfo.Status != GiftStatus.Normal)
                {
                    ret.GiftDetailStatus = GiftDetailStatus.IsOver;
                }
                if (ret.IsArrivalNotice && request.UID.HasValue && request.UID.Value > 0)
                {
                    // 是否设置到货提醒
                    var notice = await _giftStockNoticeRepo.GetAsync(e => e.MallID == request.MallID && e.UID == request.UID && e.GiftID == request.GID
                            && e.ArrivalNoticeStatus == ArrivalNoticeStatus.UnNotice);
                    if (notice != null)
                    {
                        ret.GiftDetailStatus = GiftDetailStatus.NotNotice;
                    }
                }
                if (giftInfo.CRMGiftNoCoupon != 1 && giftInfo.ExpressType == ExpressType.SelfPickUp)
                {
                    var coupons = new List<GiftCouponModel>();
                    var CVRSearchList = giftInfo.VoucherCoupons.Select(e => new Coupon.API.ContractModel.DTO.V1.QueryCVR.CVRSearch
                    {
                        MallID = request.MallID,
                        CVRID = long.Parse(e.ID)
                    }).ToList();
                    var couponDataList = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.CVRByMallIDAndIDsAsync(new Coupon.API.ContractModel.DTO.V1.QueryCVR.CVRByMallIDAndIDsParam
                    {
                        CVRSearchList = CVRSearchList
                    });
                    giftInfo.VoucherCoupons.ForEach(f =>
                    {
                        var coupon = couponDataList.Data.CVRModelList.FirstOrDefault(e => e.RuleNo == f.RuleNo);
                        if (coupon != null)
                        {
                            coupons.Add(new GiftCouponModel
                            {
                                CouponType = f.TypeName,
                                CardVoucherRealID = f.CardVoucherRealID,
                                //CouponDesc = coupon.Desc,
                                CouponExpDate = coupon.ExpDate,
                                CouponName = f.Name,

                                CouponPartTime = coupon.PartTime,
                               // CouponUseDesc = coupon.UseDesc,
                                Count = f.Count
                            });

                        }
                    });
                    //couponDataList.Data.CVRModelList.ForEach(e =>
                    //{
                    //    var coupon = giftInfo.VoucherCoupons.FirstOrDefault(f => e.RuleNo == f.RuleNo);
                    //    if (coupon != null)

                    //    {
                    //        coupons.Add(new GiftCouponModel
                    //        {
                    //            CouponType = coupon.TypeName,
                    //            CardVoucherRealID = coupon.CardVoucherRealID,
                    //            CouponDesc = e.Desc,
                    //            CouponExpDate = e.ExpDate,
                    //            CouponName = coupon.Name,

                    //            CouponPartTime = e.PartTime,
                    //            CouponUseDesc = e.UseDesc,
                    //            Count = coupon.Count
                    //        });

                    //    }
                    //});
                    ret.CouponList = coupons;
                    if (ret.CouponList != null && ret.CouponList.Count > 0)
                    {
                        var de_coupon = ret.CouponList.FirstOrDefault();
                        ret.CardVoucherRealID = de_coupon.CardVoucherRealID;
                        //ret.CouponDesc = de_coupon.CouponDesc;
                        //ret.CouponUseDesc = de_coupon.CouponUseDesc;
                        ret.CouponPartTime = de_coupon.CouponPartTime;
                    }
                    ret.SingleCouponCount = (int)Math.Floor((double)100 / coupons.Sum(e => e.Count));
                }
                // 付费会员 add 2018年12月10日
                if (giftInfo.IsNeedVIPCard)
                {
                    var vipConfig = await Mc.MemberPro.Service.Client.APIClient.GetInstance.GetConfigByMallIDAsync(new MemberPro.ContractModel.Service.V1.MemberPlus.GetConfigByMallIDRequest
                    {
                        MallID = giftInfo.MallID.Value
                    });
                    if (vipConfig.Code == 1)
                    {
                        ret.VipCardName = vipConfig.Data?.Name;
                    }
                }
                else if (ret.VipMallCardTypeList != null && ret.VipMallCardTypeList.Count > 0)
                {
                    ret.IsNeedVIPCard = true;
                    ret.VipCardName = string.Join(",", ret.VipMallCardTypeList.Select(e => e.Name));
                }
                // 兼容性判断
                if (ret.CanExchange)
                {
                    ret.UserIsVipCard = true;
                }
                #region 防刷
                if (mallGiftConfig == null || !mallGiftConfig.IsCaptcha)
                {
                    ret.IsCaptcha = false;
                }
                #endregion
                reponse.Data = ret;
            }
            else
            {
                reponse.Code = 0;
                reponse.Message = "礼品不存在";
            }
            return reponse;
        }
        #region 库存限制相关
        /// <summary>
        /// 获取限制库存
        /// </summary>
        /// <returns></returns>
        public async Task<int> GetLimitStockCount(long id, Tuple<DateTime?, DateTime?> time)
        {
            var count = await _giftOrderRepo.GetLimitCount(id, time);
            return (int)count;
        }
        #endregion 
        /// <summary>
        /// 获取礼品列表  用于大屏
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GiftInfoListForScreenResponse> GetGiftInfoListForScreen(GiftInfoListForScreenRequest request)
        {
            var res = await _giftInfoRepo.GetList(request.MallID, request.SearchType, request.PageIndex, request.PageSize);
            var result = new List<GiftInfoForScreenModel>();
            // 获取全局配置
            var mallGiftConfig = await _mallGiftConfigRepo.GetMallGiftConfig(request.MallID);
            #region 获取当前用户卡级
            var user_hasVipid = 0L;
            var user_hasCardid = 0L;
            MallCardCModel cardRes = null;
            if (request.UID > 0)
            {
                // 付费会员
                var vipCard = await Mc.MemberPro.Service.Client.APIClient.GetInstance.GetInfoByUIDAsync(new MemberPro.ContractModel.Service.V1.MemberPlus.GetInfoByUIDRequest
                {
                    MallID = request.MallID,
                    UserID = request.UID,
                });
                if (vipCard.Code == 1 && vipCard.Data != null && vipCard.Data.MemberPlusStatus == MemberPro.Code.Common.MemberPlusStatusC.Take_Effect)
                {
                    user_hasVipid = vipCard.Data.CardLevelID;
                }
                // 会员信息
                var card = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest
                {
                    MallID = request.MallID,
                    UserID = request.UID
                });

                if (card.Code == 1 && card.Data != null)
                {
                    user_hasCardid = card.Data.CardTypeID ?? 0;
                    cardRes = card.Data;
                }
            }
            #endregion
            foreach (var item in res.Item1)
            {
                var resultItem = ObjectMapperManager.DefaultInstance.GetMapper<GiftInfo, GiftInfoForScreenModel>().Map(item);
                resultItem.SingleExchangeCount = mallGiftConfig == null ? 1 : mallGiftConfig.SigleExchangeMaxCount;//默认一次兑换一个
                var dicountList = new List<DiscountPriceDetailModel>();
                var newPeopleGift = IsNewPeopleGift(item, cardRes);
                #region 计算优惠价
                if (item != null && item.IsOpenDiscount && item.DiscountPrices != null)
                {
                    if (request.UID > 0)
                    {
                        var vipDiscounts = item.DiscountPrices.Where(e => e.IsVipCard).OrderBy(e => e.Bonus).ThenBy(e => e.Price).ToList();
                        if (vipDiscounts.Count > 0)
                        {
                            dicountList.AddRange(vipDiscounts.Select(e => new DiscountPriceDetailModel
                            {
                                DiscountID = e.DiscountID,
                                Bonus = e.Bonus,
                                Icon = e.Icon,
                                ID = e.ID,
                                IsOpen = e.ID == user_hasVipid,
                                IsVipCard = true,
                                Name = e.Name,
                                Price = e.Price
                            }).ToList());
                        }

                        var cardDiscounts = item.DiscountPrices.Where(e => !e.IsVipCard).OrderBy(e => e.Bonus).ThenBy(e => e.Price).ToList();
                        dicountList.AddRange(cardDiscounts.Select(e => new DiscountPriceDetailModel
                        {
                            DiscountID = e.DiscountID,
                            Bonus = e.Bonus,
                            Icon = e.Icon,
                            ID = e.ID,
                            IsOpen = e.ID == user_hasCardid,
                            IsVipCard = false,
                            Name = e.Name,
                            Price = e.Price
                        }).ToList());
                    }
                    else
                    {
                        dicountList.AddRange(item.DiscountPrices.OrderBy(e => e.Bonus).ThenBy(e => e.Price).Select(e => new DiscountPriceDetailModel
                        {
                            DiscountID = e.DiscountID,
                            Bonus = e.Bonus,
                            Icon = e.Icon,
                            ID = e.ID,
                            IsOpen = false,
                            IsVipCard = e.IsVipCard,
                            Name = e.Name,
                            Price = e.Price
                        }).ToList());
                    }
                }
                #endregion
                #region 判断可兑换
                resultItem.IsCanExchange = true;
                if (item.IsNeedCard.HasValue && item.IsNeedCard.Value && request.UID > 0)// 需要对应卡级别
                {
                    var isVipCanExchange = item.MallCardTypeList.Any(e => e.IsVipCard && e.ID == user_hasVipid);
                    var isCommCanExchange = item.MallCardTypeList.Any(e => !e.IsVipCard && e.ID == user_hasCardid);
                    resultItem.IsCanExchange = isVipCanExchange || isCommCanExchange;
                }
                #endregion
                resultItem.DiscountPrices = dicountList;
                resultItem.NewPeopleGift = newPeopleGift;
                resultItem.IsCanExchange = resultItem.IsCanExchange && resultItem.NewPeopleGift;
                result.Add(resultItem);
            }
            return new GiftInfoListForScreenResponse()
            {
                Data = result
            };

        }
        #endregion

        #region 礼品兑换
        /// <summary>
        /// 获取礼品已领取数量
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="UID"></param>
        /// <param name="GID"></param>
        /// <param name="giftInfo"></param>
        /// <returns></returns>
        public async Task<long> ExchangeedCount(long mallID, long UID, long GID, GiftInfo giftInfo)
        {
            DateTime? startTime = null;// 00:00:00
            DateTime? endTime = null;// 23:59:59
                                     // 高级限购 每日、每周、每月
            if (giftInfo.IsAdvancedRestriction)// 启用高级限购
            {
                // 高级限购类别
                startTime = DateTime.Now.Date;// 00:00:00
                endTime = startTime.Value.AddDays(1);// 23:59:59
                if (giftInfo.AdvancedRestriction == AdvancedRestriction.EveryWeek)
                {
                    int weekNow = Convert.ToInt32(startTime.Value.DayOfWeek);//从周日始至周六止[0-6]) 
                    if (weekNow == 0)
                    {
                        weekNow = 7;
                    }
                    startTime = startTime.Value.AddDays(1 - weekNow);
                    endTime = startTime.Value.AddDays(7);
                }
                else if (giftInfo.AdvancedRestriction == AdvancedRestriction.EveryMonth)
                {
                    startTime = startTime.Value.AddDays(1 - startTime.Value.Day);
                    endTime = startTime.Value.AddMonths(1);
                }
            }
            // 已领取数量
            return await _giftExchangeRecordRepo.GetListCount(mallID, UID, GID, startTime, endTime);
        }

        /// <summary>
        /// 是否开通混合支付
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<ContractModel.ResponseModel<bool>> IsOpenMixPay(long mallID)
        {
            var response = new ContractModel.ResponseModel<bool>();
            response.Data = await _mallGiftConfigRepo.ExistsAsync(e => e.MallID == mallID && e.PayType == GiftPayType.MixedPayment);
            return response;
        }


        /// <summary>
        /// 生成高级限购日期区间
        /// </summary>
        /// <param name="giftInfo"></param>
        /// <returns></returns>
        public Tuple<DateTime?, DateTime?> GenerateDateTime(GiftInfo giftInfo)
        {
            DateTime? startTime = null;// 00:00:00
            DateTime? endTime = null;// 23:59:59
            // 高级限购 每日、每周、每月
            if (giftInfo.IsAdvancedRestriction)// 启用高级限购
            {
                // 高级限购类别
                startTime = DateTime.Now.Date;// 00:00:00
                endTime = startTime.Value.AddDays(1);// 23:59:59
                if (giftInfo.AdvancedRestriction == AdvancedRestriction.EveryWeek)
                {
                    int weekNow = Convert.ToInt32(startTime.Value.DayOfWeek);//从周日始至周六止[0-6]) 
                    if (giftInfo.WeekRestriction == WeekRestriction.NoLimit)
                    {
                        if (weekNow == 0)
                        {
                            weekNow = 7;
                        }
                        endTime = startTime.Value.AddDays(8 - weekNow);
                        startTime = endTime.Value.AddDays(-7);
                    }
                    //endTime = startTime.Value.AddDays(7);
                }
                else if (giftInfo.AdvancedRestriction == AdvancedRestriction.EveryMonth)
                {
                    startTime = startTime.Value.AddDays(1 - startTime.Value.Day);
                    endTime = startTime.Value.AddMonths(1);
                }
            }
            // 已领取数量
            return new Tuple<DateTime?, DateTime?>(startTime, endTime);
        }

        /// <summary>
        /// 礼品兑换前置校验
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        private async Task<Tuple<bool, string>> PreCheckForExchangeGift(ExchangeRequest request, GiftInfo gift, MallCardGetResponse mallCard)
        {
            if (request.Count <= 0)
            {
                return new Tuple<bool, string>(false, "非法请求!");
            }
            #region 会员基础信息判断
            if (mallCard.Code != 1 || mallCard.Data == null)
            {
                return new Tuple<bool, string>(false, "会员服务暂不可用，请详询客服");
            }

            MemberPro.ContractModel.Service.V1.MemberPlus.GetInfoByUIDModel vipUser = null;

            #region 是否是付费会员 此迭代即将作废
            if (gift.IsNeedVIPCard)
            {
                var vipUserRes = await Mc.MemberPro.Service.Client.APIClient.GetInstance.GetInfoByUIDAsync(new MemberPro.ContractModel.Service.V1.MemberPlus.GetInfoByUIDRequest
                {
                    MallID = gift.MallID.Value,
                    UserID = mallCard.Data.UID
                });
                if (vipUserRes.Code == 1 && vipUserRes.Data.MemberPlusStatus != MemberPro.Code.Common.MemberPlusStatusC.Take_Effect)
                {
                    vipUser = vipUserRes.Data;
                    var vipConfig = await Mc.MemberPro.Service.Client.APIClient.GetInstance.GetConfigByMallIDAsync(new MemberPro.ContractModel.Service.V1.MemberPlus.GetConfigByMallIDRequest
                    {
                        MallID = gift.MallID.Value
                    });
                    var vname = "-";
                    if (vipConfig.Code == 1)
                    {
                        vname = vipConfig.Data?.Name;
                    }
                    return new Tuple<bool, string>(false, $"本活动仅限{vname}可参与");
                }
            }
            #endregion

            #endregion
            //  礼品
            #region 礼品基础校验
            if (gift == null || (gift != null && gift.Status != GiftStatus.Normal))
            {
                return new Tuple<bool, string>(false, "此礼品已下架，敬请期待");
            }
            // 客服台兑换礼品
            if (request.ExchangeSource == ExchangeSource.MpBackground)
            {
                if (!gift.IsMPGift)
                {
                    return new Tuple<bool, string>(false, "此礼品非客服台礼品，不可兑换");
                }
                gift.Bonus = gift.MPPrice;// 积分使用客服台积分
            }

            if (gift.OnlineTime.Value > DateTime.Now || (gift.ExchangeStartTime.HasValue && gift.ExchangeStartTime.Value > DateTime.Now))
            {
                return new Tuple<bool, string>(false, "礼品兑换尚未开始，敬请期待");
            }
            else if (gift.OfflineTime.Value < DateTime.Now || (gift.ExchangeEndTime.HasValue && gift.ExchangeEndTime.Value < DateTime.Now))
            {
                return new Tuple<bool, string>(false, "此礼品已停止兑换");
            }

            var mallGiftConfig = await _mallGiftConfigRepo.GetMallGiftConfig(gift.MallID.Value);

            if ((mallGiftConfig == null && request.Count > 1) || (mallGiftConfig != null && mallGiftConfig.SigleExchangeMaxCount < request.Count))
            {
                return new Tuple<bool, string>(false, "兑换的太多了，篮子里装不下了~");
            }

            // 判断礼品是否投放成功
            if (gift.CRMGiftNoCoupon != 1 && (string.IsNullOrEmpty(gift.CardVoucherRealID) && gift.VoucherCoupons == null) && gift.ExpressType == ExpressType.SelfPickUp)
            {
                return new Tuple<bool, string>(false, "礼品券投放失败，如有疑问请联系客服~");
            }

            #region 是否新用户专享

            if (!IsNewPeopleGift(gift, mallCard.Data))
            {
                return new Tuple<bool, string>(false, "抱歉，本礼品仅限新注册会员可购买");
            }
            #endregion

            #region 卡等级判断
            var levelValid = false;
            var levelValidMsg = $"仅限以下卡等级可购买：{string.Join(",", gift.MallCardTypeList.Select(e => e.Name))}";
            if (gift.IsNeedCard.HasValue && gift.IsNeedCard.Value && gift.MallCardTypeList != null && gift.MallCardTypeList.Count > 0)
            {
                if (mallCard.Data.CardTypeID.HasValue)
                {
                    var selectCrdTypeLS = gift.MallCardTypeList.Where(e => e.ID == mallCard.Data.CardTypeID.Value && !e.IsVipCard);
                    if (selectCrdTypeLS != null && selectCrdTypeLS.Count() > 0)
                    {
                        levelValid = true;
                    }
                }
                else
                {
                    levelValid = true;
                }
                if (!levelValid)
                {
                    // 付费会员判断 2019年9月24日
                    var vipCardTypes = gift.MallCardTypeList.Where(e => e.IsVipCard).ToList();
                    if (vipCardTypes.Count > 0)
                    {
                        var vipUserRes = await Mc.MemberPro.Service.Client.APIClient.GetInstance.GetInfoByUIDAsync(new MemberPro.ContractModel.Service.V1.MemberPlus.GetInfoByUIDRequest
                        {
                            MallID = gift.MallID.Value,
                            UserID = mallCard.Data.UID
                        });
                        if (vipUserRes.Code == 1 && vipUserRes.Data.MemberPlusStatus == MemberPro.Code.Common.MemberPlusStatusC.Take_Effect)
                        {
                            vipUser = vipUserRes.Data;
                            if (vipCardTypes.Any(e => e.ID == vipUser.CardLevelID))
                            {
                                levelValid = true;
                            }
                        }
                    }
                }
            }
            else levelValid = true;
            if (!levelValid)
            {
                return new Tuple<bool, string>(false, levelValidMsg);
            }
            #endregion

            #region 优惠价购买
            if (!string.IsNullOrEmpty(request.DiscountID))
            {
                if (gift.DiscountPrices == null)
                {
                    return new Tuple<bool, string>(false, "无效的等级优惠");
                }
                var discount = gift.DiscountPrices.FirstOrDefault(e => e.DiscountID == request.DiscountID);
                if (discount == null)
                {
                    return new Tuple<bool, string>(false, "无效的等级优惠");
                }
                if (!discount.IsVipCard)//mallCard.Data.CardTypeID.HasValue
                {
                    if (!mallCard.Data.CardTypeID.HasValue || discount.ID != mallCard.Data.CardTypeID.Value)
                    {
                        return new Tuple<bool, string>(false, "无效的等级优惠");
                    }
                }
                else
                {
                    if (vipUser == null)
                    {
                        var vipUserRes = await Mc.MemberPro.Service.Client.APIClient.GetInstance.GetInfoByUIDAsync(new MemberPro.ContractModel.Service.V1.MemberPlus.GetInfoByUIDRequest
                        {
                            MallID = gift.MallID.Value,
                            UserID = mallCard.Data.UID
                        });
                        if (vipUserRes.Code == 1 && vipUserRes.Data.MemberPlusStatus == MemberPro.Code.Common.MemberPlusStatusC.Take_Effect)
                        {
                            vipUser = vipUserRes.Data;
                            if (discount.ID != vipUser.CardLevelID)
                            {
                                return new Tuple<bool, string>(false, "无效的等级优惠");
                            }
                        }
                    }
                }
                // 折扣价与积分
                gift.Bonus = discount.Bonus;
                gift.PayMoney = discount.Price;

            }
            #endregion

            if (gift.CouponCount < request.Count)
            {
                var errMsg = request.Count == 1 ? "礼品库存不足" : string.Format("当前最多可兑换{0}件礼品。", gift.CouponCount);
                return new Tuple<bool, string>(false, errMsg);
            }
            if (request.Count * gift.Bonus > mallCard.Data.Bonus)
            {
                return new Tuple<bool, string>(false, "积分不足~");
            }
            #endregion
            #region 库存限制校验
            if (gift.LimitStockType != LimitStockType.None)
            {
                if (gift.LimitStockCount <= 0)
                {
                    return new Tuple<bool, string>(false, $"{EnumDataDict.LimitStockTypeDict[gift.LimitStockType]}礼品已售罄");
                }
                if (gift.LimitStockCount < request.Count)
                {
                    return new Tuple<bool, string>(false, $"{EnumDataDict.LimitStockTypeDict[gift.LimitStockType]}最多可兑换{gift.LimitStockCount}件礼品。");
                }
            }
            #endregion
            #region 兑换权益限制-优惠核心校验
            if (!string.IsNullOrEmpty(gift.DiscountCoreId)) //含有优惠核心的配置
            {
                var DiscountQueryRes = await Mc.ZGDiscount.Service.Client.ServiceClient.GetInstance.DiscountQuery(new Mc.ZGDiscount.Service.ContractModel.DiscountCore.QueryRequest()
                {
                    BusinessID = gift.ID.ToString(),
                    MallID = gift.MallID.Value,
                    BusiType = BusiType.ExchangeGift,
                    SceneID = SceneType.PointExchange,
                    SerialNo = Guid.NewGuid().ToString(),
                    UID = mallCard.Data.UID,
                    CardNo = mallCard.Data.CardNo,
                    Mobile = mallCard.Data.Mobile,
                    RefID = mallCard.Data.RefID,
                    CardTitle = mallCard.Data.CardTitle,
                    CardTypeID = mallCard.Data.CardTypeID ?? 0,
                    Bonus = mallCard.Data.Bonus,
                });
                if (DiscountQueryRes.Code != 1 || DiscountQueryRes.Data == null)
                {
                    return new Tuple<bool, string>(false, $"兑换权益限制获取失败");
                }
                else
                {
                    if (DiscountQueryRes.Data.IsEnabled)
                    {

                        if (!DiscountQueryRes.Data.CanUse)
                        {
                            return new Tuple<bool, string>(false, $"抱歉，暂无该礼品兑换权限");
                        }
                        if (DiscountQueryRes.Data.Count <= 0)
                        {
                            return new Tuple<bool, string>(false, $"抱歉，超出礼品兑换次数限制");
                        }
                    }
                    else
                    {
                        gift.DiscountCoreId = "";
                    }

                }
            }
            #endregion
            #region 高级限购校验
            if (gift.IsAdvancedRestriction)
            {
                if (gift.AdvancedRestriction == AdvancedRestriction.EveryWeek && gift.WeekRestriction != WeekRestriction.NoLimit)
                {
                    int weekNow = Convert.ToInt32(DateTime.Now.DayOfWeek);//从周日始至周六止[0-6]) 
                    if (weekNow == 0)
                    {
                        weekNow = 7;
                    }
                    if ((WeekRestriction)weekNow != gift.WeekRestriction)
                    {
                        return new Tuple<bool, string>(false, $"本礼品仅限每周{gift.WeekRestriction.GetDesc()}可兑换");
                    }
                }
            }


            var staticId = "";
            if (gift.MaxChangeCount > 0)
            {
                var regTimeArea = GenerateDateTime(gift);
                if (request.Count > gift.MaxChangeCount)
                {
                    return new Tuple<bool, string>(false, "本礼品限购次数达到上限");
                }
                var statics = await _exchangeStatisticsRepo.UpdateExchangedCount(gift.MallID.Value, gift.ID, request.UID, request.Count, gift.MaxChangeCount, regTimeArea.Item1, regTimeArea.Item2);
                if (statics == null)
                {
                    return new Tuple<bool, string>(false, "本礼品限购次数达到上限");
                }
                staticId = statics.ID;
            }
            #endregion
            return new Tuple<bool, string>(true, staticId);
        }
        /// <summary>
        /// 是否新人礼品
        /// </summary>
        /// <param name="gift"></param>
        /// <param name="card"></param>
        /// <returns></returns>
        private bool IsNewPeopleGift(GiftInfo gift, Mc.ClientUser.Service.ContractModel.MallCardCModel card)
        {
            if (card == null)
                return false;
            if (!gift.IsNewPeopleGift)
                return true;
            var newPeopleGiftRule = gift.NewPeopleGiftRule;
            if (newPeopleGiftRule == null || newPeopleGiftRule.NewPeopleGiftType == NewPeopleGiftType.Not)
                return false;
            if (newPeopleGiftRule.NewPeopleGiftType == NewPeopleGiftType.FixedPeriod)
            {
                if (!newPeopleGiftRule.CreateStartTime.HasValue || !newPeopleGiftRule.CreateEndTime.HasValue)
                    return false;
                if (card.CreateTime < newPeopleGiftRule.CreateStartTime.Value || card.CreateTime > newPeopleGiftRule.CreateEndTime.Value)
                    return false;
            }
            else
            {
                if (!newPeopleGiftRule.Day.HasValue || newPeopleGiftRule.Day.Value <= 0)
                    return false;
                if (card.CreateTime < DateTime.Now.AddDays(1).Date.AddDays(-newPeopleGiftRule.Day.Value))
                {
                    return false;
                }
            }
            return true;
        }
        #region 前置校验-其中不含有数量校验
        public async Task<Tuple<bool, string>> CheckForExchangeGift(CheckForExchangeGiftRequest request, GiftInfo gift, MallCardGetResponse mallCard)
        {
            #region 会员基础信息判断
            if (mallCard.Code != 1 || mallCard.Data == null)
            {
                return new Tuple<bool, string>(false, "会员服务暂不可用，请详询客服");
            }

            MemberPro.ContractModel.Service.V1.MemberPlus.GetInfoByUIDModel vipUser = null;

            #region 是否是付费会员 此迭代即将作废
            if (gift.IsNeedVIPCard)
            {
                var vipUserRes = await Mc.MemberPro.Service.Client.APIClient.GetInstance.GetInfoByUIDAsync(new MemberPro.ContractModel.Service.V1.MemberPlus.GetInfoByUIDRequest
                {
                    MallID = gift.MallID.Value,
                    UserID = mallCard.Data.UID
                });
                if (vipUserRes.Code == 1 && vipUserRes.Data.MemberPlusStatus != MemberPro.Code.Common.MemberPlusStatusC.Take_Effect)
                {
                    vipUser = vipUserRes.Data;
                    var vipConfig = await Mc.MemberPro.Service.Client.APIClient.GetInstance.GetConfigByMallIDAsync(new MemberPro.ContractModel.Service.V1.MemberPlus.GetConfigByMallIDRequest
                    {
                        MallID = gift.MallID.Value
                    });
                    var vname = "-";
                    if (vipConfig.Code == 1)
                    {
                        vname = vipConfig.Data?.Name;
                    }
                    return new Tuple<bool, string>(false, $"本活动仅限{vname}可参与");
                }
            }
            #endregion
            #endregion
            #region 礼品基础校验
            if (gift == null || (gift != null && gift.Status != GiftStatus.Normal))
            {
                return new Tuple<bool, string>(false, "此礼品已下架，敬请期待");
            }
            // 客服台兑换礼品
            if (request.ExchangeSource == ExchangeSource.MpBackground)
            {
                if (!gift.IsMPGift)
                {
                    return new Tuple<bool, string>(false, "此礼品非客服台礼品，不可兑换");
                }
                gift.Bonus = gift.MPPrice;// 积分使用客服台积分
            }

            if (gift.OnlineTime.Value > DateTime.Now || (gift.ExchangeStartTime.HasValue && gift.ExchangeStartTime.Value > DateTime.Now))
            {
                return new Tuple<bool, string>(false, "礼品兑换尚未开始，敬请期待");
            }
            else if (gift.OfflineTime.Value < DateTime.Now || (gift.ExchangeEndTime.HasValue && gift.ExchangeEndTime.Value < DateTime.Now))
            {
                return new Tuple<bool, string>(false, "此礼品已停止兑换");
            }

            var mallGiftConfig = await _mallGiftConfigRepo.GetMallGiftConfig(gift.MallID.Value);
            //预兑换验证不需要验证  用户单次兑换最大数量
            //if ((mallGiftConfig == null && request.Count > 1) || (mallGiftConfig != null && mallGiftConfig.SigleExchangeMaxCount < request.Count))
            //{
            //    return new Tuple<bool, string>(false, "兑换的太多了，篮子里装不下了~");
            //}

            // 判断礼品是否投放成功
            if (gift.CRMGiftNoCoupon != 1 && (string.IsNullOrEmpty(gift.CardVoucherRealID) && gift.VoucherCoupons == null) && gift.ExpressType == ExpressType.SelfPickUp)
            {
                return new Tuple<bool, string>(false, "礼品券投放失败，如有疑问请联系客服~");
            }

            #region 是否新用户专享

            if (!IsNewPeopleGift(gift, mallCard.Data))
            {
                return new Tuple<bool, string>(false, "抱歉，本礼品仅限新注册会员可购买");
            }
            #endregion

            #region 卡等级判断
            var levelValid = false;
            var levelValidMsg = $"仅限以下卡等级可购买：{string.Join(",", gift.MallCardTypeList.Select(e => e.Name))}";
            if (gift.IsNeedCard.HasValue && gift.IsNeedCard.Value && gift.MallCardTypeList != null && gift.MallCardTypeList.Count > 0)
            {
                if (mallCard.Data.CardTypeID.HasValue)
                {
                    var selectCrdTypeLS = gift.MallCardTypeList.Where(e => e.ID == mallCard.Data.CardTypeID.Value && !e.IsVipCard);
                    if (selectCrdTypeLS != null && selectCrdTypeLS.Count() > 0)
                    {
                        levelValid = true;
                    }
                }
                else
                {
                    levelValid = true;
                }
                if (!levelValid)
                {
                    // 付费会员判断 2019年9月24日
                    var vipCardTypes = gift.MallCardTypeList.Where(e => e.IsVipCard).ToList();
                    if (vipCardTypes.Count > 0)
                    {
                        var vipUserRes = await Mc.MemberPro.Service.Client.APIClient.GetInstance.GetInfoByUIDAsync(new MemberPro.ContractModel.Service.V1.MemberPlus.GetInfoByUIDRequest
                        {
                            MallID = gift.MallID.Value,
                            UserID = mallCard.Data.UID
                        });
                        if (vipUserRes.Code == 1 && vipUserRes.Data.MemberPlusStatus == MemberPro.Code.Common.MemberPlusStatusC.Take_Effect)
                        {
                            vipUser = vipUserRes.Data;
                            if (vipCardTypes.Any(e => e.ID == vipUser.CardLevelID))
                            {
                                levelValid = true;
                            }
                        }
                    }
                }
            }
            else levelValid = true;
            if (!levelValid)
            {
                return new Tuple<bool, string>(false, levelValidMsg);
            }
            #endregion

            #region 优惠价购买
            if (!string.IsNullOrEmpty(request.DiscountID))
            {
                if (gift.DiscountPrices == null)
                {
                    return new Tuple<bool, string>(false, "无效的等级优惠");
                }
                var discount = gift.DiscountPrices.FirstOrDefault(e => e.DiscountID == request.DiscountID);
                if (discount == null)
                {
                    return new Tuple<bool, string>(false, "无效的等级优惠");
                }
                if (!discount.IsVipCard)//mallCard.Data.CardTypeID.HasValue
                {
                    if (!mallCard.Data.CardTypeID.HasValue || discount.ID != mallCard.Data.CardTypeID.Value)
                    {
                        return new Tuple<bool, string>(false, "无效的等级优惠");
                    }
                }
                else
                {
                    if (vipUser == null)
                    {
                        var vipUserRes = await Mc.MemberPro.Service.Client.APIClient.GetInstance.GetInfoByUIDAsync(new MemberPro.ContractModel.Service.V1.MemberPlus.GetInfoByUIDRequest
                        {
                            MallID = gift.MallID.Value,
                            UserID = mallCard.Data.UID
                        });
                        if (vipUserRes.Code == 1 && vipUserRes.Data.MemberPlusStatus == MemberPro.Code.Common.MemberPlusStatusC.Take_Effect)
                        {
                            vipUser = vipUserRes.Data;
                            if (discount.ID != vipUser.CardLevelID)
                            {
                                return new Tuple<bool, string>(false, "无效的等级优惠");
                            }
                        }
                    }
                }
                // 折扣价与积分
                gift.Bonus = discount.Bonus;
                gift.PayMoney = discount.Price;

            }
            #endregion
            //预兑换验证不需要验证礼品库存不足购买数量
            //if (gift.CouponCount < request.Count)
            //{
            //    var errMsg = request.Count == 1 ? "礼品库存不足" : string.Format("您本次兑换的礼品数量为{0}个,当前本礼品券剩余数量为{1}个,请重新选择数量后兑换。", request.Count, gift.CouponCount);
            //    return new Tuple<bool, string>(false, errMsg);
            //}
            //不计算实时积分会拖垮第三方接口
            //if (request.Count * gift.Bonus > mallCard.Data.Bonus)
            //{
            //    return new Tuple<bool, string>(false, "积分不足~");
            //}
            #endregion
            #region  周期
            #region 库存限制
            if (gift.LimitStockType != LimitStockType.None)
            {
                if (gift.LimitStockCount <= 0)
                {
                    return new Tuple<bool, string>(false, $"{EnumDataDict.LimitStockTypeDict[gift.LimitStockType]}礼品已售罄");
                }
            }
            #endregion

            #endregion
            #region 兑换权益限制-优惠核心校验
            if (!string.IsNullOrEmpty(gift.DiscountCoreId)) //含有优惠核心的配置
            {
                var DiscountQueryRes = await Mc.ZGDiscount.Service.Client.ServiceClient.GetInstance.DiscountQuery(new Mc.ZGDiscount.Service.ContractModel.DiscountCore.QueryRequest()
                {
                    BusinessID = gift.ID.ToString(),
                    MallID = gift.MallID.Value,
                    BusiType = BusiType.ExchangeGift,
                    SceneID = SceneType.PointExchange,
                    SerialNo = Guid.NewGuid().ToString(),
                    UID = mallCard.Data.UID,
                    CardNo = mallCard.Data.CardNo,
                    Mobile = mallCard.Data.Mobile,
                    RefID = mallCard.Data.RefID,
                    CardTitle = mallCard.Data.CardTitle,
                    CardTypeID = mallCard.Data.CardTypeID ?? 0,
                    Bonus = mallCard.Data.Bonus,
                });
                if (DiscountQueryRes.Code != 1 || DiscountQueryRes.Data == null)
                {
                    return new Tuple<bool, string>(false, $"兑换权益限制获取失败");
                }
                else
                {
                    if (DiscountQueryRes.Data.IsEnabled)
                    {
                        if (!DiscountQueryRes.Data.CanUse)
                        {
                            return new Tuple<bool, string>(false, $"抱歉，暂不符合兑换条件，详见礼品详情说明");
                        }
                        if (DiscountQueryRes.Data.CanUseCount.HasValue && DiscountQueryRes.Data.CanUseCount <= 0)
                        {
                            return new Tuple<bool, string>(false, $"抱歉，超出礼品兑换次数限制");
                        }
                    }
                }
            }
            #endregion
            #region 高级限购校验
            if (gift.IsAdvancedRestriction)
            {
                if (gift.AdvancedRestriction == AdvancedRestriction.EveryWeek && gift.WeekRestriction != WeekRestriction.NoLimit)
                {
                    int weekNow = Convert.ToInt32(DateTime.Now.DayOfWeek);//从周日始至周六止[0-6]) 
                    if (weekNow == 0)
                    {
                        weekNow = 7;
                    }
                    if ((WeekRestriction)weekNow != gift.WeekRestriction)
                    {
                        return new Tuple<bool, string>(false, $"本礼品仅限每周{gift.WeekRestriction.GetDesc()}可兑换");
                    }
                }
            }
            //预计算不需要计算用户礼品兑换上线
            //var staticId = "";
            //if (gift.MaxChangeCount > 0)
            //{
            //    var regTimeArea = GenerateDateTime(gift);
            //    if (request.Count > gift.MaxChangeCount)
            //    {
            //        return new Tuple<bool, string>(false, "本礼品限购次数达到上限");
            //    }
            //    var statics = await exchangeStatisticsRepo.UpdateExchangedCount(gift.ID, request.UID, request.Count, gift.MaxChangeCount, regTimeArea.Item1, regTimeArea.Item2);
            //    if (statics == null)
            //    {
            //        return new Tuple<bool, string>(false, "本礼品限购次数达到上限");
            //    }
            //    staticId = statics.ID;
            //}
            #endregion
            return new Tuple<bool, string>(true, "");
        }
        /// <summary>
        /// /礼品兑换前置预校验
        /// </summary>
        /// <param name="request"></param>
        /// <param name="gift"></param>
        /// <param name="mallCard"></param>
        /// <returns></returns>
        public async Task<ContractModel.ResponseModel> CheckForExchangeGift(CheckForExchangeGiftRequest request)
        {
            var mallCard = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest { MallID = request.MallID, UserID = request.UID, ISRealBonus = false });
            //  礼品
            var gift = await _giftInfoRepo.GetGiftInfo(request.GID, request.MallID);
            var checkResult = await CheckForExchangeGift(request, gift, mallCard);
            if (!checkResult.Item1)
            {
                return new ContractModel.ResponseModel()
                {
                    Code = 0,
                    Message = checkResult.Item2
                };
            }
            else
            {
                return new ContractModel.ResponseModel()
                {
                    Code = 1
                };
            }
        }
        #endregion
        /// <summary>
        /// 兑换礼品
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Task<ExchangeResponse> ExchangeGift(ExchangeRequest request, bool isMp = false)
        {
            return ExchangeGiftCore(request, isMp, false, DateTime.Now);
        }

        /// <summary>仅供已认证的用户提交订单入口调用。</summary>
        public Task<ExchangeResponse> ExchangeGiftForUser(ExchangeRequest request)
        {
            return ExchangeGiftCore(request, false, true, DateTime.Now);
        }

        private async Task<ExchangeResponse> ExchangeGiftCore(ExchangeRequest request, bool isMp, bool useRisk, DateTime firstRequestTime)
        {
            var exchangeResponse = new ExchangeResponse() { Code = 1 };
            GiftRiskRecord riskRecord = null;
            if (useRisk && !string.IsNullOrWhiteSpace(request.RiskEventID))
            {
                try
                {
                    riskRecord = await _giftRiskControlService.GetVerificationEventAsync(request);
                }
                catch (ArgumentException ex)
                {
                    return new ExchangeResponse { Code = 0, Message = ex.Message };
                }
                var verificationResponse = await _giftRiskControlService.SubmitVerificationResultAsync(riskRecord, request.VerifySlideTokenCRequest);
                if (verificationResponse != null)
                {
                    return verificationResponse;
                }
                GiftRiskControlService.AttachResponse(exchangeResponse, riskRecord);
            }
            #region 准备数据
            #region 获取礼品详情和礼品配置
            //  礼品
            var gift = await _giftInfoRepo.GetGiftInfo(request.GID, request.MallID);
            var config = await _mallGiftConfigRepo.GetMallGiftConfig(request.MallID);
            if (gift == null)
            {
                return new ExchangeResponse()
                {
                    Code = 0,
                    Message = "未找到礼品"
                };
            }
            #endregion
            #region 验证图型码
            if (riskRecord == null && config != null && config.IsCaptcha && gift.IsCaptcha)
            {
                if (string.IsNullOrEmpty(request.CaptchaKeyword) || string.IsNullOrEmpty(request.CaptchaVCode))
                {
                    return new ExchangeResponse()
                    {
                        Code = 0,
                        Message = "请输入图形码"
                    };
                }
                var checkVCodeCSAsyncRes = await Common.Service.Client.CommonServiceClient.GetInstance.CheckVCodeCSAsync(new Common.Service.ContractModel.CheckVCodeRequest()
                {
                    Type = 2,
                    Scene = MobileType.Gift,
                    MallID = request.MallID,
                    Keyword = request.CaptchaKeyword,
                    VCode = request.CaptchaVCode,
                });
                if (checkVCodeCSAsyncRes.Code != 1)
                {
                    return new ExchangeResponse()
                    {
                        Code = checkVCodeCSAsyncRes.Code,
                        Message = checkVCodeCSAsyncRes.Message
                    };
                }
            }
            #endregion
            #region 获取用户和会员信息
            var userRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new UserGetRequest
            {
                MallID = request.MallID,
                UID = request.UID
            });
            if (userRes.Code != 1)
            {
                exchangeResponse.Code = 0;
                exchangeResponse.Message = "用户信息不存在";
                return exchangeResponse;
            }
            var mallCard = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest { MallID = request.MallID, UserID = request.UID, ISRealBonus = true });
            //不判断会员是否存在，PreCheckForExchangeGift前置校验方法有校验
            #endregion
            #endregion

            if (useRisk && riskRecord == null)
            {
                var evaluation = await _giftRiskControlService.EvaluateAsync(request, gift, mallCard?.Data?.Mobile, firstRequestTime);
                riskRecord = evaluation.Record;
                if (evaluation.Response != null)
                {
                    return evaluation.Response;
                }
                GiftRiskControlService.AttachResponse(exchangeResponse, riskRecord);
            }

            #region 前置校验
            #region 接口强制校验 —判断单次兑换券数量不能大于100
            var scount = 1;
            if (gift.VoucherCoupons != null)
            {
                scount = gift.VoucherCoupons.Sum(e => e.Count);
            }
            if (scount * request.Count > 100)
            {
                exchangeResponse.Code = 0;
                exchangeResponse.Message = "单次兑换券数量不能大于100";
                return exchangeResponse;
            }
            #endregion
            #region  礼品配置相关的检验和获取限购ID
            var checkResult = await PreCheckForExchangeGift(request, gift, mallCard);
            if (!checkResult.Item1)
            {
                exchangeResponse.Code = 0;
                exchangeResponse.Message = checkResult.Item2;
                return exchangeResponse;
            }
            var staticId = checkResult.Item2;
            #endregion
            #endregion

            #region 处理券，（兼职很早之前老礼品只有一张券的情况）
            if (gift.ExpressType == ExpressType.SelfPickUp)
            {
                if (gift.VoucherCoupon != null)
                {
                    gift.VoucherCoupons = new List<MutiVoucherCoupon> {
                       new MutiVoucherCoupon {
                           BeginTime = gift.VoucherCoupon.BeginTime,
                           CardVoucherRealID = gift.CardVoucherRealID,
                           Count = 1,
                           EndTime = gift.VoucherCoupon.EndTime,
                           ID = gift.VoucherCoupon.ID,
                           IsPwdForVerify = gift.VoucherCoupon.IsPwdForVerify,
                           JoinShopStr = gift.VoucherCoupon.JoinShopStr,
                           LockCount = gift.StockCount,
                           Name  = gift.VoucherCoupon.Name,
                           RuleNo = gift.VoucherCoupon.RuleNo,
                           StatuName =gift.VoucherCoupon.StatuName,
                           StoreCount = gift.VoucherCoupon.StoreCount,
                           StoreOverCount = gift.VoucherCoupon.StoreOverCount,
                           TypeName = gift.VoucherCoupon.TypeName,
                           Verification = gift.VoucherCoupon.Verification,
                           YXQ = gift.VoucherCoupon.YXQ,
                           PlatformType =  CouponPlatformType.MallcooCoupon
                       }
                    };
                }
            }
            #endregion

            #region 初始化
            var giftOrder = new GiftOrder
            {
                CardGrade = mallCard.Data.CardTitle,
                CardID = mallCard.Data.RefID,
                CardNo = mallCard.Data.CardNo,
                CurrencyType = Mc.Gift.Enum.CurrencyType.Bonus,
                GiftID = gift.ID,
                GiftName = gift.Name,
                MallID = gift.MallID.HasValue ? gift.MallID.Value : 0,
                MallName = gift.MallName,
                Mobile = mallCard.Data.Mobile,
                UserName = userRes.Data.UserName ?? userRes.Data.NickName,
                GiftNo = gift.ItemNo,
                GiftType = gift.GiftType,
                Photo = gift.Photo,
                Price = gift.Bonus,
                Thumbnail = gift.IsHaveThumbnail ? gift.Thumbnail : "",
                IsMPGift = gift.IsMPGift,
                UID = request.UID,
                CreateTime = DateTime.Now,
                UpdateTime = DateTime.Now,
                ExchangeSource = request.ExchangeSource,
                OrderNo = await _incrementedService.GetOrderNo(request.MallID),
                RealCount = request.Count,
                RealFee = request.Count * gift.Bonus,
                ReduceFeeStatus = ReduceFeeStatus.UnReduce,//未扣减
                SendCouponStatus = SendCouponStatus.UnSendCoupon,//未发券
                Status = OrderStatus.Failed,// 默认订单为关闭状态
                StaticsID = staticId,
                GiftPayType = gift.PayType,
                PayType = PayType.NoSelect.GetValue(),
                PayStatus = OrderPayStatus.UnKnow,
                DataSource = (int)request.DataSource,
                UnitPrice = gift.PayMoney,
                CouponType = CouponType.MallCooCoupon,
                GiftCategoryID = gift.GiftCategoryID,
                GiftCategoryName = gift.GiftCategoryName,
                IsShowTakePlace = gift.IsShowTakePlace,
                TakePlace = gift.TakePlace,
                //无优惠核心，则状态的初始值是无，有优惠核心，状态的初始值是未扣除
                DiscountCoreDeductStatus = string.IsNullOrEmpty(gift.DiscountCoreId) ? DiscountCoreDeductStatus.Un : DiscountCoreDeductStatus.UnDeduct,
                DiscountCoreDeduct = new DiscountCoreDeduct(),
                AuthApplyId = request.AuthApplyId,
                DiscountDeductStatus = request.RightsList == null || request.RightsList.Count <= 0 ?
               DiscountDeductStatus.Un : DiscountDeductStatus.UnDeduct,
                RightsList = request.RightsList?.Select(item => new Entity.RightsModel()
                {
                    OrderRecord = item.OrderRecord,
                    RightsID = item.RightsID,
                    RightsName = item.RightsName,
                    Amount = item.Amount,
                })?.ToList() ?? new List<Entity.RightsModel>(),
                Operator = request.Operator,
                OperatorId = request.OperatorId,
                IsRefund = gift.IsRefund,
                RefundInfo = gift.RefundInfo,
                Remarks = isMp ? request.Remarks : "",
                IsSplitOrder = request.IsSplitOrder,
                ExchangeMethod = gift.ExchangeMethod
            };
            // 添加快递信息
            if (gift.ExpressType == ExpressType.Express)
            {
                giftOrder.ShipStatus = ShipStatus.NotShip;
                giftOrder.ExpressType = ExpressType.Express;
                giftOrder.ShippingAddress = request.Express?.Address;
                giftOrder.ShippingMobile = request.Express?.Mobile;
                giftOrder.ShippingName = request.Express?.ShippingName;
                giftOrder.ProvincialAreas = request.Express?.ProvincialAreas;
            }
            //混合支付同步判断是否有优惠
            if (giftOrder.GiftPayType == GiftPayType.MixedPayment)
            {
                giftOrder.PayStatus = OrderPayStatus.UnPay;
                giftOrder.AllMoney = request.Count * gift.PayMoney;
                if (giftOrder.RightsList != null && giftOrder.RightsList.Count >= 0)
                {
                    giftOrder.DiscountMoney = ((double)giftOrder.RightsList.Sum(x => decimal.Parse(String.Format("{0:F}", x.Amount / 100.0))));
                }
                if (giftOrder.DiscountMoney < 0)
                {
                    exchangeResponse.Code = 0;
                    exchangeResponse.Message = "订单异常";
                    return exchangeResponse;
                }
                decimal allMoney = decimal.Parse(String.Format("{0:F}", giftOrder.AllMoney));
                decimal discountMoney = decimal.Parse(String.Format("{0:F}", giftOrder.DiscountMoney));
                decimal payMoney = decimal.Subtract(allMoney, discountMoney);
                giftOrder.PayMoney = ((double)payMoney);
                giftOrder.PayMoney = giftOrder.PayMoney < 0 ? 0 : giftOrder.PayMoney;
                giftOrder.DiscountMoney = giftOrder.PayMoney < 0 ? ((double)allMoney) : giftOrder.DiscountMoney;
            }
            //是否等级优惠价
            if (!string.IsNullOrEmpty(request.DiscountID))
            {
                var discount = gift.DiscountPrices.FirstOrDefault(e => e.DiscountID == request.DiscountID);
                giftOrder.IsVipCard = discount.IsVipCard;
                giftOrder.Discount = discount;
            }
            if (gift.ExpressType == ExpressType.SelfPickUp)
            {
                // 发圈数量
                giftOrder.CouponSendList = gift.VoucherCoupons.Select(e => new CouponSend
                {
                    ID = e.ID,
                    Count = e.Count * giftOrder.RealCount,
                    CardVoucherRealID = e.CardVoucherRealID,
                    Name = e.Name,
                    RuleNo = e.RuleNo,
                    TypeName = e.TypeName
                }).ToList();
            }
            #endregion

            #region 减库存
            GiftInfo gift_exchange = await UpdateCouponCount(gift, giftOrder, request.Count);
            if (gift_exchange == null)
            {
                if (!string.IsNullOrEmpty(staticId))
                {
                    // 还原高级限购
                    await _exchangeStatisticsRepo.UpdateExchangedCountByID(staticId, -request.Count);
                }
                exchangeResponse.Code = 0;
                exchangeResponse.Message = "礼品库存不足";
                return exchangeResponse;
            }
            #endregion

            #region 预生成订单 及 日志
            giftOrder.RiskEventID = riskRecord?.ID;
            await _giftOrderRepo.InsertAsync(giftOrder);
            await _giftRiskRecordService.AssociateOrderAsync(giftOrder);
            var operationDesc = $"创建礼品订单成功,扣减礼品库存：{request.Count}";
            await AddGiftOrderLog(giftOrder, GiftOrderLogStatus.Create, operationDesc);
            #endregion
            #region 生成子订单项
            List<GiftOrderItem> orderItems = await SplitOrder(giftOrder, gift);
            await _giftOrderItemRepo.InsertBatchAsync(orderItems);
            await AddGiftOrderLog(giftOrder, GiftOrderLogStatus.Create, $"创建礼品订单项成功");
            #endregion

            #region 扣除优惠核心机会
            if (!string.IsNullOrEmpty(gift.DiscountCoreId))
            {
                var discountDeductRes = await DiscountDeduct(giftOrder, gift, mallCard.Data);
                if (!discountDeductRes.Item1)
                {
                    exchangeResponse.Code = 0;
                    exchangeResponse.Message = discountDeductRes.Item2;
                    return exchangeResponse;
                }
            }
            #endregion

            #region 扣除优惠价格
            if (giftOrder.DiscountDeductStatus == DiscountDeductStatus.UnDeduct)
            { //扣减优惠价格
                if (gift.PayType != GiftPayType.MixedPayment || giftOrder.PayMoney < 0 || giftOrder.AllMoney <= 0)
                {
                    exchangeResponse.Code = CodeEnum.Error.GetValue();
                    exchangeResponse.Message = "优惠金额异常";
                    // 更新订单状态
                    operationDesc = $"优惠金额异常";
                    await AddGiftOrderLog(giftOrder, GiftOrderLogStatus.Expired, operationDesc);
                    giftOrder.Status = OrderStatus.Cancelled;
                    giftOrder.DiscountDeductStatus = DiscountDeductStatus.DeductFail;
                    await _giftOrderRepo.UpdateGiftOrderStatus(giftOrder);
                    return exchangeResponse;
                }
                var discountDeductRes = await AmountDiscountDeduct(giftOrder, gift, mallCard.Data);
                if (!discountDeductRes.Item1)
                {
                    exchangeResponse.Code = 0;
                    exchangeResponse.Message = discountDeductRes.Item2;
                    return exchangeResponse;
                }
            }
            #endregion

            #region 扣减积分
            if (gift.Bonus >= 0)
            {
                var bonusStatus = GiftOrderLogStatus.ReduceSuccess;
                var errLog = "";
                var message = "";
                #region 猫酷礼品积分扣减
                if (gift.GiftType == Gift.Enum.GiftType.MallCooGift)
                {
                    if (gift.Bonus > 0)
                    {
                        var other = "";
                        if (!string.IsNullOrEmpty(gift.Remark) || !string.IsNullOrEmpty(gift.ItemNo))
                        {
                            other = JsonConvert.SerializeObject(new
                            {
                                Name = gift.Name,
                                PromotionID = gift.Remark,
                                Worth = gift.MarketPrice.HasValue ? gift.MarketPrice.Value : 0,
                                IncrementedNo = string.Format("{0:0000}", await _incrementedService.GetIncrementedNo(request.MallID)),
                                ItemNo = gift.ItemNo,
                                Count = request.Count//数量
                            });
                        }

                        try
                        {
                            #region 用户中心扣减积分
                            var bonusResult = await Mc.ClientUser.Service.Client.APIClient.GetInstance.ModifyVipBonusAsync(new BonusPostRequest
                            {
                                Bonus = -gift.Bonus * request.Count,
                                BonusAction = ClientUser.Enum.BonusAction.Gift_Redu,
                                BonusTime = DateTime.Now,
                                CreatorID = mallCard.Data.UID,
                                // Creator = mallCard.Data.UserName,
                                MallID = request.MallID,
                                Reason = gift.Name,
                                UserID = request.UID,
                                Cost = 0,
                                Pwd = request.Password,
                                Other = other,
                                RefID = "gift-new-" + giftOrder.ID.ToString()
                            });
                            message = bonusResult.Message;
                            if (bonusResult.Code == 7)// 超时
                            {
                                bonusStatus = GiftOrderLogStatus.ReduceTimeout;
                                errLog = JsonConvert.SerializeObject(bonusResult);
                            }
                            else if (bonusResult.Code != 1)// 失败
                            {
                                bonusStatus = GiftOrderLogStatus.ReduceFail;
                                errLog = JsonConvert.SerializeObject(bonusResult);
                            }
                            #endregion
                        }
                        catch (Exception ex)
                        {
                            bonusStatus = GiftOrderLogStatus.ReduceTimeout;
                            errLog = JsonConvert.SerializeObject(ex);
                        }

                    }
                }
                #endregion

                #region crm礼品兑换
                else// 积分换礼接口
                {
                    try
                    {
                        var ret = MallCardOutSideHelper.ExchangeGift(new ExchangeGiftParam
                        {
                            Code = gift.ItemNo,
                            Count = request.Count,
                            MallID = request.MallID,
                            Other = JsonConvert.SerializeObject(new
                            {
                                PromotionID = gift.Remark,
                                Bonus = gift.Bonus
                            }),
                            Query = mallCard.Data.RefID,
                            QueryType = MVip.Code.Enum.QueryType.CardNo,
                            TradeSerialNo = "gift-new-" + giftOrder.ID.ToString()
                        });

                        message = ret.Message;
                        if (ret.Code == -1)
                        {
                            bonusStatus = GiftOrderLogStatus.ReduceTimeout;
                        }
                        else if (ret.Code == 1)
                        {
                            giftOrder.ThirdVCode = ret.Data?.Code;
                            bonusStatus = GiftOrderLogStatus.ReduceSuccess;
                        }
                        else
                        {
                            bonusStatus = GiftOrderLogStatus.ReduceFail;
                        }
                        errLog = JsonConvert.SerializeObject(ret);
                    }
                    catch (Exception ex)
                    {

                        bonusStatus = GiftOrderLogStatus.ReduceTimeout;
                        errLog = JsonConvert.SerializeObject(ex);
                    }
                }
                #endregion

                // 兑换失败
                if (bonusStatus != GiftOrderLogStatus.ReduceSuccess)
                {
                    giftOrder.ReduceFeeStatus = ReduceFeeStatus.Timeout;
                    if (bonusStatus == GiftOrderLogStatus.ReduceFail)
                    {
                        giftOrder.ReduceFeeStatus = ReduceFeeStatus.Failed;
                    }
                    var desc = string.Format("积分扣减失败, 积分扣减状态：" + giftOrder.ReduceFeeStatus.GetDesc() + "，返还参与次数,返还参与次数结果：");
                    //归还机会
                    await AmountDiscountRreturn(giftOrder, gift, mallCard.Data, desc);
                    await UpdateCouponCount(gift, giftOrder, -request.Count);
                    //// 还原库存
                    //if (gift.LimitStockType == LimitStockType.None)
                    //{
                    //    // 还原库存
                    //    await _giftInfoRepo.UpdateCouponCount(request.GID, -request.Count);
                    //}
                    //else
                    //{
                    //    await _giftInfoRepo.UpdateCouponCount(request.GID, -request.Count, GiftUtil.GenerateDateTime(giftOrder.CreateTime, gift.LimitStockType));
                    //}
                    if (!string.IsNullOrEmpty(staticId))
                    {
                        // 还原限购信息
                        await _exchangeStatisticsRepo.UpdateExchangedCountByID(staticId, -request.Count);
                    }

                    // 更新订单状态
                    giftOrder.Status = OrderStatus.Failed;
                    await _giftOrderRepo.UpdateGiftOrderStatus(giftOrder);

                    // log
                    operationDesc = $"积分扣减失败,积分扣减状态：{giftOrder.ReduceFeeStatus.GetDesc()},退还礼品库存：{giftOrder.RealCount},订单状态：已关闭";
                    await AddGiftOrderLog(giftOrder, bonusStatus, operationDesc, errLog);

                    exchangeResponse.Code = 0;
                    if (await GetConfigMessage(request.MallID))// 去掉crm礼品的限制
                    {
                        exchangeResponse.Message = message;
                    }
                    else
                    {
                        if (gift.GiftType == Gift.Enum.GiftType.MallCooGift)
                        {
                            exchangeResponse.Message = message;
                        }
                        else
                        {
                            exchangeResponse.Message = "礼品兑换失败，请详询客服";
                        }
                    }
                    return exchangeResponse;
                }

                giftOrder.ReduceFeeStatus = ReduceFeeStatus.Reduced;
                if (gift.Bonus > 0)
                {
                    await _giftRiskRecordService.SetPaidBonusAsync(giftOrder);
                }
                operationDesc = $"积分扣减成功,兑换礼品：{giftOrder.RealCount},扣除积分：{giftOrder.RealFee}";
                await AddGiftOrderLog(giftOrder, bonusStatus, operationDesc);
            }
            else
            {
                // 0积分直接算成功
                giftOrder.ReduceFeeStatus = ReduceFeeStatus.Reduced;
            }
            #endregion

            #region 混合支付
            if (giftOrder.GiftPayType == GiftPayType.MixedPayment
                && request.ExchangeSource != ExchangeSource.MpBackground)
            {
                if (giftOrder.PayMoney > 0)
                {
                    // 超过20分钟,订单自动关闭
                    if ((DateTime.Now - giftOrder.CreateTime).TotalMinutes > 20)
                    {

                        exchangeResponse.Code = CodeEnum.Error.GetValue();
                        exchangeResponse.Message = "订单已过期,请重新下单";
                        // 更新订单状态
                        operationDesc = $"积分扣减成功,订单已过期,创建时间{giftOrder.CreateTime.ToString("yyyy-MM-dd HH:mm:ss")},支付时间：{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}";
                        await AddGiftOrderLog(giftOrder, GiftOrderLogStatus.Expired, operationDesc);
                        giftOrder.Status = OrderStatus.Cancelled;
                        giftOrder.PayStatus = OrderPayStatus.Timeout;
                        await _giftOrderRepo.UpdateGiftOrderStatus(giftOrder);
                        return exchangeResponse;
                    }

                    return await CreatePayOrder(giftOrder, request.CallbackUrl);
                }
                else
                {
                    // 0金额直接算成功
                    giftOrder.PayStatus = OrderPayStatus.Payed;
                }
            }
            #endregion

            #region 发券
            giftOrder.SendCouponStatus = SendCouponStatus.SentCoupon;
            if (gift.CRMGiftNoCoupon != 1 && gift.ExpressType == ExpressType.SelfPickUp && !await SendCoupon(giftOrder, gift, orderItems))
            {
                exchangeResponse.Code = 0;
                exchangeResponse.Message = "发券失败,请联系客服";
                return exchangeResponse;
            }
            else
            {
                giftOrder.Status = OrderStatus.Success;
                // 更新订单状态
                await _giftOrderRepo.UpdateGiftOrderStatus(giftOrder);
            }
            #endregion
            #region 推送消息
            //try
            //{
            //    // 兑换成功推送消息
            //    _templateMessageService.Send(new Mc.MessageCenter.Protocol.Std.TemplateMessage
            //    {
            //        MallId = (int)giftOrder.MallID,
            //        // 业务模块编号
            //        BusinessModuleId = "Gift_Bonus",
            //        // 节点编号
            //        BusinessNodeId = "Success",
            //        // 参数
            //        Parameters = new Dictionary<string, string> {
            //                            { "OrderName", giftOrder.GiftName },
            //                            { "Count", giftOrder.RealCount.ToString() },
            //                            { "Amount", giftOrder.RealFee.ToString("F0") },
            //                            { "CreateTime", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") },
            //                            { "MallID",giftOrder.MallID.ToString() },
            //                            { "OrderID", giftOrder.ID.ToString() }
            //                        },
            //        Mobile = giftOrder.Mobile,
            //        UserId = giftOrder.UID,
            //    });
            //}
            //catch (Exception)
            //{
            //}
            //兑换成功立即发消息
            if (giftOrder.Status == OrderStatus.Success)
            {
                ExchangeSuccessNotice(giftOrder);
                if (!giftOrder.IsSplitOrder)
                {
                    SplitOrder(giftOrder, orderItems);
                }
            }
            #endregion

            // 返回订单ID
            exchangeResponse.OrderID = giftOrder.ID;
            exchangeResponse.OrderNo = giftOrder.OrderNo;
            // 发布订阅消息
            ExchangeSuccessPublish(giftOrder);

            return exchangeResponse;
        }
        /// <summary>
        /// 兑换成功后的通知
        /// </summary>
        /// <param name="giftOrder"></param>
        private static void ExchangeSuccessPublish(GiftOrder giftOrder)
        {
            try
            {
                var message = new
                {
                    MallID = giftOrder.MallID,
                    UID = giftOrder.UID,
                    GiftType = giftOrder.GiftType,
                    GiftTypeName = giftOrder.GiftType.GetDesc(),
                    CategoryID = giftOrder.GiftCategoryID,
                    CategoryName = giftOrder.GiftCategoryName,
                    GiftName = giftOrder.GiftName,
                    GiftNo = giftOrder.GiftNo,
                    ExpressType = giftOrder.ExpressType,
                    ExpressTypeName = giftOrder.ExpressType.GetDesc(),
                    PayType = giftOrder.GiftPayType,
                    PayTypeName = giftOrder.GiftPayType.GetDesc(),
                    Bonus = giftOrder.RealFee,
                    PayMoney = giftOrder.PayMoney,
                    CreateTime = giftOrder.CreateTime,
                    GiftID = giftOrder.GiftID
                };
                mqclient.Publish<string>(Newtonsoft.Json.JsonConvert.SerializeObject(message),
                    "gift.exchange",
                    "gift");
            }
            catch { }
        }
        /// <summary>
        /// ThirdGiftExchangeFailMessage
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<bool> GetConfigMessage(long mallID)
        {
            try
            {
                //var configSpec = await MallCoo.CustomApi.Service.Client.APIClient.GetInstance.GetMallExtentionConfigAsync(new Custom.ClientApp.Service.ContractModel.MallExtentionConfig.MallExtentionConfigRequest
                //{
                //    MallID = mallID,
                //    ConfigKey = "ThirdGiftExchangeFailMessage"
                //});
                //if (configSpec.Code == 1 && !string.IsNullOrEmpty(configSpec.Data?.ConfigValue))
                //{
                //    return configSpec.Data.ConfigValue.Trim() == "1";
                //}
            }
            catch { }
            return false;
        }

        /// <summary>
        /// 创建支付平台支付单
        /// </summary>
        /// <param name="order"></param>
        /// <param name="callbackUrl"></param>
        /// <returns></returns>
        private async Task<ExchangeResponse> CreatePayOrder(GiftOrder order, string callbackUrl)
        {
            //order.OrderTradeNo = await incrementedService.GetOrderTradeNo(order.MallID);
            order.OrderTradeNo = order.OrderNo;
            //  生成支付中心支付单
            var payOrder = new PayOrderRequest
            {
                OrderNo = order.OrderTradeNo,
                Amount = (decimal)order.PayMoney,
                MallId = order.MallID,
                ExtendStr = "{\"数量\":\"" + order.RealCount + "\",\"单价\":\"" + order.UnitPrice + "\"}",//详细
                OrderDes = string.Format("{0}：{1}元", order.GiftName, order.PayMoney),
                UserId = order.UID,
                ExpireMintues = 20,//订单过期时间
                PayTarget = 7,
                ReturnUrl = callbackUrl + order.ID,
                CreateTime = DateTime.Now
            };
            var createPayOrder = await PayService.Instance.CreatePayOrderAsync(payOrder);
            if (createPayOrder.Code != 1)
            {
                await AddGiftOrderLog(order, GiftOrderLogStatus.PayFailed,
                    string.Format("业务系统--->创建支付中心支付单失败，{0}", createPayOrder.Message));
                // 更新订单状态
                await _giftOrderRepo.FindOneAndUpdateAsync(x => x.ID == order.ID, x => x.Set(u => u.OrderTradeNo, order.OrderTradeNo)
                    .Set(u => u.ReduceFeeStatus, order.ReduceFeeStatus)
                    .Set(u => u.PayStatus, OrderPayStatus.UnPay));
                return new ExchangeResponse
                {
                    Code = createPayOrder.Code,
                    Message = createPayOrder.Message
                };
            }
            string payOrderId = createPayOrder.Data.PayOrderId;
            await _giftOrderRepo.FindOneAndUpdateAsync(x => x.ID == order.ID, x => x.Set(u => u.OrderTradeNo, order.OrderTradeNo)
                .Set(u => u.ReduceFeeStatus, order.ReduceFeeStatus)
                .Set(u => u.Status, OrderStatus.Exchanging)
                .Set(u => u.PayOrderId, payOrderId));
            await AddGiftOrderLog(order, GiftOrderLogStatus.Paying,
                string.Format("业务系统--->创建支付中心支付单成功,更新PayOrderID为{0}", payOrderId));
            return new ExchangeResponse
            {
                Code = 1,
                OrderID = order.ID,
                PayOrderID = payOrderId
            };
        }

        /// <summary>
        /// 支付回调
        /// </summary>
        /// <param name="orderTradeNo"></param>
        /// <param name="orderPrice"></param>
        /// <param name="paymentPlatformTradeNo"></param>
        /// <param name="payTime"></param>
        /// <param name="payType"></param>
        /// <returns></returns>
        public async Task<Raven.Rpc.IContractModel.ResponseModel<int>> PayGiftOrderNotify(string orderTradeNo, double orderPrice, string paymentPlatformTradeNo, DateTime payTime, int payType)
        {
            var result = new Raven.Rpc.IContractModel.ResponseModel<int>();
            if (string.IsNullOrEmpty(orderTradeNo))
            {
                result.Code = CodeEnum.Fail.GetValue();
                result.Message = "无效的参数";
                return result;
            }
            var order = await _giftOrderRepo.GetAsync(GiftOrderRepo.Filter.Where(e => e.OrderTradeNo == orderTradeNo));
            string desc = string.Empty;
            string strPay = string.Empty;
            if (order == null)
            {
                desc = string.Format("交易号为:{0}的待支付的订单未找到", orderTradeNo);
                await AddGiftOrderLog(order, GiftOrderLogStatus.PayFailed, desc);
                result.Code = CodeEnum.Fail.GetValue();
                result.Message = desc;
                return result;
            }
            if (order.PayStatus == OrderPayStatus.Payed)
            {
                // 已支付
                desc = string.Format("交易号为:{0}的订单已支付,无需重复支付", orderTradeNo);
                await AddGiftOrderLog(order, GiftOrderLogStatus.PayFailed, desc);
                result.Code = CodeEnum.Success.GetValue();
                result.Message = desc;
                return result;
            }
            if (order.Status == OrderStatus.Cancelled || order.Status == OrderStatus.Failed)
            {
                await _giftRiskRecordService.SetPaidMoneyAsync(order, orderPrice);
                // 退款
                var refundOrderTradeNo = "tde_refund_" + order.OrderTradeNo;
                var refundRes = await Mc.PayCenter.Client.PayService.Instance.RefundAsync(new RefundRequest
                {
                    Amount = (decimal)orderPrice,
                    OperatorName = "mc_phq10083",
                    OperatorUserId = 18140,
                    OrderNo = order.PayOrderId,
                    RefundDes = "订单关闭或取消,自动退款",
                    RefundNo = refundOrderTradeNo
                });
                if (refundRes.Code == 1)
                {
                    // 更新退款状态 及 退款单号
                    await _giftOrderRepo.FindOneAndUpdateAsync(GiftOrderRepo.Filter.Where(e => e.ID == order.ID), GiftOrderRepo.Update
                        .Set(e => e.PayStatus, OrderPayStatus.Refunding).Set(e => e.RefundOrderTradeNo, refundOrderTradeNo));

                    await AddGiftOrderLog(order, GiftOrderLogStatus.PayRefund, $"订单{order.OrderNo}退款单创建成功");
                    result.Code = CodeEnum.Success.GetValue();
                    result.Message = "退款单创建成功";
                    return result;
                }
                else
                {
                    await AddGiftOrderLog(order, GiftOrderLogStatus.PayRefund, $"订单{order.OrderNo}退款单创建失败，{refundRes.Message}");
                    result.Code = CodeEnum.Fail.GetValue();
                    result.Message = "退款单创建失败-" + refundRes.Message;
                    return result;
                }
            }
            try
            {
                order = await _giftOrderRepo.FindOneAndUpdateAsync(GiftOrderRepo.Filter.Where(e => e.ID == order.ID && e.PayStatus == OrderPayStatus.UnPay), GiftOrderRepo.Update
                 .Set(e => e.PaymentPlatformTradeNo, paymentPlatformTradeNo)
                 .Set(e => e.PayStatus, OrderPayStatus.Payed)
                 .Set(e => e.Status, OrderStatus.Payed)
                 .Set(e => e.PayTime, payTime).Set(e => e.PayType, payType));
                if (order == null)
                {
                    desc = string.Format("交易号为:{0}的重复操作", orderTradeNo);
                    result.Code = CodeEnum.Fail.GetValue();
                    result.Message = desc;
                    return result;
                }

                var payMoney = order.PayMoney;
                if (payMoney.ToString("F2") != orderPrice.ToString("F2"))
                {
                    desc = string.Format("支付完成,但交易号为:{0}的订单支付价格{1}不等于订单价格{2}", orderTradeNo, orderPrice, payMoney);
                    await AddGiftOrderLog(order, GiftOrderLogStatus.PayFailed, desc);
                    result.Code = CodeEnum.Fail.GetValue();
                    result.Message = desc;
                    return result;
                }
                await _giftRiskRecordService.SetPaidMoneyAsync(order, orderPrice);
                await AddGiftOrderLog(order, GiftOrderLogStatus.PaySuccess, $"订单{orderTradeNo}支付成功");
                // 支付成功则发券
                var gift = await _giftInfoRepo.GetAsync(order.GiftID);
                // 已支付
                order.PayStatus = OrderPayStatus.Payed;

                if (order.ExpressType == ExpressType.SelfPickUp && gift.CRMGiftNoCoupon != 1)
                {
                    if (gift.CouponType == CouponType.KouBeiCoupon)
                    {
                        //await SendKouBeiCoupon(order, gift);
                    }
                    else
                    {
                        var sl = await SendCoupon(order, gift, null);
                        if (!sl)
                        {
                            // 发券失败
                            result.Code = CodeEnum.Success.GetValue();
                            return result;
                        }
                    }
                }
                else
                {
                    order.SendCouponStatus = SendCouponStatus.SentCoupon;
                    order.Status = OrderStatus.Success;
                    // 更新订单状态
                    await _giftOrderRepo.UpdateGiftOrderStatus(order);
                }
                result.Code = CodeEnum.Success.GetValue();
                if (order.Status == OrderStatus.Success)
                {
                    //发送兑换成功通知
                    ExchangeSuccessNotice(order);
                    if (!order.IsSplitOrder)
                    {
                        SplitOrder(order, new List<GiftOrderItem>());
                    }
                    //SplitOrder(order，gift);
                }
                ExchangeSuccessPublish(order);
                return result;
            }
            catch (Exception ex)
            {
                await AddGiftOrderLog(order, GiftOrderLogStatus.PayFailed, "支付成功,回调接口异常" + ex.Message);
                result.Code = CodeEnum.Fail.GetValue();
                result.Message = ex.Message;
                return result;
            }
        }
        /// <summary>
        /// 支付中心退款成功回调
        /// </summary>
        /// <param name="notify"></param>
        /// <returns></returns>

        public async Task<Raven.Rpc.IContractModel.ResponseModel<int>> RefundCallBackByPayCenter(AppRefundNotify notify)
        {
            var result = new Raven.Rpc.IContractModel.ResponseModel<int>();
            if (string.IsNullOrEmpty(notify.RefundNo))
            {
                result.Code = CodeEnum.Fail.GetValue();
                result.Message = "无效的参数";
                return result;
            }
            if (notify.RefundNo.StartsWith("refund_gto"))
            {
                var returnResult = await ReturnAmountCallBack(notify);
                if (returnResult.Code == CodeEnum.Success.GetValue())
                {
                    return returnResult;
                }
            }
            var order = await _giftOrderRepo.GetAsync(GiftOrderRepo.Filter.Where(e => e.RefundOrderTradeNo == notify.RefundNo), readPreference: ReadPreference.Primary);
            var desc = string.Empty;
            if (order == null)
            {
                // desc = string.Format("退款单号为:{0}的退款订单未找到", notify.RefundNo);
                // await AddGiftOrderLog(order, GiftOrderLogStatus.PayRefund, desc);
                result.Code = CodeEnum.Fail.GetValue();
                result.Message = desc;
                return result;
            }
            if (order.PayStatus == OrderPayStatus.Refund)
            {
                result.Code = CodeEnum.Success.GetValue();
                result.Message = desc;
                return result;
            }
            if (notify.Success)
            {
                desc = string.Format("退款完成,收到支付中心退款结果通知，退款结果：成功");
                order.PayStatus = OrderPayStatus.Refund;
                if (order.SendCouponStatus == SendCouponStatus.PartCoupon)
                {
                    order.PayStatus = OrderPayStatus.PartRefund;
                }
                await AddGiftOrderLog(order, GiftOrderLogStatus.PayRefund, desc);
                await _giftOrderRepo.FindOneAndUpdateAsync(GiftOrderRepo.Filter.Where(e => e.ID == order.ID), GiftOrderRepo.Update
                       .Set(e => e.PayStatus, order.PayStatus));
            }
            else
            {
                var fail_body = Newtonsoft.Json.JsonConvert.SerializeObject(notify);
                desc = string.Format("退款失败,支付中心退款报文：{0}", fail_body);
                await AddGiftOrderLog(order, GiftOrderLogStatus.PayRefund, desc);
                await _giftOrderRepo.FindOneAndUpdateAsync(GiftOrderRepo.Filter.Where(e => e.ID == order.ID), GiftOrderRepo.Update
                       .Set(e => e.PayStatus, OrderPayStatus.RefundFail));
            }
            result.Code = CodeEnum.Success.GetValue();
            return result;
        }

        /// <summary>
        /// 拆单发券
        /// </summary>
        /// <param name="order"></param>
        /// <param name="gift"></param>
        /// <returns></returns>
        private async Task<bool> SendCoupon(GiftOrder order, List<GiftOrderItem> orderItems, GiftInfo gift)
        {
            if (!order.IsSplitOrder)
            {
                return false;
            }
            var operationDesc = "";
            #region 发券
            var sendCouponStatus = GiftOrderLogStatus.SendCouponSuccess;
            var couponLog = "";
            order.SendCouponStatus = SendCouponStatus.UnSendCoupon;
            order.Status = OrderStatus.Failed;

            var userCouponList = new List<Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCoupon_UserInfo>();
            foreach (var orderItem in orderItems)
            {
                foreach (var coupon in orderItem.CouponSendList)
                {
                    for (int i = 0; i < coupon.Count; i++)
                    {
                        userCouponList.Add(new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCoupon_UserInfo
                        {
                            CardNo = order.CardNo,
                            Mobile = order.Mobile,
                            PICMID = long.Parse(coupon.CardVoucherRealID),
                            UserID = order.UID,
                            UserName = order.UserName,
                            TraceID = $"{order.ID}-{orderItem.ID}-n-{coupon.ID}-{i}",
                            BussinessID = orderItem.OrderItemNo,
                        });
                    }
                }
            }
            try
            {

                var bCouponResult = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.SendCoupon(new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCouponParam
                {
                    MallID = order.MallID,
                    ReceiveState = Mc.CouponCenter.Enum.ReceiveState.Receive,
                    ChangeChannel = Mc.CouponCenter.Enum.CouponChangeChannelV2.PointsForGift,
                    IsAllSuccess = true,
                    ChangePlatform = ConvertDataSourceToCouponChangePlatform((DataSource)order.DataSource),
                    UserList = userCouponList
                });

                #region 领券后逻辑处理
                var scStatus = SendCouponStatus.SentCoupon;
                if (bCouponResult.Code == Coupon.API.ClientCode.APIClientCode.Success)
                {
                    order.Status = OrderStatus.Success;
                    order.CouponList = new List<CouponItem>();
                    foreach (var bCoupon in bCouponResult.Data)
                    {

                        if (bCoupon.Code == Coupon.API.ClientCode.APIClientCode.Success)
                        {
                            order.CouponList.Add(new CouponItem
                            {
                                CouponID = bCoupon.CVIID,
                                ExpiredTime = bCoupon.OverdueTime,
                                MallCooVCode = bCoupon.VCode,
                                CardVoucherRealID = bCoupon.PICMID.ToString()
                            });
                            order.CouponExpiredMaxTime = order.CouponList.Select(x => x.ExpiredTime).Max();
                        }
                        else
                        {
                            operationDesc = "券发放失败";
                            await AddGiftOrderLog(order, sendCouponStatus, operationDesc, bCoupon.CodeMsg);
                            scStatus = SendCouponStatus.PartCoupon;
                        }
                        #region 处理子项
                        var orderItem = orderItems.Where(x => x.OrderItemNo == bCoupon.BussinessID).FirstOrDefault();
                        if (orderItem != null)
                        {
                            orderItem.CouponList.Add(new CouponItem
                            {
                                CouponID = bCoupon.CVIID,
                                ExpiredTime = bCoupon.OverdueTime,
                                MallCooVCode = bCoupon.VCode,
                                CardVoucherRealID = bCoupon.PICMID.ToString()
                            });
                        }
                        #endregion
                    }
                }
                else
                {
                    scStatus = SendCouponStatus.UnSendCoupon;
                    sendCouponStatus = GiftOrderLogStatus.SendCouponFail;
                    couponLog = bCouponResult.Message;
                }
                order.SendCouponStatus = scStatus;
                #endregion
            }
            catch (Exception ex)
            {
                order.SendCouponStatus = SendCouponStatus.SendCouponTimeout;
                sendCouponStatus = GiftOrderLogStatus.SendCouponTimeout;
                couponLog = ex.Message;
            }
            if (sendCouponStatus != GiftOrderLogStatus.SendCouponSuccess)
            {
                if (sendCouponStatus == GiftOrderLogStatus.SendCouponTimeout)
                {
                    //// 更新订单状态
                    order.Status = OrderStatus.Failed;

                    await _giftOrderRepo.UpdateGiftOrderStatus(order);
                }
                else
                {
                    await _giftOrderRepo.UpdateGiftOrderStatus(order);
                    await ReturnPart(gift, order);
                }
                // log
                operationDesc = $"发券失败,发券状态：{order.SendCouponStatus.GetDesc()},订单状态：已关闭";
                await AddGiftOrderLog(order, sendCouponStatus, operationDesc, couponLog);
                return false;
            }

            // 更新订单状态
            await _giftOrderRepo.UpdateGiftOrderStatus(order);

            //微信券部分发放成功,退款、退积分、还原库存
            if (order.SendCouponStatus == SendCouponStatus.PartCoupon && gift.VoucherCoupons.All(e => e.PlatformType != CouponPlatformType.MallcooCoupon && e.PlatformType != CouponPlatformType.WuShangCoupon))
            {
                await ReturnPart(gift, order);
            }
            if (order.Status == OrderStatus.Failed)
            {
                operationDesc = $"发券失败,订单状态：兑换失败";
                await AddGiftOrderLog(order, GiftOrderLogStatus.SendCouponFail, operationDesc);
                return false;
            }
            if (order.Status == OrderStatus.Success)
            { //批量更新子项
                await _giftOrderItemRepo.BatchUpdateCoupon(orderItems);
            }
            operationDesc = $"发券成功,订单状态：兑换成功";
            await AddGiftOrderLog(order, sendCouponStatus, operationDesc);
            #endregion
            return true;
        }

        /// <summary>
        /// 不拆单发券
        /// </summary>
        /// <param name="order"></param>
        /// <param name="gift"></param>
        /// <returns></returns>
        private async Task<bool> SendCoupon(GiftOrder order, GiftInfo gift)
        {
            if (order.IsSplitOrder)
            {
                return false;
            }
            var operationDesc = "";
            // 多张券发放
            if (gift.VoucherCoupon != null)
            {
                gift.VoucherCoupons = new List<MutiVoucherCoupon> {
                       new MutiVoucherCoupon {
                           BeginTime = gift.VoucherCoupon.BeginTime,
                           CardVoucherRealID = gift.CardVoucherRealID,
                           Count = 1,
                           EndTime = gift.VoucherCoupon.EndTime,
                           ID = gift.VoucherCoupon.ID,
                           IsPwdForVerify = gift.VoucherCoupon.IsPwdForVerify,
                           JoinShopStr = gift.VoucherCoupon.JoinShopStr,
                           LockCount = gift.StockCount,
                           Name  = gift.VoucherCoupon.Name,
                           RuleNo = gift.VoucherCoupon.RuleNo,
                           StatuName =gift.VoucherCoupon.StatuName,
                           StoreCount = gift.VoucherCoupon.StoreCount,
                           StoreOverCount = gift.VoucherCoupon.StoreOverCount,
                           TypeName = gift.VoucherCoupon.TypeName,
                           Verification = gift.VoucherCoupon.Verification,
                           YXQ = gift.VoucherCoupon.YXQ,
                           PlatformType =  CouponPlatformType.MallcooCoupon
                       }
                    };
            }

            #region 发券
            var sendCouponStatus = GiftOrderLogStatus.SendCouponSuccess;
            var couponLog = "";
            order.SendCouponStatus = SendCouponStatus.UnSendCoupon;
            order.Status = OrderStatus.Failed;

            var userCouponList = new List<Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCoupon_UserInfo>();
            foreach (var coupon in gift.VoucherCoupons)
            {
                for (int i = 0; i < (order.RealCount * coupon.Count); i++)
                {
                    userCouponList.Add(new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCoupon_UserInfo
                    {
                        CardNo = order.CardNo,
                        Mobile = order.Mobile,
                        PICMID = long.Parse(coupon.CardVoucherRealID),
                        UserID = order.UID,
                        UserName = order.UserName,
                        TraceID = $"{order.ID}-n-{coupon.ID}-{i}",
                        BussinessID = order.OrderNo,
                    });
                }
            }

            try
            {

                var bCouponResult = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.SendCoupon(new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCouponParam
                {
                    MallID = order.MallID,
                    ReceiveState = Mc.CouponCenter.Enum.ReceiveState.Receive,
                    ChangeChannel = Mc.CouponCenter.Enum.CouponChangeChannelV2.PointsForGift,
                    IsAllSuccess = true,
                    ChangePlatform = ConvertDataSourceToCouponChangePlatform((DataSource)order.DataSource),
                    UserList = userCouponList
                });

                #region 领券后逻辑处理
                var scStatus = SendCouponStatus.SentCoupon;
                if (bCouponResult.Code == Coupon.API.ClientCode.APIClientCode.Success)
                {
                    order.Status = OrderStatus.Success;

                    // 发圈数量
                    order.CouponSendList = gift.VoucherCoupons.Select(e => new CouponSend
                    {
                        ID = e.ID,
                        Count = e.Count * order.RealCount,
                        CardVoucherRealID = e.CardVoucherRealID,
                        Name = e.Name,
                        RuleNo = e.RuleNo,
                        TypeName = e.TypeName
                    }).ToList();
                    order.CouponList = new List<CouponItem>();
                    foreach (var bCoupon in bCouponResult.Data)
                    {
                        if (bCoupon.Code == Coupon.API.ClientCode.APIClientCode.Success)
                        {
                            order.CouponList.Add(new CouponItem
                            {
                                CouponID = bCoupon.CVIID,
                                ExpiredTime = bCoupon.OverdueTime,
                                MallCooVCode = bCoupon.VCode,
                                CardVoucherRealID = bCoupon.PICMID.ToString()
                            });
                            order.CouponExpiredMaxTime = order.CouponList.Select(x => x.ExpiredTime).Max();
                        }
                        else
                        {
                            operationDesc = "券发放失败";
                            await AddGiftOrderLog(order, sendCouponStatus, operationDesc, bCoupon.CodeMsg);
                            scStatus = SendCouponStatus.PartCoupon;
                        }
                    }
                    //order.CouponList = bCouponResult.Data.Select(e => new CouponItem()
                    //{
                    //    CouponID = e.CVIID,
                    //    ExpiredTime = e.OverdueTime,
                    //    MallCooVCode = e.VCode
                    //}).ToList();
                }
                else
                {
                    scStatus = SendCouponStatus.UnSendCoupon;
                    sendCouponStatus = GiftOrderLogStatus.SendCouponFail;
                    couponLog = bCouponResult.Message;
                }
                order.SendCouponStatus = scStatus;
                #endregion
            }
            catch (Exception ex)
            {
                order.SendCouponStatus = SendCouponStatus.SendCouponTimeout;
                sendCouponStatus = GiftOrderLogStatus.SendCouponTimeout;
                couponLog = ex.Message;
            }
            if (sendCouponStatus != GiftOrderLogStatus.SendCouponSuccess)
            {
                if (sendCouponStatus == GiftOrderLogStatus.SendCouponTimeout)
                {
                    //// 更新订单状态
                    order.Status = OrderStatus.Failed;

                    await _giftOrderRepo.UpdateGiftOrderStatus(order);
                }
                else
                {
                    await _giftOrderRepo.UpdateGiftOrderStatus(order);
                    await ReturnPart(gift, order);
                }
                // log
                operationDesc = $"发券失败,发券状态：{order.SendCouponStatus.GetDesc()},订单状态：已关闭";
                await AddGiftOrderLog(order, sendCouponStatus, operationDesc, couponLog);
                return false;
            }

            // 更新订单状态
            await _giftOrderRepo.UpdateGiftOrderStatus(order);

            // 微信券部分发放成功,退款、退积分、还原库存
            if (order.SendCouponStatus == SendCouponStatus.PartCoupon && gift.VoucherCoupons.All(e => e.PlatformType != CouponPlatformType.MallcooCoupon && e.PlatformType != CouponPlatformType.WuShangCoupon))
            {
                await ReturnPart(gift, order);
            }
            if (order.Status == OrderStatus.Failed)
            {
                operationDesc = $"发券失败,订单状态：兑换失败";
                await AddGiftOrderLog(order, GiftOrderLogStatus.SendCouponFail, operationDesc);
                return false;
            }
            operationDesc = $"发券成功,订单状态：兑换成功";
            await AddGiftOrderLog(order, sendCouponStatus, operationDesc);
            #endregion
            return true;
        }
        /// <summary>
        /// 统一方法
        /// </summary>
        /// <returns></returns>
        private async Task<bool> SendCoupon(GiftOrder order, GiftInfo gift, List<GiftOrderItem> orderItems)
        {
            if (order.IsSplitOrder)
            {
                if (orderItems == null || orderItems.Count <= 0)
                {
                    orderItems = await _giftOrderItemRepo.GetGiftOrderItems(order.MallID, order.ID);
                }
                if (orderItems == null || orderItems.Count <= 0)
                {
                    return false;
                }
                return await SendCoupon(order, orderItems, gift);
            }
            else
            {
                return await SendCoupon(order, gift);
            }

        }

        #region 资格优惠
        /// <summary>
        ///核销机会
        /// </summary>
        /// <returns></returns>
        public async Task<Tuple<bool, string>> DiscountDeduct(GiftOrder order, GiftInfo gift, MallCardCModel cardInfo)
        {
            var deductStatus = GiftOrderLogStatus.DiscountCoreDeductSuccess;
            var errLog = "";
            var message = "";
            var SerialNo = order.OrderNo + "||" + order.CreateTime.ToString("yyyyMMddHHmmssfff");
            try
            {
                order.DiscountCoreDeduct = new DiscountCoreDeduct()
                {
                    SerialNo = SerialNo
                };
                var DiscountDeductRes = await Mc.ZGDiscount.Service.Client.ServiceClient.GetInstance.DiscountDeduct(new Mc.ZGDiscount.Service.ContractModel.DiscountCore.DeductRequest()
                {
                    BusinessID = gift.ID.ToString(),
                    MallID = gift.MallID.Value,
                    BusiType = BusiType.ExchangeGift,
                    SceneID = SceneType.PointExchange,
                    SerialNo = SerialNo,
                    UID = cardInfo.UID,
                    CardNo = cardInfo.CardNo,
                    Mobile = cardInfo.Mobile,
                    RefID = cardInfo.RefID,
                    CardTitle = cardInfo.CardTitle,
                    CardTypeID = cardInfo.CardTypeID ?? 0,
                });
                message = DiscountDeductRes.Message;
                if (DiscountDeductRes.Code == 1 && DiscountDeductRes.Data != null)
                {
                    if (DiscountDeductRes.Data.IsSuc && DiscountDeductRes.Data.DeductStates == 1)
                    {
                        message = DiscountDeductRes.Data.Msg;
                        order.DiscountCoreDeduct.RightsID = DiscountDeductRes.Data.RightsID;
                        order.DiscountCoreDeductStatus = DiscountCoreDeductStatus.Deducted;
                        errLog = JsonConvert.SerializeObject(DiscountDeductRes);
                        await AddGiftOrderLog(order, deductStatus, "参与次数扣除成功", errLog);
                    }
                    else
                    {
                        deductStatus = GiftOrderLogStatus.DiscountCoreDeductFail;
                        message = DiscountDeductRes.Data.Msg;
                        errLog = JsonConvert.SerializeObject(DiscountDeductRes);
                        await AddGiftOrderLog(order, deductStatus, "参与次数扣除失败", errLog);
                    }
                }
                else
                {
                    deductStatus = GiftOrderLogStatus.DiscountCoreDeductFail;
                    errLog = JsonConvert.SerializeObject(DiscountDeductRes);
                    await AddGiftOrderLog(order, deductStatus, "参与次数扣除失败", errLog);
                }
            }
            catch (Exception ex)
            {
                deductStatus = GiftOrderLogStatus.DiscountCoreDeductTimeout;
                errLog = JsonConvert.SerializeObject(ex);
                await AddGiftOrderLog(order, deductStatus, "参与次数扣除失败", errLog);
            }
            if (deductStatus != GiftOrderLogStatus.DiscountCoreDeductSuccess)
            {
                order.DiscountCoreDeductStatus = DiscountCoreDeductStatus.DeductTimeout;
                if (deductStatus == GiftOrderLogStatus.DiscountCoreDeductFail)
                {
                    order.DiscountCoreDeductStatus = DiscountCoreDeductStatus.DeductFail;
                }
            }
            var updator = Builders<GiftOrder>.Update.Set(e => e.Status, order.Status)
             .Set(e => e.RefundOrderTradeNo, order.RefundOrderTradeNo).Set(e => e.UpdateTime, DateTime.Now)
             .Set(x => x.DiscountCoreDeductStatus, order.DiscountCoreDeductStatus).Set(x => x.DiscountCoreDeduct, order.DiscountCoreDeduct);
            order = await _giftOrderRepo.FindOneAndUpdateAsync(e => e.ID == order.ID, updator);
            if (order.DiscountCoreDeductStatus == DiscountCoreDeductStatus.DeductTimeout)//扣除超时，回滚
            {
                var desc = string.Format("参与次数扣除超时,：" + "，返还参与次数,返还参与次数结果：");
                //归还机会
                await DiscounRreturn(order, gift, cardInfo, desc);
            }
            if (order.DiscountCoreDeductStatus != DiscountCoreDeductStatus.Deducted)
            {

                return new Tuple<bool, string>(false, "礼品兑换失败，请详询客服");
            }
            return new Tuple<bool, string>(true, "");
        }
        /// <summary>
        /// 退还机会
        /// </summary>
        /// <param name="order"></param>
        /// <param name="gift"></param>
        /// <param name="cardInfo"></param>
        /// <returns></returns>
        public async Task DiscounRreturn(GiftOrder order, GiftInfo gift, MallCardCModel cardInfo, string desc)
        {

            if (!string.IsNullOrEmpty(gift.DiscountCoreId) && (order.DiscountCoreDeductStatus == DiscountCoreDeductStatus.Deducted || order.DiscountCoreDeductStatus == DiscountCoreDeductStatus.DeductTimeout) && order.DiscountCoreDeduct != null) //没有发券且扣除成功，则退还次数
            {

                var discountRollBackRs = GiftOrderLogStatus.DiscountCoreReturnSuccess;
                try
                {
                    var DiscountRollBackRes = await Mc.ZGDiscount.Service.Client.ServiceClient.GetInstance.DiscountRollBack(new Mc.ZGDiscount.Service.ContractModel.DiscountCore.RollbackRequest()
                    {
                        BusinessID = gift.ID.ToString(),
                        MallID = gift.MallID.Value,
                        BusiType = BusiType.ExchangeGift,
                        SceneID = SceneType.PointExchange,
                        SerialNo = order.DiscountCoreDeduct.SerialNo,
                        UID = order.UID,
                        CardNo = order.CardNo,
                        Mobile = order.Mobile,
                        RightsID = order.DiscountCoreDeduct.RightsID
                    });
                    if (DiscountRollBackRes.Code == 1 && DiscountRollBackRes.Data != null)
                    {
                        if (!DiscountRollBackRes.Data.IsSuc)
                        {
                            discountRollBackRs = GiftOrderLogStatus.DiscountCoreReturnFail;
                            order.DiscountCoreDeductStatus = DiscountCoreDeductStatus.ReturnFail;
                            desc += "失败-" + DiscountRollBackRes.Data.Msg;
                        }
                        else
                        {
                            desc += "成功";
                            order.DiscountCoreDeduct.OrderRecord = DiscountRollBackRes.Data.OrderRecord;
                            order.DiscountCoreDeductStatus = DiscountCoreDeductStatus.Return;
                        }
                    }
                    else
                    {
                        discountRollBackRs = GiftOrderLogStatus.DiscountCoreReturnFail;
                        order.DiscountCoreDeductStatus = DiscountCoreDeductStatus.DeductFail;
                        desc += "失败-" + DiscountRollBackRes.Message;
                    }

                }
                catch (Exception ex)
                {
                    discountRollBackRs = GiftOrderLogStatus.DiscountCoreReturnTimeout;
                    order.DiscountCoreDeductStatus = DiscountCoreDeductStatus.ReturnTimeout;
                    desc += "失败-" + ex.Message;
                }
                await AddGiftOrderLog(order, discountRollBackRs, desc);
                var updator = Builders<GiftOrder>.Update
                 .Set(e => e.RefundOrderTradeNo, order.RefundOrderTradeNo).Set(e => e.UpdateTime, DateTime.Now)
                 .Set(x => x.DiscountCoreDeductStatus, order.DiscountCoreDeductStatus).Set(x => x.DiscountCoreDeduct, order.DiscountCoreDeduct);
                await _giftOrderRepo.FindOneAndUpdateAsync(e => e.ID == order.ID, updator);
            }

        }
        #endregion

        #region  价格优惠
        /// <summary>
        ///核销优惠
        /// </summary>
        /// <returns></returns>
        public async Task<Tuple<bool, string>> AmountDiscountDeduct(GiftOrder order, GiftInfo gift, MallCardCModel cardInfo)
        {
            var deductStatus = GiftOrderLogStatus.DiscountDeductSuccess;
            var errLog = "";
            var message = "";
            try
            {
                Mc.Park.DiscountService.ContractModel.DeductDiscountResponse deduRes = await Mc.DiscountCore.Client.ServiceClient.GetInstance.DeductDiscounts(new Mc.Park.DiscountService.ContractModel.DeductDiscountRequest
                {
                    /*
                    主要分为三大部分：
                    1、基本字段
                    2、用户相关字段，直接传入的目的是为了不用在接口中再取
                    3、车场特有字段，可空
                    */
                    MallID = order.MallID,  //商场ID，必填
                    BusiType = 4,//业务在优惠核心唯一标识字段（车场为0,电商为1），必填
                    BusinessID = order.ID.ToString(), // 业务订单唯一标识 ，必填

                    UID = order.UID,  //用户ID，必填
                    rightsList = order.RightsList.Select(item => new Mc.Park.DiscountService.ContractModel.RightsModel()
                    {
                        OrderRecord = item.OrderRecord,
                        RightsID = item.RightsID,
                        RightsName = item.RightsName,
                        RightsType = 0,
                        Amount = item.Amount
                    }).ToList(), //用户选择优惠列表 (如：上面小程序接入中C处获取的信息)，必填
                    RefID = cardInfo.RefID,   //会员卡-第三方会员卡ID，选填
                    CardNo = cardInfo.CardNo, //会员卡-卡编号，选填
                    Mobile = cardInfo.Mobile,  //会员卡-手机号，选填
                    CardTitle = cardInfo.CardTitle, //会员卡-会员等级名称（兼容字段，请使用会员卡-会员等级ID），选填
                    CardTypeID = cardInfo.CardTypeID.HasValue ? cardInfo.CardTypeID.Value : 0, //会员卡-会员等级ID，选填
                    ExtendFields = Newtonsoft.Json.JsonConvert.SerializeObject(new
                    {
                        Name = order.GiftName,
                        OrderNo = order.OrderNo,
                        GiftID = order.GiftID,
                        RealCount = order.RealCount
                    })
                });
                message = deduRes.Message;
                if (deduRes.Code == 1 && deduRes.Data != null)
                {
                    if (deduRes.Data.IsSuc)
                    {
                        order.DiscountDeductStatus = DiscountDeductStatus.Deducted;
                        errLog = JsonConvert.SerializeObject(deduRes);
                        await AddGiftOrderLog(order, deductStatus, "优惠扣减成功", errLog);
                    }
                    else
                    {
                        deductStatus = GiftOrderLogStatus.DiscountDeductFail;
                        errLog = JsonConvert.SerializeObject(deduRes);
                        await AddGiftOrderLog(order, deductStatus, "优惠扣减失败", errLog);
                    }
                }
                else
                {
                    deductStatus = GiftOrderLogStatus.DiscountDeductFail;
                    errLog = JsonConvert.SerializeObject(deduRes);
                    await AddGiftOrderLog(order, deductStatus, "优惠扣减失败", errLog);
                }
            }
            catch (Exception ex)
            {
                deductStatus = GiftOrderLogStatus.DiscountDeductTimeout;
                errLog = JsonConvert.SerializeObject(ex);
                await AddGiftOrderLog(order, deductStatus, "优惠扣减超时", errLog);
            }
            if (deductStatus != GiftOrderLogStatus.DiscountDeductSuccess)
            {
                order.DiscountDeductStatus = DiscountDeductStatus.DeductTimeout;
                if (deductStatus == GiftOrderLogStatus.DiscountDeductFail)
                {
                    order.DiscountDeductStatus = DiscountDeductStatus.DeductFail;
                }
                await UpdateCouponCount(gift, order, -order.RealCount);
                if (!string.IsNullOrEmpty(order.StaticsID))
                {
                    // 还原限购信息
                    await _exchangeStatisticsRepo.UpdateExchangedCountByID(order.StaticsID, -order.RealCount);
                }
                order.Status = OrderStatus.Failed;
            }
            var updator = Builders<GiftOrder>.Update.Set(e => e.Status, order.Status).Set(e => e.UpdateTime, DateTime.Now)
             .Set(x => x.DiscountDeductStatus, order.DiscountDeductStatus);
            order = await _giftOrderRepo.FindOneAndUpdateAsync(e => e.ID == order.ID, updator);
            if (order.DiscountDeductStatus == DiscountDeductStatus.DeductTimeout)//扣除超时，回滚
            {
                var desc = string.Format("优惠扣减超时,：" + "，返还参与次数,返还参与次数结果：");
                //归还机会
                await AmountDiscountRreturn(order, gift, cardInfo, desc);
            }
            if (order.DiscountDeductStatus != DiscountDeductStatus.Deducted)
            {

                return new Tuple<bool, string>(false, "礼品兑换失败，请详询客服");
            }
            return new Tuple<bool, string>(true, "");
        }
        /// <summary>
        /// 退还优惠
        /// </summary>
        /// <param name="order"></param>
        /// <param name="gift"></param>
        /// <param name="cardInfo"></param>
        /// <returns></returns>
        public async Task AmountDiscountRreturn(GiftOrder order, GiftInfo gift, MallCardCModel cardInfo, string desc)
        {
            //归还机会
            await DiscounRreturn(order, gift, cardInfo, desc);
            if (order.RightsList != null && order.RightsList.Count > 0 && (order.DiscountDeductStatus == DiscountDeductStatus.Deducted || order.DiscountDeductStatus == DiscountDeductStatus.DeductTimeout)) //没有发券且扣除成功，则退还次数
            {

                var discountRollBackRs = GiftOrderLogStatus.DiscountCoreReturnSuccess;
                var errLog = "";
                try
                {

                    Mc.Park.DiscountService.ContractModel.RollBackDiscountResponse rollbackRes = await Mc.DiscountCore.Client.ServiceClient.GetInstance.RollBackDiscounts(new Mc.Park.DiscountService.ContractModel.RollBackDiscountRequest()
                    {
                        MallID = order.MallID,//商场ID，必填
                        BusiType = 4,//业务在优惠核心唯一标识字段（车场为0,电商为1），必填
                        BusinessID = order.ID.ToString(),// 业务订单唯一标识 (车场)，必填
                        UID = order.UID//用户ID，必填
                    });
                    errLog = JsonConvert.SerializeObject(rollbackRes);
                    if (rollbackRes.Code == 1 && rollbackRes.Data != null)
                    {
                        if (!rollbackRes.Data.IsSuc)
                        {
                            discountRollBackRs = GiftOrderLogStatus.DiscountReturnFail;
                            order.DiscountDeductStatus = DiscountDeductStatus.ReturnFail;
                            desc += "失败";
                        }
                        else
                        {
                            desc += "成功";
                            order.DiscountDeductStatus = DiscountDeductStatus.Return;
                        }
                    }
                    else
                    {
                        discountRollBackRs = GiftOrderLogStatus.DiscountReturnFail;
                        order.DiscountDeductStatus = DiscountDeductStatus.DeductFail;
                        desc += "失败-" + rollbackRes.Message;
                    }

                }
                catch (Exception ex)
                {
                    discountRollBackRs = GiftOrderLogStatus.DiscountReturnTimeout;
                    order.DiscountDeductStatus = DiscountDeductStatus.ReturnTimeout;
                    desc += "失败-" + ex.Message;
                }
                await AddGiftOrderLog(order, discountRollBackRs, desc, errLog);
                var updator = Builders<GiftOrder>.Update.Set(e => e.UpdateTime, DateTime.Now)
                 .Set(x => x.DiscountDeductStatus, order.DiscountDeductStatus);
                await _giftOrderRepo.FindOneAndUpdateAsync(e => e.ID == order.ID, updator);
            }
        }
        #endregion

        /// <summary>
        /// 某一环节失败，
        /// </summary>
        /// <param name="gift"></param>
        /// <param name="order"></param>
        /// <returns></returns>
        private async Task ReturnPart(GiftInfo gift, GiftOrder order)
        {
            // 券退还数量
            order.RefundCount = order.RealCount - (order.CouponList?.Count ?? 0);
            order.RefundBonus = gift.Bonus * order.RefundCount;
            order.RefundAmount = order.UnitPrice * order.RefundCount;
            var scStatus = order.RefundCount == order.RealCount ? SendCouponStatus.UnSendCoupon : SendCouponStatus.PartCoupon;
            if (order.RefundBonus > 0)
            {
                var other = "";
                if (!string.IsNullOrEmpty(gift.Remark) || !string.IsNullOrEmpty(gift.ItemNo))
                {
                    other = JsonConvert.SerializeObject(new
                    {
                        Name = gift.Name,
                        PromotionID = gift.Remark,
                        Worth = gift.MarketPrice.HasValue ? gift.MarketPrice.Value : 0,
                        IncrementedNo = string.Format("{0:0000}", await _incrementedService.GetIncrementedNo(order.MallID)),
                        ItemNo = gift.ItemNo,
                        Count = order.RealCount//数量
                    });
                }
                // 退还积分
                //var bonusRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.ModifyVipBonusAsync(new BonusPostRequest
                //{
                //    Bonus = order.RefundBonus,
                //    BonusAction = Mc.ClientUser.Enum.BonusAction.GiftReturn,
                //    BonusTime = DateTime.Now,
                //    CreatorID = order.UID,
                //    Creator = order.UserName,
                //    MallID = order.MallID,
                //    Reason = order.GiftName,
                //    UserID = order.UID,
                //    Cost = 0,
                //    Pwd = "",
                //    RefID = "gift-new-" + order.ID.ToString() + "-pr"
                //});
                var bonusRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.ModifyVipBonusRevokeAsync(new ModifyVipBonusRevokeRequest()
                {
                    AppChannelID = "",
                    AppChannelName = "",
                    BusinessSourceID = 2,
                    MallID = order.MallID,
                    UserID = order.UID,
                    RefID = "gift-new-" + order.ID.ToString(),
                    BonusAction = Mc.ClientUser.Enum.BonusAction.Gift_Redu,
                    RollBackRefID = "gift-new-" + order.ID.ToString() + "-pr",
                    Bonus = order.RefundBonus,
                    //Reason = order.GiftName,
                    //Other = other
                });
                var desc = string.Format(scStatus.GetDesc() + ",返还积分:{0},返回积分结果:{1}", order.RefundBonus, (bonusRes.Code == 1 ? "成功" : "失败-" + bonusRes.Message));
                var returnFeeRs = bonusRes.Code != 1 ? GiftOrderLogStatus.ReturnFeeFail : GiftOrderLogStatus.ReturnFeeSuccess;
                await AddGiftOrderLog(order, returnFeeRs, desc);
                order.ReduceFeeStatus = scStatus == SendCouponStatus.UnSendCoupon ? ReduceFeeStatus.Returned : ReduceFeeStatus.PartReturned;
                if (bonusRes.Code != 1)
                {
                    order.ReduceFeeStatus = ReduceFeeStatus.ReturnedFail;
                }
            }
            if (order.RefundAmount > 0)
            {
                // 退款
                var refundOrderTradeNo = "tde_refund_" + order.OrderTradeNo;
                var refundRes = await Mc.PayCenter.Client.PayService.Instance.RefundAsync(new RefundRequest
                {
                    Amount = (decimal)order.RefundAmount,
                    OperatorName = order.UserName,
                    OperatorUserId = order.UID,
                    OrderNo = order.PayOrderId,
                    RefundDes = scStatus.GetDesc() + ",自动退款",
                    RefundNo = refundOrderTradeNo
                });

                if (refundRes.Code == 1)
                {
                    order.PayStatus = OrderPayStatus.Refunding;
                    order.RefundOrderTradeNo = refundOrderTradeNo;
                    await AddGiftOrderLog(order, GiftOrderLogStatus.PayRefund, $"{scStatus.GetDesc()},订单{order.OrderNo}退款单创建成功");
                }
                else
                {
                    order.PayStatus = OrderPayStatus.RefundFail;
                    await AddGiftOrderLog(order, GiftOrderLogStatus.PayRefund, $"{scStatus.GetDesc()},订单{order.OrderNo}退款单创建失败，{refundRes.Message}");
                }
            }
            if (!string.IsNullOrEmpty(gift.DiscountCoreId) && scStatus == SendCouponStatus.UnSendCoupon && order.DiscountCoreDeductStatus == DiscountCoreDeductStatus.Deducted && order.DiscountCoreDeduct != null) //没有发券且扣除成功，则退还次数
            {
                var desc = string.Format(scStatus.GetDesc() + "，返还参与次数,返还参与次数结果：");
                var discountRollBackRs = GiftOrderLogStatus.DiscountCoreReturnSuccess;
                try
                {
                    var DiscountRollBackRes = await Mc.ZGDiscount.Service.Client.ServiceClient.GetInstance.DiscountRollBack(new Mc.ZGDiscount.Service.ContractModel.DiscountCore.RollbackRequest()
                    {
                        BusinessID = gift.ID.ToString(),
                        MallID = gift.MallID.Value,
                        BusiType = BusiType.ExchangeGift,
                        SceneID = SceneType.PointExchange,
                        SerialNo = order.DiscountCoreDeduct.SerialNo,
                        UID = order.UID,
                        CardNo = order.CardNo,
                        Mobile = order.Mobile,
                        RightsID = order.DiscountCoreDeduct.RightsID,
                    });
                    if (DiscountRollBackRes.Code == 1 && DiscountRollBackRes.Data != null)
                    {
                        if (!DiscountRollBackRes.Data.IsSuc)
                        {
                            discountRollBackRs = GiftOrderLogStatus.DiscountCoreReturnFail;
                            order.DiscountCoreDeductStatus = DiscountCoreDeductStatus.ReturnFail;
                            desc += "失败-" + DiscountRollBackRes.Data.Msg;
                        }
                        else
                        {
                            desc += "成功";
                            order.DiscountCoreDeduct.OrderRecord = DiscountRollBackRes.Data.OrderRecord;
                            order.DiscountCoreDeductStatus = DiscountCoreDeductStatus.Return;
                        }
                    }
                    else
                    {
                        discountRollBackRs = GiftOrderLogStatus.DiscountCoreReturnFail;
                        order.DiscountCoreDeductStatus = DiscountCoreDeductStatus.ReturnTimeout;
                        desc += "失败-" + DiscountRollBackRes.Message;
                    }

                }
                catch (Exception ex)
                {
                    discountRollBackRs = GiftOrderLogStatus.DiscountCoreReturnTimeout;
                    order.DiscountCoreDeductStatus = DiscountCoreDeductStatus.ReturnTimeout;
                    desc += "失败-" + ex.Message;
                }
                await AddGiftOrderLog(order, discountRollBackRs, desc, JsonConvert.SerializeObject(discountRollBackRs));
            }
            if (order.RightsList != null && order.RightsList.Count > 0 && order.DiscountDeductStatus == DiscountDeductStatus.Deducted) //没有发券且扣除成功，则退还次数
            {
                var desc = string.Format(scStatus.GetDesc() + "，回滚优惠,回滚优惠结果：");
                var discountRollBackRs = GiftOrderLogStatus.DiscountReturnSuccess;
                var errLog = "";
                try
                {
                    Mc.Park.DiscountService.ContractModel.RollBackDiscountResponse rollbackRes = await Mc.DiscountCore.Client.ServiceClient.GetInstance.RollBackDiscounts(new Mc.Park.DiscountService.ContractModel.RollBackDiscountRequest()
                    {
                        MallID = order.MallID,//商场ID，必填
                        BusiType = 4,//业务在优惠核心唯一标识字段（车场为0,电商为1），必填
                        BusinessID = order.ID.ToString(),// 业务订单唯一标识 (车场)，必填
                        UID = order.UID//用户ID，必填
                    });
                    errLog = JsonConvert.SerializeObject(rollbackRes);
                    if (rollbackRes.Code == 1 && rollbackRes.Data != null)
                    {
                        if (!rollbackRes.Data.IsSuc)
                        {
                            discountRollBackRs = GiftOrderLogStatus.DiscountReturnFail;
                            order.DiscountDeductStatus = DiscountDeductStatus.ReturnFail;
                            desc += "失败-" + rollbackRes.Message;
                        }
                        else
                        {
                            desc += "成功";
                            order.DiscountDeductStatus = DiscountDeductStatus.Return;
                        }
                    }
                    else
                    {
                        discountRollBackRs = GiftOrderLogStatus.DiscountReturnFail;
                        order.DiscountDeductStatus = DiscountDeductStatus.DeductFail;
                        desc += "失败-" + rollbackRes.Message;
                    }

                }
                catch (Exception ex)
                {
                    discountRollBackRs = GiftOrderLogStatus.DiscountReturnTimeout;
                    order.DiscountDeductStatus = DiscountDeductStatus.ReturnTimeout;
                    desc += "失败-" + ex.Message;
                }
                await AddGiftOrderLog(order, discountRollBackRs, desc, errLog);
            }
            await UpdateCouponCount(gift, order, -order.RefundCount);
            if (!string.IsNullOrEmpty(order.StaticsID))
            {
                // 还原高级限购
                await _exchangeStatisticsRepo.UpdateExchangedCountByID(order.StaticsID, -order.RefundCount);
            }
            order.Status = scStatus == SendCouponStatus.UnSendCoupon ? OrderStatus.Failed : OrderStatus.Success;
            var updator = Builders<GiftOrder>.Update.Set(e => e.Status, order.Status)
               .Set(e => e.ReduceFeeStatus, order.ReduceFeeStatus)
               .Set(e => e.PayStatus, order.PayStatus)
               .Set(e => e.RefundCount, order.RefundCount).Set(e => e.RefundBonus, order.RefundBonus)
               .Set(e => e.RefundAmount, order.RefundAmount)
               .Set(e => e.SendCouponStatus, scStatus)
               .Set(e => e.Status, order.Status)
               .Set(e => e.RefundOrderTradeNo, order.RefundOrderTradeNo)
               .Set(e => e.UpdateTime, DateTime.Now)
               .Set(x => x.DiscountCoreDeductStatus, order.DiscountCoreDeductStatus).Set(x => x.DiscountCoreDeduct, order.DiscountCoreDeduct).Set(x => x.DiscountDeductStatus, order.DiscountDeductStatus);
            await _giftOrderRepo.FindOneAndUpdateAsync(e => e.ID == order.ID, updator);
        }
        /// <summary>
        /// 添加日志
        /// </summary>
        /// <param name="order"></param>
        /// <param name="status"></param>
        /// <param name="desc"></param>
        /// <param name="thirdLog"></param>
        /// <returns></returns>
        private async Task AddGiftOrderLog(GiftOrder order, GiftOrderLogStatus status, string desc, string thirdLog = "")
        {
            await _giftOrderLogRepo.InsertAsync(new GiftOrderLog
            {
                CreateTime = DateTime.Now,
                GiftID = order.GiftID,
                MallID = order.MallID,
                Mobile = order.Mobile,
                OrderID = order.ID,
                OrderNo = order.OrderNo,
                Status = status,
                UID = order.UID,
                UserName = order.UserName,
                OperationDesc = desc,
                ThirdLog = thirdLog,
                Operator = order.Operator,
                OperatorId = order.OperatorId
            });
        }

        /// <summary>
        /// 来源转换
        /// </summary>
        /// <param name="source"></param>
        /// <returns></returns>
        private Mc.CouponCenter.Enum.CouponChangePlatformV2 ConvertDataSourceToCouponChangePlatform(DataSource source)
        {
            switch (source)
            {
                case DataSource.Web:
                    return Mc.CouponCenter.Enum.CouponChangePlatformV2.Web;
                case DataSource.Android:
                    return Mc.CouponCenter.Enum.CouponChangePlatformV2.Android;
                case DataSource.IOS:
                    return Mc.CouponCenter.Enum.CouponChangePlatformV2.IOS;
                case DataSource.Weixin:
                    return Mc.CouponCenter.Enum.CouponChangePlatformV2.WiXin;
                case DataSource.AliPay:
                    return Mc.CouponCenter.Enum.CouponChangePlatformV2.AliPay;
                default:
                    return Mc.CouponCenter.Enum.CouponChangePlatformV2.Other;
            }
        }
        #endregion

        #region 礼品兑换记录
        /// <summary>
        /// 兑换记录列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ExchangeRecordListResponse> GetExchangeRecordList(ExchangeRecordListRequest request)
        {
            var recordList = await _giftExchangeRecordRepo.GetRecordList(request.MallID, null, request.PageIndex, request.PageSize, request.UID);
            var count = await _giftExchangeRecordRepo.GetRecordListCount(request.MallID, request.UID);
            var ret = ObjectMapperManager.DefaultInstance.GetMapper<List<GiftExchangeRecord>, List<ExchangeRecordModel>>().Map(recordList);

            var reponse = new ExchangeRecordListResponse
            {
                Code = 1,
                Data = ret,
                Count = count,
            };
            return reponse;
        }

        /// <summary>
        /// 兑换记录详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ExchangeRecordDetailResponse> GetExchangeRecord(ExchangeRecordDetailRequest request)
        {
            var detail = await _giftExchangeRecordRepo.GetModel(request.RID);
            return new ExchangeRecordDetailResponse { Code = 1, Data = ObjectMapperManager.DefaultInstance.GetMapper<GiftExchangeRecord, ExchangeRecordModel>().Map(detail) };
        }
        #endregion

        #region 礼品订单记录
        /// <summary>
        /// 礼品订单列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GiftOrderListResponse> GetGiftOrderList(GiftOrderListRequest request)
        {
            var dataResult = await _giftOrderRepo.GetOrderList(request.MallID, request.UID.Value, request.PageIndex, request.PageSize, request.GiftCategoryID, request.GiftCategoryIDs, request.Status);
            var refundOrders = new List<GiftRefundOrder>();
            var ret = new List<BaseGiftOrderModel>();
            if (dataResult.Item2 != null && dataResult.Item2.Count > 0)
            {
                var orderIds = dataResult.Item2.Where(x => x.IsHasRefund).Select(x => x.ID).ToList();
                if (orderIds != null && orderIds.Count > 0)
                {
                    refundOrders = await _giftRefundOrderRepo.GetRefundOrders(request.MallID, orderIds);
                }

                foreach (var item in dataResult.Item2)
                {
                    var retItem = ObjectMapperManager.DefaultInstance.GetMapper<GiftOrder, GiftOrderModel>().Map(item);
                    #region  获取退单赋值退单状态
                    //是否支持随意退
                    if (retItem.IsRefund)
                    {
                        retItem.IsAnyTimeRefund = item.RefundInfo.IsAnyTimeRefund;
                        retItem.IsRefundAudit = item.RefundInfo.IsRefundAudit;
                        retItem.IsWholeRefund = item.RefundInfo.IsWholeRefund;
                    }
                    if (retItem.IsHasRefund)
                    {
                        if (refundOrders != null && refundOrders.Count > 0)
                        {
                            var refundOrderItems = refundOrders.Where(x => x.OrderId == retItem.ID).ToList();
                            if (refundOrderItems != null)
                            {
                                retItem.RefundOrderInfo = ObjectMapperManager.DefaultInstance.GetMapper<List<GiftRefundOrder>, List<RefundOrderListModel>>().Map(refundOrderItems);
                                retItem.IsHasRefund = true;
                                retItem.RefundCount = retItem.RefundOrderInfo.Where(x => x.Status == RefundOrderStatus.Refunded || x.Status == RefundOrderStatus.WaitRefund).Sum(x => x.Count);
                                try
                                {
                                    retItem.RefundAmount = (double)retItem.RefundOrderInfo.Where(x => x.Status == RefundOrderStatus.Refunded).Sum(x => (decimal)x.RefundAmount);
                                }
                                catch (Exception)
                                {
                                }
                                var refundOrder = refundOrderItems.FirstOrDefault();
                                if (refundOrder != null)
                                {
                                    retItem.RefundStatus = refundOrder.Status;
                                }
                            }
                        }
                    }
                    #endregion
                    ret.Add(retItem);
                }
            }
            var reponse = new GiftOrderListResponse
            {
                Code = 1,
                Data = ret,
                Count = dataResult.Item1,
            };
            return reponse;
        }

        /// <summary>
        /// 商场礼品订单列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<MallGiftOrderListResponse> GetMallGiftOrderList(MallGiftOrderListRequest request)
        {
            var dataResult = await _giftOrderRepo.GetMallOrderList(request.MallID, request.UID, request.GiftName, request.StartTime, request.EndTime, request.PageIndex, request.PageSize, status: request.Status);
            var ret = ObjectMapperManager.DefaultInstance.GetMapper<List<GiftOrder>, List<MallGiftOrderModel>>().Map(dataResult.Item2);

            var reponse = new MallGiftOrderListResponse
            {
                Code = 1,
                Data = ret,
                Count = dataResult.Item1,
            };
            return reponse;
        }

        /// <summary>
        /// 订单详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GiftOrderDetailResponse> GetGiftOrderDetail(GiftOrderDetailRequest request)
        {
            var detail = await _giftOrderRepo.GetAsync(x => x.MallID == request.MallID && x.ID == request.ID && x.UID == request.UID);
            if (detail == null)
            {
                return new GiftOrderDetailResponse { Code = 0, Message = "查询的订单不存在!" };
            }
            var gift = await _giftInfoRepo.GetAsync(detail.GiftID);
            var giftOrdeModel = ObjectMapperManager.DefaultInstance.GetMapper<GiftOrder, GiftOrderModel>().Map(detail);
            giftOrdeModel.GiftRemark = gift.Remark;
            // 获取可退款的订单项
            var orderItemsRes = await GetCanRefundOrderItems(detail);
            if (orderItemsRes.Item1 != null)
            {
                giftOrdeModel.RefundableCount = orderItemsRes.Item1.Count;
            }
            if (detail.Status == OrderStatus.Success && detail.ExpressType == ExpressType.SelfPickUp)
            {

                giftOrdeModel.CouponList = orderItemsRes.Item2;
                if (giftOrdeModel.CouponList != null && giftOrdeModel.CouponList.Exists(X => X.CouponStatus != Mc.CouponCenter.Enum.UseCouponState.Normal.GetValue() && X.CouponStatus != Mc.CouponCenter.Enum.UseCouponState.Expire.GetValue()))
                {
                    giftOrdeModel.IsRefund = false;
                }
            }
            else
            {
                var shortCoupons = new List<GiftCouponShortModel>();
                if (gift.VoucherCoupons == null)
                {
                    shortCoupons.Add(new GiftCouponShortModel
                    {
                        CardVoucherRealID = gift.CardVoucherRealID,
                        Count = 1
                    });
                }
                else
                {
                    shortCoupons = gift.VoucherCoupons.Select(e => new GiftCouponShortModel
                    {
                        CardVoucherRealID = e.CardVoucherRealID,
                        Count = e.Count
                    }).ToList();

                }
                giftOrdeModel.GiftCoupons = shortCoupons;
            }

            #region  获取退单赋值退单状态
            //是否支持随意退
            if (giftOrdeModel.IsRefund)
            {
                giftOrdeModel.IsAnyTimeRefund = detail.RefundInfo.IsAnyTimeRefund;
                giftOrdeModel.IsRefundAudit = detail.RefundInfo.IsRefundAudit;
                giftOrdeModel.IsWholeRefund = detail.RefundInfo.IsWholeRefund;
            }
            //if (giftOrdeModel.IsRefund)
            //{
            List<long> orderIds = new List<long>() { giftOrdeModel.ID };
            if (orderIds != null && orderIds.Count > 0)
            {
                var refundOrders = await _giftRefundOrderRepo.GetRefundOrders(request.MallID, orderIds);
                if (refundOrders != null && refundOrders.Count > 0)
                {
                    giftOrdeModel.IsHasRefund = true;
                    giftOrdeModel.RefundCount = refundOrders.Where(x => x.Status == RefundOrderStatus.Refunded || x.Status == RefundOrderStatus.WaitRefund).Sum(x => x.Count);
                    try
                    {
                        giftOrdeModel.RefundAmount = (double)refundOrders.Where(x => x.Status == RefundOrderStatus.Refunded).Sum(x => (decimal)x.RefundAmount);
                    }
                    catch (Exception)
                    {
                    }
                    var refundOrderItems = refundOrders.Where(x => x.OrderId == giftOrdeModel.ID).ToList();
                    if (refundOrderItems != null)
                    {
                        giftOrdeModel.RefundOrderInfo = ObjectMapperManager.DefaultInstance.GetMapper<List<GiftRefundOrder>, List<RefundOrderListModel>>().Map(refundOrderItems);
                        var refundOrder = refundOrderItems.FirstOrDefault();
                        if (refundOrder != null)
                        {
                            giftOrdeModel.RefundStatus = refundOrder.Status;
                        }
                    }
                }
                else
                {
                    giftOrdeModel.IsHasRefund = false;
                }
            }
            //}
            #endregion

            #region 订单成功且发券成功，返回BusinessID
            List<string> businessIDList = null;
            businessIDList = new List<string> { detail.OrderNo };
            if (detail.IsSplitOrder)
            {
                var orderItems = await _giftOrderItemRepo.GetGiftOrderItems(detail.MallID, detail.ID);
                if (orderItems == null && orderItems.Count <= 0)
                {
                    throw new Exception("数据异常");
                }
                businessIDList = orderItems?.Where(x => !String.IsNullOrEmpty(x.OrderItemNo)).Select(x => x.OrderItemNo).ToList();
            }
            giftOrdeModel.BusinessIDList = businessIDList;
            #endregion
            return new GiftOrderDetailResponse { Code = 1, Data = giftOrdeModel };
        }
        #endregion

        #region 到货提醒
        /// <summary>
        /// 设置或者取消到货提醒
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ContractModel.ResponseModel<bool>> ArrivalNotice(ArrivalNoticeRequest request)
        {
            var res = new ContractModel.ResponseModel<bool>
            {
                Code = 1
            };
            // 基础校验
            var cardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest { MallID = request.MallID, UserID = request.UID, ISRealBonus = false });
            if (cardRes.Code != 1 || cardRes.Data == null)
            {
                res.Code = 0;
                res.Message = "会员信息不存在!";
                return res;
            }

            var mallGiftConfig = await _mallGiftConfigRepo.GetMallGiftConfig(request.MallID);
            if (mallGiftConfig == null || !mallGiftConfig.IsArrivalNotice)
            {
                res.Code = 0;
                res.Message = "该商场未开通或已关闭到货通知功能!";
                return res;
            }


            var gift = await _giftInfoRepo.GetAsync(request.GID);
            if (gift == null || gift.Status != GiftStatus.Normal || gift.MallID != request.MallID)
            {
                res.Code = 0;
                res.Message = "礼品不存在或已删除!";
                return res;
            }
            if (gift.StockCount > 0)
            {
                res.Code = 0;
                res.Message = "当前礼品库存大于0，请刷新页面!";
                return res;
            }

            var notice = await _giftStockNoticeRepo.GetAsync(e => e.MallID == gift.MallID && e.GiftID == gift.ID && e.UID == request.UID && e.ArrivalNoticeStatus == ArrivalNoticeStatus.UnNotice);
            if (notice != null && request.IsArrival)
            {
                res.Code = 0;
                res.Message = "你已设置到货提醒，无需重复设置!";
                return res;
            }
            else if (notice == null && !request.IsArrival)
            {
                res.Code = 0;
                res.Message = "尚未设置到货提醒，取消提醒失败!";
                return res;
            }
            if (request.IsArrival)
            {
                // 新增到货提醒
                await _giftStockNoticeRepo.InsertAsync(new GiftStockNotice
                {
                    MallID = gift.MallID.Value,
                    CardID = cardRes.Data.RefID,
                    CardNo = cardRes.Data.CardNo,
                    CreateTime = DateTime.Now,
                    GiftID = gift.ID,
                    MallName = gift.MallName,
                    Mobile = cardRes.Data.Mobile,
                    UID = request.UID,
                    GiftName = gift.Name,
                    ArrivalNoticeStatus = ArrivalNoticeStatus.UnNotice,
                    AuthApplyId = request.AuthApplyId,
                });
            }
            else
            {
                var filter = GiftStockNoticeRepo.Filter.Where(e => e.ID == notice.ID);
                var updator = Builders<GiftStockNotice>.Update.Set(e => e.ArrivalNoticeStatus, ArrivalNoticeStatus.CancelNotice)
                    .Set(e => e.CreateTime, DateTime.Now);
                await _giftStockNoticeRepo.FindOneAndUpdateAsync(filter, updator);
            }
            res.Data = true;
            return res;
        }
        #endregion

        #region 查询支付单
        /// <summary>
        /// 查询支付单
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GiftPayOrderResponse> GetGiftPayOrder(GiftPayOrderResquest request)
        {
            var response = new GiftPayOrderResponse();
            // 查询订单
            var order = await _giftOrderRepo.GetAsync(e => e.MallID == request.MallID && e.ID == request.OrderID && e.UID == request.UID);
            if (order == null)
            {
                response.Code = 0;
                response.Message = "查询的订单不存在!";
                return response;
            }
            // 查询支付状态
            if (order.PayStatus == OrderPayStatus.UnPay)
            {
                // 
                var payCenterOrder = await PayService.Instance.OrderQueryAsync(new OrderQueryRequest
                {
                    MallId = request.MallID,
                    OrderNo = order.OrderTradeNo
                });
                if (payCenterOrder != null && payCenterOrder.Code == 1)
                {
                    if (payCenterOrder.Data.PayOrderState == PayState.Success)
                    {
                        order.PayStatus = OrderPayStatus.Payed;
                        await PayGiftOrderNotify(order.OrderTradeNo, (double)payCenterOrder.Data.PayOrderAmount, payCenterOrder.Data.TransactionId, payCenterOrder.Data.PaymentTime,payCenterOrder.Data.Channel);
                    }
                }
            }
            var payOrderModel = new PayOrderModel
            {
                Amount = order.PayMoney,
                Bonus = order.RealFee,
                OrderNo = order.OrderNo,
                OrderTime = order.CreateTime,
                PayStatus = (int)order.PayStatus,
                PayOrderId = order.PayOrderId,
                CouponType = (int)order.CouponType
            };
            response.Data = payOrderModel;
            return response;
        }
        #endregion

        /// <summary>
        /// 取消订单
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ContractModel.ResponseModel<bool>> CancelGiftOrder(GiftOrderDetailRequest request)
        {
            var response = new ContractModel.ResponseModel<bool>();
            var order = await _giftOrderRepo.GetAsync(e => e.MallID == request.MallID && e.ID == request.ID && e.UID == request.UID);
            if (order == null)
            {
                response.Code = 0;
                response.Message = "查询的订单不存在!";
                return response;
            }
            if (order.GiftPayType == GiftPayType.MixedPayment && order.PayStatus != OrderPayStatus.UnPay)
            {
                response.Code = 0;
                response.Message = "订单支付中或已支付,不能取消!";
                return response;
            }
            if (order.Status == OrderStatus.Failed)
            {
                response.Code = 0;
                response.Message = "订单已被取消!";
                return response;
            }
            if (order.Status == OrderStatus.Cancelled)
            {
                response.Code = 0;
                response.Message = "订单已被关闭!";
                return response;
            }
            if (order.Status == OrderStatus.Success)
            {
                response.Code = 0;
                response.Message = "订单已成功!";
                return response;
            }
            var gift = await _giftInfoRepo.GetAsync(e => e.MallID == request.MallID && e.ID == order.GiftID);
            if (order.ReduceFeeStatus == ReduceFeeStatus.Reduced && order.RealFee > 0)
            {
                var other = "";
                if (gift != null && (!string.IsNullOrEmpty(gift.Remark) || !string.IsNullOrEmpty(gift.ItemNo)))
                {
                    other = JsonConvert.SerializeObject(new
                    {
                        Name = gift.Name,
                        PromotionID = gift.Remark,
                        Worth = gift.MarketPrice.HasValue ? gift.MarketPrice.Value : 0,
                        IncrementedNo = string.Format("{0:0000}", await _incrementedService.GetIncrementedNo(order.MallID)),
                        ItemNo = gift.ItemNo,
                        Count = order.RealCount//数量
                    });
                }
                var bonusRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.ModifyVipBonusRevokeAsync(new ModifyVipBonusRevokeRequest()
                {
                    AppChannelID = "",
                    AppChannelName = "",
                    BusinessSourceID = 2,
                    MallID = order.MallID,
                    UserID = order.UID,
                    RefID = "gift-new-" + order.ID.ToString(),
                    BonusAction = Mc.ClientUser.Enum.BonusAction.Gift_Redu,
                    RollBackRefID = "gift-new-" + order.ID.ToString() + "-r",
                    Bonus = order.RealFee,
                    //Reason = order.GiftName,
                    //Other = other
                });
                var desc = string.Format("订单取消,返还积分:{0},返回积分结果:{1}", order.RealFee, (bonusRes.Code == 1 ? "成功" : "失败-" + bonusRes.Message));
                if (bonusRes.Code != 1)
                {
                    await AddGiftOrderLog(order, GiftOrderLogStatus.ReturnFeeFail, desc);
                    response.Code = 0;
                    response.Message = "返还积分失败,请重试!";
                    return response;
                }

                await AddGiftOrderLog(order, GiftOrderLogStatus.ReturnFeeSuccess, string.Format("订单取消,返还积分:{0},返回积分结果:成功", order.RealFee));
                //// 还原积分
                //var bonusRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.ModifyVipBonusAsync(new BonusPostRequest
                //{
                //  Bonus = order.RealFee,
                //    BonusAction = Mc.ClientUser.Enum.BonusAction.GiftReturn,
                //    BonusTime = DateTime.Now,
                //    CreatorID = order.UID,

                //    Creator = order.UserName,
                //    MallID = order.MallID,
                //    Reason = order.GiftName,
                //    UserID = order.UID,
                //    Cost = 0,
                //    Pwd = "",
                //    RefID = "gift-new-" + order.ID.ToString() + "-r"
                //});
                //var desc = string.Format("订单取消,返还积分:{0},返回积分结果:{1}", order.RealFee, (bonusRes.Code == 1 ? "成功" : "失败-" + bonusRes.Message));
                //if (bonusRes.Code != 1)
                //{
                //    await AddGiftOrderLog(order, GiftOrderLogStatus.ReturnFeeFail, desc);
                //    response.Code = 0;
                //    response.Message = "返还积分失败,请重试!";
                //    return response;
                //}

                //await AddGiftOrderLog(order, GiftOrderLogStatus.ReturnFeeSuccess, string.Format("订单取消,返还积分:{0},返回积分结果:成功", order.RealFee));


            }
            //退还机会
            if (order.DiscountCoreDeductStatus == DiscountCoreDeductStatus.Deducted && order.DiscountCoreDeduct != null)
            {
                var discountCoreDeductdesc = string.Format("订单取消,返还参与次数结果:");
                var discountCoreDeductLog = "";
                var discountCoreDeductStatus = GiftOrderLogStatus.DiscountCoreReturnSuccess;
                try
                {
                    var DiscountRollBackRes = await Mc.ZGDiscount.Service.Client.ServiceClient.GetInstance.DiscountRollBack(new Mc.ZGDiscount.Service.ContractModel.DiscountCore.RollbackRequest()
                    {
                        BusinessID = order.GiftID.ToString(),
                        MallID = order.MallID,
                        BusiType = BusiType.ExchangeGift,
                        SceneID = SceneType.PointExchange,
                        SerialNo = order.DiscountCoreDeduct.SerialNo,
                        UID = order.UID,
                        CardNo = order.CardNo,
                        Mobile = order.Mobile,
                        RightsID = order.DiscountCoreDeduct.RightsID
                    });
                    discountCoreDeductLog = JsonConvert.SerializeObject(DiscountRollBackRes.Data);
                    if (DiscountRollBackRes.Code == 1 && DiscountRollBackRes.Data != null)
                    {

                        if (!DiscountRollBackRes.Data.IsSuc)
                        {
                            order.DiscountCoreDeductStatus = DiscountCoreDeductStatus.ReturnFail;
                            discountCoreDeductdesc += "失败-" + DiscountRollBackRes.Data.Msg;
                            discountCoreDeductStatus = GiftOrderLogStatus.DiscountCoreReturnFail;
                        }
                        else
                        {
                            discountCoreDeductdesc += "成功";
                            order.DiscountCoreDeduct.OrderRecord = DiscountRollBackRes.Data.OrderRecord;
                            order.DiscountCoreDeductStatus = DiscountCoreDeductStatus.Return;
                        }
                    }
                    else
                    {
                        order.DiscountCoreDeductStatus = DiscountCoreDeductStatus.DeductFail;
                        discountCoreDeductdesc += "失败-" + DiscountRollBackRes.Message;
                        discountCoreDeductStatus = GiftOrderLogStatus.DiscountCoreReturnFail;
                    }

                }
                catch (Exception ex)
                {
                    discountCoreDeductLog = JsonConvert.SerializeObject(ex.Message);
                    order.DiscountCoreDeductStatus = DiscountCoreDeductStatus.ReturnTimeout;
                    discountCoreDeductdesc += "失败-" + ex.Message;
                    discountCoreDeductStatus = GiftOrderLogStatus.DiscountCoreReturnTimeout;
                }
                await AddGiftOrderLog(order, discountCoreDeductStatus, discountCoreDeductdesc, discountCoreDeductLog);
            }
            if (order.RightsList != null && order.RightsList.Count > 0 && order.DiscountDeductStatus == DiscountDeductStatus.Deducted) //没有发券且扣除成功，则退还次数
            {
                var desc = string.Format("回滚优惠,回滚优惠结果:");
                var discountRollBackRs = GiftOrderLogStatus.DiscountReturnSuccess;
                var errLog = "";
                try
                {
                    Mc.Park.DiscountService.ContractModel.RollBackDiscountResponse rollbackRes = await Mc.DiscountCore.Client.ServiceClient.GetInstance.RollBackDiscounts(new Mc.Park.DiscountService.ContractModel.RollBackDiscountRequest()
                    {
                        MallID = order.MallID,//商场ID，必填
                        BusiType = 4,//业务在优惠核心唯一标识字段（车场为0,电商为1），必填
                        BusinessID = order.ID.ToString(),// 业务订单唯一标识 (车场)，必填
                        UID = order.UID//用户ID，必填
                    });
                    errLog = JsonConvert.SerializeObject(rollbackRes);
                    if (rollbackRes.Code == 1 && rollbackRes.Data != null)
                    {
                        if (!rollbackRes.Data.IsSuc)
                        {
                            discountRollBackRs = GiftOrderLogStatus.DiscountReturnFail;
                            order.DiscountDeductStatus = DiscountDeductStatus.ReturnFail;
                            desc += "失败-" + rollbackRes.Message;
                        }
                        else
                        {
                            desc += "成功";
                            order.DiscountDeductStatus = DiscountDeductStatus.Return;
                        }
                    }
                    else
                    {
                        discountRollBackRs = GiftOrderLogStatus.DiscountReturnFail;
                        order.DiscountDeductStatus = DiscountDeductStatus.DeductFail;
                        desc += "失败-" + rollbackRes.Message;
                    }

                }
                catch (Exception ex)
                {
                    discountRollBackRs = GiftOrderLogStatus.DiscountReturnTimeout;
                    order.DiscountDeductStatus = DiscountDeductStatus.ReturnTimeout;
                    desc += "失败-" + ex.Message;
                }
                await AddGiftOrderLog(order, discountRollBackRs, desc, errLog);
            }
            await UpdateCouponCount(gift, order, -order.RealCount);
            if (!string.IsNullOrEmpty(order.StaticsID))
            {
                // 还原高级限购
                await _exchangeStatisticsRepo.UpdateExchangedCountByID(order.StaticsID, -order.RealCount);
            }

            // 设置状态
            var updator = GiftOrderRepo.Update
                   .Set(e => e.Status, OrderStatus.Cancelled)
                   .Set(e => e.ReduceFeeStatus, ReduceFeeStatus.Returned).Set(e => e.DiscountCoreDeductStatus, order.DiscountCoreDeductStatus).Set(e => e.DiscountCoreDeduct, order.DiscountCoreDeduct).Set(e => e.DiscountDeductStatus, order.DiscountDeductStatus);
            if (request.IsTimeout)
            {
                updator = GiftOrderRepo.Update
                   .Set(e => e.Status, OrderStatus.Failed)
                   .Set(e => e.PayStatus, OrderPayStatus.Timeout)

                   .Set(e => e.ReduceFeeStatus, ReduceFeeStatus.Returned).Set(e => e.DiscountCoreDeductStatus, order.DiscountCoreDeductStatus).Set(e => e.DiscountCoreDeduct, order.DiscountCoreDeduct);
            }

            await _giftOrderRepo.FindOneAndUpdateAsync(GiftOrderRepo.Filter.Where(e =>
                e.ID == order.ID), updator);
            return response;
        }

        /// <summary>
        /// 根据礼品Id集合获取礼品信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GiftInfoListByGiftInfoIdLstResponse> GetGiftInfosByGiftInfoIdLst(GiftInfoListByGiftInfoIdLstRequest request)
        {
            if (request == null || request.GiftInfoIdLst == null || request.GiftInfoIdLst.Count <= 0)
            {
                return new GiftInfoListByGiftInfoIdLstResponse() { Message = "请求参数为空!", Code = 0 };
            }

            List<GiftInfo> giftInfos = await _giftInfoRepo.GetListAsync(o => o.MallID == request.MallID && request.GiftInfoIdLst.Contains(o.ID));
            if (giftInfos == null || giftInfos.Count <= 0) { return new GiftInfoListByGiftInfoIdLstResponse() { Message = "未查询到数据", Code = 0 }; }
            return new GiftInfoListByGiftInfoIdLstResponse()
            {
                Message = "请求成功",
                Data = Mc.Util.ModelConverter.ConvertObject<List<GiftInfo>, List<GiftInfoModel>>(giftInfos)
            };
        }

        /// <summary>
        /// 根据订单号和UID查询订单支付金额
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetGiftOrderResponse> GetGiftOrderAmountByOrderNoAsync(GetGiftOrderRequest request)
        {
            var res = new GetGiftOrderResponse();
            var order = await _giftOrderRepo.GetAsync(o => o.MallID == request.MallID && o.UID == request.UID && o.OrderNo == request.OrderNo);
            if (order != null)
            {
                res.Data = new GetGiftOrderModel()
                {
                    OrderNo = order.OrderNo,
                    GiftPayType = order.GiftPayType,
                    PayMoney = order.PayMoney,
                };
                return res;
            }
            res.Code = 0;
            res.Message = "无匹配订单";
            return res;
        }
        #region 分享
        public async Task<ContractModel.ResponseModel<ShareContentModel>> GetShareContent(BaseMallIDRequest request)
        {
            var result = new ShareContentModel();
            var config = await _mallGiftConfigRepo.GetMallGiftConfig(request.MallID);
            if (config != null && config.ShareContent != null)
            {
                result.Photo = config.ShareContent.Photo;
                result.Title = config.ShareContent.Title;
                result.Content = config.ShareContent.Content;
            }
            return new ContractModel.ResponseModel<ShareContentModel>()
            {
                Data = result
            };
        }
        #endregion

        #region 消息中心2.0
        /// <summary>
        /// 写入订阅授权的Id
        /// </summary>
        /// <returns></returns>
        public async Task<ContractModel.ResponseModel<bool>> AuthApply(AuthApplyRequest request)
        {
            if (string.IsNullOrEmpty(request.AuthApplyId))
            {
                return new ContractModel.ResponseModel<bool>()
                {
                    Code = 0,
                    Message = "订阅授权id不能为空"
                };
            }
            #region 判断订单存不存在
            var order = await _giftOrderRepo.GetAsync(x => x.ID == request.OrderID && x.MallID == request.MallID && x.UID == request.UID);
            if (order == null) //
            {
                return new ContractModel.ResponseModel<bool>()
                {
                    Code = 0,
                    Message = "订单不存在"
                };
            }
            #endregion
            #region 插入订阅消息的ID 
            order = await _giftOrderRepo.FindOneAndUpdateAsync(x => x.ID == request.OrderID, GiftOrderRepo.Update.Set(x => x.AuthApplyId, request.AuthApplyId));
            #endregion
            if (order.Status == OrderStatus.Success)
            {
                ExchangeSuccessNotice(order);
            }
            return new ContractModel.ResponseModel<bool>()
            {
                Code = 1
            };
        }
        /// <summary>
        /// 兑换成功发送消息
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        public void ExchangeSuccessNotice(GiftOrder order)
        {
            try
            {
                //if (!string.IsNullOrEmpty(order.AuthApplyId))
                //{
                _ = Task.Run(
             async () =>
             await Mc.MessageCenter2.Client.Std.MessageService.Instance.SendMessage(new MessageCenter2.Client.Std.contract.SendMessageRequest()
             {
                 MallId = order.MallID,
                 Module = "gift_bonus",
                 Event = "exchange_success",
                 UserAuth = new MessageCenter2.Client.Std.contract.UserAuth()
                 {
                     UserId = order.UID
                 },
                 Order = new MessageCenter2.Client.Std.contract.OrderCollection()
                 {
                     BusinessId = order.OrderNo,
                     AuthApplyId = order.AuthApplyId,
                     RelationId = order.ID.ToString()
                 },
                 Parameters = new Dictionary<string, string> {
                                        { "orderName", order.GiftName },
                                        { "count", order.RealCount.ToString() },
                                        { "amount", order.RealFee.ToString("F0") },
                                        { "createTime", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") },
                                        { "mallid",order.MallID.ToString() },
                                        { "orderId", order.ID.ToString() }
                 }
             }));
                //}
            }
            catch (Exception)
            {

            }
        }

        /// <summary>
        /// 修改兑换须知-临时
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ContractModel.ResponseModel<bool>> UpdateGiftExchangeDesc(GiftOrderDetailRequest request)
        {
            var gift = await _giftInfoRepo.GetAsync(e => e.MallID == request.MallID && e.ID == request.ID);
            if (gift == null)
            {
                return new ContractModel.ResponseModel<bool>
                {
                    Code = 0,
                    Message = "礼品不存在"
                };
            }
            if (!gift.ExchangeDesc.Contains("特别说明"))
            {
                await _giftInfoRepo.FindOneAndUpdateAsync(e => e.MallID == request.MallID && e.ID == request.ID,
               Builders<GiftInfo>.Update.Set(e => e.ExchangeDesc, gift.ExchangeDesc + @"<br />特别说明：<br />1、在全国所有参与活动的吾悦广场范围内，每人每日限购、换1张优惠券，活动期内限购、换2张，跨广场反复兑换及购买无效。无效订单金额及积分将在活动结束后7个工作日内退还原账户。<br />2、优惠券在核销时需使用62开头银联卡进行线下支付。<br />"));
            }

            return new ContractModel.ResponseModel<bool> { Code = 1 };
        }

        /// <summary>
        /// 退款库存
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ContractModel.ResponseModel<List<long>>> GiftOrderRefundStock(GiftInfoDetailRequest request)
        {
            var mallID = request.MallID;
            var giftID = request.GID;
            var gift = await _giftInfoRepo.GetAsync(e => e.MallID == mallID && e.ID == giftID);
            if (gift == null)
            {
                return new ContractModel.ResponseModel<List<long>>
                {
                    Code = 0,
                    Message = "礼品不存在"
                };
            }
            // 订单处理
            var orderList = await _giftOrderRepo.GetListAsync(e => e.MallID == mallID && e.GiftID == giftID &&
                e.Status == OrderStatus.Success && e.SendCouponStatus == SendCouponStatus.PartCoupon);
            if (orderList == null || orderList.Count == 0)
            {
                return new ContractModel.ResponseModel<List<long>>
                {
                    Code = 1
                };
            }
            var orderIdList = new List<long>();
            foreach (var order in orderList)
            {
                await ReturnPart(gift, order);
                orderIdList.Add(order.ID);
            }
            return new ContractModel.ResponseModel<List<long>>
            {
                Code = 1,
                Data = orderIdList
            };
        }
        #endregion
        /// <summary>
        /// 根据refid获取订单信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GiftOrderDetailResponse> GiftOrderDetailByRefID(GiftOrderDetailByRefIDRequest request)
        {
            if (string.IsNullOrEmpty(request.RefId) || request.Type != 1 || request.UserId <= 0)
            {
                return new GiftOrderDetailResponse()
                {
                    Code = 0,
                    Message = "参数异常"
                };
            }
            long id = 0;
            try
            {
                if (request.RefId.Contains("gift-new-refund"))
                {//退款单
                    id = long.Parse(request.RefId.Replace("gift-new-refund", ""));
                    var refundOrder = await _giftRefundOrderRepo.GetAsync(x => x.ID == id && x.UID == request.UserId && x.MallID == request.MallID);
                    if (refundOrder == null)
                    {
                        return new GiftOrderDetailResponse()
                        {
                            Code = 0,
                            Message = "未获取到退款单"
                        };
                    }
                    id = refundOrder.OrderId;
                }
                else if (request.RefId.Contains("gift-new-"))
                {
                    var idStr = request.RefId.Replace("gift-new-", "");
                    if (idStr.IndexOf("-") > -1)
                    {
                        id = long.Parse(idStr.Substring(0, idStr.IndexOf("-")));
                    }
                    else
                    {
                        id = long.Parse(idStr);
                    }
                }
                else
                {
                    return new GiftOrderDetailResponse()
                    {
                        Code = 0,
                        Message = "参数异常"
                    };
                }
            }
            catch (Exception ex)
            {

                return new GiftOrderDetailResponse()
                {
                    Code = 0,
                    Message = "参数异常:" + ex.Message,
                };
            }

            var detail = await _giftOrderRepo.GetAsync(x => x.ID == id && x.UID == request.UserId && x.MallID == request.MallID);
            if (detail == null)
            {
                return new GiftOrderDetailResponse { Code = 0, Message = "查询的订单不存在!" };
            }
            var gift = await _giftInfoRepo.GetAsync(detail.GiftID);
            var giftOrdeModel = ObjectMapperManager.DefaultInstance.GetMapper<GiftOrder, GiftOrderModel>().Map(detail);
            giftOrdeModel.GiftRemark = gift.Remark;
            // 券码信息及状态
            if (detail.Status == OrderStatus.Success && detail.ExpressType == ExpressType.SelfPickUp)
            {
                giftOrdeModel.CouponList = detail.CouponList.Select(e => new CouponModel
                {
                    ID = e.CouponID,
                    VCode = e.MallCooVCode,
                }).ToList();
                //var couponRes = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetMyCouponListAsync(new Coupon.API.ContractModel.DTO.V1.QueryCoupon.GetMyCouponListParam
                //{
                //    MallID = detail.MallID,
                //    MinID = 0,
                //    PageSize = 100,
                //    UserID = detail.UID,
                //    BusinessIDList = new List<string> { detail.OrderNo }
                //});

                ////var couponRes = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetUserAppointCouponList_LappAsync(new Coupon.API.ContractModel.DTO.V1.QueryCoupon.GetUserAppointCouponList_LappParam
                ////{
                ////    MallID = detail.MallID,
                ////    UserID = detail.UID,
                ////    CVIIDList = detail.CouponList.Select(e => e.CouponID).ToList()
                ////});
                //if (couponRes.Code == Coupon.API.ClientCode.APIClientCode.Success)
                //{
                //    var couponList = couponRes.Data;
                //    if (couponList != null && couponList.Count > 0)
                //    {
                //        giftOrdeModel.CouponList = couponList.Select(e => new CouponModel
                //        {
                //            ID = e.CouponID,
                //            CouponStatus = (int)e.UseState,
                //            VCode = e.VCode,
                //            CodeUrl = e.CodeUrl
                //        }).ToList();
                //    }
                //}
            }
            else
            {
                var shortCoupons = new List<GiftCouponShortModel>();
                if (gift.VoucherCoupons == null)
                {
                    shortCoupons.Add(new GiftCouponShortModel
                    {
                        CardVoucherRealID = gift.CardVoucherRealID,
                        Count = 1
                    });
                }
                else
                {
                    shortCoupons = gift.VoucherCoupons.Select(e => new GiftCouponShortModel
                    {
                        CardVoucherRealID = e.CardVoucherRealID,
                        Count = e.Count
                    }).ToList();

                }
                giftOrdeModel.GiftCoupons = shortCoupons;
            }
            return new GiftOrderDetailResponse { Code = 1, Data = giftOrdeModel };
        }

        #region 兑换数量
        /// <summary>
        /// 获取订单数量
        /// </summary>
        /// <returns></returns>
        public async Task<ContractModel.ResponseModel<long>> GetGiftOrderCount(long mallId, long userId)
        {
            return new ContractModel.ResponseModel<long>()
            {
                Data = await _giftOrderRepo.getGiftOrderCount(mallId, userId)
            };

        }
        #endregion


        #region 刷数据
        //public async Task<Mc.Gift.ClientApp.Service.ContractModel.ResponseModel<long>> UpdateGift(GiftInfoDetailRequest request)
        //{
        //    if (request.GID <= 0 || request.MallID <= 0) {
        //        return new ContractModel.ResponseModel<long>()
        //        {
        //            Code = 0,
        //            Message = "参数异常"
        //        };
        //    }
        //    var orderList = await giftInfoRepo.FindOneAndUpdateAsync(Builders<GiftInfo>.Filter.Where(e => e.MallID == request.MallID && e.ID == request.GID), Builders<GiftInfo>.Update.Inc(x => x.StockCount, request.StockCount).Inc(x => x.CouponCount, request.StockCount));
        //    if (orderList == null) {
        //        return new ContractModel.ResponseModel<long>()
        //        {
        //            Code = 0,
        //            Message = "失败"
        //        };
        //    }
        //    return new ContractModel.ResponseModel<long>()
        //    {
        //        Data = orderList.ID,
        //        Message = orderList.Name,
        //        Code= orderList.CouponCount
        //    };
        //}

        public async Task<ContractModel.ResponseModel<List<long?>>> getMPGiftUseNowMallId(Raven.Rpc.IContractModel.RequestModel request)
        {
            var result = await _giftInfoRepo.getMPGiftUseNowMallId();
            return new ContractModel.ResponseModel<List<long?>>()
            {
                Data = result
            };
        }
        #endregion

        #region 拆订单项
        /// <summary>
        /// 拆订单项
        /// </summary>
        /// <returns></returns>
        public async Task<List<GiftOrderItem>> SplitOrder(GiftOrder giftOrder, GiftInfo gift)
        {
            #region 计算价格
            decimal payMoney = decimal.Parse(string.Format("{0:F}", giftOrder.PayMoney));
            decimal unitPrice = giftOrder.PayMoney == 0 ? 0 : Math.Round((payMoney / giftOrder.RealCount), 2); //金额单价
            long realFee = long.Parse(giftOrder.RealFee.ToString());
            var unitFee = giftOrder.RealFee == 0 ? 0 : realFee / giftOrder.RealCount;//积分单价
            #endregion
            List<GiftOrderItem> orderItems = new List<GiftOrderItem>();
            for (int i = 0; i < giftOrder.RealCount; i++)
            {
                GiftOrderItem giftOrderItem = new GiftOrderItem()
                {
                    OrderItemNo = await _incrementedService.GetOrderItemNo(giftOrder.MallID),
                    MallID = giftOrder.MallID,
                    OrderId = giftOrder.ID,
                    OrderNo = giftOrder.OrderNo,
                    CouponSendList = giftOrder.CouponSendList,
                    Status = GiftOrderItemStatus.Normal,
                    CreateTime = DateTime.Now,
                    Bonus = unitFee,
                    Amount = (double)unitPrice
                };
                giftOrderItem.UpdateTime = giftOrderItem.CreateTime;
                if (payMoney > 0 && i == giftOrder.RealCount - 1)
                {
                    giftOrderItem.Amount = (double)(payMoney - unitPrice * (giftOrder.RealCount - 1));
                }
                if (giftOrder.ExpressType == ExpressType.SelfPickUp)
                {
                    // 发圈数量
                    giftOrderItem.CouponSendList = gift.VoucherCoupons.Select(e => new CouponSend
                    {
                        ID = e.ID,
                        Count = e.Count,
                        CardVoucherRealID = e.CardVoucherRealID,
                        Name = e.Name,
                        RuleNo = e.RuleNo,
                        TypeName = e.TypeName
                    }).ToList();
                    giftOrderItem.CouponList = new List<CouponItem>();
                }
                orderItems.Add(giftOrderItem);
            }
            return orderItems;
        }
        /// <summary>
        /// 拆订单项
        /// </summary>
        /// <returns></returns>
        public void SplitOrder(GiftOrder order, List<GiftOrderItem> orderItems)
        {
            try
            {
                //异步处理
                var _ = Task.Run(async () =>
                {
                    if (order.Status != OrderStatus.Success)
                    {
                        return;
                    }
                    if (orderItems == null || orderItems.Count <= 0)
                    {

                        orderItems = await _giftOrderItemRepo.GetGiftOrderItems(order.MallID, order.ID);
                    }
                    var sendCoupons = order.CouponSendList;
                    var coupons = order.CouponList;
                    for (int i = 0; i < orderItems.Count; i++)
                    {
                        var orderItem = orderItems[i];
                        List<CouponItem> giftOrderCoupons = new List<CouponItem>();
                        foreach (var sendCouponItem in orderItem.CouponSendList)
                        {
                            var count = sendCouponItem.Count;
                            var giftOrderCouponItems = coupons.Where(x => x.CardVoucherRealID == sendCouponItem.CardVoucherRealID).Take(count).ToList();
                            if (giftOrderCouponItems != null)
                            {
                                giftOrderCoupons.AddRange(giftOrderCouponItems);
                                coupons.RemoveAll(x => giftOrderCouponItems.Contains(x));
                            }
                        }
                        orderItem.CouponList = giftOrderCoupons;
                    }
                    await _giftOrderItemRepo.BatchUpdateCoupon(orderItems);
                });
            }
            catch
            {

            }
        }
        #endregion

        #region  退款
        /// <summary>
        /// 前端申请退款
        /// </summary>
        /// <returns></returns>
        public async Task<ContractModel.ResponseModel<BaseRefundOrderModel>> RefundOrder(RefundOrderRequest request, long userId)
        {
            #region 校验
            var order = await _giftOrderRepo.GetAsync(x => x.ID == request.OrderId && x.UID == userId && x.MallID == request.MallID);
            if (order == null)
            {
                return new ContractModel.ResponseModel<BaseRefundOrderModel>()
                {
                    Code = 0,
                    Message = "未查询到订单"
                };
            }
            if (order.Status != OrderStatus.Success)
            {
                return new ContractModel.ResponseModel<BaseRefundOrderModel>()
                {
                    Code = 0,
                    Message = "该订单不支持退款"
                };
            }
            if (!order.IsRefund || order.RefundInfo == null)
            {
                return new ContractModel.ResponseModel<BaseRefundOrderModel>()
                {
                    Code = 0,
                    Message = "该订单不支持退款"
                };
            }
            if (!order.RefundInfo.IsAnyTimeRefund)
            {
                return new ContractModel.ResponseModel<BaseRefundOrderModel>()
                {
                    Code = 0,
                    Message = "该订单不支持随意退"
                };
            }
            if (order.RealCount != request.Count && (!order.IsSplitOrder || order.RefundInfo.IsWholeRefund))
            {
                return new ContractModel.ResponseModel<BaseRefundOrderModel>()
                {
                    Code = 0,
                    Message = "该订单不支持拆单退"
                };
            }
            if (order.RealCount - order.RefundCount <= 0)
            {
                return new ContractModel.ResponseModel<BaseRefundOrderModel>()
                {
                    Code = 0,
                    Message = "最多可选择0件礼品"
                };
            }
            if (order.RealCount - order.RefundCount < request.Count)
            {
                return new ContractModel.ResponseModel<BaseRefundOrderModel>()
                {
                    Code = 0,
                    Message = $"最多可选择{order.RealCount - order.RefundCount}件礼品"
                };
            }
            #endregion
            return await RefundOrder(request, order, RefundOrderType.Randomly);
        }

        /// <summary>
        /// 退款
        /// </summary>
        /// <param name="request"></param>
        /// <param name="order"></param>
        /// <param name="refundOrderType"></param>
        /// <returns></returns>
        public async Task<ContractModel.ResponseModel<BaseRefundOrderModel>> RefundOrder(RefundOrderRequest request, GiftOrder order, RefundOrderType refundOrderType)
        {
            #region 创建锁(同一笔订单不能同时操作)
            string redisKey = $"Gift:Refund_OrderID_{order.ID}";
            var startTime = DateTime.Now;
            var isLock = await RedisServiceClient.CacheInstance.Database.LockTakeAsync(redisKey, redisKey, TimeSpan.FromSeconds(10));
            if (!isLock)
            {
                return new ContractModel.ResponseModel<BaseRefundOrderModel>()
                {
                    Code = 0,
                    Message = "退款中"
                };
            }
            #endregion
            try
            {
                #region 判断订单
                if (order == null)
                {
                    order = await _giftOrderRepo.GetAsync(x => x.ID == order.ID, readPreference: ReadPreference.Primary);
                }
                if (order.RealCount - order.RefundCount <= 0)
                {
                    return new ContractModel.ResponseModel<BaseRefundOrderModel>()
                    {
                        Code = 0,
                        Message = "该订单已退"
                    };
                }
                #region 处理订单数量
                // 获取可退款的订单项
                var orderItemsRes = await GetCanRefundOrderItems(order);
                var orderItems = orderItemsRes.Item1;
                if (refundOrderType == RefundOrderType.Automatic)
                {
                    request.Count = orderItems.Count;
                }
                else
                {
                    if (orderItems.Count < request.Count)
                    {
                        return new ContractModel.ResponseModel<BaseRefundOrderModel>()
                        {
                            Code = 0,
                            Message = "最多可选择" + orderItems.Count + "件礼品"
                        };
                    }
                }
                #endregion
                if (order.RealCount != request.Count && (!order.IsSplitOrder || order.RefundInfo.IsWholeRefund))
                {
                    return new ContractModel.ResponseModel<BaseRefundOrderModel>()
                    {
                        Code = 0,
                        Message = "该订单不支持拆单退"
                    };
                }
                #endregion
                orderItems = orderItems.Take(request.Count).ToList();
                #region 创建退款单
                GiftRefundOrder giftRefundOrder = new GiftRefundOrder()
                {
                    CreateTime = DateTime.Now,
                    UpdateTime = DateTime.Now,
                    MallID = order.MallID,
                    OrderId = order.ID,
                    OrderNo = order.OrderNo,
                    RefundNo = await _incrementedService.GetRefundNo(request.MallID),
                    Status = order.RefundInfo.IsRefundAudit && refundOrderType == RefundOrderType.Randomly ? RefundOrderStatus.Auditing : RefundOrderStatus.WaitRefund,
                    RefundReason = request.Reason,
                    GiftID = order.GiftID,
                    GiftNo = order.GiftNo,
                    GiftName = order.GiftName,
                    Count = request.Count,
                    DataSource = (int)request.DataSource,
                    RefundAmount = (double)orderItems.Sum(x => (decimal)x.Amount),
                    RefundBonus = orderItems.Sum(x => x.Bonus),
                    RefundOrderType = refundOrderType,
                    //用户信息
                    UserName = order.UserName,
                    UID = order.UID,
                    Mobile = order.Mobile,
                    GiftPayType = order.GiftPayType,
                    GiftCategoryName = order.GiftCategoryName,
                    PayType = order.PayType,
                    ExpressType = order.ExpressType,
                    ExecuteRefundTime = DateTime.Now,
                };
                #endregion
                #region 判断券是否使用
                if (order.CouponSendList != null && order.CouponSendList.Count > 0)
                {
                    var checkCouponHasUseRes = await CheckCouponHasRefund(order, orderItems, refundOrderType);
                    if (!checkCouponHasUseRes.Item1)
                    {
                        return new ContractModel.ResponseModel<BaseRefundOrderModel>()
                        {
                            Code = 0,
                            Message = checkCouponHasUseRes.Item2
                        };
                    }
                }
                #endregion
                #region  券冻结
                if (order.ExpressType == ExpressType.SelfPickUp)
                {
                    if (giftRefundOrder.Status == RefundOrderStatus.Auditing)
                    {
                        var freezeAndThawRes = await FreezeAndThawForCoupon(order, orderItems, giftRefundOrder, true);
                        if (!freezeAndThawRes.Item1)
                        {
                            return new ContractModel.ResponseModel<BaseRefundOrderModel>()
                            {
                                Code = 0,
                                Message = freezeAndThawRes.Item2
                            };
                        }
                    }
                    else if (giftRefundOrder.Status == RefundOrderStatus.WaitRefund)
                    {
                        var cancelByBusinessIDRes = await CancelForCoupon(order, orderItems, giftRefundOrder);
                        if (!cancelByBusinessIDRes.Item1)
                        {
                            return new ContractModel.ResponseModel<BaseRefundOrderModel>()
                            {
                                Code = 0,
                                Message = "申请退款失败"
                            };
                        }
                        giftRefundOrder.ReturnCouponStatus = ReturnStatus.Returned;
                    }
                }
                #endregion
                #region 插入退款单
                await _giftRefundOrderRepo.InsertAsync(giftRefundOrder);
                #endregion
                #region  变更订单项状态
                await _giftOrderItemRepo.UpdateStatus(order.MallID, order.ID, orderItems.Select(x => x.ID).ToList(), giftRefundOrder.Status == RefundOrderStatus.Auditing ? GiftOrderItemStatus.Auditing : GiftOrderItemStatus.Refunded, giftRefundOrder.ID, giftRefundOrder.RefundNo);
                #endregion
                #region 变更订时候有退款
                order = await _giftOrderRepo.UpdateHasRefund(order.MallID, order.ID, true);
                #endregion
                #region 记录日志
                var operationDesc = $"创建礼品退单成功,退款数量：{request.Count}";
                await _giftRefundOrderLogRepo.AddLog(giftRefundOrder, operationDesc);
                #endregion
                if (giftRefundOrder.Status == RefundOrderStatus.WaitRefund)
                {
                    #region 回滚限购
                    if (!string.IsNullOrEmpty(order.StaticsID))
                    {
                        // 还原高级限购
                        await _exchangeStatisticsRepo.UpdateExchangedCountByID(order.StaticsID, -giftRefundOrder.Count);
                        await _giftRefundOrderLogRepo.AddLog(giftRefundOrder, $"还原高级限购：{giftRefundOrder.Count}");
                    }
                    #endregion
                    #region 计算是最后一笔退款，退优惠
                    if (order.RealCount - order.RefundCount - giftRefundOrder.Count == 0)
                    {
                        giftRefundOrder.DiscountCoreDeduct = order.DiscountCoreDeduct;
                        giftRefundOrder.RightsList = order.RightsList;
                        if (giftRefundOrder.RightsList != null && giftRefundOrder.RightsList.Count > 0)
                        {
                            giftRefundOrder.RefundDiscountMoney = (double)giftRefundOrder.RightsList.Sum(x => (decimal)(x.Amount / 100));
                        }
                        #region 记录日志
                        await _giftRefundOrderLogRepo.AddLog(giftRefundOrder, "更新退还优惠信息");
                        #endregion
                        giftRefundOrder = await _giftRefundOrderRepo.FindOneAndUpdateAsync(GiftRefundOrderRepo.Filter.Where(e => e.ID == giftRefundOrder.ID), GiftRefundOrderRepo.Update.Set(x => x.DiscountCoreDeduct, giftRefundOrder.DiscountCoreDeduct).Set(x => x.RightsList, giftRefundOrder.RightsList).Set(x => x.RefundDiscountMoney, giftRefundOrder.RefundDiscountMoney));
                    }
                    #endregion
                    #region 变更订单退款数量
                    order = await _giftOrderRepo.UpdateRefundCount(order.MallID, order.ID, giftRefundOrder.Count, true);
                    #endregion
                    #region 更新订单退款金额
                    order = await _giftOrderRepo.UpdateRefundAmountAndBonus(order.MallID, order.ID, giftRefundOrder);
                    #endregion
                    //await ExecuteRefund(giftRefundOrder, order);
                }
                return new ContractModel.ResponseModel<BaseRefundOrderModel>()
                {
                    Data = new BaseRefundOrderModel()
                    {
                        ID = giftRefundOrder.ID,
                        Count = giftRefundOrder.Count,
                        Status = giftRefundOrder.Status,
                        RefundOrderType = giftRefundOrder.RefundOrderType
                    }
                };
            }
            finally
            {

                await RedisServiceClient.CacheInstance.Database.LockReleaseAsync(redisKey, redisKey);
            }

        }
        /// <summary>
        /// 执行退款
        /// </summary>
        /// <returns></returns>
        public async Task<ContractModel.ResponseModel> ExecuteRefund(GiftRefundOrder giftRefundOrder, GiftOrder order)
        {
            #region 创建锁(同一笔订单不能同时操作)
            string redisKey = $"Gift:Refund_OrderID_{giftRefundOrder.OrderId}";
            var startTime = DateTime.Now;
            var isLock = await RedisServiceClient.CacheInstance.Database.LockTakeAsync(redisKey, redisKey, TimeSpan.FromSeconds(10));
            if (!isLock)
            {
                return new ContractModel.ResponseModel()
                {
                    Code = 1,
                    Message = "同笔订单有退款正在处理，稍后重试"
                };
            }
            #endregion
            try
            {
                if (order == null)
                {
                    order = await _giftOrderRepo.GetAsync(x => x.ID == giftRefundOrder.OrderId, readPreference: ReadPreference.Primary);
                }
                if (order == null)
                {
                    return new ContractModel.ResponseModel()
                    {
                        Code = 1,
                        Message = "同笔订单有退款正在处理，稍后重试"
                    };
                }
                if (giftRefundOrder.Status != RefundOrderStatus.WaitRefund)//不等于退款中
                {
                    return new ContractModel.ResponseModel()
                    {
                        Code = 1,
                        Message = "订单状态不是退款中"
                    };
                }
                #region 回滚券
                // await ReturnCoupon(giftRefundOrder, order);
                #endregion
                #region 退积分
                await ReturnBonus(giftRefundOrder, order);
                #endregion
                #region 退金额
                await ReturnAmount(giftRefundOrder, order);
                #endregion
                #region 退资格优惠
                await ReturnDiscountCore(giftRefundOrder, order);
                #endregion
                #region 退金额优惠
                await ReturnDiscount(giftRefundOrder, order);
                #endregion
                if (giftRefundOrder.ReturnAmountStatus == ReturnStatus.CreateRefundOrder || giftRefundOrder.ReturnAmountStatus == ReturnStatus.CreateRefundOrderFail)
                {
                    return new ContractModel.ResponseModel()
                    {
                        Code = 1,
                        Message = "创建退款单失败"
                    };
                }
                if (giftRefundOrder.ReturnBonusStatus == ReturnStatus.ReturnedFail || giftRefundOrder.ReturnAmountStatus == ReturnStatus.ReturnedFail || giftRefundOrder.ReturnDiscountStatus == ReturnStatus.ReturnedFail || giftRefundOrder.ReturnDiscountCoreStatus == ReturnStatus.ReturnedFail)
                {
                    giftRefundOrder = await _giftRefundOrderRepo.FindOneAndUpdateAsync(Builders<GiftRefundOrder>.Filter.Where(x => x.ID == giftRefundOrder.ID), Builders<GiftRefundOrder>.Update.Set(x => x.Status, RefundOrderStatus.RefundFailed));
                }
                else
                {
                    giftRefundOrder = await _giftRefundOrderRepo.FindOneAndUpdateAsync(Builders<GiftRefundOrder>.Filter.Where(x => x.ID == giftRefundOrder.ID), Builders<GiftRefundOrder>.Update.Set(x => x.Status, RefundOrderStatus.Refunded).Set(x => x.RefundTime, DateTime.Now));
                }
                return new ContractModel.ResponseModel() { Code = 1 };
            }
            finally
            {
                #region  更新最后一次执行时间
                await _giftRefundOrderRepo.FindOneAndUpdateAsync(Builders<GiftRefundOrder>.Filter.Where(x => x.OrderId == giftRefundOrder.OrderId), Builders<GiftRefundOrder>.Update.Set(x => x.ExecuteRefundTime, DateTime.Now));
                #endregion
                await RedisServiceClient.CacheInstance.Database.LockReleaseAsync(redisKey, redisKey);
                //同笔订单两秒中内，不得再次操作
                await RedisServiceClient.CacheInstance.Database.LockTakeAsync(redisKey, redisKey, TimeSpan.FromSeconds(2));
            }
        }
        #region 退积分，金额，资格优惠，金额优惠，券
        /// <summary>
        ///退积分
        /// </summary>
        public async Task ReturnBonus(GiftRefundOrder refundOrder, GiftOrder giftOrder)
        {
            var format = "退还积分:{0},返回积分结果:{1}";
            var desc = "";
            ReturnStatus refundBonusStatus = ReturnStatus.NoReturn;
            try
            {
                if (refundOrder.RefundBonus > 0 && refundOrder.ReturnBonusStatus == ReturnStatus.None)
                {
                    var gift = await _giftInfoRepo.GetAsync(e => e.MallID == giftOrder.MallID && e.ID == giftOrder.GiftID);
                    var other = "";
                    if (gift != null && (!string.IsNullOrEmpty(gift.Remark) || !string.IsNullOrEmpty(gift.ItemNo)))
                    {
                        other = JsonConvert.SerializeObject(new
                        {
                            Name = gift.Name,
                            PromotionID = gift.Remark,
                            Worth = gift.MarketPrice.HasValue ? gift.MarketPrice.Value : 0,
                            IncrementedNo = string.Format("{0:0000}", await _incrementedService.GetIncrementedNo(giftOrder.MallID)),
                            ItemNo = gift.ItemNo,
                            Count = giftOrder.RealCount//数量
                        });
                    }
                    refundBonusStatus = ReturnStatus.Returned;
                    var bonusRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.ModifyVipBonusRevokeAsync(new ModifyVipBonusRevokeRequest()
                    {
                        AppChannelID = "",
                        AppChannelName = "",
                        BusinessSourceID = 2,
                        MallID = refundOrder.MallID,
                        UserID = refundOrder.UID,
                        RefID = "gift-new-" + refundOrder.OrderId.ToString(),
                        BonusAction = Mc.ClientUser.Enum.BonusAction.Gift_Redu,
                        RollBackRefID = "gift-new-refund" + refundOrder.ID.ToString(),
                        Bonus = refundOrder.RefundBonus,
                        //Reason = refundOrder.GiftName,
                        // Other = other
                    });
                    desc = string.Format(format, refundOrder.RefundBonus, (bonusRes.Code == 1 ? "成功" : "失败-" + bonusRes.Message));
                    if (bonusRes.Code != 1)
                    {
                        refundBonusStatus = ReturnStatus.ReturnedFail;
                    }
                }
            }
            catch (Exception ex)
            {
                desc = string.Format(format, refundOrder.RefundBonus, "失败-" + ex.Message);
                refundBonusStatus = ReturnStatus.ReturnedFail;
            }
            finally
            {
                if (!string.IsNullOrEmpty(desc))
                {
                    await _giftRefundOrderLogRepo.AddLog(refundOrder, desc);
                }
                #region 更新积分变更记录
                refundOrder.ReturnBonusStatus = refundBonusStatus;
                refundOrder = await _giftRefundOrderRepo.FindOneAndUpdateAsync(Builders<GiftRefundOrder>.Filter.Where(x => x.ID == refundOrder.ID), Builders<GiftRefundOrder>.Update.Set(x => x.ReturnBonusStatus, refundBonusStatus));
                #endregion
            }
        }
        /// <summary>
        /// 退金额
        /// </summary>
        /// <param name="refundOrder"></param>
        /// <returns></returns>
        public async Task ReturnAmount(GiftRefundOrder refundOrder, GiftOrder giftOrder)
        {
            var format = "退还金额:{0},创建退款单结果:{1}";
            var desc = "";
            ReturnStatus refundAmountStatus = ReturnStatus.NoReturn;
            try
            {
                if (refundOrder.RefundAmount > 0 && refundOrder.ReturnAmountStatus == ReturnStatus.None)
                {
                    refundAmountStatus = ReturnStatus.CreateRefundOrder;
                    // 退款
                    var refundRes = await Mc.PayCenter.Client.PayService.Instance.RefundAsync(new RefundRequest
                    {
                        Amount = (decimal)refundOrder.RefundAmount,
                        OperatorName = refundOrder.UserName,
                        OperatorUserId = refundOrder.UID,
                        OrderNo = giftOrder.PayOrderId,
                        RefundDes = "申请退款",
                        RefundNo = refundOrder.RefundNo
                    });
                    desc = string.Format(format, refundOrder.RefundAmount, (refundRes.Code == 1 ? "成功" : "失败-" + refundRes.Message));
                    if (refundRes.Code != 1)
                    {
                        refundAmountStatus = ReturnStatus.CreateRefundOrderFail;
                    }
                }
            }
            catch (Exception ex)
            {
                desc = string.Format(format, refundOrder.RefundBonus, "失败-" + ex.Message);
                refundAmountStatus = ReturnStatus.CreateRefundOrderFail;
            }
            finally
            {
                if (!string.IsNullOrEmpty(desc))
                {
                    await _giftRefundOrderLogRepo.AddLog(refundOrder, desc);
                }
                #region 更新变更记录
                refundOrder.ReturnAmountStatus = refundAmountStatus;
                refundOrder = await _giftRefundOrderRepo.FindOneAndUpdateAsync(Builders<GiftRefundOrder>.Filter.Where(x => x.ID == refundOrder.ID), Builders<GiftRefundOrder>.Update.Set(x => x.ReturnAmountStatus, refundAmountStatus));
                #endregion
            }
        }
        /// <summary>
        /// 支付中心退款成功回调
        /// </summary>
        /// <param name="notify"></param>
        /// <returns></returns>

        public async Task<Raven.Rpc.IContractModel.ResponseModel<int>> ReturnAmountCallBack(AppRefundNotify notify)
        {
            var result = new Raven.Rpc.IContractModel.ResponseModel<int>();
            if (string.IsNullOrEmpty(notify.RefundNo))
            {
                result.Code = CodeEnum.Fail.GetValue();
                result.Message = "无效的参数";
                return result;
            }
            var giftRefundOrder = await _giftRefundOrderRepo.GetAsync(GiftRefundOrderRepo.Filter.Where(e => e.RefundNo == notify.RefundNo), readPreference: ReadPreference.Primary);
            var desc = string.Empty;
            if (giftRefundOrder == null)
            {
                //desc = string.Format("退款单号为:{0}的退款订单未找到", notify.RefundNo);
                //await AddGiftOrderLog(order, GiftOrderLogStatus.PayRefund, desc);
                result.Code = CodeEnum.Fail.GetValue();
                result.Message = desc;
                return result;
            }
            if (giftRefundOrder.ReturnAmountStatus == ReturnStatus.Returned)
            {
                result.Code = CodeEnum.Success.GetValue();
                result.Message = desc;
                return result;
            }
            if (notify.Success)
            {
                desc = string.Format("退款完成,收到支付中心退款结果通知，退款结果：成功");
                giftRefundOrder.ReturnAmountStatus = ReturnStatus.Returned;
                if (giftRefundOrder.ReturnBonusStatus == ReturnStatus.ReturnedFail || giftRefundOrder.ReturnAmountStatus == ReturnStatus.ReturnedFail || giftRefundOrder.ReturnDiscountStatus == ReturnStatus.ReturnedFail || giftRefundOrder.ReturnDiscountCoreStatus == ReturnStatus.ReturnedFail)
                {
                    giftRefundOrder.Status = RefundOrderStatus.RefundFailed;
                }
                else
                {
                    giftRefundOrder.Status = RefundOrderStatus.Refunded;
                    giftRefundOrder.RefundTime = DateTime.Now;
                }
                await _giftRefundOrderLogRepo.AddLog(giftRefundOrder, desc);
                await _giftRefundOrderRepo.FindOneAndUpdateAsync(Builders<GiftRefundOrder>.Filter.Where(x => x.ID == giftRefundOrder.ID), Builders<GiftRefundOrder>.Update.Set(x => x.Status, giftRefundOrder.Status).Set(x => x.RefundTime, giftRefundOrder.RefundTime).Set(x => x.ReturnAmountStatus, giftRefundOrder.ReturnAmountStatus));
            }
            else
            {
                var fail_body = Newtonsoft.Json.JsonConvert.SerializeObject(notify);
                desc = string.Format("退款失败,支付中心退款报文：{0}", fail_body);
                await _giftRefundOrderLogRepo.AddLog(giftRefundOrder, desc);
                await _giftRefundOrderRepo.FindOneAndUpdateAsync(Builders<GiftRefundOrder>.Filter.Where(e => e.ID == giftRefundOrder.ID), Builders<GiftRefundOrder>.Update
                       .Set(e => e.Status, RefundOrderStatus.RefundFailed).Set(x => x.ReturnAmountStatus, ReturnStatus.ReturnedFail));
            }
            result.Code = CodeEnum.Success.GetValue();
            return result;
        }
        /// <summary>
        /// 退资格优惠
        /// </summary>
        /// <returns></returns>
        public async Task ReturnDiscountCore(GiftRefundOrder refundOrder, GiftOrder giftOrder)
        {
            var format = "返还参与次数,返还参与次数结果：{0}";
            var desc = "";
            var returnDiscountCoreStatus = ReturnStatus.NoReturn;
            try
            {
                if (refundOrder.DiscountCoreDeduct != null && !string.IsNullOrEmpty(refundOrder.DiscountCoreDeduct.RightsID) && refundOrder.ReturnDiscountCoreStatus == ReturnStatus.None)
                {
                    returnDiscountCoreStatus = ReturnStatus.Returned;
                    var DiscountRollBackRes = await Mc.ZGDiscount.Service.Client.ServiceClient.GetInstance.DiscountRollBack(new Mc.ZGDiscount.Service.ContractModel.DiscountCore.RollbackRequest()
                    {
                        BusinessID = giftOrder.ID.ToString(),
                        MallID = giftOrder.MallID,
                        BusiType = BusiType.ExchangeGift,
                        SceneID = SceneType.PointExchange,
                        SerialNo = refundOrder.DiscountCoreDeduct.SerialNo,
                        UID = giftOrder.UID,
                        CardNo = giftOrder.CardNo,
                        Mobile = giftOrder.Mobile,
                        RightsID = refundOrder.DiscountCoreDeduct.RightsID,
                    });
                    desc = string.Format(format, "成功");
                    if (DiscountRollBackRes.Code == 1 && DiscountRollBackRes.Data != null)
                    {
                        if (!DiscountRollBackRes.Data.IsSuc)
                        {
                            desc = string.Format(format, "失败-" + DiscountRollBackRes.Data.Msg);
                            returnDiscountCoreStatus = ReturnStatus.ReturnedFail;
                        }
                    }
                    else
                    {
                        desc = string.Format(format, "失败-" + DiscountRollBackRes.Message);
                        returnDiscountCoreStatus = ReturnStatus.ReturnedFail;
                    }
                }
            }
            catch (Exception ex)
            {
                desc = string.Format(format, "失败-" + ex.Message);
                returnDiscountCoreStatus = ReturnStatus.ReturnedFail;
            }
            finally
            {
                if (!string.IsNullOrEmpty(desc))
                {
                    await _giftRefundOrderLogRepo.AddLog(refundOrder, desc);
                }
                #region 更新变更记录
                refundOrder.ReturnDiscountCoreStatus = returnDiscountCoreStatus;
                refundOrder = await _giftRefundOrderRepo.FindOneAndUpdateAsync(Builders<GiftRefundOrder>.Filter.Where(x => x.ID == refundOrder.ID), Builders<GiftRefundOrder>.Update.Set(x => x.ReturnDiscountCoreStatus, returnDiscountCoreStatus));
                #endregion
            }
        }
        /// <summary>
        /// 退金额优惠
        /// </summary>
        /// <returns></returns>
        public async Task ReturnDiscount(GiftRefundOrder refundOrder, GiftOrder giftOrder)
        {
            var format = "回滚优惠,回滚优惠结果：{0}";
            var desc = "";
            var returnDiscountStatus = ReturnStatus.NoReturn;
            try
            {
                if (refundOrder.RightsList != null && refundOrder.RightsList.Count > 0 && refundOrder.ReturnDiscountStatus == ReturnStatus.None)
                {
                    returnDiscountStatus = ReturnStatus.Returned;
                    Mc.Park.DiscountService.ContractModel.RollBackDiscountResponse rollbackRes = await Mc.DiscountCore.Client.ServiceClient.GetInstance.RollBackDiscounts(new Mc.Park.DiscountService.ContractModel.RollBackDiscountRequest()
                    {
                        MallID = refundOrder.MallID,//商场ID，必填
                        BusiType = 4,//业务在优惠核心唯一标识字段（车场为0,电商为1），必填
                        BusinessID = refundOrder.OrderId.ToString(),// 业务订单唯一标识 (车场)，必填
                        UID = refundOrder.UID//用户ID，必填
                    });
                    if (rollbackRes.Code == 1)
                    {
                        desc = string.Format(format, "成功");
                    }
                    else
                    {
                        returnDiscountStatus = ReturnStatus.ReturnedFail;
                        desc = string.Format(format, "失败：" + rollbackRes.Message);
                    }
                }
            }
            catch (Exception ex)
            {
                desc = string.Format(format, "失败-" + ex.Message);
                returnDiscountStatus = ReturnStatus.ReturnedFail;
            }
            finally
            {
                if (!string.IsNullOrEmpty(desc))
                {
                    await _giftRefundOrderLogRepo.AddLog(refundOrder, desc);
                }
                #region 更新变更记录
                refundOrder.ReturnDiscountStatus = returnDiscountStatus;
                refundOrder = await _giftRefundOrderRepo.FindOneAndUpdateAsync(Builders<GiftRefundOrder>.Filter.Where(x => x.ID == refundOrder.ID), Builders<GiftRefundOrder>.Update.Set(x => x.ReturnDiscountStatus, returnDiscountStatus));
                #endregion
            }
        }
        /// <summary>
        /// 作废券
        /// </summary>
        /// <returns></returns>
        public async Task ReturnCoupon(GiftRefundOrder refundOrder, GiftOrder giftOrder)
        {
            var format = "作废券,作废券结果：{0}";
            var desc = "";
            var returnCouponStatus = ReturnStatus.NoReturn;
            try
            {
                if (giftOrder.CouponSendList != null && giftOrder.CouponSendList.Count > 0)
                {
                    returnCouponStatus = ReturnStatus.Returned;
                    Mc.Coupon.API.ContractModel.APIResponse<List<Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon.CancelByBusinessIDModel>> rollbackRes = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.CancelByBusinessID(new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.CancelByBusinessIDParam()
                    {
                        MallID = refundOrder.MallID,
                        UID = refundOrder.UID,
                        BussinessID = refundOrder.OrderNo,
                        ChangeChannel = Mc.CouponCenter.Enum.CouponChangeChannelV2.PointsForGift,
                        ChangePlatform = ConvertDataSourceToCouponChangePlatform((DataSource)refundOrder.DataSource),
                        ChangePeopleID = 1,
                        ChangePeople = "积分换礼",
                        IsAllSuccess = true
                    });
                    if (rollbackRes.Code != Mc.Coupon.API.ClientCode.APIClientCode.Success)
                    {
                        returnCouponStatus = ReturnStatus.ReturnedFail;
                        desc += "失败-" + rollbackRes.Message;
                    }
                }
            }
            catch (Exception ex)
            {
                desc = string.Format(format, "失败-" + ex.Message);
                returnCouponStatus = ReturnStatus.ReturnedFail;
            }
            finally
            {
                if (!string.IsNullOrEmpty(desc))
                {
                    await _giftRefundOrderLogRepo.AddLog(refundOrder, desc);
                }
                #region 更新变更记录
                refundOrder.ReturnCouponStatus = returnCouponStatus;
                refundOrder = await _giftRefundOrderRepo.FindOneAndUpdateAsync(Builders<GiftRefundOrder>.Filter.Where(x => x.ID == refundOrder.ID), Builders<GiftRefundOrder>.Update.Set(x => x.ReturnCouponStatus, returnCouponStatus));
                #endregion
            }
        }
        #endregion
        /// <summary>
        /// 退单详情
        /// </summary>
        /// <returns></returns>
        public async Task<ContractModel.ResponseModel<RefundOrderModel>> GetRefundOrder(IdRequest request, long userId)
        {
            var refundOrder = await _giftRefundOrderRepo.GetAsync(x => x.ID == request.ID && x.UID == userId && x.MallID == request.MallID);
            if (refundOrder == null)
            {
                return new ContractModel.ResponseModel<RefundOrderModel>()
                {
                    Code = 0,
                    Message = "未查询到退单"
                };
            }
            var order = await _giftOrderRepo.GetAsync(x => x.ID == refundOrder.OrderId && x.UID == userId && x.MallID == request.MallID);
            if (order == null)
            {
                return new ContractModel.ResponseModel<RefundOrderModel>()
                {
                    Code = 0,
                    Message = "未查询到订单"
                };
            }
            var result = ObjectMapperManager.DefaultInstance.GetMapper<GiftRefundOrder, RefundOrderModel>().Map(refundOrder);
            result.Thumbnail = order.Thumbnail;
            result.Photo = order.Photo;
            result.GiftName = order.GiftName;
            result.GiftPayType = order.GiftPayType;
            result.RejectReason = refundOrder.AuditInfo?.Remarks ?? "";
            return new ContractModel.ResponseModel<RefundOrderModel>()
            {
                Data = result,
                Code = 1
            };
        }
        /// <summary>
        /// 取消退款
        /// </summary>
        /// <param name="request"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        public async Task<ContractModel.ResponseModel> CancelRefund(IdRequest request, long userId)
        {
            var refundOrder = await _giftRefundOrderRepo.GetAsync(x => x.ID == request.ID && x.UID == userId && x.MallID == request.MallID);
            if (refundOrder == null)
            {
                return new ContractModel.ResponseModel()
                {
                    Code = 0,
                    Message = "未查询到退款申请"
                };
            }
            if (refundOrder.Status != RefundOrderStatus.Auditing && refundOrder.Status != RefundOrderStatus.AuditReject)
            {
                return new ContractModel.ResponseModel()
                {
                    Code = 0,
                    Message = "该退款申请不支持取消"
                };
            }
            var order = await _giftOrderRepo.GetAsync(x => x.ID == refundOrder.OrderId && x.UID == userId && x.MallID == request.MallID);
            if (order == null)
            {
                return new ContractModel.ResponseModel()
                {
                    Code = 0,
                    Message = "未查询到订单"
                };
            }
            var orderItems = await _giftOrderItemRepo.GetGiftOrderItemByRefundId(refundOrder.MallID, refundOrder.ID);
            if (orderItems == null || orderItems.Count != refundOrder.Count)
            {
                return new ContractModel.ResponseModel()
                {
                    Code = 0,
                    Message = "参数异常"
                };
            }
            #region  券解冻
            if (order.ExpressType == ExpressType.SelfPickUp)
            {
                var freezeRes = await FreezeAndThawForCoupon(order, orderItems, refundOrder, false);
                if (!freezeRes.Item1)
                {
                    return new ContractModel.ResponseModel()
                    {
                        Code = 0,
                        Message = freezeRes.Item2
                    };
                }
            }
            #endregion
            #region 变更订单项状态
            await _giftOrderItemRepo.UpdateStatus(refundOrder.MallID, refundOrder.OrderId, refundOrder.ID, GiftOrderItemStatus.Normal);
            #endregion
            #region 更新退单状态
            refundOrder = await _giftRefundOrderRepo.UpdateStatus(refundOrder.MallID, refundOrder.ID, RefundOrderStatus.UserCancel);
            #endregion
            #region 变更订单是否有退款
            if (!(await _giftRefundOrderRepo.IsHasRefund(refundOrder.MallID, refundOrder.OrderId, refundOrder.ID)))
            {
                await _giftOrderRepo.UpdateHasRefund(order.MallID, order.ID, false);
            }
            #endregion
            return new ContractModel.ResponseModel()
            {
                Code = 1
            };
        }
        /// <summary>
        /// 重新申请退款单
        /// </summary>
        /// <returns></returns>
        public async Task<ContractModel.ResponseModel<BaseRefundOrderModel>> ReapplyRefundOrder(IdRequest request, long userId)
        {
            var refundOrder = await _giftRefundOrderRepo.GetAsync(x => x.ID == request.ID && x.UID == userId && x.MallID == request.MallID);
            if (refundOrder == null)
            {
                return new ContractModel.ResponseModel<BaseRefundOrderModel>()
                {
                    Code = 0,
                    Message = "未查询到退款申请"
                };
            }
            if (refundOrder.Status != RefundOrderStatus.AuditReject)
            {
                return new ContractModel.ResponseModel<BaseRefundOrderModel>()
                {
                    Code = 0,
                    Message = "该退款申请不支持重新申请"
                };
            }
            var order = await _giftOrderRepo.GetAsync(x => x.ID == refundOrder.OrderId && x.UID == userId && x.MallID == request.MallID);
            if (order == null)
            {
                return new ContractModel.ResponseModel<BaseRefundOrderModel>()
                {
                    Code = 0,
                    Message = "未查询到订单"
                };
            }
            #region 获取订单项
            var orderItems = await _giftOrderItemRepo.GetGiftOrderItemByRefundId(refundOrder.MallID, refundOrder.OrderId, refundOrder.ID);
            if (orderItems == null || orderItems.Count < refundOrder.Count)
            {
                return new ContractModel.ResponseModel<BaseRefundOrderModel>()
                {
                    Code = 0,
                    Message = "还剩" + orderItems?.Count ?? 0 + "礼品可退,请前往订单详情重新申请退款"
                };
            }
            #endregion
            #region 判断券是否使用
            if (order.CouponSendList != null && order.CouponSendList.Count > 0)
            {
                var checkCouponHasUseRes = await CheckCouponHasRefund(order, orderItems, refundOrder.RefundOrderType);
                if (!checkCouponHasUseRes.Item1)
                {
                    return new ContractModel.ResponseModel<BaseRefundOrderModel>()
                    {
                        Code = 0,
                        Message = checkCouponHasUseRes.Item2
                    };
                }
            }
            #endregion
            #region  券冻结
            if (order.CouponSendList != null && order.CouponSendList.Count > 0)
            {
                var freezeAndThawRes = await FreezeAndThawForCoupon(order, orderItems, refundOrder, true);
                if (!freezeAndThawRes.Item1)
                {
                    return new ContractModel.ResponseModel<BaseRefundOrderModel>()
                    {
                        Code = 0,
                        Message = freezeAndThawRes.Item2
                    };
                }
            }
            #endregion
            refundOrder = await _giftRefundOrderRepo.UpdateStatus(refundOrder.MallID, refundOrder.ID, RefundOrderStatus.Auditing);
            return new ContractModel.ResponseModel<BaseRefundOrderModel>()
            {
                Data = new BaseRefundOrderModel()
                {
                    ID = refundOrder.ID,
                    Count = refundOrder.Count,
                    Status = refundOrder.Status,
                    RefundOrderType = refundOrder.RefundOrderType
                }
            };
        }
        /// <summary>
        /// 验证是否含有已使用的券
        /// </summary>
        /// <returns></returns>
        public async Task<Tuple<bool, string>> CheckCouponHasUse(GiftOrder order, RefundOrderType refundOrderType)
        {
            var couponRes = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetCouponListByBusinessIDsAsync(new Coupon.API.ContractModel.DTO.V1.QueryCoupon.GetCouponListByBusinessIDsParam()
            {
                MallID = order.MallID,
                // UID = userId,
                BusinessIDList = new List<string> { order.OrderNo }
            });
            if (couponRes.Code == Coupon.API.ClientCode.APIClientCode.Success)
            {
                var couponData = couponRes.Data?.GetCouponListByBusinessIDsDic;
                if (couponData != null && couponData.ContainsKey(order.OrderNo))
                {
                    var couponList = couponData[order.OrderNo];
                    if (refundOrderType == RefundOrderType.Automatic)
                    {
                        if (couponList.Exists(x => x.UseState != Mc.CouponCenter.Enum.UseCouponState.Expire))
                        {
                            await UpdateNoExpireAutoRefund(order, "过期自动退失败：含有不可退款的券");
                            return new Tuple<bool, string>(true, "过期自动退失败：含有不可退款的券");
                        }
                        else
                        {
                            return new Tuple<bool, string>(false, "");
                        }
                    }
                    else
                    {
                        if (couponList.Exists(x => x.UseState != Mc.CouponCenter.Enum.UseCouponState.Normal && x.UseState != Mc.CouponCenter.Enum.UseCouponState.Expire))
                        {
                            return new Tuple<bool, string>(true, "含有不可退款的券");
                        }
                        else
                        {
                            return new Tuple<bool, string>(false, "");
                        }
                    }
                }
                else
                {
                    return new Tuple<bool, string>(true, "查询券使用状态失败");
                }
            }
            else
            {
                return new Tuple<bool, string>(true, "查询券使用状态失败");
            }
        }
        /// <summary>
        ///冻结或解冻已发送的券
        /// </summary>
        /// <returns></returns>
        public async Task<Tuple<bool, string>> FreezeAndThaw(long mallId, long userId, string businessId, DataSource dataSource, bool isFreeze, long changePeopleId, string changePeople)
        {
            var freezeRes = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.FreezeAndThawV2Async(new Coupon.API.ContractModel.DTO.V2.OperatingCoupon.FreezeAndThawV2Param()
            {
                IsAllSuccess = true,
                MallID = mallId,
                // UserID = userId,
                BussinessID = businessId,
                IsFreeze = isFreeze,
                ChangeChannel = Mc.CouponCenter.Enum.CouponChangeChannelV2.PointsForGift,
                ChangePlatform = ConvertDataSourceToCouponChangePlatform((DataSource)dataSource),
                ChangePeopleID = changePeopleId,
                ChangePeople = changePeople
            });
            if (freezeRes.Code != Mc.Coupon.API.ClientCode.APIClientCode.Success)
            {
                return new Tuple<bool, string>(false, freezeRes.Message);
            }
            return new Tuple<bool, string>(true, "");
        }


        /// <summary>
        /// 作废券
        /// </summary>
        /// <returns></returns>
        public async Task<Tuple<bool, string>> CancelByBusinessID(long mallId, long userId, string businessId, DataSource dataSource, long changePeopleId, string changePeople)
        {
            var rollbackRes = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.CancelByBusinessID(new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.CancelByBusinessIDParam()
            {
                MallID = mallId,
                // UID = userId,
                BussinessID = businessId,
                ChangeChannel = Mc.CouponCenter.Enum.CouponChangeChannelV2.PointsForGift,
                ChangePlatform = ConvertDataSourceToCouponChangePlatform(dataSource),
                ChangePeopleID = 1,
                ChangePeople = "积分换礼",
                IsAllSuccess = true
            });
            if (rollbackRes.Code != Mc.Coupon.API.ClientCode.APIClientCode.Success)
            {
                return new Tuple<bool, string>(false, rollbackRes.Message);
            }
            return new Tuple<bool, string>(true, "");
        }
        /// <summary>
        /// 随机退JOb
        /// </summary>
        /// <returns></returns> 
        public ContractModel.ResponseModel AutomaticRefundJob()
        {

            //异步处理
            var _ = Task.Run(async () =>
            {
                try
                {
                    var refundOrders = await _giftOrderRepo.Automatic();
                    foreach (var order in refundOrders)
                    {
                        if (order.Status != OrderStatus.Success)
                        {
                            return;
                        }
                        if (!order.IsRefund || order.RefundInfo == null)
                        {
                            return;
                        }
                        if (order == null)
                        {
                            return;
                        }
                        if (order.RealCount - order.RefundCount <= 0)
                        {
                            return;
                        }
                        await RefundOrder(new RefundOrderRequest()
                        {
                            MallID = order.MallID,
                            OrderId = order.ID,
                            Count = order.RealCount - order.RefundCount,
                            Reason = "过期自动退",
                            DataSource = DataSource.Web,

                        }, order, RefundOrderType.Automatic);
                    }
                }
                catch (Exception ex)
                {

                    var error = ex.Message;
                }

            });
            return new ContractModel.ResponseModel()
            {
                Code = 1
            };
        }
        /// <summary>
        /// 更新不执行过期自动退状态
        /// </summary>
        /// <returns></returns>
        private async Task UpdateNoExpireAutoRefund(GiftOrder order, string operationDesc)
        {
            order = await _giftOrderRepo.UpdateNoExpireAutoRefund(order.MallID, order.ID, true);
            await AddGiftOrderLog(order, GiftOrderLogStatus.PayRefund, operationDesc);
        }
        #region 审核退款
        /// <summary>
        /// 审核退款
        /// </summary>
        /// <returns></returns>
        public async Task<ContractModel.ResponseModel> AuditRefund(AuditRefundRequest request)
        {
            var refundOrder = await _giftRefundOrderRepo.GetAsync(x => x.ID == request.RefundId && x.MallID == request.MallID);
            if (refundOrder.Status != RefundOrderStatus.Auditing)
            {//不等于审核中
                return new ContractModel.ResponseModel()
                {
                    Code = 0,
                    Message = "当前退单不支持审核"
                };
            }
            #region 创建锁(同一笔订单不能同时操作)
            string redisKey = $"Gift:Refund_OrderID_{refundOrder.OrderId}";
            var startTime = DateTime.Now;
            var isLock = await RedisServiceClient.CacheInstance.Database.LockTakeAsync(redisKey, redisKey, TimeSpan.FromSeconds(10));
            if (!isLock)
            {
                return new ContractModel.ResponseModel()
                {
                    Code = 0,
                    Message = "关联的订单有正在处理的退款，请稍后再试"
                };
            }
            #endregion
            try
            {
                var order = await _giftOrderRepo.GetAsync(x => x.ID == refundOrder.OrderId && x.UID == refundOrder.UID && x.MallID == request.MallID);
                if (order == null)
                {
                    return new ContractModel.ResponseModel()
                    {
                        Code = 0,
                        Message = "未查询到订单"
                    };
                }
                var orderItems = await _giftOrderItemRepo.GetGiftOrderItemByRefundId(refundOrder.MallID, refundOrder.ID);
                if (orderItems == null || orderItems.Count != refundOrder.Count)
                {
                    return new ContractModel.ResponseModel()
                    {
                        Code = 0,
                        Message = "参数异常"
                    };
                }
                if (request.Status == 1)
                {
                    refundOrder.Status = RefundOrderStatus.WaitRefund;
                    refundOrder.ReturnCouponStatus = ReturnStatus.NoReturn;
                    #region  券作废
                    if (order.CouponSendList != null && order.CouponSendList.Count > 0)
                    {
                        var cancelByBusinessIDRes = await CancelForCoupon(order, orderItems, refundOrder);
                        if (!cancelByBusinessIDRes.Item1)
                        {
                            await _giftRefundOrderLogRepo.AddLog(refundOrder,
             $"审核通过,作废券失败:{cancelByBusinessIDRes.Item2}", operatorId: request.OperatorId, Operator: request.Operator);
                            return new ContractModel.ResponseModel()
                            {
                                Code = 0,
                                Message = cancelByBusinessIDRes.Item2
                            };
                        }
                        refundOrder.ReturnCouponStatus = ReturnStatus.Returned;
                    }
                    await _giftRefundOrderRepo.FindOneAndUpdateAsync(GiftRefundOrderRepo.Filter.Where(e => e.MallID == refundOrder.MallID && e.ID == refundOrder.ID), GiftRefundOrderRepo.Update.Set(x => x.ReturnCouponStatus, refundOrder.ReturnCouponStatus));
                    #endregion
                }
                else if (request.Status == -1)
                {
                    #region  券解冻
                    if (order.CouponSendList != null && order.CouponSendList.Count > 0)
                    {
                        var freezeAndThawRes = await FreezeAndThawForCoupon(order, orderItems, refundOrder, false);
                        if (!freezeAndThawRes.Item1)
                        {
                            await _giftRefundOrderLogRepo.AddLog(refundOrder,
             $"审核驳回,解冻券失败:{freezeAndThawRes.Item2}", operatorId: request.OperatorId, Operator: request.Operator);
                            return new ContractModel.ResponseModel()
                            {
                                Code = 0,
                                Message = freezeAndThawRes.Item2
                            };
                        }
                    }
                    #endregion
                    refundOrder.Status = RefundOrderStatus.AuditReject;
                }
                else
                {
                    return new ContractModel.ResponseModel()
                    {
                        Code = 0,
                        Message = "参数异常"
                    };
                }
                refundOrder = await _giftRefundOrderRepo.UpdateStatus(refundOrder.MallID, refundOrder.ID, refundOrder.Status, "", new OperateInfo()
                {
                    OperateTime = DateTime.Now,
                    Operator = request.Operator,
                    OperatorId = request.OperatorId,
                    Remarks = request.OperationDesc,
                });
                await _giftRefundOrderLogRepo.AddLog(refundOrder,
                    $"审核{(request.Status == 1 ? "通过" : "驳回")},审核人：{request.Operator},{(request.Status == 1 ? "" : $"驳回原因：{request.OperationDesc}")}");
                if (refundOrder.Status == RefundOrderStatus.WaitRefund)
                {
                    #region 回滚限购
                    if (!string.IsNullOrEmpty(order.StaticsID))
                    {
                        // 还原高级限购
                        await _exchangeStatisticsRepo.UpdateExchangedCountByID(order.StaticsID, -refundOrder.Count);
                        await _giftRefundOrderLogRepo.AddLog(refundOrder, $"还原高级限购：{refundOrder.Count}");
                    }
                    #endregion
                    #region 计算是最后一笔退款，退优惠
                    if (order.RealCount - order.RefundCount - refundOrder.Count == 0)
                    {
                        refundOrder.DiscountCoreDeduct = order.DiscountCoreDeduct;
                        refundOrder.RightsList = order.RightsList;
                        if (refundOrder.RightsList != null && refundOrder.RightsList.Count > 0)
                        {
                            refundOrder.RefundDiscountMoney = (double)refundOrder.RightsList.Sum(x => (decimal)(x.Amount / 100));
                        }
                        #region 记录日志
                        await _giftRefundOrderLogRepo.AddLog(refundOrder, "更新退还优惠信息");
                        #endregion
                        refundOrder = await _giftRefundOrderRepo.FindOneAndUpdateAsync(GiftRefundOrderRepo.Filter.Where(e => e.ID == refundOrder.ID), GiftRefundOrderRepo.Update.Set(x => x.DiscountCoreDeduct, order.DiscountCoreDeduct).Set(x => x.RightsList, refundOrder.RightsList).Set(x => x.RefundDiscountMoney, order.RefundDiscountMoney));
                    }
                    #endregion
                    #region 变更订单退款数量
                    order = await _giftOrderRepo.UpdateRefundCount(order.MallID, order.ID, refundOrder.Count, true);
                    #endregion
                    #region 更新订单退款金额
                    order = await _giftOrderRepo.UpdateRefundAmountAndBonus(order.MallID, order.ID, refundOrder);
                    #endregion
                    //await ExecuteRefund(refundOrder, order);
                }
                return new ContractModel.ResponseModel()
                {
                    Code = 1
                };
            }
            finally
            {
                await RedisServiceClient.CacheInstance.Database.LockReleaseAsync(redisKey, redisKey);
            }

        }
        #endregion
        #endregion

        #region 客户端
        public async Task<GiftDetailResponse> GetGiftDetail(GiftDetailRequest request)
        {
            var giftInfo = await _giftInfoRepo.GetAsync(x => x.ID == request.GiftID && x.MallID == request.MallID);
            if (giftInfo != null)
            {
                return new GiftDetailResponse()
                {
                    Code = 0,
                    Message = "礼品不存在"
                };
            }
            var ret = ObjectMapperManager.DefaultInstance.GetMapper<GiftInfo, GiftModel>().Map(giftInfo);
            return new GiftDetailResponse()
            {
                Code = 1,
                Data = ret
            };
        }
        #endregion

        #region 券过期提醒
        /// <summary>
        /// 券过期提醒
        /// </summary>
        /// <returns></returns>
        public async Task<ContractModel.ResponseModel<BaseRefundOrderModel>> CouponExpireNotify(CouponExpireNotify couponExpireNotify)
        {
            if (couponExpireNotify.ChannelEnumValue == null || couponExpireNotify.ChannelEnumValue != CouponChangeChannelV2.PointsForGift.GetValue())
            {
                return new ContractModel.ResponseModel<BaseRefundOrderModel>()
                {
                    Code = 1,
                    Message = "该券渠道不是积分换礼"
                };
            }
            GiftOrder order = null;
            var orderItem = await _giftOrderItemRepo.GetAsync(x => x.MallID == couponExpireNotify.MallID && x.OrderItemNo == couponExpireNotify.BussinessID);
            if (orderItem != null)
            {
                order = await _giftOrderRepo.GetAsync(x => x.ID == orderItem.OrderId);
            }
            else
            {
                order = await _giftOrderRepo.GetAsync(x => x.OrderNo == couponExpireNotify.BussinessID);
            }
            if (order == null)
            {
                return new ContractModel.ResponseModel<BaseRefundOrderModel>()
                {
                    Code = 1,
                    Message = "订单不存在"
                };
            }
            if (order.Status != OrderStatus.Success)
            {
                return new ContractModel.ResponseModel<BaseRefundOrderModel>()
                {
                    Code = 1,
                    Message = "该订单不支持退款"
                };
            }
            if (!order.IsRefund || order.RefundInfo == null)
            {
                return new ContractModel.ResponseModel<BaseRefundOrderModel>()
                {
                    Code = 1,
                    Message = "该订单不支持退款"
                };
            }
            if (!order.RefundInfo.IsExpireAutoRefund)
            {
                return new ContractModel.ResponseModel<BaseRefundOrderModel>()
                {
                    Code = 1,
                    Message = "该订单不支持过期自动退"
                };
            }
            if (order.RealCount - order.RefundCount <= 0)
            {
                return new ContractModel.ResponseModel<BaseRefundOrderModel>()
                {
                    Code = 1,
                    Message = "该订单已退"
                };
            }
            var result = await RefundOrder(new RefundOrderRequest()
            {
                MallID = order.MallID,
                OrderId = order.ID,
                Count = order.RealCount - order.RefundCount,
                Reason = "过期自动退",
                DataSource = DataSource.Web,

            }, order, RefundOrderType.Automatic);
            return new ContractModel.ResponseModel<BaseRefundOrderModel>()
            {
                Code = 1,
                Message = result.Message,
                Data = result.Data
            };
        }
        #endregion


        /// <summary>
        /// 随机退JOb(临时处理)
        /// </summary>
        /// <returns></returns>
        public async Task<ContractModel.ResponseModel<long>> AutomaticRefundJob_Temporary(AutomaticRefundJob_TemporaryRequest request)
        {
            var refundOrders = await _giftOrderRepo.Automatic(request.endTime, request.MallID);
            //异步处理
            var _ = Task.Run(async () =>
            {
                try
                {
                    foreach (var order in refundOrders)
                    {
                        if (order.Status != OrderStatus.Success)
                        {
                            return;
                        }
                        if (!order.IsRefund || order.RefundInfo == null)
                        {
                            return;
                        }
                        if (order == null)
                        {
                            return;
                        }
                        if (order.RealCount - order.RefundCount <= 0)
                        {
                            return;
                        }
                        await RefundOrder(new RefundOrderRequest()
                        {
                            MallID = order.MallID,
                            OrderId = order.ID,
                            Count = order.RealCount - order.RefundCount,
                            Reason = "过期自动退",
                            DataSource = DataSource.Web,

                        }, order, RefundOrderType.Automatic);
                    }
                }
                catch (Exception ex)
                {

                    var error = ex.Message;
                }

            });
            return new ContractModel.ResponseModel<long>
            {
                Code = 1,
                Data = refundOrders.Count()
            };
        }

        #region 图形验证码

        public async Task<ContractModel.ResponseModel<ContractModel.GetVCodeModel>> GetVCode(GetVCodeRequest request)
        {
            var codeRes = await Common.Service.Client.CommonServiceClient.GetInstance.GetVCodeAsync(new Common.Service.ContractModel.GetVCodeRequest()
            {
                Type = 2,
                Scene = MobileType.Gift,
                MallID = request.MallID,
                Width = request.Width,
                Height = request.Height,
            });
            if (codeRes.Code != 1)
            {
                return new ContractModel.ResponseModel<ContractModel.GetVCodeModel>()
                {
                    Code = codeRes.Code,
                    Message = codeRes.Message,
                };
            }
            if (codeRes.Data == null)
            {
                return new ContractModel.ResponseModel<ContractModel.GetVCodeModel>()
                {
                    Code = 0,
                    Message = "获取图形码失败",
                };
            }
            return new ContractModel.ResponseModel<ContractModel.GetVCodeModel>()
            {
                Code = 1,
                Data = new GetVCodeModel()
                {
                    Keyword = codeRes.Data.Keyword,
                    Image = codeRes.Data.Image
                }
            };
        }
        #endregion

        #region 获取配置
        /// <summary>
        /// 获取礼品基础配置
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<ContractModel.ResponseModel<MallGiftConfigModel>> GetGiftConfig(BaseMallIDRequest request)
        {
            var config = await _mallGiftConfigRepo.GetMallGiftConfig(request.MallID);
            var result = new MallGiftConfigModel();
            if (config == null)
            {
                result.ThumbnailSize = new PhotoSizeModel()
                {
                    Width = 375,
                    Height = 375
                };
                result.PhotoSize = new PhotoSizeModel()
                {
                    Width = 750,
                    Height = 320
                };
            }
            result.ThumbnailSize = new PhotoSizeModel()
            {
                Width = config.ThumbnailSize?.Width ?? 375,
                Height = config.ThumbnailSize?.Height ?? 375
            };
            result.PhotoSize = new PhotoSizeModel()
            {
                Width = config.PhotoSize?.Width ?? 750,
                Height = config.PhotoSize?.Height ?? 320
            };
            return new ContractModel.ResponseModel<MallGiftConfigModel>
            {
                Data = result
            };
        }
        #endregion

        #region 获取订单项
        public async Task<OrderItemResponse> GetOrderItem(OrderItemRequest request, long userId)
        {
            if (request.QueryType.HasValue && request.QueryType.Value != 1 && request.QueryType.Value != 2 && request.QueryType.Value != 3)
            {
                return new OrderItemResponse()
                {
                    Code = 0,
                    Message = "参数异常"
                };
            }
            var result = new OrderItemResponse();
            #region 查询主订单
            var order = await _giftOrderRepo.GetAsync(request.OrderId);
            if (order == null || order.MallID != request.MallID || order.UID != userId)
            {

                return new OrderItemResponse()
                {
                    Code = 0,
                    Message = "订单不存在"
                };
            }
            result.ExpressType = order.ExpressType;
            result.Status = order.Status;
            result.OrderId = order.ID;
            result.RealCount = order.RealCount;
            result.RefundCount = order.RefundCount;
            result.IsRefund = order.IsRefund;
            //是否支持随意退
            if (result.IsRefund)
            {
                result.IsAnyTimeRefund = order.RefundInfo.IsAnyTimeRefund;
                result.IsRefundAudit = order.RefundInfo.IsRefundAudit;
                result.IsWholeRefund = order.RefundInfo.IsWholeRefund;
            }
            result.IsHasRefund = order.IsHasRefund;
            #endregion
            #region 查询子订单
            List<GiftOrderItem> orderItems = null;
            if (order.IsSplitOrder)
            {
                orderItems = await _giftOrderItemRepo.GetGiftOrderItems(request.MallID, request.OrderId);
                if (orderItems == null || orderItems.Count == 0)
                {
                    return new OrderItemResponse()
                    {
                        Code = 0,
                        Message = "未查询到订单项"
                    };
                }
            }
            #endregion
            #region 查询所有退款单
            var refundOrders = await _giftRefundOrderRepo.GetRefundOrders(request.MallID, order.ID);
            if (refundOrders != null && refundOrders.Count > 0)
            {
                order.IsHasRefund = result.IsHasRefund = true;
            }
            #endregion
            //#region 自提需要查询券
            //Dictionary<string, List<GetCouponListByBusinessIDs_Out>> couponListByBusinessIDsDic = null;
            //if (order.Status== OrderStatus.Success&& result.ExpressType== ExpressType.SelfPickUp) 
            //{
            //    var couponRes =await  GetCouponListByBusinessIDs(order, orderItems);
            //    if (couponRes.Code== Coupon.API.ClientCode.APIClientCode.Success&& couponRes.Data!=null) {
            //        couponListByBusinessIDsDic = couponRes.Data.GetCouponListByBusinessIDsDic;
            //    }
            //}
            //#endregion
            List<OrderItemModel> resultItems = new List<OrderItemModel>();
            #region 查询所有退款单
            if (!request.QueryType.HasValue || request.QueryType.Value == 3)
            {
                if (refundOrders != null)
                {
                    foreach (var refundOrder in refundOrders)
                    {
                        OrderItemModel resultItem = new OrderItemModel()
                        {
                            OrderItemNo = refundOrder.RefundNo,
                            Status = refundOrder.Status,
                            RefundId = refundOrder.ID,
                            IsRefundOrder = true,
                            count = refundOrder.Count
                        };
                        resultItems.Add(resultItem);
                    }
                }
            }
            #endregion
            //除了只查退款的，其他都须判断
            if (!request.QueryType.HasValue || request.QueryType.Value != 3)
            {
                #region 处理子订单项
                if (order.IsSplitOrder) //拆单的
                {
                    orderItems = orderItems.Where(x => x.RefundId == 0).ToList();
                    for (int i = 0; i < orderItems.Count; i++)
                    {
                        GiftOrderItem item = orderItems[i];
                        if (item.RefundId == 0)
                        {
                            OrderItemModel resultItem = new OrderItemModel()
                            {
                                OrderItemNo = item.OrderItemNo,
                                IsRefundOrder = false,
                                Status = RefundOrderStatus.None
                            };
                            resultItems.Add(resultItem);
                        }
                    }
                }
                else
                {  //非拆单
                    if (!order.IsHasRefund)
                    {
                        OrderItemModel resultItem = new OrderItemModel()
                        {
                            OrderItemNo = order.OrderNo,
                            IsRefundOrder = false,
                            Status = RefundOrderStatus.None
                        };
                        resultItems.Add(resultItem);
                    }
                }
                #endregion

                #region 已使用和未使用的查询
                if (request.QueryType.HasValue && resultItems != null && resultItems.Count > 0)
                {
                    var couponRes = await GetCouponListByBusinessIDs(request.MallID, resultItems.Where(x => !x.IsRefundOrder).Select(x => x.OrderItemNo).ToList());
                    if (couponRes.Code != Coupon.API.ClientCode.APIClientCode.Success || couponRes.Data == null || couponRes.Data.GetCouponListByBusinessIDsDic == null || couponRes.Data.GetCouponListByBusinessIDsDic.Count <= 0)
                    {
                        return new OrderItemResponse()
                        {
                            Code = 0,
                            Message = "获取券状态异常"
                        };
                    }
                    foreach (var item in couponRes.Data.GetCouponListByBusinessIDsDic)
                    {
                        var couponList = item.Value;
                        if (!couponList.Exists(x => x.UseState == (request.QueryType == 1 ? Mc.CouponCenter.Enum.UseCouponState.Normal : Mc.CouponCenter.Enum.UseCouponState.Used)))
                        {
                            resultItems.Remove(resultItems.FirstOrDefault(x => x.OrderItemNo == item.Key));
                        }
                    }
                }
                #endregion
            }
            result.Data = resultItems;
            return result;
        }
        #endregion

        #region 已发券相关的逻辑
        public async Task<APIResponse<GetCouponListByBusinessIDsModel>> GetCouponListByBusinessIDs(GiftOrder order, List<GiftOrderItem> orderItems)
        {
            #region 处理BusinessID
            List<string> businessIDList = null;
            businessIDList = new List<string> { order.OrderNo };
            if (order.IsSplitOrder)
            {
                if (orderItems == null)
                {
                    orderItems = await _giftOrderItemRepo.GetGiftOrderItems(order.MallID, order.ID);
                }
                if (orderItems == null || orderItems.Count <= 0)
                {
                    throw new Exception("数据异常");
                }
                businessIDList = orderItems?.Where(x => !String.IsNullOrEmpty(x.OrderItemNo)).Select(x => x.OrderItemNo).ToList();
            }
            #endregion
            return await GetCouponListByBusinessIDs(order.MallID, businessIDList);
        }


        public async Task<APIResponse<GetCouponListByBusinessIDsModel>> GetCouponListByBusinessIDs(long mallId, List<string> businessIDList)
        {
            #region 根据BusinessID查询券信息
            return await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetCouponListByBusinessIDsAsync(new Coupon.API.ContractModel.DTO.V1.QueryCoupon.GetCouponListByBusinessIDsParam()
            {
                MallID = mallId,
                BusinessIDList = businessIDList
            });
            #endregion
        }
        #region  判断券是否可退
        /// <summary>
        /// 判断是否可退
        /// </summary>
        /// <param name="order"></param>
        /// <param name="orderItems"></param>
        /// <param name="refundOrderType"></param>
        /// <returns></returns>
        public async Task<Tuple<bool, string>> CheckCouponHasRefund(GiftOrder order, List<GiftOrderItem> orderItems, RefundOrderType refundOrderType)
        {
            #region 处理BusinessID
            if (order.IsSplitOrder)
            {
                if (orderItems == null || orderItems.Count <= 0)
                {
                    throw new Exception("数据异常");
                }
            }
            #endregion
            var couponRes = await GetCouponListByBusinessIDs(order, orderItems);
            if (couponRes.Code == Coupon.API.ClientCode.APIClientCode.Success)
            {
                var couponData = couponRes.Data?.GetCouponListByBusinessIDsDic;
                if (order.IsSplitOrder)
                {
                    foreach (var item in orderItems)
                    {
                        if (couponData != null && couponData.ContainsKey(item.OrderItemNo))
                        {
                            var couponList = couponData[item.OrderItemNo];
                            return await CheckCouponHasRefund(order, couponList, refundOrderType);
                        }
                        else
                        {
                            return new Tuple<bool, string>(false, "查询券使用状态失败");
                        }
                    }
                    return new Tuple<bool, string>(false, "查询券使用状态失败");
                }
                else
                {
                    if (couponData != null && couponData.ContainsKey(order.OrderNo))
                    {
                        var couponList = couponData[order.OrderNo];
                        return await CheckCouponHasRefund(order, couponList, refundOrderType);
                    }
                    else
                    {
                        return new Tuple<bool, string>(false, "查询券使用状态失败");
                    }
                }
            }
            else
            {
                return new Tuple<bool, string>(false, "查询券使用状态失败");
            }
        }
        public async Task<Tuple<bool, string>> CheckCouponHasRefund(GiftOrder order, List<GetCouponListByBusinessIDs_Out> couponList, RefundOrderType refundOrderType)
        {
            if (refundOrderType == RefundOrderType.Automatic)
            {
                if (couponList.Exists(x => x.UseState != Mc.CouponCenter.Enum.UseCouponState.Expire))
                {
                    await UpdateNoExpireAutoRefund(order, "过期自动退失败：含有不可退款的券");
                    return new Tuple<bool, string>(false, "过期自动退失败：含有不可退款的券");
                }
                else
                {
                    return new Tuple<bool, string>(true, "");
                }
            }
            else
            {
                if (couponList.Exists(x => x.UseState != Mc.CouponCenter.Enum.UseCouponState.Normal && x.UseState != Mc.CouponCenter.Enum.UseCouponState.Expire))
                {
                    return new Tuple<bool, string>(false, "含有不可退款的券");
                }
                else
                {
                    return new Tuple<bool, string>(true, "");
                }
            }
        }
        /// <summary>
        /// 回去可退款的订单项
        /// </summary>
        public async Task<Tuple<List<GiftOrderItem>, List<CouponModel>>> GetCanRefundOrderItems(GiftOrder order)
        {
            #region 获取正常的订单项
            List<GiftOrderItem> orderItems = await _giftOrderItemRepo.GetGiftOrderItems(order.MallID, order.ID);
            List<CouponModel> coupons = new List<CouponModel>();
            #endregion
            if (order.Status == OrderStatus.Success)
            {
                if (order.ExpressType == ExpressType.SelfPickUp)
                {
                    var couponRes = await GetCouponListByBusinessIDs(order, orderItems);
                    if (couponRes.Code == Coupon.API.ClientCode.APIClientCode.Success && couponRes.Data != null)
                    {
                        var couponListDic = couponRes.Data.GetCouponListByBusinessIDsDic;
                        foreach (var item in couponListDic)
                        {
                            var couponList = item.Value;
                            if (couponList != null && couponList.Count > 0)
                            {
                                coupons = couponList.Select(e => new CouponModel
                                {
                                    ID = e.CouponID,
                                    CouponStatus = (int)e.UseState,
                                    VCode = e.VCode,
                                    CodeUrl = e.CodeUrl
                                }).ToList();
                            }
                            if (order.IsSplitOrder)
                            {
                                if (couponList.Exists(x => (x.UseState != Mc.CouponCenter.Enum.UseCouponState.Normal && x.UseState != Mc.CouponCenter.Enum.UseCouponState.Expire)))
                                {
                                    orderItems.Remove(orderItems.FirstOrDefault(x => x.OrderItemNo == item.Key));
                                }
                            }
                        }
                    }
                }
            }
            if (order.IsSplitOrder)
            {
                orderItems = orderItems.Where(c => c.Status == GiftOrderItemStatus.Normal).ToList();
            }
            if (!order.IsSplitOrder)
            {
                if (orderItems.Count < order.RealCount || await _giftRefundOrderRepo.ExistsRefundOrders(order.MallID, order.ID))
                {
                    orderItems = new List<GiftOrderItem>();
                }
            }
            return new Tuple<List<GiftOrderItem>, List<CouponModel>>(orderItems, coupons);
        }
        #endregion
        /// <summary>
        /// 冻结或解冻已发送的券
        /// </summary>
        /// <param name="order">订单</param>
        /// <param name="orderItems">订单项</param>
        /// <param name="refundOrder">退款单</param>
        /// <param name="isFreeze">true:冻结；false:解冻</param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<Tuple<bool, string>> FreezeAndThawForCoupon(GiftOrder order, List<GiftOrderItem> orderItems, GiftRefundOrder refundOrder, bool isFreeze)
        {
            #region 处理BusinessID
            List<string> businessIDList = null;
            businessIDList = new List<string> { order.OrderNo };
            if (order.IsSplitOrder)
            {
                if (orderItems == null && orderItems.Count <= 0)
                {
                    throw new Exception("数据异常");
                }
                businessIDList = orderItems?.Where(x => !String.IsNullOrEmpty(x.OrderItemNo)).Select(x => x.OrderItemNo).ToList();
            }
            #endregion
            foreach (var businessId in businessIDList)
            {
                var freezeRes = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.FreezeAndThawV2Async(new Coupon.API.ContractModel.DTO.V2.OperatingCoupon.FreezeAndThawV2Param()
                {
                    IsAllSuccess = true,
                    MallID = order.MallID,
                    BussinessID = businessId,
                    IsFreeze = isFreeze,
                    ChangeChannel = Mc.CouponCenter.Enum.CouponChangeChannelV2.PointsForGift,
                    ChangePlatform = ConvertDataSourceToCouponChangePlatform((DataSource)refundOrder.DataSource),
                    ChangePeopleID = refundOrder.RefundOrderType == RefundOrderType.Automatic ? 1 : refundOrder.UID,
                    ChangePeople = refundOrder.RefundOrderType == RefundOrderType.Automatic ? "积分换礼" : refundOrder.UserName
                });
                //if (freezeRes.Code != Mc.Coupon.API.ClientCode.APIClientCode.Success)
                //{

                //    return new Tuple<bool, string>(false, freezeRes.Message);
                //}
            }
            return new Tuple<bool, string>(true, "");
        }
        /// <summary>
        /// 券作废
        /// </summary>
        /// <param name="order"></param>
        /// <param name="orderItems"></param>
        /// <param name="refundOrder"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<Tuple<bool, string>> CancelForCoupon(GiftOrder order, List<GiftOrderItem> orderItems, GiftRefundOrder refundOrder)
        {
            #region 处理BusinessID
            List<string> businessIDList = null;
            businessIDList = new List<string> { order.OrderNo };
            if (order.IsSplitOrder)
            {
                if (orderItems == null && orderItems.Count <= 0)
                {
                    throw new Exception("数据异常");
                }
                businessIDList = orderItems?.Where(x => !String.IsNullOrEmpty(x.OrderItemNo)).Select(x => x.OrderItemNo).ToList();
            }
            #endregion
            foreach (var businessId in businessIDList)
            {
                var rollbackRes = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.CancelByBusinessID(new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.CancelByBusinessIDParam()
                {
                    MallID = order.MallID,
                    // UID = userId,
                    BussinessID = businessId,
                    ChangeChannel = Mc.CouponCenter.Enum.CouponChangeChannelV2.PointsForGift,
                    ChangePlatform = ConvertDataSourceToCouponChangePlatform((DataSource)refundOrder.DataSource),
                    ChangePeopleID = refundOrder.RefundOrderType == RefundOrderType.Automatic ? 1 : refundOrder.UID,
                    ChangePeople = refundOrder.RefundOrderType == RefundOrderType.Automatic ? "积分换礼" : refundOrder.UserName,
                    IsAllSuccess = true
                });
                //if (rollbackRes.Code != Mc.Coupon.API.ClientCode.APIClientCode.Success)
                //{

                //    return new Tuple<bool, string>(false, freezeRes.Message);
                //}
            }
            return new Tuple<bool, string>(true, "");
        }
        #endregion

        #region 刷新订单数据
        /// <summary>
        /// 获取订单项
        /// </summary>
        /// <returns></returns>
        public async Task<Mc.Gift.ClientApp.ContractModel.ResponseModel> RefreshOrder(BaseMallIDRequest request)
        {
            var endTime = DateTime.Now;
            var startTime = endTime.AddMonths(-1);
            var filter = GiftRefundOrderRepo.Filter.Where(e => e.MallID == request.MallID && e.CreateTime <= endTime && e.CreateTime >= startTime && (e.Status == RefundOrderStatus.Auditing || e.Status == RefundOrderStatus.AuditReject || e.Status == RefundOrderStatus.AuditSuccess || e.Status == RefundOrderStatus.WaitRefund || e.Status == RefundOrderStatus.Refunded || e.Status == RefundOrderStatus.RefundFailed));
            var refundOrder = await _giftRefundOrderRepo.GetListAsync(filter, projection: GiftRefundOrderRepo.Projection.Include(e => e.OrderId));
            foreach (var item in refundOrder)
            {
                await _giftOrderRepo.UpdateHasRefund(request.MallID, item.OrderId, true);
            }
            return new ContractModel.ResponseModel();
        }
        #endregion

        #region 执行退款
        public async Task<ContractModel.ResponseModel> ExecuteRefundJob()
        {
            var info = await _giftRefundOrderRepo.ExecuteRefundInfo();
            if (info == null)
            {
                return new ContractModel.ResponseModel()
                {
                    Code = 1,
                    Message = "没有退款的订单"
                };
            }
            return await ExecuteRefund(info, null);
        }
        #endregion

        #region 计算退款
        /// <summary>
        /// 计算退款金额
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ContractModel.ResponseModel<RefundAmontModel>> GetRefundAmont(RefundAmontRequest request, long userId)
        {
            var order = await _giftOrderRepo.GetAsync(x => x.ID == request.OrderId && x.UID == userId && x.MallID == request.MallID);
            if (order == null)
            {
                return new ContractModel.ResponseModel<RefundAmontModel>()
                {
                    Code = 0,
                    Message = "未查询到订单"
                };
            }
            if (request.Count <= 0)
            {
                return new ContractModel.ResponseModel<RefundAmontModel>()
                {
                    Data = new RefundAmontModel()
                    {
                        GiftPayType = order.GiftPayType,
                        RefundAmount = 0,
                        RefundBonus = 0,
                    }
                };
            }
            if (!order.IsSplitOrder)
            {
                if (request.Count != order.RealCount)
                {
                    return new ContractModel.ResponseModel<RefundAmontModel>()
                    {
                        Code = 0,
                        Message = "参数异常"
                    };
                }
            }
            List<GiftOrderItem> orderItems = await _giftOrderItemRepo.GetGiftOrderNormalItems(order.MallID, order.ID, true, request.Count);
            if (orderItems == null || orderItems.Count <= 0 || orderItems.Count < request.Count)
            {
                return new ContractModel.ResponseModel<RefundAmontModel>()
                {
                    Code = 0,
                    Message = $"最多可选择{orderItems?.Count ?? 0}件礼品"
                };
            }
            return new ContractModel.ResponseModel<RefundAmontModel>()
            {
                Data = new RefundAmontModel()
                {
                    GiftPayType = order.GiftPayType,
                    RefundAmount = (double)orderItems.Sum(x => (decimal)x.Amount),
                    RefundBonus = orderItems.Sum(x => x.Bonus),
                }
            };
        }
        #endregion

        #region 变更库存
        /// <summary>
        /// 变更库存
        /// </summary>
        /// <param name="ID"></param>
        /// <param name="count"></param>
        /// <param name="order"></param>
        /// <returns></returns>
        private async Task<GiftInfo> UpdateCouponCount(GiftInfo gift, GiftOrder order, int count)
        {
            GiftInfo gift_exchange = null;
            if (gift.LimitStockType == LimitStockType.None)
            {
                gift_exchange = await _giftInfoRepo.UpdateCouponCount(gift.ID, count);
            }
            else
            {
                gift_exchange = await _giftInfoRepo.UpdateCouponCount(gift.ID, count, GiftUtil.GenerateDateTime(order.CreateTime, gift.LimitStockType));
            }
            #region 修改当日兑换记录
            try
            {
                await _exchangeStatisticsByDayRepo.UpdateExchangedCount(gift.ID, count, order.CreateTime);
            }
            catch (Exception)
            {
            }
            #endregion
            return gift_exchange;
        }
        #endregion

        #region 刷限购数据的MallID
        public async Task<ContractModel.ResponseModel> RefreshMalIIDByExchangeStatistics(long mallId)
        {
            var list = await _giftInfoRepo.GetListAsync(x => x.MallID == mallId, includeFieldExp: (GiftInfo x) => new { x.ID, x.MallID });
            foreach (var subitem in list)
            {
                var count = 0;
                do
                {
                    var filter = Builders<ExchangeStatistics>.Filter.Eq("GiftID", subitem.ID) &
                         Builders<ExchangeStatistics>.Filter.Exists("MallID", false);
                    var statistics = await _exchangeStatisticsRepo.GetListAsync(filter, limit: 100);
                    if (statistics.Count > 0)
                    {
                        var statisticsIds = statistics.Select(x => x.ID).ToList();
                        await _exchangeStatisticsRepo.UpdateManyAsync(x => statisticsIds.Contains(x.ID), update: Builders<ExchangeStatistics>.Update.Set(x => x.MallID, mallId));
                    }
                    count = statistics.Count;
                } while (count == 100);
            }
            return new ContractModel.ResponseModel();
        }
        #endregion
    }
}
