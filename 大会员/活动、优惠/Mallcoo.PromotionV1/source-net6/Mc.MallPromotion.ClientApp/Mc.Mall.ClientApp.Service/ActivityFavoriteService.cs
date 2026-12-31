using Mc.Mall.ClientApp.ActivityEntity;
using Mc.Mall.ClientApp.Repository;
using Mc.Mall.ClientApp.Service.CacheUtil;
using Mc.Mall.ClientApp.Service.ContractModel;
using Mc.Mall.ClientApp.Service.ContractModel.Activity;
using Mc.Mall.Code;
using Mc.Mall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Promotion = Mc.Mall.ClientApp.ActivityEntity.Promotion;
using ActivityInfo = Mc.Mall.Entity.ActivityInfo;

namespace Mc.Mall.ClientApp.Service
{
    /// <summary>
    /// 活动收藏服务
    /// </summary>
    public class ActivityFavoriteService
    {
        #region 构造
        private readonly ActivityFavoriteRepo activityFavoriteRepo;
        private readonly ActivityFavoriteCancelLogRepo activityFavoriteCancelLogRepo;
        private readonly PromotionRepo promotionRepo;
        private readonly ActivityInfoRepo activityInfoRepo;

        public ActivityFavoriteService(ActivityFavoriteRepo activityFavoriteRepo, ActivityFavoriteCancelLogRepo activityFavoriteCancelLogRepo,
            PromotionRepo promotionRepo, ActivityInfoRepo activityInfoRepo)
        {
            this.activityFavoriteRepo = activityFavoriteRepo;
            this.activityFavoriteCancelLogRepo = activityFavoriteCancelLogRepo;
            this.promotionRepo = promotionRepo;
            this.activityInfoRepo = activityInfoRepo;
        }
        #endregion

        /// <summary>香港置地收藏列表，按收藏时间分页，不使用原收藏缓存。</summary>
        public async Task<GetXgzdFavoriteListResponse> GetxgzdFavoriteList(GetActivityFavoriteListRequest request, long userId)
        {
            var result = new GetXgzdFavoriteListResponse { Data = new List<XgzdFavoriteItem>() };
            if (request == null || request.MallID <= 0 || userId <= 0)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            var pageIndex = request.PageIndex < 1 ? 1 : request.PageIndex;
            var pageSize = request.PageSize < 1 ? 10 : Math.Min(request.PageSize, 100);
            var page = await activityFavoriteRepo.GetXgzdFavoritePage(userId, request.MallID, pageIndex, pageSize);
            var now = DateTime.Now;
            result.Data = page.Items.Select(x => BuildXgzdFavoriteItem(x.Activity, x.FavoriteTime, now)).ToList();
            if (result.Data.Count > 0)
            {
                var actInfoList = await activityInfoRepo.GetListByActList(actIdList: result.Data.Select(x => x.ID).ToList());
                FillFavoriteLabels(result.Data, actInfoList);
            }
            result.TotalCount = page.TotalCount;
            result.Code = CodeEnum.Success.GetValue();
            result.Message = CodeEnum.Success.GetDesc();
            return result;
        }

        #region 收藏活动
        /// <summary>
        /// 收藏活动
        /// </summary>
        /// <param name="request">收藏请求</param>
        /// <param name="userId">用户ID</param>
        /// <returns></returns>
        public async Task<ActivityFavoriteResponse> AddFavorite(ActivityFavoriteRequest request, long userId)
        {
            var result = new ActivityFavoriteResponse();
            if (request == null || request.MallID <= 0 || request.ActivityID <= 0)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            // 查询是否已收藏
            var isFavorited = await activityFavoriteRepo.IsFavorited(userId, request.ActivityID, request.MallID);
            if (isFavorited)
            {
                result.Code = CodeEnum.Error.GetValue();
                result.Message = "活动已收藏";
                return result;
            }

            // 插入收藏记录
            await activityFavoriteRepo.Add(new ActivityFavorite
            {
                MallID = request.MallID,
                UserID = userId,
                ActivityID = request.ActivityID,
                ActivityName = request.ActivityName
            });

            result.Code = CodeEnum.Success.GetValue();
            result.Message = CodeEnum.Success.GetDesc();
            return result;
        }
        #endregion

