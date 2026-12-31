using Mc.Coupon.API.ContractModel.DTO.V1.QueryCVR;
using Mc.Mall.Code;
using Mc.Market.Client;
using Mc.Market.Client.Contract;
using Mc.Market.Client.Contract.Request;
using Mc.Tuan.AllClientService;
using Mc.Tuan.API.ContractModel;
using Mc.Tuan.API.ContractModel.Dto;
using Mc.Tuan.API.ContractModel.Group;
using Mc.Tuan.API.ContractModel.Markting;
using Mc.Tuan.API.ContractModel.TuanAcitivity;
using Mc.Tuan.API.ContractModel.TuanDetail;
using Mc.Tuan.API.ContractModel.TuanList;
using Mc.Tuan.Code;
using Mc.Tuan.Const;
using Mc.Tuan.Entity;
using Mc.Tuan.Enum;
using Mc.Tuan.Repository;
using Mc.Tuan.Repository.Abstract;
using Mc.Tuan.Service.Abstract;
using Mc.Tuan.Util;
using Mc.Tuan.Util.Cache;
using Mc.Util;
using Microsoft.Extensions.DependencyInjection;
using Raven.Rpc.IContractModel;

namespace Mc.Tuan.Service
{
    [DependencyIoc(typeof(ITuanQueryService))]
    public class TuanQueryService : ITuanQueryService
    {
        ITuanRepository _tuanRepository = null;
        ITuanLogRepository _tuanLogRepository = null;
        IGoodsInfoRepository _goodsInfoRepository = null;
        ICategoryRepository _categoryRepository = null;
        ITuanDetailRepository _tuanDetailRepository = null;
        IGlobalConfigRepository _globalConfigRepository = null;
        IDistributedCache distributedCache = null;//幂等性检查
        IGroupFoundRepository _groupFoundRepository = null;
        IGroupItemRepository _groupItemRepository = null;
        //IShopGrouponRepository _iShopGrouponRepository = null;
        readonly Log _log = new Log("TuanQueryService");
        ITuanService _tuanService = null;
        ITuanActivityRuleRepository _activityRuleRep = null;
        ITuanMarketRecordRepository _marketRecordRep = null;
        ITuanActivityRepository _tuanActivityRep = null;
        readonly int QueryMaximumLimit = 100;
        private MarketingService marketingService = new MarketingService();
        private MallService mallService = new MallService();
        private ClientUserService clientUserService = SingleInstance<ClientUserService>.Instance;
        private readonly McMarketServiceClient marketingServiceClient = McMarketServiceClient.GetInstance;


        ITuanBuyChanceRecordRepository _tuanBuyChanceRecordRepository = null;

        public TuanQueryService()
        {
            _tuanRepository = GlobalAppContext.ServiceProvider.GetRequiredService<ITuanRepository>();
            _tuanLogRepository = GlobalAppContext.ServiceProvider.GetRequiredService<ITuanLogRepository>();
            _goodsInfoRepository = GlobalAppContext.ServiceProvider.GetRequiredService<IGoodsInfoRepository>();
            _categoryRepository = GlobalAppContext.ServiceProvider.GetRequiredService<ICategoryRepository>();
            _tuanDetailRepository = GlobalAppContext.ServiceProvider.GetRequiredService<ITuanDetailRepository>();
            _globalConfigRepository = GlobalAppContext.ServiceProvider.GetRequiredService<IGlobalConfigRepository>();
            _groupFoundRepository = GlobalAppContext.ServiceProvider.GetRequiredService<IGroupFoundRepository>();
            _groupItemRepository = GlobalAppContext.ServiceProvider.GetRequiredService<IGroupItemRepository>();
            //_iShopGrouponRepository = GlobalAppContext.ServiceProvider.GetRequiredService<IShopGrouponRepository>();
            _tuanService = GlobalAppContext.ServiceProvider.GetRequiredService<ITuanService>();
            _activityRuleRep = GlobalAppContext.ServiceProvider.GetRequiredService<ITuanActivityRuleRepository>();
            _marketRecordRep = GlobalAppContext.ServiceProvider.GetRequiredService<ITuanMarketRecordRepository>();
            _tuanActivityRep = GlobalAppContext.ServiceProvider.GetRequiredService<ITuanActivityRepository>();

            _tuanBuyChanceRecordRepository = GlobalAppContext.ServiceProvider.GetRequiredService<ITuanBuyChanceRecordRepository>();
            try
            {
                distributedCache = GlobalAppContext.ServiceProvider.GetRequiredService<IDistributedCache>();
            }
            catch (Exception ex)
            {
                _log.Error(ex);
            }
        }
        /// <summary>
        /// 获取团购详情
        /// </summary>
        /// <param name="id"></param>
        /// <param name="canUseCache"></param>
        /// <returns></returns>
        public async Task<TuanOffer> GetTuanAsync(long id, bool canUseCache = false)
        {
            string cacheKey = string.Format(CacheConst.TuanOfferCacheKey, id);
            return await TradeCache.Instance().GetCache(cacheKey, async () =>
            {
                return await _tuanRepository.GetTuanAsync(id);
            }, 10, canUseCache);
        }

        /// <summary>
        /// 获取团购商品
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<List<GoodsInfo>> GetTuanGoodsInfosAsync(long id, bool canUseCache = false)
        {
            string cacheKey = string.Format(CacheConst.GoodsInfoCacheKey, id);
            return await TradeCache.Instance().GetCache(cacheKey, async () =>
            {
                return await _goodsInfoRepository.GetGoodsInfosAsync(id);
            }, 60, canUseCache);
        }

        /// <summary>
        /// 获取所有的goods
        /// </summary>
        /// <param name="tuanIds"></param>
        /// <returns></returns>
        public async Task<List<GoodsInfo>> GetAllGoodsInfo(List<long> tuanIds)
        {
            return await _goodsInfoRepository.GetAllGoodsInfo(tuanIds);
        }


        //public async Task<List<CategoryDto>> GetCategoryList(long mallID)
        //{
        //    var categoryList = await _categoryRepository.GetCategoryList(mallID);
        //    var categoryListDto = new List<CategoryDto>();
        //    categoryList.ForEach(x =>
        //    {
        //        CategoryDto cgDto = new CategoryDto();
        //        cgDto.Id = x.ID;
        //        cgDto.Name = x.Name;
        //        cgDto.Weight = x.Weight;
        //        categoryListDto.Add(cgDto);
        //    });
        //    return categoryListDto;
        //}

        /// <summary>
        /// 团购列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="categoryID"></param>
        /// <param name="pageIndex"></param>
        /// <param name="Count"></param>
        /// <param name="IsCategory">是否查询分类</param>
        /// <returns></returns>
        public async Task<TuanListResponse> GetTuanList(TuanListRequest request)
        {
            long cid = request.CategoryId.HasValue ? request.CategoryId.Value : 0;
            TuanListResponse res = new TuanListResponse();
            res.Code = APIResponseCode.Success.GetValue();
            res.Message = APIResponseCode.Success.GetDesc();

            var categoryListDto = new List<CategoryDto>();
            var tuanListDto = new List<TuanDto>();

            string cacheKey = string.Format(CacheConst.CategoriesCacheKey, request.MallId);
            var categoryList = await TradeCache.Instance().GetCache(cacheKey, async () =>
             {
                 return await _categoryRepository.GetCategoryList(request.MallId);
             }, 60);

            if (categoryList != null)
            {
                if (request.QueryCategory)//是否查询业态分类
                {
                    categoryList.ForEach(x =>
                    {
                        CategoryDto cgDto = new CategoryDto();
                        cgDto.Id = x.ID;
                        cgDto.Name = x.Name;
                        cgDto.Weight = x.Weight;
                        categoryListDto.Add(cgDto);
                    });
                }
            }
            var tuanList = await _tuanRepository.GetTuanByCategoryID(request.MallId, cid, request.PageIndex, request.Count, request.TuanType,sortType:request.SortType);
            if (tuanList != null)
            {
                var groupMasterList = new List<GroupFound>();
                List<long> tuanIdList = new List<long>();
                //拼团

                tuanIdList = tuanList.Where(o => o.Type == TuanType.Group).Select(it => it.ID).ToList();
                if (tuanIdList.Count > 0)
                {
                    groupMasterList = await _groupFoundRepository.GetGroupMasterInfos(request.MallId, tuanIdList);
                }


                //开始查询营销活动
                var marketingInfoList = await marketingService.GetActivityRuleByTuanIds(request.MallId, tuanList.Select(l => l.ID).ToList());

                tuanList.ForEach(x =>
                   {
                       TuanDto tDto = new TuanDto();
                       tDto.Id = x.ID;
                       tDto.Name = x.Name;
                       tDto.Stock = x.Stock;
                       tDto.BeginTime = Common.ConvertDateTimeInt(x.BeginTime);
                       tDto.EndTime = Common.ConvertDateTimeInt(x.EndTime);
                       tDto.MarketPrice = x.MarketPrice;
                       tDto.Price = x.Price;
                       tDto.BigImage = x.BigImage;
                       tDto.SmallImage = x.SmallImage;
                       tDto.TotalSaled = x.Saled;
                       //这边做一套逻辑，如果团购生效了，就加上预设人数，如果没有生效就显示实际的购买数量
                       if (DateTime.Now >= x.BeginTime && DateTime.Now <= x.EndTime)
                       {
                           tDto.TotalSaled = x.PreSaled + x.Saled;
                       }

                       tDto.Type = (int)x.Type;
                       tDto.IsHidePresetBuy = x.IsHidePresetBuy;
                       tDto.GroupPrice = x.GroupPrice;
                       tDto.MaxDeductAmount = x.MaxDeductAmount;
                       tDto.IsAllowScoreDeduct = x.IsAllowScoreDeduct;
                       tDto.MaxDeductScore = x.MaxDeductScore;
                       tDto.MinDeductAmount = Math.Round(Convert.ToDecimal(x.MinDeductAmount * 0.01), 2);
                       tDto.MinDeductScore = x.MinDeductScore;
                       tDto.ExpireSeconds = x.GroupExpire * 60;
                       tDto.GroupPeopleNumber = x.GroupPeopleNumber;
                       tDto.BuyLimit = x.BuyLimit;
                       tDto.GroupPayAmount = x.GroupPayAmount;
                       tDto.GroupPayScore = x.GroupPayScore;
                       tDto.TuanPayAmount = x.TuanPayAmount;
                       tDto.TuanPayScore = x.TuanPayScore;
                       tDto.IsAllowDynamicDeduct = x.IsAllowScoreDeduct == false && x.Type != TuanType.Group ? true : x.IsAllowDynamicDeduct == true;
                       tDto.IsCompatFullScore = x.IsAllowDynamicDeduct.HasValue;

                       //营销活动标签
                       var goodsMarktingInfo = marketingInfoList.FirstOrDefault(l => l.TuanId == x.ID);
                       if (goodsMarktingInfo != null)
                       {
                           tDto = ApplyMarktingData(tDto, goodsMarktingInfo);
                       }

                       //特殊状态
                       List<TuanDto.Remark> remarks = ModelConverter.ConvertObject<List<Remark>, List<TuanDto.Remark>>(x.Remarks);
                       tDto.Remarks = remarks.OrderByDescending(c => c.Order).ToList();
                       tDto.GroupMasterInfos = new List<string>();
                       //拼团
                       if (groupMasterList.Count > 0 && x.Type == TuanType.Group)
                       {
                           var masterInfos = groupMasterList.Where(p => p.TuanId == x.ID).OrderByDescending(it => it.OpenGroupTime).Take(2).ToList();
                           tDto.GroupMasterInfos = masterInfos.Count > 0 ? masterInfos.Select(o => o.Avatar).ToList() : new List<string>();
                       }
                       tDto.MemberCardDiscountParams = new TuanDto.MemberCardDiscountEntity()
                       {
                           IsOpenMemberLevelDiscount = false,
                           PaidMemberCardDiscount = new List<TuanDto.MallCardDiscountEntity>(),
                           MallCardDiscount = new List<TuanDto.MallCardDiscountEntity>()

                       };
                       //开启会员优惠
                       if (x.IsOpenMemberLevelDiscount)
                       {
                           tDto.MemberCardDiscountParams.IsOpenMemberLevelDiscount = true;

                           if (x.PaidMemberCardDiscount != null && x.PaidMemberCardDiscount.Count > 0)
                           {
                               foreach (var item in x.PaidMemberCardDiscount)
                               {
                                   tDto.MemberCardDiscountParams.PaidMemberCardDiscount.Add(new TuanDto.MallCardDiscountEntity()
                                   {
                                       Id = item.Id,
                                       Price = item.Price,
                                       PayScore = item.PayScore,
                                       PayAmount = item.PayAmount
                                   });
                               }
                           }

                           if (x.MallCardDiscount != null && x.MallCardDiscount.Count > 0)
                           {
                               foreach (var item in x.MallCardDiscount)
                               {
                                   tDto.MemberCardDiscountParams.MallCardDiscount.Add(new TuanDto.MallCardDiscountEntity()
                                   {
                                       Id = item.Id,
                                       Price = item.Price,
                                       PayScore = item.PayScore,
                                       PayAmount = item.PayAmount
                                   });
                               }
                           }
                       }
                       tuanListDto.Add(tDto);
                   });
            }

            res.Data = new TuanListModel()
            {
                Categories = categoryListDto,
                Tuans = tuanListDto
            };
            return res;

        }

