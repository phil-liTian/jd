using Mallcoo.MessageCenter.Enum.Std;
using Mc.Mall.ClientApp.Repository;
using Mc.Mall.ClientApp.Service.CacheUtil;
using Mc.Mall.ClientApp.Service.ContractModel;
using Mc.Mall.Code;
using Mc.Mall.Entity;
using Mc.Mall.Enum;
using Mc.Tuan.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Promotion = Mc.Mall.ClientApp.ActivityEntity.Promotion;
using PromotionCategory = Mc.Mall.ClientApp.ActivityEntity.PromotionCategory;

namespace Mc.Mall.ClientApp.Service
{
    /// <summary>
    /// 活动相关方法
    /// </summary>
    public class ActInfoService
    {
        private readonly ActivityCategoryService activityCategoryService;
        private readonly PromotionRepo promotionRepo;
        /// <summary>
        /// 标签
        /// </summary>
        private readonly ActivityInfoRepo activityInfoRepo;
        private readonly PromotionSessionRepo promotionSessionRepo;
        private readonly PromotionSignRepo promotionSignRepo;
        private readonly PromotionCategoryRepo promotionCategoryRepo;

        public ActInfoService(ActivityCategoryService activityCategoryService, PromotionRepo promotionRepo, 
            ActivityInfoRepo activityInfoRepo, PromotionSessionRepo promotionSessionRepo, PromotionSignRepo promotionSignRepo, PromotionCategoryRepo promotionCategoryRepo)
        {
            this.activityCategoryService = activityCategoryService;
            this.promotionRepo = promotionRepo;
            this.activityInfoRepo = activityInfoRepo;
            this.promotionSessionRepo = promotionSessionRepo;
            this.promotionSignRepo = promotionSignRepo;
            this.promotionCategoryRepo = promotionCategoryRepo;
        }