        #region 取消收藏活动
        /// <summary>
        /// 取消收藏活动
        /// </summary>
        /// <param name="request">取消收藏请求</param>
        /// <param name="userId">用户ID</param>
        /// <returns></returns>
        public async Task<CancelActivityFavoriteResponse> CancelFavorite(CancelActivityFavoriteRequest request, long userId)
        {
            var result = new CancelActivityFavoriteResponse();
            if (request == null || request.MallID <= 0 || request.ActivityID <= 0)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            // 查询收藏记录是否存在
            var isFavorited = await activityFavoriteRepo.IsFavorited(userId, request.ActivityID, request.MallID);
            if (!isFavorited)
            {
                result.Code = CodeEnum.Error.GetValue();
                result.Message = "活动已取消收藏";
                return result;
            }

            // 删除收藏记录
            await activityFavoriteRepo.Delete(userId, request.ActivityID, request.MallID);

            // 新增取消收藏日志
            await activityFavoriteCancelLogRepo.Add(new ActivityFavoriteCancelLog
            {
                MallID = request.MallID,
                UserID = userId,
                ActivityID = request.ActivityID
            });

            result.Code = CodeEnum.Success.GetValue();
            result.Message = CodeEnum.Success.GetDesc();
            return result;
        }
        #endregion

        #region 获取收藏列表
        /// <summary>
        /// 获取用户收藏的活动列表
        /// </summary>
        /// <param name="request">收藏列表请求</param>
        /// <param name="userId">用户ID</param>
        /// <returns></returns>
        public async Task<GetActivityFavoriteListResponse> GetFavoriteList(GetActivityFavoriteListRequest request, long userId)
        {
            var result = new GetActivityFavoriteListResponse();
            if (request == null || request.MallID <= 0)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            if (request.PageIndex < 1) request.PageIndex = 1;
            if (request.PageSize < 1) request.PageSize = 10;

            return await HuiLocalCache<GetActivityFavoriteListResponse>.Instance().GetCache(
                $"{userId}_{request.MallID}_{request.PageIndex}_{request.PageSize}_GetFavoriteList",
                async () => await GetFavoriteListData(request, userId),
                seconds: 30);
        }

        /// <summary>
        /// 获取收藏列表实际数据
        /// </summary>
        private async Task<GetActivityFavoriteListResponse> GetFavoriteListData(GetActivityFavoriteListRequest request, long userId)
        {
            var result = new GetActivityFavoriteListResponse();

            // 第一步：不分页查询用户所有收藏数据，获取活动ID集合
            var allFavoriteList = await activityFavoriteRepo.GetAllList(userId, request.MallID);
            if (allFavoriteList == null || allFavoriteList.Count == 0)
            {
                result.Data = new List<PromotionLModel>();
                result.TotalCount = 0;
                result.Code = CodeEnum.Success.GetValue();
                result.Message = CodeEnum.Success.GetDesc();
                return result;
            }

            var activityIdList = allFavoriteList.Select(o => o.ActivityID).Distinct().ToList();

            // 第二步：通过活动ID集合查询状态正常的活动数据总数
            result.TotalCount = await promotionRepo.GetFavoriteActivityCount(activityIdList);

            // 第三步：分页查询活动数据（状态正常，_id倒序）
            var promotionList = await promotionRepo.GetFavoriteActivityList(activityIdList, request.PageIndex, request.PageSize);

            var resultList = new List<PromotionLModel>();
            if (promotionList != null && promotionList.Count > 0)
            {
                // 查询标签数据
                var actInfoList = await activityInfoRepo.GetListByActList(actIdList: promotionList.Select(o => o.ID).ToList());

                foreach (var item in promotionList)
                {
                    // 计算活动状态
                    int status;
                    var currentDate = DateTime.Now;
                    if (item.StartTime > currentDate)
                        status = 2; // 即将开始
                    else if (item.EndTime < currentDate)
                        status = 3; // 已结束
                    else
                        status = 1; // 进行中

                    // 报名中的活动即使活动未开始也显示进行中
                    if (item.UsedForType == PromotionUsedForType.Activity && status == 2
                        && item.IsNeedSign && item.SignStartTime.HasValue && item.SignStartTime.Value < currentDate
                        && item.SignEndTime.HasValue && item.SignEndTime.Value > currentDate)
                    {
                        status = 1;
                    }

                    var model = new PromotionLModel { Status = status };
                    FillFavoriteModel(model, item);
                    resultList.Add(model);
                }
                FillFavoriteLabels(resultList, actInfoList);
            }

            result.Data = resultList;
            result.Code = CodeEnum.Success.GetValue();
            result.Message = CodeEnum.Success.GetDesc();
            return result;
        }