        /// <summary>
        /// 这边整合营销活动额度数据进入团购实体中
        /// 本方法为通用方法，未来可能会移到关键方法中
        /// </summary>
        /// <param name="tuanDto"></param>
        /// <param name="goodsMarktingInfo"></param>
        /// <returns></returns>
        private TuanDto ApplyMarktingData(TuanDto tuanDto, GoodsMarktingInfo goodsMarktingInfo)
        {
            //如果两个事件没有交集，取团购时间-1年作为团购开始时间和结束时间
            bool marketingTimeBefore = goodsMarktingInfo.EndDateTime != null && Common.ConvertDateTimeInt(goodsMarktingInfo.EndDateTime.Value) < tuanDto.BeginTime;
            bool marketingTimeAfter = goodsMarktingInfo.StartDateTime != null && Common.ConvertDateTimeInt(goodsMarktingInfo.StartDateTime.Value) > tuanDto.EndTime;

            if (marketingTimeBefore || marketingTimeAfter)
            {
                if(goodsMarktingInfo.StartDateTime != null &&  Common.ConvertDateTimeInt(goodsMarktingInfo.StartDateTime.Value) < tuanDto.BeginTime &&
                   goodsMarktingInfo.EndDateTime != null && Common.ConvertDateTimeInt(goodsMarktingInfo.EndDateTime.Value) > tuanDto.EndTime)
                {
                    // 营销活动时间包含了团购时间                    
                }
                else if (goodsMarktingInfo.StartDateTime != null && Common.ConvertDateTimeInt(goodsMarktingInfo.StartDateTime.Value) < tuanDto.BeginTime &&
                    goodsMarktingInfo.EndDateTime != null && Common.ConvertDateTimeInt(goodsMarktingInfo.EndDateTime.Value) < tuanDto.BeginTime)
                {
                    // 营销活动开始了，团购未开始
                }
                else if (goodsMarktingInfo.StartDateTime != null && goodsMarktingInfo.StartDateTime > DateTime.Now && tuanDto.BeginTime > Common.ConvertDateTimeInt(DateTime.Now))
                {
                    // 营销活动未开始且团购也未开始
                }
                else
                {
                    tuanDto.BeginTime = Common.ConvertDateTimeInt(DateTime.Now.AddYears(-1));
                    tuanDto.StrBeginTime = DateTime.Now.AddYears(-1).ToString("yyyy-MM-dd HH:mm:ss");
                    tuanDto.EndTime = Common.ConvertDateTimeInt(DateTime.Now.AddYears(-1));
                    tuanDto.StrEndTime = DateTime.Now.AddYears(-1).ToString("yyyy-MM-dd HH:mm:ss");
                }
            }
            else
            {
                //如果营销活动开始时间大于团购开始时间，并且小于团购结束时间，去营销活动开始时间
                if (goodsMarktingInfo.StartDateTime != null && Common.ConvertDateTimeInt(goodsMarktingInfo.StartDateTime.Value) > tuanDto.BeginTime
                    && Common.ConvertDateTimeInt(goodsMarktingInfo.StartDateTime.Value) < tuanDto.EndTime
                    )
                {
                    tuanDto.BeginTime = Common.ConvertDateTimeInt(goodsMarktingInfo.StartDateTime.Value);
                }

                if (goodsMarktingInfo.EndDateTime != null && Common.ConvertDateTimeInt(goodsMarktingInfo.EndDateTime.Value) < tuanDto.EndTime
                    && Common.ConvertDateTimeInt(goodsMarktingInfo.EndDateTime.Value) > tuanDto.BeginTime
                    )
                {
                    tuanDto.EndTime = Common.ConvertDateTimeInt(goodsMarktingInfo.EndDateTime.Value);
                }

                if (goodsMarktingInfo.Stock != null && goodsMarktingInfo.Stock.Value < tuanDto.Stock)
                {
                    tuanDto.Stock = goodsMarktingInfo.Stock.Value;
                }
            }
            tuanDto.ActivityInfo = new TuanDto.ActivityInfoEntity()
            {
                activityDetails = goodsMarktingInfo?.ActivityDetailList?.Select(l => new TuanDto.ActivityInfoEntity.ActivityDetail()
                {
                    ActivityDes = l.ActivityDesciption,
                    ActivityTagName = l.ActivityTagName
                }).ToList()
            };
            return tuanDto;
        }

        /// <summary>
        /// 这边整合营销活动额度数据进入团购实体中
        /// 本方法为通用方法，未来可能会移到关键方法中
        /// </summary>
        /// <param name="tuanDto"></param>
        /// <param name="goodsMarktingInfo"></param>
        /// <returns></returns>
        private TuanOffer ApplyMarktingData(TuanOffer tuan, GoodsMarktingInfo goodsMarktingInfo)
        {
            //如果两个事件没有交集，取团购时间-1年作为团购开始时间和结束时间
            bool marketingTimeBefore = goodsMarktingInfo.EndDateTime != null && goodsMarktingInfo.EndDateTime.Value < tuan.BeginTime;
            bool marketingTimeAfter = goodsMarktingInfo.StartDateTime != null && goodsMarktingInfo.StartDateTime.Value > tuan.EndTime;
            if (marketingTimeBefore || marketingTimeAfter)
            {
                tuan.BeginTime = DateTime.Now.AddYears(-1);
                tuan.EndTime = DateTime.Now.AddYears(-1);
            }
            else
            {
                //如果营销活动开始时间大于团购开始时间，并且小于团购结束时间，去营销活动开始时间
                if (goodsMarktingInfo.StartDateTime != null && goodsMarktingInfo.StartDateTime.Value > tuan.BeginTime
                    && goodsMarktingInfo.StartDateTime.Value < tuan.EndTime
                    )
                {
                    tuan.BeginTime = goodsMarktingInfo.StartDateTime.Value;
                }

                if (goodsMarktingInfo.EndDateTime != null && goodsMarktingInfo.EndDateTime.Value < tuan.EndTime
                    && goodsMarktingInfo.EndDateTime.Value > tuan.BeginTime
                    )
                {
                    tuan.EndTime = goodsMarktingInfo.EndDateTime.Value;
                }

                if (goodsMarktingInfo.Stock != null && goodsMarktingInfo.Stock.Value < tuan.Stock)
                {
                    tuan.Stock = goodsMarktingInfo.Stock.Value;
                }
            }
            return tuan;
        }


        /// <summary>
        /// 查询分类列表
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public async Task<List<CategoryDto>> CategoryList(long mallId)
        {
            var categoryListDto = new List<CategoryDto>();
            string cacheKey = string.Format(CacheConst.CategoriesCacheKey, mallId);
            var categoryList = await TradeCache.Instance().GetCache(cacheKey, async () =>
            {
                return await _categoryRepository.GetCategoryList(mallId);
            }, 60);

            if (categoryList != null)
            {
                categoryList.ForEach(x =>
                {
                    CategoryDto cgDto = new CategoryDto();
                    cgDto.Id = x.ID;
                    cgDto.Name = x.Name;
                    cgDto.Weight = x.Weight;
                    categoryListDto.Add(cgDto);
                });
            }
            return categoryListDto;
        }