        #region 查询活动列表
        public async Task<GetActListResponseModel> GetActList(GetActListRequest request)
        {
            var result = new GetActListResponseModel();
            if (request == null || request.MallID <= 0 || request.StartDate == null || request.StartDate.Value < DateTime.Now.Date ||
                request.EndDate == null || request.EndDate.Value < DateTime.Now.Date)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            if (request.StartDate.Value.Date == request.EndDate.Value.Date)
            {
                request.EndDate = request.EndDate.Value.AddDays(1);
            }
            var categoryRequest = new GetActDisplayStyleRequest();
            categoryRequest.MallID = request.MallID;
            categoryRequest.SubCategoryID = request.SubCategoryID;
            categoryRequest.CategoryID =  request.CategoryID;
            categoryRequest.Type = Enum.PromotionUsedForType.Activity;

            result.Data = new GetActListModel();
            //增加活动类型的缓存，二次数据库查询
            var promotionDisplayStyleResponse = await HuiLocalCache<PromotionDisplayStyleResponse>.Instance().GetCache($"{request.MallID}_1_{request.SubCategoryID}_{request.CategoryID}_1_promotionDisplayStyleResponse", async () =>
            {
                return await activityCategoryService.GetPromotionDisplayStyleResponse(categoryRequest);
            }, seconds: 120);
            result.Data.PromotionDisplayStyle = promotionDisplayStyleResponse.PromotionDisplayStyle.GetValue();
            result.Data.CalendarBgImg = promotionDisplayStyleResponse.CalendarBgImg;
            #region 获取有效分类
            List<long> categoryIdList = null;
            List<long> subCategoryIdList = null;
            // 获取有效分类的缓存，一次数据库查询
            var tupItem = await HuiLocalCache<Tuple<List<long>, List<long>>>.Instance().GetCache($"{request.MallID}_1_GetCategoryList", async () =>
            {
                return await activityCategoryService.GetCategoryList(mallId: request.MallID, type:  Enum.PromotionUsedForType.Activity);
            }, seconds: 120);

            if (!request.CategoryID.HasValue || request.CategoryID.Value < 1)
            {
                categoryIdList = tupItem.Item1;
            }
            // 传了二级分类ID时，查询分类下所有的数据，不管此分类是否隐藏
            if (!request.SubCategoryID.HasValue || request.SubCategoryID.Value < 1)
            {
                subCategoryIdList = tupItem.Item2;
            }
            #endregion

            //获取活动、优惠，一次数据库查询,但这是分页大列表
            var promotionList = await HuiLocalCache<List<Mc.Mall.ClientApp.ActivityEntity.Promotion>>.Instance().GetCache($"{request.MallID}_1_{request.SubCategoryID}_{request.CategoryID}_{request.OrderField}_ {request.PageIndex}_{request.PageSize}_{request.StartDate}_{request.EndDate}_{request.KeyQuery}_{categoryIdList}_{subCategoryIdList}_promotionList", async () =>
            {
                return await promotionRepo.GetActList(request.MallID, request.StartDate, request.EndDate, request.CategoryID, request.SubCategoryID, request.KeyQuery, request.OrderField,request.PageIndex,request.PageSize);
            }, seconds: 60);
            var actItemList = new List<GetActItem>();
            if (promotionList != null && promotionList.Count> 0)
            {
                var actInfoList = new List<ActivityInfo>();
                var sessionList = new List<PromotionSession>();
                // 获取有效的场次信息，一次数据库查询,但这是场次列表
                sessionList = await HuiLocalCache<List<PromotionSession>>.Instance().GetCache($"{request.MallID}_{string.Join("_", promotionList.Select(o => o.ID).ToList())}_sessionList", async () =>
                {
                    return await promotionSessionRepo.GetAllSessionListV2(mallId: request.MallID, promotionIdList: promotionList.Select(o => o.ID).ToList());
                }, seconds: 5);
                actInfoList = await HuiLocalCache<List<ActivityInfo>>.Instance().GetCache($"{request.MallID}_{string.Join("_", promotionList.Select(o => o.ID).ToList())}_LahelList", async () =>
                {
                    return await activityInfoRepo.GetListByActList(actIdList: promotionList.Select(o => o.ID).ToList());
                }, seconds: 60);
                /// 30秒过期
                var tsSeconds = DateTime.Now.AddSeconds(30) - DateTime.Now;
                /// 两小时过期
                var tsHours = DateTime.Now.AddHours(2) - DateTime.Now;
                foreach (var item in promotionList)
                {
                    var isHasSurplusSession = false;
                    var actItem = new GetActItem();

                    var labelList = new List<string>();
                    if (actInfoList != null && actInfoList.Count > 0)
                    {
                        var actInfoItem = actInfoList.Find(x => x.ActID == item.ID);
                        if (actInfoItem != null && actInfoItem.ID > 0 && actInfoItem.ActLabelList != null && actInfoItem.ActLabelList.Count > 0)
                        {
                            labelList = actInfoItem.ActLabelList.OrderByDescending(x => x.Sort).ToList().Select(o => o.Title).ToList();
                        }
                    }
                    actItem.ID = item.ID;
                    actItem.ActLabels = labelList;
                    actItem.Version = item.Version >= 2 ? 2 : 1;
                    actItem.EndTime = item.EndTime;
                    actItem.MallID = item.MallID;
                    actItem.Name = item.Name;
                    actItem.Photo = GetPhoto(promotionDisplayStyleResponse.PromotionDisplayStyle, item);
                    actItem.StartTime = item.StartTime;
                    actItem.SubTitle = item.SubTitle;
                    actItem.CategoryID = item.CategoryID.HasValue ? item.CategoryID.Value : 0;
                    actItem.CategoryName = item.CategoryName;
                    actItem.SubCategoryID = item.SubCategoryID.HasValue ? item.SubCategoryID.Value : 0;
                    actItem.SubCategoryName = item.SubCategoryName;
                    actItem.Rank = item.Rank;
                    actItem.PublishTime = item.CreateTime;


                    actItem.PhotoSmall = item.PhotoForList;
                    actItem.CategoryID = item.CategoryID.HasValue ? item.CategoryID.Value : 0;
                    actItem.SubCategoryID = item.SubCategoryID.HasValue ? item.SubCategoryID.Value : 0;
                    actItem.IsNeedSignUp = item.IsNeedSign;
                    actItem.IsAudit = item.IsAudit;
                    actItem.HeadImage = item.Photo;
                    actItem.ActAddress = item.ActAddress;
                    actItem.IsHideSignCount = item.IsHideSignCount;
                    actItem.PayAmount = (item.PayType == PromotionPayType.AllMoney || item.PayType == PromotionPayType.Mixed) ? item.PayAmount : 0;
                    actItem.PayBonus = ((item.PayType == PromotionPayType.AllBonus || item.PayType == PromotionPayType.Mixed) && item.IsDeductionBonus) ? item.DeductionBonus : 0;


                    var currentDate = DateTime.Now;
                    if (item.StartTime > currentDate)//即将开始
                    {
                        actItem.Status = 2;
                        if (item.IsNeedSign && item.SignStartTime.HasValue && item.SignStartTime.Value < DateTime.Now && item.SignEndTime.HasValue && item.SignEndTime.Value > DateTime.Now)
                        {
                            actItem.Status = 1; //进行中
                        }
                    }
                    else if (item.EndTime < currentDate)//已结束
                    {
                        actItem.Status = 3;
                    }
                    else
                    {
                        actItem.Status = 1; //进行中
                    }

                    #region  拷贝过来的

                    // 失效场次名额
                    long expireCount = 0;

                    #region 列表页剩余名额及头像展示
                    long remainingCount = 0;
                    // 如果有券，则用券的投放量当作报名的人数限制
                    if (item.RewardPlanList != null && item.RewardPlanList.Count > 0)
                    {
                        item.TotalCountLimit = (int)item.RewardPlanList[0].UseNumber;
                    }

                    #region 活动时需要用到的查询
                    //报名人数
                    long signCount = 0;
                    // 查找前三报名人头像
                    string[] avatars = new string[3];
                    if (sessionList != null && sessionList.Count > 0)
                    {
                        var promotionSessionList = sessionList.FindAll(x => x.PromotionID == item.ID);
                        if (promotionSessionList != null && promotionSessionList.Count > 0)
                        {
                            if (item.IsNeedSign && item.SignEndTime.HasValue && item.SignEndTime.Value < DateTime.Now)
                            {
                                signCount = promotionSessionList.Sum(o => o.TotalCount) - promotionSessionList.Sum(o => o.RemainCount);
                                signCount = signCount < 0 ? 0 : signCount;
                                if (promotionSessionList.Sum(o => o.RemainCount) == 0)
                                {
                                    expireCount = 0;
                                    remainingCount = 0;
                                }
                                else
                                {
                                    expireCount = promotionSessionList.Sum(o => o.RemainCount);
                                    remainingCount = 0;
                                }
                            }
                            else
                            {
                                var effectiveSessionList = promotionSessionList.FindAll(x => x.SessionEndTime > DateTime.Now && x.RemainCount > 0);
                                if (effectiveSessionList != null && effectiveSessionList.Count > 0)
                                {
                                    remainingCount = effectiveSessionList.Sum(o => o.RemainCount);
                                }
                                var expireSessionList = promotionSessionList.FindAll(x => x.SessionEndTime <= DateTime.Now);
                                if (expireSessionList != null && expireSessionList.Count > 0)
                                {
                                    expireCount = expireSessionList.Sum(o => o.RemainCount);
                                }

                                var totalCouponCount = promotionSessionList.Sum(x => x.TotalCount);
                                var remainCouponCount = promotionSessionList.Sum(x => x.RemainCount);
                                signCount = totalCouponCount - remainCouponCount;
                                signCount = signCount < 0 ? 0 : signCount;
                            }
                        }

                        if (promotionSessionList != null && promotionSessionList.Count > 0)
                        {
                            if (!item.IsNeedSign)
                            {
                                isHasSurplusSession = true;
                            }
                            else
                            {
                                if (item.SignEndTime.HasValue && item.SignEndTime.Value > DateTime.Now)
                                {
                                    if (request.StartDate.HasValue && request.EndDate.HasValue)
                                    {
                                        // 报名时间未过
                                        var remaindEn = promotionSessionList.Find(x => x.EnterStartTime >= request.StartDate.Value && x.EnterEndTime <= request.EndDate.Value && x.RemainCount > 0);
                                        if (remaindEn != null && remaindEn.ID > 0)
                                        {
                                            isHasSurplusSession = true;
                                        }
                                    }
                                }
                            }
                        }
                    }

                    #region  查找报名者图像 前三名  2021-11-18 改为查最新三个
                    // 查找报名者图像 前三名，一次数据库查询,但这是图像列表
                    List<Mc.Mall.ClientApp.ActivityEntity.PromotionSign> signs = await HuiLocalCache<List<Mc.Mall.ClientApp.ActivityEntity.PromotionSign>>.Instance().GetCache($"{request.MallID}_{item.ID}_{avatars.Length}_PromotionSignList", async () =>
                    {
                        return await promotionSignRepo.GetSignListSimple(item.MallID, item.ID, avatars.Length, isNewest: true);
                    }, seconds: 10);
                    if (signs != null && signs.Count > 0)
                    {
                        var signAvatarList = signs.Select(a => a.Avatar ?? "").ToList();
                        avatars = signs.Select(a => a.Avatar ?? "").ToArray();
                    }
                    #endregion
                    #endregion

                    #region 活动时如果场次时间中有开始得显示进行中
                    var status = actItem.Status;
                    if (item.UsedForType == PromotionUsedForType.Activity && status == 2
                        && item.IsNeedSign && item.SignStartTime.HasValue && item.SignStartTime.Value < DateTime.Now
                        && item.SignEndTime.HasValue && item.SignEndTime.Value > DateTime.Now)
                    {
                        status = 1;
                    }
                    #endregion

                    #endregion
                    #endregion


                    actItem.ExpireCount = expireCount;
                    actItem.RemainingCount = remainingCount;
                    actItem.Avatars = avatars;
                    actItem.SignCount = signCount;
                    actItem.IsHasSurplusSession = isHasSurplusSession;
                    actItem.IsShopActivity = (item.IsMerchantCreation && item.ShopID > 0) ? true : false;
                    actItem.IsCardTypeLimit = item.IsNeedCardType;
                    actItem.CardName = (item.UsedForType == PromotionUsedForType.Promotion && item.IsNeedCardType && item.MemberLimit != null && item.MemberLimit.LimitType == 1) ? (item.MemberLimit.MallCardTypeName.EndsWith(",") ? item.MemberLimit.MallCardTypeName.Substring(0, item.MemberLimit.MallCardTypeName.Length - 1) : item.MemberLimit.MallCardTypeName) : "";
                    actItem.HeadImage = item.Photo;




                    actItemList.Add(actItem);
                }
            }
            result.Data.ActItems = actItemList;

            return result;
        }
        #endregion