        /// <summary>新旧收藏列表沿用原活动标签规则。</summary>
        private static void FillFavoriteLabels(IEnumerable<PromotionLModel> models, List<ActivityInfo> actInfoList)
        {
            foreach (var model in models)
            {
                var actInfoItem = actInfoList?.Find(x => x.ActID == model.ID);
                model.ActLabels = actInfoItem != null && actInfoItem.ID > 0 && actInfoItem.ActLabelList != null
                    ? actInfoItem.ActLabelList.OrderByDescending(x => x.Sort).Select(x => x.Title).Take(3).ToList()
                    : new List<string>();
            }
        }

        /// <summary>新旧收藏卡片复用原字段组装，状态和标签由各自流程设置。</summary>
        private static void FillFavoriteModel(PromotionLModel model, Promotion item)
        {
            model.ID = item.ID;
            model.MallID = item.MallID;
            model.Name = item.Name;
            model.SubTitle = item.SubTitle;
            model.Photo = item.Photo;
            model.PhotoSmall = item.PhotoForList;
            model.HeadImage = item.Photo;
            model.StartTime = item.StartTime;
            model.EndTime = item.EndTime;
            model.Version = item.Version >= 2 ? 2 : 1;
            model.CategoryID = item.CategoryID.HasValue ? item.CategoryID.Value : 0;
            model.CategoryName = item.CategoryName;
            model.SubCategoryID = item.SubCategoryID.HasValue ? item.SubCategoryID.Value : 0;
            model.SubCategoryName = item.SubCategoryName;
            model.Rank = item.Rank;
            model.PublishTime = item.CreateTime;
            model.IsNeedSignUp = item.IsNeedSign;
            model.IsAudit = item.IsAudit;
            model.IsHideSignCount = item.IsHideSignCount;
            model.PayAmount = (item.PayType == PromotionPayType.AllMoney || item.PayType == PromotionPayType.Mixed) ? item.PayAmount : 0;
            model.PayBonus = ((item.PayType == PromotionPayType.AllBonus || item.PayType == PromotionPayType.Mixed) && item.IsDeductionBonus) ? item.DeductionBonus : 0;
            model.IsShopActivity = (item.IsMerchantCreation && item.ShopID > 0);
            model.IsCardTypeLimit = item.IsNeedCardType;
            model.CardName = (item.UsedForType == PromotionUsedForType.Promotion && item.IsNeedCardType && item.MemberLimit != null && item.MemberLimit.LimitType == 1) ? (item.MemberLimit.MallCardTypeName.EndsWith(",") ? item.MemberLimit.MallCardTypeName.Substring(0, item.MemberLimit.MallCardTypeName.Length - 1) : item.MemberLimit.MallCardTypeName) : "";
            model.ActAddress = item.ActAddress;
        }

        private static XgzdFavoriteItem BuildXgzdFavoriteItem(Promotion entity, DateTime favoriteTime, DateTime now)
        {
            var model = new XgzdFavoriteItem
            {
                Status = entity.StartTime > now ? 2 : entity.EndTime < now ? 3 : 1,
                IsOffShelf = entity.Status == Status.Freezed,
                FavoriteTime = favoriteTime,
                ActSelLabels = entity.ActFilterList?.OrderByDescending(x => x.Sort).Select(x => x.Title).ToList() ?? new List<string>(),
                UserIdentityList = UserIdentity.GetTitles(entity.UserIdentityList)
            };
            FillFavoriteModel(model, entity);
            return model;
        }

        #endregion
    }
}