        /// <summary>
        /// 查询团购的详情
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="id"></param>
        /// <param name="eventTimes"></param>
        /// <returns></returns>
        public async Task<ResponseModel<Tuple<TuanDetailDto, List<TuanGoodsDto>>, int>> GetTuanDetail(long mallID, long id, bool useCache)
        {
            ResponseModel<Tuple<TuanDetailDto, List<TuanGoodsDto>>, int> res = new ResponseModel<Tuple<TuanDetailDto, List<TuanGoodsDto>>, int>();
            res.Code = APIResponseCode.Success.GetValue();
            res.Message = APIResponseCode.Success.GetDesc();

            string tuanOfferCacheKey = string.Format(CacheConst.TuanOfferCacheKey, id);
            var tuan = await TradeCache.Instance().GetCache(tuanOfferCacheKey, async () =>
               {
                   return await _tuanRepository.GetTuanAsync(id);
               }, 5, useCache);
            if (tuan == null || tuan.Status == Mall.Enum.Status.Deleted)
            {
                res.Code = APIResponseCode.TuanNotFound.GetValue();
                res.Message = APIResponseCode.TuanNotFound.GetDesc();
                return res;
            }

            if (tuan.ShelfStatus == ShelfStatusType.ShelfOff)
            {
                res.Code = APIResponseCode.TuanShelfOff.GetValue();
                res.Message = APIResponseCode.TuanShelfOff.GetDesc();
                return res;
            }
            if (tuan.Status == Mall.Enum.Status.Freezed)
            {
                res.Code = APIResponseCode.TuanFrozen.GetValue();
                res.Message = APIResponseCode.TuanFrozen.GetDesc();
                return res;
            }
            if (tuan.MallId != mallID)
            {
                res.Code = APIResponseCode.MallIdEmpty.GetValue();
                res.Message = APIResponseCode.MallIdEmpty.GetDesc();
                return res;
            }
            string tuanDetailCacheKey = string.Format(CacheConst.TuanDetailCacheKey, id);
            var tuanDetail = await TradeCache.Instance().GetCache(tuanDetailCacheKey, async () =>
             {
                 return await _tuanDetailRepository.GetTuanDetail(id);
             }, 5, true);
            if (tuanDetail == null)
            {
                res.Code = APIResponseCode.TuanNotFound.GetValue();
                res.Message = APIResponseCode.TuanNotFound.GetDesc();
                return res;
            }
            var goods = await GetGoodInfoList(mallID, id);
            if (goods == null || goods.Count == 0)
            {
                res.Code = APIResponseCode.TuanCouponNotFound.GetValue();
                res.Message = APIResponseCode.TuanCouponNotFound.GetDesc();
                return res;
            }
            TuanDetailDto tDto = tuan.ConvertDto();
            tDto.Detail = tuanDetail.Detail;
            tDto.Readme = tuanDetail.Readme;

            var paidMembersName = "";
            if (tuan.PaidMembersOnly)
            {
                //商场配置的付费专享会员名称
                paidMembersName = await MemberService.GetPaidMembersNameByUIDAsync(mallID);
            }
            tDto.PaidMembersName = paidMembersName;
            List<TuanDto.Remark> remarks = ModelConverter.ConvertObject<List<Remark>, List<TuanDto.Remark>>(tuan.Remarks);
            tDto.Remarks = remarks.OrderByDescending(x => x.Order).ToList();
            List<TuanGoodsDto> clDto = new List<TuanGoodsDto>();
            foreach (var gi in goods)
            {
                try
                {
                    TuanGoodsDto tgDto = new TuanGoodsDto();
                    tgDto.Id = gi.CVRID;
                    tgDto.Name = gi.Name;
                    tgDto.CouponPutId = gi.CouponPutId;
                    clDto.Add(tgDto);
                }
                catch { }
            }


            //开启会员优惠
            if (tDto.MemberCardDiscountParams.IsOpenMemberLevelDiscount == true)
            {

                if (tuan.MallCardDiscount != null && tuan.MallCardDiscount.Count > 0)
                {
                    tDto.MemberCardDiscountParams.MallCardDiscount = new List<TuanDto.MallCardDiscountEntity>();
                    //获取会员卡列表
                    var memberCardList = await GetMemberCardListByMallId(mallID);

                    if (memberCardList != null && memberCardList.Count > 0)
                    {
                        foreach (var item in tuan.MallCardDiscount)
                        {
                            var memberCardInfo = memberCardList?.Where(p => p.Id == item.Id).FirstOrDefault();
                            if (memberCardInfo != null && memberCardInfo.Id > 0)
                            {
                                tDto.MemberCardDiscountParams.MallCardDiscount.Add(new TuanDto.MallCardDiscountEntity
                                {
                                    Id = item.Id,
                                    PayAmount = item.PayAmount,
                                    PayScore = item.PayScore,
                                    Price = item.Price,
                                    Name = memberCardInfo.Name
                                });
                            }
                        }
                    }
                }
                if (tuan.PaidMemberCardDiscount != null && tuan.PaidMemberCardDiscount.Count > 0)
                {
                    tDto.MemberCardDiscountParams.PaidMemberCardDiscount = new List<TuanDto.MallCardDiscountEntity>();
                    var paidMembersCardLevelList = await GetPaidMembersCardLevelListByMallId(mallID);
                    if (paidMembersCardLevelList != null && paidMembersCardLevelList.Count > 0)
                    {
                        foreach (var item in tuan.PaidMemberCardDiscount)
                        {
                            var paidMembersCardLevelInfo = paidMembersCardLevelList.Where(p => p.Id == item.Id).FirstOrDefault();
                            if (paidMembersCardLevelInfo != null && paidMembersCardLevelInfo.Id > 0)
                            {
                                tDto.MemberCardDiscountParams.PaidMemberCardDiscount.Add(new TuanDto.MallCardDiscountEntity
                                {
                                    Id = item.Id,
                                    PayAmount = item.PayAmount,
                                    PayScore = item.PayScore,
                                    Price = item.Price,
                                    Name = paidMembersCardLevelInfo.Name
                                });
                            }
                        }
                    }
                }
            }
            Tuple<TuanDetailDto, List<TuanGoodsDto>> tup = new Tuple<TuanDetailDto, List<TuanGoodsDto>>(tDto, clDto);
            res.Data = tup;
            return res;
        }

        public async Task<CheckUserMemberResponse> CheckUserMember(CheckUserMemberRequest request, List<KeyValuePair<string, DateTime>> eventTimes = null)
        {
            if (request.TuanID <= 0)
                return ResponseBuilder.CreateCustomResponse<CheckUserMemberResponse>(APIResponseCode.TuanIdEmpty);
            if (request.MallID <= 0)
                return ResponseBuilder.CreateCustomResponse<CheckUserMemberResponse>(APIResponseCode.MallIdEmpty);
            if (request.UserID <= 0)
                return ResponseBuilder.CreateCustomResponse<CheckUserMemberResponse>(APIResponseCode.UserIdEmpty);

            var tuanOfferCacheKey = string.Format(CacheConst.TuanOfferCacheKey, request.TuanID);
            var tuan = await TradeCache.Instance().GetCache(tuanOfferCacheKey, async () =>
             {
                 return await _tuanRepository.GetTuanAsync(request.TuanID);
             }, 5);
            if (tuan == null)
                return ResponseBuilder.CreateCustomResponse<CheckUserMemberResponse>(APIResponseCode.TuanNotFound);

            //判断是否付费会员
            var isPaidMembersOnly = false;
            var paidMembersName = "";
            if (tuan.PaidMembersOnly)
            {
                if (tuan.PaidMemberCardLevels != null && tuan.PaidMemberCardLevels.Count > 0)
                {
                    isPaidMembersOnly = await MemberService.CheckFitPaidMembersOnlyByUID(request.MallID, request.UserID, tuan.PaidMemberCardLevels.Select(p => p.Id).ToList());
                }
                else
                {
                    isPaidMembersOnly = await MemberService.GetPaidMembersOnlyByUIDAsync(request.MallID, request.UserID);
                }
                paidMembersName = await MemberService.GetPaidMembersNameByUIDAsync(request.MallID);
            }

            var checkUserMember = new CheckUserMemberModel();
            checkUserMember.PaidMembersName = paidMembersName;
            checkUserMember.IsPaidMembersOnly = isPaidMembersOnly;


            if (tuan.NeedMallCard)
            {
                if ((tuan.MallCardTypes == null || tuan.MallCardTypes.Count == 0) && (!tuan.PaidMembersOnly && (tuan.PaidMemberCardLevels == null || tuan.PaidMemberCardLevels.Count == 0)))
                {
                    checkUserMember.IsMatchMallCard = true;
                    checkUserMember.IsMember = true;
                }
                else
                {
                    var isMatcheMallCard = false;
                    if (tuan.MallCardTypes != null && tuan.MallCardTypes.Count > 0)
                    {

                        var mallCardResponse = await clientUserService.GetMallCard(request.MallID, request.UserID, false);
                        if (mallCardResponse.Code != 1 && mallCardResponse.Code != 403)
                        {
                            CheckUserMemberResponse mallCardResult = new CheckUserMemberResponse();
                            mallCardResult.Code = 1411;
                            mallCardResult.Message = mallCardResponse.Message;
                            return mallCardResult;
                            //return ResponseBuilder.CreateCustomResponse<CheckUserMemberResponse>(APIResponseCode.Error);
                        }
                        if (mallCardResponse.Data != null)
                        {
                            //403未开卡
                            checkUserMember.IsMember = mallCardResponse.Code == 1;
                            var card = mallCardResponse.Data;
                            if (card.CardTypeID != null && tuan.MallCardTypes.Exists(t => t != null && t.Id == card.CardTypeID.Value))
                            {
                                isMatcheMallCard = true;
                            }
                        }
                    }
                    else
                    {
                        checkUserMember.IsMember = true;
                    }
                    //验证付费会员等级
                    if (tuan.PaidMembersOnly == false && isMatcheMallCard == false && tuan.PaidMemberCardLevels != null && tuan.PaidMemberCardLevels.Count > 0)
                    {
                        isMatcheMallCard = await MemberService.CheckFitPaidMembersOnlyByUID(request.MallID, request.UserID, tuan.PaidMemberCardLevels.Select(p => p.Id).ToList());
                    }
                    checkUserMember.IsMatchMallCard = isMatcheMallCard;
                }
            }
            else
            {
                checkUserMember.IsMatchMallCard = true;
                checkUserMember.IsMember = true;
            }
            return ResponseBuilder.CreateCustomResponse<CheckUserMemberResponse, CheckUserMemberModel>(APIResponseCode.Success, checkUserMember);
        }
        /// <summary>
        /// 查询团购快照
        /// </summary>
        /// <param name="tuanId"></param>
        /// <param name="tuanVersion"></param>
        /// <returns></returns>
        public async Task<TuanDetailSnapshotResponse> GetTuanDetailSnapshot(TuanDetailSnapshotRequest request)
        {
            if (request == null || request.MallId <= 0)
                return ResponseBuilder.CreateCustomResponse<TuanDetailSnapshotResponse>(APIResponseCode.MallIdEmpty);
            if (request.TuanId <= 0)
                return ResponseBuilder.CreateCustomResponse<TuanDetailSnapshotResponse>(APIResponseCode.TuanIdEmpty);
            if (request.Version < 0)
                return ResponseBuilder.CreateCustomResponse<TuanDetailSnapshotResponse>(APIResponseCode.TuanVersionError);

            string bizId = string.Format("tuansnapshot_{0}_{1}_{2}", request.MallId, request.TuanId, request.Version);
            //var oldResult = await _idempotentChecker.CheckAsync(bizId);
            //if (oldResult.Item1 && oldResult.Item2 != null && oldResult.Item2.Length > 0)
            //{
            //    try
            //    {
            //        return Newtonsoft.Json.JsonConvert.DeserializeObject<TuanDetailSnapshotResponse>(Encoding.UTF8.GetString(oldResult.Item2));
            //    }
            //    catch { }
            //}
            //TODO变更缓存方式
            var resultString = distributedCache.Get(bizId);

            if (!string.IsNullOrEmpty(resultString))
            {
                return Newtonsoft.Json.JsonConvert.DeserializeObject<TuanDetailSnapshotResponse>(resultString);
            }

            var tuan = await _tuanRepository.GetTuanAsync(request.TuanId);
            if (tuan == null)
                return ResponseBuilder.CreateCustomResponse<TuanDetailSnapshotResponse>(APIResponseCode.TuanNotFound);
            var tuanDetail = await _tuanDetailRepository.GetTuanDetail(request.TuanId);
            if (tuanDetail == null)
                return ResponseBuilder.CreateCustomResponse<TuanDetailSnapshotResponse>(APIResponseCode.TuanNotFound);
            var tuanLogs = await _tuanLogRepository.GetByIdAndVersionAsync(request.TuanId, request.Version);
            var goods = await GetGoodInfoList(request.MallId, request.TuanId);
            if (goods == null || goods.Count == 0)
                return ResponseBuilder.CreateCustomResponse<TuanDetailSnapshotResponse>(APIResponseCode.TuanCouponNotFound);

            TuanDetailDto tDto = tuan.ConvertDto();
            tDto.Detail = tuanDetail.Detail;
            tDto.Readme = tuanDetail.Readme;
            List<TuanDto.Remark> remarks = ModelConverter.ConvertObject<List<Remark>, List<TuanDto.Remark>>(tuan.Remarks);
            tDto.Remarks = remarks.OrderByDescending(x => x.Order).ToList();

            tDto = await GetActivityDetail(tDto, request.MallId);

            bool isFinalResult = false;
            if (tuanLogs != null && tuanLogs.Count > 0)
            {
                List<Remark> updateRemarks = null;
                foreach (TuanOfferLog tuanLog in tuanLogs)
                {
                    isFinalResult |= tuanLog.Version == request.Version;
                    if (!string.IsNullOrEmpty(tuanLog.CurrentBigImage))
                        tDto.BigImage = tuanLog.CurrentBigImage;
                    if (!string.IsNullOrEmpty(tuanLog.CurrentSmallImage))
                        tDto.SmallImage = tuanLog.CurrentSmallImage;
                    if (tuanLog.CurrentRemarks != null && tuanLog.CurrentRemarks.Count > 0)
                        updateRemarks = tuanLog.CurrentRemarks;
                    if (!string.IsNullOrEmpty(tuanLog.CurrentReadme))
                        tDto.Readme = tuanLog.CurrentReadme;
                    if (!string.IsNullOrEmpty(tuanLog.CurrentDetail))
                        tDto.Detail = tuanLog.CurrentDetail;
                    if (tuanLog.CurrentMarketPrice > 0)
                        tDto.MarketPrice = tuanLog.CurrentMarketPrice;
                    if (!string.IsNullOrEmpty(tuanLog.CurrentName))
                        tDto.Name = tuanLog.CurrentName;
                }
                if (updateRemarks != null)
                    tDto.Remarks = ModelConverter.ConvertObject<List<Remark>, List<TuanDto.Remark>>(tuan.Remarks).OrderByDescending(o => o.Order).ToList();
            }
            List<TuanGoodsDto> clDto = new List<TuanGoodsDto>();

            var cvrs = await CouponService.GetBatchCVRByMallIDAndID(request.MallId, goods.Select(l => l.CVRID));
            foreach (var cvr in cvrs)
            {
                TuanGoodsDto tgDto = new TuanGoodsDto();
                tgDto.Id = cvr.CVRID;
                tgDto.Name = cvr.Name;

                tgDto.expDate = cvr.ExpDate;
                tgDto.Type = (int)cvr.Type;
                clDto.Add(tgDto);
            }
            var result = ResponseBuilder.CreateCustomResponse<TuanDetailSnapshotResponse, TuanDetailSnapshotModel>(APIResponseCode.Success, new TuanDetailSnapshotModel
            {
                Tuan = tDto,
                TuanGoods = clDto,
            });
            try
            {
                if (isFinalResult)

                    distributedCache.Set(bizId, Newtonsoft.Json.JsonConvert.SerializeObject(result), TimeSpan.FromDays(30));
            }
            catch { }
            return result;
        }