        private string GetPhoto(PromotionDisplayStyle promotionDisplayStyle,Promotion entity)
        {
            var photo = "";
            switch (promotionDisplayStyle)
            {
                case PromotionDisplayStyle.SmallGraphic:
                    photo = string.IsNullOrWhiteSpace(entity.PhotoForList) ? entity.Photo : entity.PhotoForList;
                    break;
                case PromotionDisplayStyle.BigGraphicVerlay:
                case PromotionDisplayStyle.BigImage:
                case PromotionDisplayStyle.BigGraphicSeparate:
                case PromotionDisplayStyle.BigGraphicSeparateWithCenterTitle:
                    photo = entity.Photo;
                    break;
                case PromotionDisplayStyle.TwoGraphic:
                    photo = string.IsNullOrWhiteSpace(entity.MidPhotoForList) ? entity.Photo : entity.MidPhotoForList;
                    break;
            }
            return photo;
        }

        #region 星天地活动列表查询
        /// <summary>
        /// 星天地活动列表查询
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetXtdActListResponse> GetXtdActList(GetXtdActListRequest request)
        {
            var result = new GetXtdActListResponse();
            if (request == null || request.MallID <= 0)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            // 用途类型：1-活动（默认），2-优惠；非 1/2 取值归一到活动
            var promotionUsedForType = request.UsedForType == 2 ? PromotionUsedForType.Promotion : PromotionUsedForType.Activity;

            // 未指定分类时，查询活动下所有分类数据，将不在分类列表中展示的一级分类、二级分类分别并入排除集合
            var excludeCategoryIDList = request.ExcludeCategoryIDList;
            var excludeSubCategoryIDList = request.ExcludeSubCategoryIDList;
            var hasSpecifiedCategory = (request.CategoryID.HasValue && request.CategoryID.Value > 0)
                || (request.SubCategoryID.HasValue && request.SubCategoryID.Value > 0)
                || (request.CategoryIDList != null && request.CategoryIDList.Count > 0)
                || (request.SubCategoryIDList != null && request.SubCategoryIDList.Count > 0);
            if (!hasSpecifiedCategory)
            {
                // 查询不在列表中展示的分类（缓存30秒）
                var notShowCategoryList = await HuiLocalCache<List<PromotionCategory>>.Instance().GetCache($"{request.MallID}_{request.UsedForType}_XtdNotShowCategoryList", async () =>
                {
                    return await promotionCategoryRepo.GetNotShowInListCategoryList(request.MallID, promotionUsedForType);
                }, seconds: 30);
                if (notShowCategoryList != null && notShowCategoryList.Count > 0)
                {
                    var notShowCategoryIDs = notShowCategoryList.FindAll(x => x.Level == 1).Select(o => o.ID).ToList();
                    var notShowSubCategoryIDs = notShowCategoryList.FindAll(x => x.Level == 2).Select(o => o.ID).ToList();
                    excludeCategoryIDList = (excludeCategoryIDList ?? new List<long>()).Union(notShowCategoryIDs).ToList();
                    excludeSubCategoryIDList = (excludeSubCategoryIDList ?? new List<long>()).Union(notShowSubCategoryIDs).ToList();
                }
            }

            // 查询活动列表（缓存30秒）
            var excludeCategoryKey = excludeCategoryIDList != null && excludeCategoryIDList.Count > 0 ? string.Join("_", excludeCategoryIDList) : "";
            var excludeSubCategoryKey = excludeSubCategoryIDList != null && excludeSubCategoryIDList.Count > 0 ? string.Join("_", excludeSubCategoryIDList) : "";
            var categoryKey = request.CategoryIDList != null && request.CategoryIDList.Count > 0 ? string.Join("_", request.CategoryIDList) : "";
            var subCategoryKey = request.SubCategoryIDList != null && request.SubCategoryIDList.Count > 0 ? string.Join("_", request.SubCategoryIDList) : "";
            var cardTypeID = request.UsedForType == 2 && request.CardTypeID > 0 ? request.CardTypeID : null;
            var cardTypeCacheSuffix = cardTypeID.HasValue ? $"_CardType_{cardTypeID.Value}" : "";
            var promotionList = await HuiLocalCache<List<Promotion>>.Instance().GetCache($"{request.MallID}_{request.UsedForType}_{request.CategoryID}_{request.SubCategoryID}_{categoryKey}_{subCategoryKey}_{excludeCategoryKey}_{excludeSubCategoryKey}_{request.ActSelLabel}_{request.ActLabel}_{request.StartTime}_{request.EndTime}_{request.Sort}_{request.PageIndex}_{request.PageSize}_{request.DataType}_XtdActList{cardTypeCacheSuffix}", async () =>
            {
                return await promotionRepo.GetXtdActList(
                    mallId: request.MallID,
                    categoryID: request.CategoryID,
                    subCategoryID: request.SubCategoryID,
                    excludeCategoryIDList: excludeCategoryIDList,
                    excludeSubCategoryIDList: excludeSubCategoryIDList,
                    actSelLabel: request.ActSelLabel,
                    actLabel: request.ActLabel,
                    startTime: request.StartTime,
                    endTime: request.EndTime,
                    usedForType: request.UsedForType,
                    categoryIdList: request.CategoryIDList,
                    subCategoryIdList: request.SubCategoryIDList,
                    sort: request.Sort,
                    pageIndex: request.PageIndex,
                    pageSize: request.PageSize,
                    dataType: request.DataType,
                    cardTypeID: cardTypeID
                );
            }, seconds: 30);

            var resultList = new List<GetXtdActListItem>();
            if (promotionList != null && promotionList.Count > 0)
            {
                // 获取活动标签信息
                var actInfoList = await activityInfoRepo.GetListByActList(promotionList.Select(o => o.ID).ToList());

                // 活动才需要场次信息用于计算报名人数（缓存10秒）；优惠无需报名人数
                var isActivity = request.UsedForType != 2;
                List<PromotionSession> sessionList = null;
                if (isActivity)
                {
                    sessionList = await HuiLocalCache<List<PromotionSession>>.Instance().GetCache($"{request.MallID}_{string.Join("_", promotionList.Select(o => o.ID).ToList())}_XtdSessionList", async () =>
                    {
                        return await promotionSessionRepo.GetAllSessionListV2(
                            mallId: request.MallID,
                            promotionIdList: promotionList.Select(o => o.ID).ToList()
                        );
                    }, seconds: 10);
                }

                foreach (var item in promotionList)
                {
                    var actItem = new GetXtdActListItem();
                    actItem.ID = item.ID;
                    actItem.Name = item.Name;
                    actItem.StartTime = item.StartTime;
                    actItem.EndTime = item.EndTime;
                    actItem.ActAddress = item.ActAddress;
                    actItem.HeadImage = item.Photo;
                    actItem.PhotoSmall = item.PhotoForList;
                    actItem.PhotoMiddle = item.MidPhotoForList;
                    actItem.Photo = string.IsNullOrWhiteSpace(item.PhotoForList) ? item.Photo : item.PhotoForList;

                    // 活动特色标签
                    var labelList = new List<string>();
                    if (item.SpecialTagList != null && item.SpecialTagList.Count > 0)
                    {
                        labelList = item.SpecialTagList.OrderByDescending(x => x.Sort).Select(o => o.Title).ToList();
                    }

                    actItem.ActLabels = labelList;

                    // 活动筛选标签
                    var selLabelList = new List<string>();
                    if (item.ActFilterList != null && item.ActFilterList.Count > 0)
                    {
                        selLabelList = item.ActFilterList.OrderByDescending(x => x.Sort).Select(o => o.Title).ToList();
                    }

                    actItem.ActSelLabels = selLabelList;

                    // 报名人数、支付类型与金额、积分仅活动处理；优惠无需处理
                    if (isActivity)
                    {
                        // 计算报名人数
                        long signCount = 0;
                        if (sessionList != null && sessionList.Count > 0)
                        {
                            var promotionSessionList = sessionList.FindAll(x => x.PromotionID == item.ID);
                            if (promotionSessionList != null && promotionSessionList.Count > 0)
                            {
                                if (item.IsNeedSign)
                                {
                                    if (item.SessionType == PromotionSessionType.Multi && item.MultiSessionType == 1)
                                    {
                                        signCount = promotionSessionList.Sum(o => o.UseCount);
                                    }
                                    else
                                    {
                                        signCount = promotionSessionList.Sum(o => o.TotalCount) - promotionSessionList.Sum(o => o.RemainCount);
                                        signCount = signCount < 0 ? 0 : signCount;
                                    }
                                }
                                else if (item.RewardPlanList != null && item.RewardPlanList.Count > 0)
                                {
                                    var totalCouponCount = item.RewardPlanList[0].UseNumber;
                                    var remainCouponCount = promotionSessionList.Sum(o => o.RemainCount);
                                    signCount = totalCouponCount - remainCouponCount;
                                    signCount = signCount < 0 ? 0 : signCount;
                                }
                            }
                        }
                        actItem.SignCount = signCount;

                        // 支付类型和金额
                        actItem.PayType = item.PayType;
                        actItem.PayAmount = (item.PayType == PromotionPayType.AllMoney || item.PayType == PromotionPayType.Mixed) ? item.PayAmount : 0;
                        actItem.PayBonus = ((item.PayType == PromotionPayType.AllBonus || item.PayType == PromotionPayType.Mixed) && item.IsDeductionBonus) ? item.DeductionBonus : 0;
                    }

                    // 活动状态
                    var currentDate = DateTime.Now;
                    if (item.StartTime > currentDate)
                    {
                        actItem.Status = 2; // 即将开始
                    }
                    else if (item.EndTime < currentDate)
                    {
                        actItem.Status = 3; // 已结束
                    }
                    else
                    {
                        actItem.Status = 1; // 进行中
                    }

                    resultList.Add(actItem);
                }
            }

            result.Data = resultList;
            return result;
        }
        #endregion
    }
}