        public async Task<ResponseModel<TuanOffer, int>> GetTuanDetailConfirm(long mallID, long id)
        {
            ResponseModel<TuanOffer, int> res = new ResponseModel<TuanOffer, int>();
            res.Code = APIResponseCode.Success.GetValue();
            res.Message = APIResponseCode.Success.GetDesc();
            string tuanOfferCacheKey = string.Format(CacheConst.TuanOfferCacheKey, id);

            var tuan = await TradeCache.Instance().GetCache(tuanOfferCacheKey, async () =>
             {
                 return await _tuanRepository.GetTuanAsync(id);
             }, 5);
            if (tuan == null)
            {
                res.Code = APIResponseCode.TuanNotFound.GetValue();
                res.Message = APIResponseCode.TuanNotFound.GetDesc();
                return res;
            }
            tuan = await GetActivityDetail(tuan);

            if (tuan.Status != Mall.Enum.Status.Normal)
            {
                res.Code = APIResponseCode.TuanFrozen.GetValue();
                res.Message = APIResponseCode.TuanFrozen.GetDesc();
                return res;
            }
            if (tuan.MallId != mallID)
            {
                res.Code = APIResponseCode.MallIdEmpty.GetValue();
                res.Message = APIResponseCode.MallIdEmpty.GetDesc();
                return res;
            }
            if (tuan.BeginTime > DateTime.Now)
            {
                res.Code = APIResponseCode.TuanNotStarted.GetValue();
                res.Message = APIResponseCode.TuanNotStarted.GetDesc();
                return res;
            }
            if (tuan.EndTime < DateTime.Now)
            {
                res.Code = APIResponseCode.TuanStopped.GetValue();
                res.Message = APIResponseCode.TuanStopped.GetDesc();
                return res;
            }

            res.Data = tuan;
            return res;
        }

        public async Task<ResponseModel<TuanDetailDto, int>> GetTuanShare(long mallID, long id)
        {
            ResponseModel<TuanDetailDto, int> res = new ResponseModel<TuanDetailDto, int>();
            res.Code = APIResponseCode.Success.GetValue();
            res.Message = APIResponseCode.Success.GetDesc();

            //团购分享详情增加缓存一分钟
            string tuanDetailCacheKey = string.Format(CacheConst.TuanDetailCacheKey, id);
            var tuanDetail = await TradeCache.Instance().GetCache(tuanDetailCacheKey, async () =>
             {
                 return await _tuanDetailRepository.GetTuanDetail(id);
             }, 60);

            if (tuanDetail == null)
            {
                res.Code = APIResponseCode.TuanNotFound.GetValue();
                res.Message = APIResponseCode.TuanNotFound.GetDesc();
                return res;
            }

            TuanDetailDto tDto = new TuanDetailDto();
            tDto.Id = tuanDetail.ID;
            tDto.SharePicture = tuanDetail.SharePicture;
            tDto.ShareTitle = tuanDetail.ShareTitle;
            tDto.ShareContent = tuanDetail.ShareContent;
            tDto.HShareContent = tuanDetail.HShareContent;
            tDto.HSharePicture = tuanDetail.HSharePicture;
            tDto.HShareTitle = tuanDetail.HShareTitle;

            res.Data = tDto;
            return res;
        }

        public async Task<ResponseModel<TuanGoodDetailDto, int>> GetCouponDetail(long mallID, long crvID)
        {
            ResponseModel<TuanGoodDetailDto, int> res = new ResponseModel<TuanGoodDetailDto, int>();
            res.Code = APIResponseCode.Success.GetValue();
            res.Message = APIResponseCode.Success.GetDesc();
            //CouponCVRSearchParam param = new CardVoucher.ContractModel.CouponCVRSearchParam() { MallID = mallID, CVRID = crvID };
            //2.0升级
            var coupon = await CouponService.GetCVRByMallIDAndID(mallID, crvID);
            //Response<CouponCVRModel> couponData = await CouponService.GetCVRByMallIDAndID(mallID, crvID);
            ////await Mc.CardVoucher.Service.Client.APIClient.GetInstance.GetCVRByMallIDAndID(param);
            //var coupon = couponData.Data;
            if (coupon == null)
            {
                res.Code = APIResponseCode.TuanCouponNotFound.GetValue();
                res.Message = APIResponseCode.TuanCouponNotFound.GetDesc();
                return res;
            }
            TuanGoodDetailDto tgDto = new TuanGoodDetailDto();
            //tgDto.Name = coupon.Name;
            //tgDto.ExpDate = coupon.expDate;
            //tgDto.CouponType = (int)coupon.Type;
            //2.0升级
            tgDto = ModelConverter.ConvertObject<CVRByMallIDAndIDs, TuanGoodDetailDto>(coupon);

            tgDto.expDate = coupon.ExpDate;

            //tgDto = ModelConverter.ConvertObject<CouponCVRModel, TuanGoodDetailDto>(coupon);
            res.Data = tgDto;

            return res;
        }

        /// <summary>
        /// 团购商品数据
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="tuanID"></param>
        /// <returns></returns>
        private async Task<List<GoodsInfo>> GetGoodInfoList(long mallID, long tuanID)
        {
            string goodsCacheKey = string.Format(CacheConst.GoodsInfoCacheKey, tuanID);
            var goodsInfo = await TradeCache.Instance().GetCache(goodsCacheKey, async () =>
              {
                  return await _goodsInfoRepository.GetGoodsInfosAsync(tuanID);
              }, 5);
            return goodsInfo;
        }

        /// <summary>
        /// 获取全局配置
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<GlobalConfig> GetGlobalConfig(long mallID)
        {
            string globalCacheKey = string.Format(CacheConst.GlobalConfigCacheKey, mallID);
            var config = await TradeCache.Instance().GetCache(globalCacheKey, async () =>
            {
                return await _globalConfigRepository.GetGlobalConfig(mallID);
            }, 60);
            return config;
        }

        /// <summary>
        /// 获取退款详情
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<RefundReadmeResponse> GetRefundReadme(long mallID)
        {
            var res = new RefundReadmeResponse();
            res.Code = APIResponseCode.Success.GetValue();
            res.Message = APIResponseCode.Success.GetDesc();
            var config = await GetGlobalConfig(mallID);

            if (config != null)
            {
                if (!string.IsNullOrEmpty(config.RefundReadme))
                {
                    res.Data = config.RefundReadme;
                    return res;
                }
            }

            res.Code = APIResponseCode.TuanNotFound.GetValue();
            res.Message = APIResponseCode.TuanNotFound.GetDesc();
            return res;

        }

        /// <summary>
        /// 获取团购列表
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<TuanListResult> GetTuanList(GetTuanList param)
        {
            var res = new TuanListResult();
            res.Code = APIResponseCode.Success.GetValue();
            res.Message = APIResponseCode.Success.GetDesc();
            res.Data = new TuanListResultModel()
            {
                Count = 0,
                Tuans = new List<TuanResultModel>()
            };
            List<long> mallIdList = new List<long>() { param.MallID };
            var dict = await _tuanRepository.GetTuan(mallIdList, param.CategoryID, param.TuanName, param.paging, param.pageIndex, param.pageSize, param.TuanType, param.ShowLimit, param.TuanSort, param.ShowHide);

            if (dict != null && dict.Item2 != null && dict.Item2.Count() > 0)
            {

                res.Data = new TuanListResultModel();
                res.Data.Count = dict.Item1;
                var tuanIds = dict.Item2.Select(t => t.ID).ToList();
                var details = await _tuanDetailRepository.GetTuanDetailByIds(tuanIds);
                res.Data.Tuans = ConvertToTuanResultModelList(dict.Item2, details);
            }
            return res;
        }

        /// <summary>
        /// 通过商场列表查询团购列表
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<TuanListResult> GetTuanListByMallIds(GetTuanListByMallIdsRequest param)
        {
            var res = new TuanListResult();
            res.Code = APIResponseCode.Success.GetValue();
            res.Message = APIResponseCode.Success.GetDesc();
            res.Data = new TuanListResultModel()
            {
                Count = 0,
                Tuans = new List<TuanResultModel>()
            };
            var dict = await _tuanRepository.GetTuan(param.MallIDList, null, param.TuanName, param.paging, param.pageIndex, param.pageSize, param.TuanType, param.ShowLimit, param.TuanSort,
                param.ShowHide);

            if (dict != null && dict.Item2 != null && dict.Item2.Count() > 0)
            {
                res.Data = new TuanListResultModel();
                res.Data.Count = dict.Item1;
                var tuanIds = dict.Item2.Select(t => t.ID).ToList();
                var details = await _tuanDetailRepository.GetTuanDetailByIds(tuanIds);
                res.Data.Tuans = ConvertToTuanResultModelList(dict.Item2, details);
            }
            return res;
        }

        /// <summary>
        /// 获取商户团购列表
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<TuanListResult> GetShopTuanList(GetShopTuanListRequest param)
        {
            TuanListResult result = new TuanListResult()
            {
                Code = (int)APIResponseCode.Success,
                Data = new TuanListResultModel(),
                Message = APIResponseCode.Success.GetDesc()
            };

            //判断参数是否正确
            if (param.MallID < 1 || param.ShopID < 1)
            {
                result.Code = (int)APIResponseCode.ParamsError;
                result.Message = APIResponseCode.ParamsError.GetDesc();
                return result;
            }

            //先获取当前商户有哪些团购
            var grouponIDs = (await mallService.getTuanData(param.MallID, param.ShopID)).Distinct().ToList();
            var tuanlist = await _tuanRepository.GetTuanListByTuanIDs(param.MallID, grouponIDs);
            var details = await _tuanDetailRepository.GetTuanDetailByIds(grouponIDs);
            result.Data.Tuans = new List<TuanResultModel>();
            result.Data.Count = tuanlist.Count();
            tuanlist.ForEach(x =>
            {
                var detail = details.FirstOrDefault(c => c.ID == x.ID);
                TuanResultModel tDto = new TuanResultModel();
                tDto.ID = x.ID;
                tDto.Name = x.Name;
                tDto.BeginTime = x.BeginTime;
                tDto.CategoryId = x.CategoryId;
                tDto.CreateID = x.CreateID;
                tDto.CreateTime = x.CreateTime;
                tDto.Creator = x.Creator;
                tDto.EndTime = x.EndTime;
                tDto.MallId = x.MallId;
                tDto.Price = x.Price;
                tDto.ShelfStatus = x.ShelfStatus;
                tDto.ShowBeginTime = x.ShowBeginTime;
                tDto.ShowEndTime = x.ShowEndTime;
                tDto.Status = x.Status;
                tDto.Stock = x.Stock;
                tDto.Type = x.Type;
                tDto.UpdateID = x.UpdateID;
                tDto.UpdateTime = x.UpdateTime;
                tDto.Updator = x.Updator;
                tDto.Weight = x.Weight;
                tDto.SmallImage = x.SmallImage;
                tDto.BigImage = x.BigImage;
                tDto.Saled = x.PreSaled + x.Saled;
                tDto.Refundable = x.CanRefund;
                tDto.Showable = !x.IsNotShow;
                tDto.BuyLimit = x.BuyLimit;
                tDto.BuyMinLimit = x.BuyMinLimit;
                tDto.NeedMallCard = x.NeedMallCard;
                tDto.MallCardIDs = x.MallCardTypes?.Select(c => c.Id).ToArray();
                tDto.TuanDetail = detail?.Detail;
                tDto.TuanReadme = detail?.Readme;
                tDto.MarketPrice = x.MarketPrice;

                //补充字段
                //拼团相关价格
                tDto.GroupPrice = x.GroupPrice;
                tDto.GroupMasterPrice = x.GroupMasterPrice;
                //旧版积分抵扣
                tDto.MaxDeductScore = x.MaxDeductScore;
                tDto.MinDeductScore = x.MinDeductScore;
                //是否允许抵扣积分
                tDto.IsAllowScoreDeduct = x.IsAllowScoreDeduct;
                tDto.IsAllowDynamicDeduct = x.IsAllowDynamicDeduct == true;
                tDto.IsCompatFullScore = x.IsAllowDynamicDeduct.HasValue;
                //动态抵扣积分相关
                tDto.GroupMasterPayAmount = x.GroupMasterPayAmount;
                tDto.GroupMasterPayScore = x.GroupMasterPayScore;
                tDto.GroupPayAmount = x.GroupPayAmount;
                tDto.GroupPayScore = x.GroupPayScore;
                tDto.TuanPayAmount = x.TuanPayAmount;
                tDto.TuanPayScore = x.TuanPayScore;
                result.Data.Tuans.Add(tDto);
            });
            return result;
        }


        public Task<TuanDetail> GetTuanDetailById(long tuanId)
        {
            return _tuanDetailRepository.GetTuanDetail(tuanId);
        }


        //public async Task<List<CouponCVRModel>> GetGoodInfoList(long mallID, long tuanID)
        //{
        //    List<CouponCVRModel> coupons = new List<CouponCVRModel>();
        //    var goodsInfo = await _goodsInfoRepository.GetGoodsInfosAsync(tuanID);
        //    if (goodsInfo != null)
        //    {
        //        foreach (var gi in goodsInfo)
        //        {
        //            CouponCVRSearchParam param = new CardVoucher.ContractModel.CouponCVRSearchParam() { MallID = mallID, CVRID = gi.CVRID };
        //            var coupon = await Mc.CardVoucher.Service.Client.APIClient.GetInstance.GetCouponByMallIDAndID(param);
        //            coupons.Add(coupon.Data);
        //        }
        //    }
        //    return coupons;
        //}
        /// <summary>
        /// 根据TuanIds获取团购列表
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<TuanListResult> GetTuanListByIds(GetTuanListByIdsRequest param)
        {
            TuanListResult result = new TuanListResult()
            {
                Code = (int)APIResponseCode.Success,
                Data = new TuanListResultModel(),
                Message = APIResponseCode.Success.GetDesc()
            };
            //判断参数是否正确
            if (param == null || param.TuanIDList.Count == 0 || param.TuanIDList == null)
            {
                result.Code = (int)APIResponseCode.ParamsError;
                result.Message = APIResponseCode.ParamsError.GetDesc();
                return result;
            }
            //最多传入100个
            if (param.TuanIDList.Count > QueryMaximumLimit)
            {
                result.Code = APIResponseCode.QueryNOReachedMaximum.GetValue();
                result.Message = APIResponseCode.QueryNOReachedMaximum.GetDesc();
                return result;
            }
            var tuanlist = await _tuanRepository.DoGetTuanListByTuanIDs(param.TuanIDList
                , param.ShowLimit
                , param.Status
                , param.ShelfStatusType
                , param.IsNotShow
                );
            var details = await _tuanDetailRepository.GetTuanDetailByIds(param.TuanIDList);
            result.Data.Tuans = new List<TuanResultModel>();
            result.Data.Count = tuanlist.Count();
            tuanlist.ForEach(x =>
            {
                var detail = details.FirstOrDefault(c => c.ID == x.ID);
                TuanResultModel tDto = new TuanResultModel();
                tDto.ID = x.ID;
                tDto.Name = x.Name;
                tDto.BeginTime = x.BeginTime;
                tDto.CategoryId = x.CategoryId;
                tDto.CreateID = x.CreateID;
                tDto.CreateTime = x.CreateTime;
                tDto.Creator = x.Creator;
                tDto.EndTime = x.EndTime;
                tDto.MallId = x.MallId;
                tDto.Price = x.Price;
                tDto.ShelfStatus = x.ShelfStatus;
                tDto.ShowBeginTime = x.ShowBeginTime;
                tDto.ShowEndTime = x.ShowEndTime;
                tDto.Status = x.Status;
                tDto.Stock = x.Stock;
                tDto.Type = x.Type;
                tDto.UpdateID = x.UpdateID;
                tDto.UpdateTime = x.UpdateTime;
                tDto.Updator = x.Updator;
                tDto.Weight = x.Weight;
                tDto.SmallImage = x.SmallImage;
                tDto.BigImage = x.BigImage;
                tDto.Saled = x.PreSaled + x.Saled;
                tDto.Refundable = x.CanRefund;
                tDto.Showable = !x.IsNotShow;
                tDto.BuyLimit = x.BuyLimit;
                tDto.BuyMinLimit = x.BuyMinLimit;
                tDto.NeedMallCard = x.NeedMallCard;
                tDto.MallCardIDs = x.MallCardTypes?.Select(c => c.Id).ToArray();
                tDto.TuanDetail = detail?.Detail;
                tDto.TuanReadme = detail?.Readme;
                tDto.MarketPrice = x.MarketPrice;

                //补充字段
                //拼团相关价格
                tDto.GroupPrice = x.GroupPrice;
                tDto.GroupMasterPrice = x.GroupMasterPrice;
                //旧版积分抵扣
                tDto.MaxDeductScore = x.MaxDeductScore;
                tDto.MinDeductScore = x.MinDeductScore;
                //是否允许抵扣积分
                tDto.IsAllowScoreDeduct = x.IsAllowScoreDeduct;
                tDto.IsAllowDynamicDeduct = x.IsAllowDynamicDeduct == true;
                tDto.IsCompatFullScore = x.IsAllowDynamicDeduct.HasValue;
                //动态抵扣积分相关
                tDto.GroupMasterPayAmount = x.GroupMasterPayAmount;
                tDto.GroupMasterPayScore = x.GroupMasterPayScore;
                tDto.GroupPayAmount = x.GroupPayAmount;
                tDto.GroupPayScore = x.GroupPayScore;
                tDto.TuanPayAmount = x.TuanPayAmount;
                tDto.TuanPayScore = x.TuanPayScore;
                result.Data.Tuans.Add(tDto);
            });
            return result;
        }

        /// <summary>
        /// 获取团购首页分享信息
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<ResponseModel<TuanShareDto, int>> GetTuanHomeShare(long mallID)
        {
            ResponseModel<TuanShareDto, int> res = new ResponseModel<TuanShareDto, int>();
            res.Code = APIResponseCode.Success.GetValue();
            res.Message = APIResponseCode.Success.GetDesc();
            TuanShareDto tDto = new TuanShareDto();
            string globalCacheKey = string.Format(CacheConst.GlobalConfigCacheKey, mallID);
            var globalConfig = await TradeCache.Instance().GetCache(globalCacheKey, async () =>
             {
                 return await _globalConfigRepository.GetGlobalConfig(mallID);
             }, 60);
            if (globalConfig != null)
            {
                tDto.SharePicture = globalConfig.SharePicture;
                tDto.ShareTitle = globalConfig.ShareTitle;
                tDto.ShareContent = globalConfig.ShareContent;
            }
            res.Data = tDto;
            return res;
        }

        #region 拼团

        /// <summary>
        /// 获取拼团正在拼单列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="tuanID"></param>
        /// <param name="userId"></param>
        /// <param name="count"></param>
        /// <returns></returns>
        public async Task<ResponseModel<List<GroupFoundDto>, int>> GetGroupOrderList(long mallID, long tuanID, long userId, int count)
        {
            ResponseModel<List<GroupFoundDto>, int> response = new ResponseModel<List<GroupFoundDto>, int>();
            response.Code = APIResponseCode.Success.GetValue();
            var groupListDto = new List<GroupFoundDto>();
            //需要展示的拼单用户个数
            int showMemberNum = 4;
            List<GroupFound> groupFoundList = new List<GroupFound>();
            List<GroupFound> offeredGroupList = new List<GroupFound>();
            List<long> offeredGroupIdList = new List<long>();
            List<GroupItem> joinGroupItemList = new List<GroupItem>();
            //获取团购信息
            var tuan = await _tuanRepository.GetTuanAsync(tuanID);
            if (tuan == null)
            {
                response.Data = groupListDto;
                return response;
            }
            //已经参与的正在拼单信息
            if (userId > 0)
            {
                //获取用户已参团的拼单记录(参团中和参团成功)
                joinGroupItemList = await _groupItemRepository.GetGroupItemList(mallID, tuanID, userId);
                if (joinGroupItemList.Count > 0)
                {
                    //已经参与的拼单Id列表
                    offeredGroupIdList = joinGroupItemList.Select(p => p.GroupId).Distinct().ToList();
                    //获取正在拼单列表(拼单中, 拼团人数未满)
                    offeredGroupList = await _groupFoundRepository.GetOfferedGroupList(mallID, tuanID, offeredGroupIdList, count, tuan.GroupPeopleNumber);
                    //按照已拼单人数倒序排列，拼团截止时间正序排列
                    groupFoundList = offeredGroupList.OrderByDescending(it => it.OfferedNumber).ThenBy(p => p.ExpireTime).ToList();
                }
            }
            //还需要展示多少条拼单信息
            var stillNeedCount = 10 - groupFoundList.Count;
            if (stillNeedCount > 0)
            {
                var selectGroupList = await _groupFoundRepository.GetGroupList(mallID, tuanID, stillNeedCount, offeredGroupIdList, tuan.GroupPeopleNumber);
                //按照已拼单人数倒序排列，拼团截止时间正序排列
                selectGroupList = selectGroupList.OrderByDescending(it => it.OfferedNumber).ThenBy(p => p.ExpireTime).ToList();
                groupFoundList.AddRange(selectGroupList);
            }
            //获取全部的GroupId,查询拼单记录
            List<long> allGroupIdList = new List<long>();
            List<GroupItem> allGroupItemList = new List<GroupItem>();
            allGroupIdList = groupFoundList.Select(p => p.ID).ToList();
            //查询全部拼单的拼团记录信息
            if (allGroupIdList.Count > 0)
            {
                allGroupItemList = await _groupItemRepository.GetItemListByGroupIds(mallID, tuanID, allGroupIdList);
            }
            foreach (var item in groupFoundList)
            {
                GroupFoundDto gDto = new GroupFoundDto();
                gDto.ID = item.ID;
                gDto.LeaderAvatar = item.Avatar;
                gDto.LeaderNickName = item.NickName;
                gDto.GroupPeopleNumber = item.GroupPeopleNumber;
                gDto.OfferedNumber = item.OfferedNumber;
                gDto.ExpireTime = Common.ConvertDateTimeInt(item.ExpireTime);
                gDto.MallId = item.MallId;
                gDto.TuanId = item.TuanId;
                gDto.TuanName = item.TuanName;
                gDto.IsOffered = offeredGroupIdList.Contains(item.ID) ? true : false;
                gDto.IsMaster = userId > 0 && item.UserId == userId ? true : false;
                //获取拼单的拼团记录信息
                var groupItems = allGroupItemList.Where(p => p.GroupId == item.ID).OrderByDescending(it => it.OffertdSuccessTime).Take(showMemberNum).ToList();
                var MemberInfos = ModelConverter.ConvertObject<List<GroupItem>, List<GroupMemberInfo>>(groupItems);
                gDto.GroupMemberInfos = MemberInfos;
                groupListDto.Add(gDto);
            }
            response.Data = groupListDto;
            return response;
        }


        /// <summary>
        /// 获取拼团详情
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="tuanID"></param>
        /// <param name="groupId"></param>
        /// <returns></returns>
        public async Task<ResponseModel<GroupFoundDto, int>> GetGroupOrderDetail(long mallID, long tuanID, long groupId, long userId)
        {
            ResponseModel<GroupFoundDto, int> res = new ResponseModel<GroupFoundDto, int>();
            res.Code = APIResponseCode.Success.GetValue();
            GroupFoundDto gDto = new GroupFoundDto();
            //需要展示的拼单用户个数
            int showMemberNum = 4;
            var groupInfo = await _groupFoundRepository.GetGroupDetail(mallID, tuanID, groupId);
            if (groupInfo != null)
            {
                gDto.ID = groupInfo.ID;
                gDto.LeaderAvatar = groupInfo.Avatar;
                gDto.LeaderNickName = groupInfo.NickName;
                gDto.GroupPeopleNumber = groupInfo.GroupPeopleNumber;
                gDto.OfferedNumber = groupInfo.OfferedNumber;
                gDto.ExpireTime = Common.ConvertDateTimeInt(groupInfo.ExpireTime);
                gDto.MallId = groupInfo.MallId;
                gDto.TuanId = groupInfo.TuanId;
                gDto.TuanName = groupInfo.TuanName;
                gDto.GroupMemberInfos = new List<GroupMemberInfo>();
                gDto.FormSuccessTime = groupInfo.GroupStatus == GroupStatus.SpellSuccess ? Common.ConvertDateTimeInt(groupInfo.FormSuccessTime) : 0;
                gDto.GroupStatus = groupInfo.GroupStatus;
                //获取拼单的拼团记录详情
                var groupItemList = await _groupItemRepository.GetItemListByGroupId(mallID, tuanID, groupId);
                if (userId > 0)
                {
                    gDto.IsMaster = userId == groupInfo.UserId ? true : false;
                    var offeredItem = groupItemList.Where(it => it.UserId == userId).FirstOrDefault();
                    if (offeredItem != null)
                    {
                        gDto.IsOffered = true;
                        gDto.OfferedOrderID = offeredItem.OrderId;
                    }
                }
                var offeredSuccessItemList = groupItemList.Where(x => x.IdentityType == GroupIdentityType.Member && x.OfferedStatus == OfferedGroupStatus.OfferedSuccess)
                                      .OrderByDescending(it => it.OffertdSuccessTime);
                var selectedItemList = offeredSuccessItemList.Take(showMemberNum).ToList();
                if (selectedItemList.Count > 0)
                {
                    var MemberInfos = ModelConverter.ConvertObject<List<GroupItem>, List<GroupMemberInfo>>(selectedItemList);
                    gDto.GroupMemberInfos = MemberInfos;
                }
            }
            res.Data = gDto;
            return res;

        }

        /// <summary>
        /// 获取拼团信息
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="tuanID"></param>
        /// <param name="groupId"></param>
        /// <returns></returns>
        public async Task<GroupFound> GetGroupFoundInfo(long mallID, long tuanID, long groupId)
        {
            return await _groupFoundRepository.GetGroupDetail(mallID, tuanID, groupId);
        }


        /// <summary>
        /// 获取正在拼单人数
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="tuanId"></param>
        /// <returns></returns>
        public async Task<int> GetSpellingPerpleNumber(long mallId, long tuanId)
        {
            int totalNumber = 0;
            var spellingOrderList = await _groupFoundRepository.GetSpellingOrderList(mallId, tuanId);
            if (spellingOrderList.Count > 0)
            {
                totalNumber = spellingOrderList.Select(it => it.OfferedNumber).ToList().Sum();
            }
            return totalNumber;
        }

        /// <summary>
        /// 获取用户参团信息
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="tuanID"></param>
        /// <param name="groupId"></param>
        /// <returns></returns>
        public async Task<GroupItem> GetUserGroupItemByGroupId(long mallID, long tuanID, long groupId, long userId)
        {
            return await _groupItemRepository.GetUserGroupItemByGroupId(mallID, tuanID, groupId, userId);
        }
        /// <summary>
        /// 同步获取团购信息
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="tuanId"></param>
        /// <returns></returns>
        public TuanOffer GetTuanSync(long mallId, long tuanId)
        {
            return _tuanRepository.GetTuanSync(mallId, tuanId);
        }

        #endregion


        #region 营销活动
        /// <summary>
        /// 营销活动规则是否存在
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="tuanId"></param>
        /// <returns></returns>
        public async Task<bool> IsExistActivityRule(long mallId, long tuanId)
        {
            var flag = false;
            var rule = await _activityRuleRep.GetActivityRuleByMallId(mallId, tuanId);
            if (rule != null)
            {
                flag = true;
            }
            return flag;
        }
        /// <summary>
        /// 获取团购属营销规则
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="tuanId"></param>
        /// <returns></returns>
        public async Task<TuanActivityRule> GetActivityRuleByMallId(long mallId, long tuanId, bool canUseCache = false)
        {
            string activityRuleCacheKey = string.Format(CacheConst.ActivityRuleCacheKey, mallId, tuanId);
            return await TradeCache.Instance().GetCache(activityRuleCacheKey, async () =>
            {
                return await _activityRuleRep.GetActivityRuleByMallId(mallId, tuanId);
            }, 60, canUseCache);
        }
        /// <summary>
        /// 获取用户营销活动购买记录
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="userId"></param>
        /// <param name="activityId"></param>
        /// <returns></returns>
        public async Task<TuanMarketRecord> GetTuanMarkeRecordByActivityId(long mallId, long userId, long activityId)
        {
            return await _marketRecordRep.GetTuanMarkeRecordByActivityId(mallId, userId, activityId);
        }
        /// <summary>
        /// 获取营销活动
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="Id"></param>
        /// <returns></returns>
        public async Task<TuanActivity> GetActivityById(long mallId, long Id, bool canUseCache)
        {
            string tuanActivityCacheKey = string.Format(CacheConst.TuanActivityCacheKey, mallId, Id);
            return await TradeCache.Instance().GetCache(tuanActivityCacheKey, async () =>
            {
                return await _tuanActivityRep.GetActivityById(mallId, Id);
            }, 60, canUseCache);
        }

        /// <summary>
        /// 验证营销活动限制
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel<CheckActivityLimitModel, int>> CheckOldMarketActivityLimit(CheckActivityLimitRequest request)
        {
            ResponseModel<CheckActivityLimitModel, int> res = new ResponseModel<CheckActivityLimitModel, int>();
            res.Code = APIResponseCode.Success.GetValue();
            res.Message = APIResponseCode.Success.GetDesc();
            res.Data = new CheckActivityLimitModel { IsCanBuy = false };

            #region 团购验证

            if (request.TuanID <= 0)
            {
                res.Code = APIResponseCode.TuanIdEmpty.GetValue();
                res.Message = APIResponseCode.TuanIdEmpty.GetDesc();
                return res;
            }
            if (request.MallID <= 0)
            {
                res.Code = APIResponseCode.MallIdEmpty.GetValue();
                res.Message = APIResponseCode.MallIdEmpty.GetDesc();
                return res;
            }
            if (request.UserID <= 0)
            {
                res.Code = APIResponseCode.UserIdEmpty.GetValue();
                res.Message = APIResponseCode.UserIdEmpty.GetDesc();
                return res;
            }
            var tuan = await _tuanRepository.GetTuanAsync(request.TuanID);
            if (tuan == null || tuan.Status == Mall.Enum.Status.Deleted)
            {
                res.Code = APIResponseCode.TuanNotFound.GetValue();
                res.Message = APIResponseCode.TuanNotFound.GetDesc();
                return res;
            }
            if (tuan.ShelfStatus == ShelfStatusType.ShelfOff)
            {
                res.Code = APIResponseCode.TuanShelfOff.GetValue();
                res.Message = APIResponseCode.TuanShelfOff.GetDesc();
                return res;
            }
            if (tuan.Status == Mall.Enum.Status.Freezed)
            {
                res.Code = APIResponseCode.TuanFrozen.GetValue();
                res.Message = APIResponseCode.TuanFrozen.GetDesc();
                return res;
            }
            if (tuan.MallId != request.MallID)
            {
                res.Code = APIResponseCode.MallIdEmpty.GetValue();
                res.Message = APIResponseCode.MallIdEmpty.GetDesc();
                return res;
            }

            #endregion
            //营销活动
            string activityRuleCacheKey = string.Format(CacheConst.ActivityRuleCacheKey, request.MallID, request.TuanID);
            var activityRuleInfo = await TradeCache.Instance().GetCache(activityRuleCacheKey, async () =>
            {
                return await _activityRuleRep.GetActivityRuleByMallId(request.MallID, request.TuanID);
            }, 10);
            if (activityRuleInfo != null)
            {
                string tuanActivityCacheKey = string.Format(CacheConst.TuanActivityCacheKey, request.MallID, activityRuleInfo.ActivityId);
                var activityInfo = await TradeCache.Instance().GetCache(tuanActivityCacheKey, async () =>
                {
                    return await _tuanActivityRep.GetActivityById(request.MallID, activityRuleInfo.ActivityId);
                }, 10);
                if (activityInfo != null)
                {
                    //用户购买记录
                    var marketRecord = await _marketRecordRep.GetTuanMarkeRecordByActivityId(tuan.MallId, request.UserID, activityInfo.ID);
                    if (activityInfo.GoodsLimitType == GoodsLimitType.BuyChance)
                    {
                        int buyChanceTotalLimit = 0;
                        int usedBuyChance = 0;
                        int canUseBuyChance = 0;

                        var buyChanceRecord = await _tuanBuyChanceRecordRepository.GetTuanBuyChanceRecord(tuan.MallId, request.UserID, activityInfo.ID);
                        if (buyChanceRecord != null && buyChanceRecord.TotalCount > 0)
                        {
                            buyChanceTotalLimit = buyChanceRecord.TotalCount + activityInfo.ChanceLimit;
                        }
                        else
                        {
                            buyChanceTotalLimit = activityInfo.ChanceLimit;
                        }

                        if (marketRecord != null && marketRecord.TuanList != null && marketRecord.TuanList.Count > 0)
                        {
                            //验证已参加本次营销活动的团购Id列表
                            var buyTuanList = marketRecord?.TuanList.Where(it => it.Count > 0).ToList();
                            var buyTuanIdList = buyTuanList.Select(it => it.TuanId).ToList();
                            if (buyTuanList != null && buyTuanList.Count > 0)
                            {
                                usedBuyChance = buyTuanList.Sum(it => it.Count);
                            }
                        }
                        canUseBuyChance = buyChanceTotalLimit - usedBuyChance;

                        if (canUseBuyChance <= 0)
                        {
                            res.Code = APIResponseCode.MarketBuyChanceLimit.GetValue();
                            res.Message = !string.IsNullOrEmpty(activityInfo.ExtraChanceDesc) ? activityInfo.ExtraChanceDesc : string.Format(APIResponseCode.MarketBuyChanceLimit.GetDesc(), activityInfo.TagName, buyChanceTotalLimit);
                            return res;
                        }
                    }
                    else
                    {
                        if (marketRecord != null)
                        {
                            //验证已参加本次营销活动的团购Id列表
                            var buyTuanList = marketRecord?.TuanList.Where(it => it.Count > 0);
                            var buyTuanIdList = buyTuanList.Select(it => it.TuanId).ToList();
                            if (buyTuanList != null && !buyTuanIdList.Contains(tuan.ID) && buyTuanIdList.Count() >= activityInfo.KindLimit)
                            {
                                res.Code = APIResponseCode.MarketBuyLimit.GetValue();
                                res.Message = string.Format(APIResponseCode.MarketBuyLimit.GetDesc(), activityInfo.TagName, activityInfo.KindLimit);
                                return res;
                            }
                        }
                    }
                }
            }
            res.Data = new CheckActivityLimitModel { IsCanBuy = true };
            return res;
        }



        /// <summary>
        /// 验证营销活动限制
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel<CheckActivityLimitModel, int>> CheckMarketActivityLimit(CheckActivityLimitRequest request)
        {
            //检查当前团购是否在营销活动中,这个接口记得有重复逻辑，需要重新规划 TODO:///
            string cacheKey = $"Marketing_{request.MallID}_{request.TuanID}";
            MarketResponseModel<ActivityGoodsCheckResponse> activityResponse = await TradeCache.Instance().GetCache(cacheKey, async () =>
            {
                //校验营销活动权益限制
                return await Mc.Market.Client.McMarketServiceClient.GetInstance.CheckSingleActivityGoodsAsync(new ActivityGoodsCheckRequest()
                {
                    mallId = request.MallID,
                    goodsId = request.TuanID,
                    businessType = 1
                });
            }, 10);

            if (activityResponse.Code != 1)
            {
                return new ResponseModel<CheckActivityLimitModel, int>()
                {
                    Code = (int)APIResponseCode.MarketBuyLimit,
                    Data = new CheckActivityLimitModel()
                    {
                        IsCanBuy = false
                    },
                    Message = activityResponse.Message
                };
            }
            //营销活动下单
            if (activityResponse.Data != null && activityResponse.Data.isActivityGoods)
            {
                var marketingResponse = await McMarketServiceClient.GetInstance.MarketingCheckChance(new MarketingCheckChanceRequest()
                {
                    BusinessType = 1,
                    GoodsId = request.TuanID,
                    MallId = request.MallID,
                    UserId = request.UserID
                });

                if (marketingResponse.Code != 1)
                {
                    return new ResponseModel<CheckActivityLimitModel, int>()
                    {
                        Code = (int)APIResponseCode.MarketBuyLimit,
                        Data = new CheckActivityLimitModel()
                        {
                            IsCanBuy = false
                        },
                        Message = marketingResponse.Message
                    };
                }

                if (marketingResponse.Data.IsActivityGoods == true && (marketingResponse.Data.HasChance == null || marketingResponse.Data.HasChance == false))
                {
                    return new ResponseModel<CheckActivityLimitModel, int>()
                    {
                        Code = (int)APIResponseCode.MarketBuyLimit,
                        Data = new CheckActivityLimitModel()
                        {
                            IsCanBuy = false
                        },
                        Message = marketingResponse.Data.NoChanceMsg
                    };
                }
            }

            return new ResponseModel<CheckActivityLimitModel, int>()
            {
                Code = (int)APIResponseCode.Success,
                Data = new CheckActivityLimitModel()
                {
                    IsCanBuy = true
                },
                Message = APIResponseCode.Success.GetDescription()
            };
        }

        /// <summary>
        /// 获取营销活动详情
        /// </summary>
        /// <param name="tuanDetailDto"></param>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public async Task<TuanDetailDto> GetActivityDetail(TuanDetailDto tuanDetailDto, long mallId)
        {
            var goodsMarktingInfo = await marketingService.GetActivityRuleByTuanId(mallId, tuanDetailDto.Id);
            return (TuanDetailDto)ApplyMarktingData(tuanDetailDto, goodsMarktingInfo);
        }

        /// <summary>
        /// 获取营销活动详情 
        /// todo:这个逻辑不合理，目前拆分成两个能力，将活动商品信息写入团购中，未来将改成另外一个结构体
        /// </summary>
        /// <param name="tuan"></param>
        /// <returns></returns>
        public async Task<TuanOffer> GetActivityDetail(TuanOffer tuan)
        {
            var goodsMarktingInfo = await marketingService.GetActivityRuleByTuanId(tuan.MallId, tuan.ID);
            return ApplyMarktingData(tuan, goodsMarktingInfo);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="userId"></param>
        /// <param name="activityId"></param>
        /// <returns></returns>
        public async Task<TuanBuyChanceRecord> GetBuyChanceRecord(long mallID, long userId, long activityId)
        {
            return await _tuanBuyChanceRecordRepository.GetTuanBuyChanceRecord(mallID, userId, activityId);
        }

        /// <summary>
        /// 获取限购购买总机会以及可使用购买机会
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="activity"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        public async Task<Tuple<int, int>> GetBuyChanceLimit(long mallID, long userId, TuanActivity activity)
        {

            int buyChanceTotalLimit = 0;
            int canUseBuyChance = 0;
            int usedBuyChance = 0;
            var buyChanceRecord = await _tuanBuyChanceRecordRepository.GetTuanBuyChanceRecord(mallID, userId, activity.ID);
            if (buyChanceRecord != null && buyChanceRecord.TotalCount > 0)
            {
                buyChanceTotalLimit = buyChanceRecord.TotalCount + activity.ChanceLimit;
            }
            else
            {
                buyChanceTotalLimit = activity.ChanceLimit;
            }
            //用户购买记录
            var marketRecord = await _marketRecordRep.GetTuanMarkeRecordByActivityId(mallID, userId, activity.ID);
            if (marketRecord != null)
            {
                //验证已参加本次营销活动的团购Id列表
                var buyTuanList = marketRecord?.TuanList.Where(it => it.Count > 0).ToList();
                var buyTuanIdList = buyTuanList.Select(it => it.TuanId).ToList();
                if (buyTuanList != null && buyTuanList.Count > 0)
                {
                    usedBuyChance = buyTuanList.Sum(it => it.Count);
                }
            }
            canUseBuyChance = buyChanceTotalLimit - usedBuyChance;
            return new Tuple<int, int>(buyChanceTotalLimit, canUseBuyChance > 0 ? canUseBuyChance : 0);
        }

        /// <summary>
        /// 获取今天活动的团购列表
        /// </summary>
        /// <returns></returns>
        public async Task<List<TuanOffer>> GetTodayTuanList()
        {
            var result = await _tuanRepository.GetTodayTuanList();
            return result;
        }

        /// <summary>
        /// 获取所有的商场全局配置
        /// </summary>
        /// <returns></returns>
        public Task<List<GlobalConfig>> GetGlobalConfigs(List<long> mallIds)
        {
            return _globalConfigRepository.GetGlobalConfigs(mallIds);
        }

        /// <summary>
        /// 获取团购详情列表
        /// </summary>
        /// <param name="tuanIds"></param>
        /// <returns></returns>
        public Task<List<TuanDetail>> GetTuanDetails(List<long> tuanIds)
        {
            return _tuanDetailRepository.GetTuanDetailByIds(tuanIds);
        }

        /// <summary>
        /// 获取所有分类
        /// </summary>
        /// <param name="mallids"></param>
        /// <returns></returns>
        public Task<List<Category>> GetCategories(List<long> mallids)
        {
            return _categoryRepository.GetAllCategories(mallids);
        }

        /// <summary>
        /// 获取所有的团购列表
        /// </summary>
        /// <param name="tuanOffers"></param>
        /// <returns></returns>
        public Task<List<TuanActivityRule>> GetTuanActivityRules(List<long> tuanIds)
        {
            return _activityRuleRep.GetAllActivityRule(tuanIds);
        }

        /// <summary>
        /// 获取所有的活动数据
        /// </summary>
        /// <param name="mallIds"></param>
        /// <returns></returns>
        public Task<List<TuanActivity>> GetTuanActivities(List<long> mallIds)
        {
            return _tuanActivityRep.GetAllActivity(mallIds);
        }



        /// <summary>
        /// 验证并获取机会购信息
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="tuanId"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        public async Task<CheckBuyChanceForMarketingResponse> CheckBuyChanceForMarketing(long mallId, long tuanId)
        {
            CheckBuyChanceForMarketingResponse res = new CheckBuyChanceForMarketingResponse()
            {
                Code = APIResponseCode.Success.GetValue(),
                Message = APIResponseCode.Success.GetDesc()
            };
            res.Data = new CheckBuyChanceForMarketingModel()
            {
                IsBuyChanceLimit = false
            };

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

            if (activityInfo.Code != 1 || activityInfo.Data == null)
            {
                throw new McTuanException(APIResponseCode.MarketingServiceError, activityInfo.Message);
            }
            if (activityInfo?.Data.currentActive == true && activityInfo?.Data.activityDetail != null && activityInfo?.Data.activityDetail?.quotaLimitType.HasValue == true)
            {
                if (activityInfo?.Data.activityDetail?.quotaLimitType == (int)GoodsLimitType.BuyChance)
                {
                    res.Data.IsBuyChanceLimit = true;
                }
            }
            return res;
        }



        /// <summary>
        /// 验证并获取机会购信息
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="tuanId"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        public async Task<GetBuyChanceActivityResponse> GetBuyChanceMarketingInfo(long mallId, long tuanId, long userId)
        {
            GetBuyChanceActivityResponse res = new GetBuyChanceActivityResponse()
            {
                Code = APIResponseCode.Success.GetValue(),
                Message = APIResponseCode.Success.GetDesc()
            };
            res.Data = new GetBuyChanceActivityModel();
            //进行机会查询
            var marketingResponse = await Mc.Market.Client.McMarketServiceClient.GetInstance.MarketingCheckChance(new MarketingCheckChanceRequest()
            {
                BusinessType = 1,
                GoodsId = tuanId,
                MallId = mallId,
                UserId = userId
            });

            if (marketingResponse.Code != 1 || marketingResponse.Data == null)
            {
                throw new McTuanException(APIResponseCode.MarketingServiceError, marketingResponse.Message);
            }
            res.Data.IsBuyChanceLimit = true;
            res.Data.CanUseBuyChance = (int)marketingResponse.Data?.extDesc?.currBuyChance;
            res.Data.BuyChanceTotalLimit = (int)marketingResponse.Data?.extDesc?.totalBuyChance;
            return res;
        }


        #endregion

        #region 私有方法

        /// <summary>
        /// 转换模型数据
        /// </summary>
        /// <param name="tuanOfferList"></param>
        /// <param name="details"></param>
        /// <returns></returns>
        private List<TuanResultModel> ConvertToTuanResultModelList(List<TuanOffer> tuanOfferList, List<TuanDetail> details)
        {
            var result = new List<TuanResultModel>();
            tuanOfferList.ForEach(x =>
            {
                var detail = details.FirstOrDefault(c => c.ID == x.ID);
                TuanResultModel tDto = new TuanResultModel();
                tDto.ID = x.ID;
                tDto.Name = x.Name;
                tDto.BeginTime = x.BeginTime;
                tDto.CategoryId = x.CategoryId;
                tDto.CreateID = x.CreateID;
                tDto.CreateTime = x.CreateTime;
                tDto.Creator = x.Creator;
                tDto.EndTime = x.EndTime;
                tDto.MallId = x.MallId;
                tDto.Price = x.Price;
                tDto.ShelfStatus = x.ShelfStatus;
                tDto.ShowBeginTime = x.ShowBeginTime;
                tDto.ShowEndTime = x.ShowEndTime;
                tDto.Status = x.Status;
                tDto.Stock = x.Stock;
                tDto.Type = x.Type;
                tDto.UpdateID = x.UpdateID;
                tDto.UpdateTime = x.UpdateTime;
                tDto.Updator = x.Updator;
                tDto.Weight = x.Weight;
                tDto.SmallImage = x.SmallImage;
                tDto.BigImage = x.BigImage;
                tDto.Saled = x.PreSaled + x.Saled;
                tDto.Refundable = x.CanRefund;
                tDto.Showable = !x.IsNotShow;
                tDto.BuyLimit = x.BuyLimit;
                tDto.BuyMinLimit = x.BuyMinLimit;
                tDto.NeedMallCard = x.NeedMallCard;
                tDto.MallCardIDs = x.MallCardTypes?.Select(c => c.Id).ToArray();
                tDto.TuanDetail = detail?.Detail;
                tDto.TuanReadme = detail?.Readme;
                tDto.MarketPrice = x.MarketPrice;

                //补充字段
                //拼团相关价格
                tDto.GroupPrice = x.GroupPrice;
                tDto.GroupMasterPrice = x.GroupMasterPrice;
                //旧版积分抵扣
                tDto.MaxDeductScore = x.MaxDeductScore;
                tDto.MinDeductScore = x.MinDeductScore;
                //是否允许抵扣积分
                tDto.IsAllowScoreDeduct = x.IsAllowScoreDeduct;
                tDto.IsAllowDynamicDeduct = x.IsAllowDynamicDeduct == true;
                tDto.IsCompatFullScore = x.IsAllowDynamicDeduct.HasValue;
                //动态抵扣积分相关
                tDto.GroupMasterPayAmount = x.GroupMasterPayAmount;
                tDto.GroupMasterPayScore = x.GroupMasterPayScore;
                tDto.GroupPayAmount = x.GroupPayAmount;
                tDto.GroupPayScore = x.GroupPayScore;
                tDto.TuanPayAmount = x.TuanPayAmount;
                tDto.TuanPayScore = x.TuanPayScore;

                result.Add(tDto);
            });
            return result;
        }

        #endregion


        /// <summary>
        /// 根据mallId获取付费会员等级
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<List<MemberCardDto>> GetPaidMembersCardLevelListByMallId(long mallID)
        {
            List<MemberCardDto> levelListDto = new List<MemberCardDto>();
            string paidMembersCardLevelCacheKey = string.Format(CacheConst.PaidMembersCardLevelCacheKey, mallID);
            var levelList = await TradeCache.Instance().GetCache(paidMembersCardLevelCacheKey, async () =>
            {
                return await MemberService.GetPaidMembersCardLevelList(mallID);
            }, 60);

            levelList.ForEach(p =>
            {
                levelListDto.Add(new MemberCardDto()
                {
                    Id = p.Id,
                    Name = p.Name
                });
            });
            return levelListDto;
        }

        /// <summary>
        /// 根据MallId获取会员卡信息
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<List<MemberCardDto>> GetMemberCardListByMallId(long mallID)
        {
            List<MemberCardDto> levelListDto = new List<MemberCardDto>();
            string memberCardLevelCacheKey = string.Format(CacheConst.MemberCardLevelCacheKey, mallID);
            var levelList = await TradeCache.Instance().GetCache(memberCardLevelCacheKey, async () =>
            {
                return await ClientUserService.GetMemberCardList(mallID);
            }, 60);

            levelList.ForEach(p =>
            {
                levelListDto.Add(new MemberCardDto()
                {
                    Id = p.Id,
                    Name = p.Name
                });
            });
            return levelListDto;
        }

    }
}
