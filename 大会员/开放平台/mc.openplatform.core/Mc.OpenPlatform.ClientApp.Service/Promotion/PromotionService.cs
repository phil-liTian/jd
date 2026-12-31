using Mc.OpenPlatform.ClientApp.Code;
using Mc.OpenPlatform.ClientApp.ContractModel;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Activity;
using pr = Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Promotion;
using Mc.Promotion.Service.ContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.OpenPlatform.Enum.Event;

namespace Mc.OpenPlatform.ClientApp.Service.Promotion
{
    /// <summary>
    /// 活动优惠服务
    /// </summary>
    public class PromotionService
    {
        /// <summary>
        /// 活动优惠列表  一年无访问
        /// </summary>
        /// <returns></returns>
        public async Task<APIResponse<List<ContractModel.DTO.API.V1.Event.EventModel>>> GetEventList(long mallID, int sortField = 1, int pageIndex = 1, int pageSize = 10)
        {
            var result = new APIResponse<List<ContractModel.DTO.API.V1.Event.EventModel>>();
            if (mallID <= 0)
            {
                result.Code = (int)ClientCode.Fail;
                result.Message = ClientCode.Fail.Description();
                return result;
            }

            try
            {
                var listRes = await Mc.Promotion.Service.Client.APIClient.GetInstance.GetListAsync(new PromotionListRequest
                {
                    MallID = mallID,
                    SortField = sortField,
                    PageIndex = pageIndex,
                    PageSize = pageSize,
                });

                if (listRes.Code != (int)ClientCode.Success || listRes.Data == null)
                {
                    result.Code = (int)ClientCode.Fail;
                    result.Message = ClientCode.Fail.Description();
                    return result;
                }

                result.Code = (int)ClientCode.Success;
                result.Message = ClientCode.Success.Description();
                result.Data = listRes.Data.Select(x => new ContractModel.DTO.API.V1.Event.EventModel
                {
                    ID = x.ID,
                    Name = x.Name,
                    Photo = Mc.Web.Util.ImageUtility.GetPhotoByUrl(x.Photo),
                    SubTitle = x.SubTitle,
                    StartTime = x.StartTime,
                    EndTime = x.EndTime,
                    //PublishStartTime = x.PublishStartTime,
                    //PublishEndTime = x.PublishEndTime,
                    State = x.State
                }).ToList();
                return result;
            }
            catch (Exception ex)
            {
                result.Code = (int)ClientCode.Fail;
                result.Message = ClientCode.Fail.Description();
                return result;
            }
        }

        /// <summary>
        /// 活动优惠详情  一年无访问
        /// </summary>
        /// <returns></returns>
        public async Task<APIResponse<ContractModel.DTO.API.V1.Event.EventDetailModel>> GetEvent(long id, long mallID)
        {
            var result = new APIResponse<ContractModel.DTO.API.V1.Event.EventDetailModel>();
            if (id <= 0)
            {
                result.Code = (int)ClientCode.Fail;
                result.Message = ClientCode.Fail.Description();
                return result;
            }
            try
            {
                var detailRes = await Mc.Promotion.Service.Client.APIClient.GetInstance.GetAsync(new PromotionRequest
                {
                    ID = id,
                    MallID = mallID,
                });

                if (detailRes.Code != (int)ClientCode.Success || detailRes.Data == null)
                {
                    result.Code = (int)ClientCode.Fail;
                    result.Message = ClientCode.Fail.Description();
                    return result;
                }

                result.Code = (int)ClientCode.Success;
                result.Message = ClientCode.Success.Description();
                result.Data = new ContractModel.DTO.API.V1.Event.EventDetailModel
                {
                    ID = detailRes.Data.ID,
                    Name = detailRes.Data.Name,
                    Photo = Mc.Web.Util.ImageUtility.GetPhotoByUrl(detailRes.Data.Photo),
                    Article = detailRes.Data.Article,
                    Pact = detailRes.Data.Pact,
                    StartTime = detailRes.Data.StartTime,
                    EndTime = detailRes.Data.EndTime,
                };
                return result;
            }
            catch (Exception ex)
            {
                result.Code = (int)ClientCode.Fail;
                result.Message = ClientCode.Fail.Description();
                return result;
            }
        }

        #region 活动
        /// <summary>
        /// 活动分类列表  一天100次
        /// </summary>
        /// <returns></returns>
        public async Task<APIResponse<List<ActivityCategoryModel>>> GetActivityCategoryList(long mallID, long parentID = 0)
        {
            if (mallID <= 0)
                return ResponseBuilder.Create<List<ActivityCategoryModel>>(ClientCode.ParamsError);

            try
            {
                var listRes = await Mc.Promotion.Service.Client.APIClient.GetInstance.GetCategoryListAsync(new PromotionCategoryListRequest
                {
                    MallID = mallID,
                    UsedForType = Mc.Mall.Enum.PromotionUsedForType.Activity,
                    ParentID = parentID,
                });

                if (listRes.Code != (int)ClientCode.Success)
                    return ResponseBuilder.Create<List<ActivityCategoryModel>>(ClientCode.Fail);
                if (listRes.Data == null)
                    return ResponseBuilder.Create<List<ActivityCategoryModel>>(ClientCode.DataIsNull);

                var result = ResponseBuilder.Create<List<ActivityCategoryModel>>(ClientCode.Success);
                result.Data = listRes.Data.Select(x => new ActivityCategoryModel
                {
                    ActivityCategoryID = x.ID,
                    Name = x.Name,
                    TypeIcon = Mc.Web.Util.ImageUtility.GetPhotoByUrl(x.TypeIcon),
                }).ToList();
                return result;
            }
            catch (Exception ex)
            {
                return ResponseBuilder.Create<List<ActivityCategoryModel>>(ClientCode.Error);
            }
        }

        /// <summary>
        /// 活动列表  一天3000次
        /// </summary>
        /// <returns></returns>
        public async Task<APIResponse<List<ActivityModel>>> GetActivityList(long mallID, long? categoryID = null, long? subCategoryID = null, int sortField = 1, int pageIndex = 1, int pageSize = 10, EventStateType? state = null)
        {
            if (mallID <= 0)
                return ResponseBuilder.Create<List<ActivityModel>>(ClientCode.ParamsError);

            var proRequest = new PromotionListRequest
            {
                MallID = mallID,
                UsedForType = Mc.Mall.Enum.PromotionUsedForType.Activity,
                CategoryID = categoryID,
                SubCategoryID = subCategoryID,
                SortField = sortField,
                PageIndex = pageIndex,
                PageSize = pageSize,
            };

            if (state.HasValue)
                proRequest.State = (int)state.Value;
            var listRes = await Mc.Promotion.Service.Client.APIClient.GetInstance.GetListAsync(proRequest);

            if (listRes.Code != (int)ClientCode.Success)
                return ResponseBuilder.Create<List<ActivityModel>>(ClientCode.Fail);
            if (listRes.Data == null)
                return ResponseBuilder.Create<List<ActivityModel>>(ClientCode.DataIsNull);

            var result = ResponseBuilder.Create<List<ActivityModel>>(ClientCode.Success);
            result.Data = new List<ActivityModel>();
            foreach (var x in listRes.Data)
            {
                var model = new ActivityModel();
                model.ActivityID = x.ID;
                model.Name = x.Name;
                model.SubTitle = x.SubTitle;
                model.Photo = Mc.Web.Util.ImageUtility.GetPhotoByUrl(x.Photo);
                model.SubTitle = x.SubTitle;
                model.StartTime = x.StartTime;
                model.EndTime = x.EndTime;
                model.ShowStartTime = x.ShowStartTime;
                model.ShowEndTime = x.ShowEndTime;
                model.ActivityCategoryID = x.CategoryID;
                model.ActivitySubCategoryID = x.SubCategoryID;
                model.Rank = x.Rank;
                model.CreateTime = x.CreateTime;
                if (x.StartTime > DateTime.Now)//即将开始
                {
                    model.State = EventStateType.NoStart;
                }
                else if (x.EndTime < DateTime.Now)//已结束
                {
                    model.State = EventStateType.Over;
                }
                else
                {
                    model.State = EventStateType.InProgress; //进行中
                }
                result.Data.Add(model);
            }

            return result;
        }

        /// <summary>
        /// 活动详情  一天30000次
        /// </summary>
        /// <returns></returns>
        public async Task<APIResponse<ActivityDetailModel>> GetActivity(long id, long mallID)
        {
            if (id <= 0 || mallID <= 0)
                return ResponseBuilder.Create<ActivityDetailModel>(ClientCode.ParamsError);

            try
            {
                var detailRes = await Mc.Promotion.Service.Client.APIClient.GetInstance.GetAsync(new PromotionRequest
                {
                    ID = id,
                    MallID = mallID,
                });

                if (detailRes.Code != (int)ClientCode.Success)
                    return ResponseBuilder.Create<ActivityDetailModel>(ClientCode.Fail);
                if (detailRes.Data == null)
                    return ResponseBuilder.Create<ActivityDetailModel>(ClientCode.DataIsNull);

                var promotion = detailRes.Data;
                var result = ResponseBuilder.Create<ActivityDetailModel>(ClientCode.Success);
                result.Data = new ActivityDetailModel
                {
                    ActivityID = promotion.ID,
                    Name = promotion.Name,
                    SubTitle = promotion.SubTitle,
                    Photo = Mc.Web.Util.ImageUtility.GetPhotoByUrl(promotion.Photo),
                    Article = promotion.Article,
                    Pact = promotion.Pact,
                    StartTime = promotion.StartTime,
                    EndTime = promotion.EndTime,
                    Rank = promotion.Rank,
                    ActivityCategoryID = promotion.CategoryID,
                    ActivitySubCategoryID = promotion.SubCategoryID,
                    IsNeedSign = promotion.IsNeedSign,
                    IsAudit = promotion.IsAudit,
                    SignStartTime = promotion.SignStartTime,
                    SignEndTime = promotion.SignEndTime,
                    IsDeductionBonus = promotion.IsDeductionBonus,
                    DeductionBonus = promotion.DeductionBonus,
                    TotalCountLimit = promotion.TotalCountLimit,
                    IsBindMobile = promotion.IsBindMobile,
                    IsNeedCardType = promotion.IsNeedCardType,
                    IsAllCardType = promotion.IsAllCardType,
                    MallCardTypeName = promotion.MallCardTypeName,
                    MiniPageUrl = String.Format("https://m.mallcoo.cn/a/hui/{0}/activity/detailV2?id={1}", mallID, promotion.ID)

                };
                return result;
            }
            catch (Exception ex)
            {
                return ResponseBuilder.Create<ActivityDetailModel>(ClientCode.Error);
            }
        }
        #endregion

        #region 优惠
        /// <summary>
        /// 优惠分类列表  一天600次
        /// </summary>
        /// <returns></returns>
        public async Task<APIResponse<List<pr.PromotionCategoryModel>>> GetPromotionCategoryList(long mallID, long parentID = 0)
        {
            if (mallID <= 0)
                return ResponseBuilder.Create<List<pr.PromotionCategoryModel>>(ClientCode.ParamsError);

            try
            {
                var listRes = await Mc.Promotion.Service.Client.APIClient.GetInstance.GetCategoryListAsync(new PromotionCategoryListRequest
                {
                    MallID = mallID,
                    UsedForType = Mc.Mall.Enum.PromotionUsedForType.Promotion,
                    ParentID = parentID,
                });

                if (listRes.Code != (int)ClientCode.Success)
                    return ResponseBuilder.Create<List<pr.PromotionCategoryModel>>(ClientCode.Fail);
                if (listRes.Data == null)
                    return ResponseBuilder.Create<List<pr.PromotionCategoryModel>>(ClientCode.DataIsNull);

                var result = ResponseBuilder.Create<List<pr.PromotionCategoryModel>>(ClientCode.Success);
                result.Data = listRes.Data.Select(x => new pr.PromotionCategoryModel
                {
                    ActivityCategoryID = x.ID,
                    Name = x.Name,
                    TypeIcon = Mc.Web.Util.ImageUtility.GetPhotoByUrl(x.TypeIcon),
                }).ToList();
                return result;
            }
            catch (Exception ex)
            {
                return ResponseBuilder.Create<List<pr.PromotionCategoryModel>>(ClientCode.Error);
            }
        }

        /// <summary>
        /// 优惠列表  一天700次
        /// </summary>
        /// <returns></returns>
        public async Task<APIResponse<List<pr.PromotionModel>>> GetPromotionList(long mallID, long? categoryID = null, long? subCategoryID = null, int sortField = 1, int pageIndex = 1, int pageSize = 10, EventStateType? state = null)
        {
            if (mallID <= 0)
                return ResponseBuilder.Create<List<pr.PromotionModel>>(ClientCode.ParamsError);

            try
            {
                var proRequest = new PromotionListRequest
                {
                    MallID = mallID,
                    UsedForType = Mc.Mall.Enum.PromotionUsedForType.Promotion,
                    CategoryID = categoryID,
                    SubCategoryID = subCategoryID,
                    SortField = sortField,
                    PageIndex = pageIndex,
                    PageSize = pageSize,
                };
                if (state.HasValue)
                    proRequest.State = (int)state.Value;
                var listRes = await Mc.Promotion.Service.Client.APIClient.GetInstance.GetListAsync(proRequest);

                if (listRes.Code != (int)ClientCode.Success)
                    return ResponseBuilder.Create<List<pr.PromotionModel>>(ClientCode.Fail);
                if (listRes.Data == null)
                    return ResponseBuilder.Create<List<pr.PromotionModel>>(ClientCode.DataIsNull);

                var result = ResponseBuilder.Create<List<pr.PromotionModel>>(ClientCode.Success);
                result.Data = new List<pr.PromotionModel>();
                foreach (var x in listRes.Data)
                {
                    var model = new pr.PromotionModel();
                    model.PromotionID = x.ID;
                    model.Name = x.Name;
                    model.SubTitle = x.SubTitle;
                    model.Photo = Mc.Web.Util.ImageUtility.GetPhotoByUrl(x.Photo);
                    model.SubTitle = x.SubTitle;
                    model.StartTime = x.StartTime;
                    model.EndTime = x.EndTime;
                    model.PromotionCategoryID = x.CategoryID;
                    model.PromotionSubCategoryID = x.SubCategoryID;
                    model.Rank = x.Rank;
                    model.CreateTime = x.CreateTime;
                    if (x.StartTime > DateTime.Now)//即将开始
                    {
                        model.State = EventStateType.NoStart;
                    }
                    else if (x.EndTime < DateTime.Now)//已结束
                    {
                        model.State = EventStateType.Over;
                    }
                    else
                    {
                        model.State = EventStateType.InProgress; //进行中
                    }
                    result.Data.Add(model);
                }

                return result;
            }
            catch (Exception ex)
            {
                return ResponseBuilder.Create<List<pr.PromotionModel>>(ClientCode.Error);
            }
        }

        /// <summary>
        /// 优惠详情  一天5000次
        /// </summary>
        /// <returns></returns>
        public async Task<APIResponse<pr.PromotionDetailModel>> GetPromotion(long id, long mallID)
        {
            if (id <= 0 || mallID <= 0)
                return ResponseBuilder.Create<pr.PromotionDetailModel>(ClientCode.ParamsError);

            try
            {
                var detailRes = await Mc.Promotion.Service.Client.APIClient.GetInstance.GetAsync(new PromotionRequest
                {
                    ID = id,
                    MallID = mallID,
                });

                if (detailRes.Code != (int)ClientCode.Success)
                    return ResponseBuilder.Create<pr.PromotionDetailModel>(ClientCode.Fail);
                if (detailRes.Data == null)
                    return ResponseBuilder.Create<pr.PromotionDetailModel>(ClientCode.DataIsNull);

                List<pr.Promotion_Coupon> couponList = null;
                var promotion = detailRes.Data;
                if (promotion.RewardPlanList != null && promotion.RewardPlanList.Count > 0)
                {
                    var refidList = promotion.RewardPlanList.Select(x => x.RefID).ToList();

                    var cruleListRequest = new Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon.GetCouponRuleList_LappParam() { MallID = mallID, UserID = 0, PICMIDList = refidList };
                    var cruleListRes = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetCouponRuleList_LappAsync(cruleListRequest);

                    //var cruleListRes = await Mc.CardVoucher.Service.Client.APIClient.GetInstance.GetCouponRuleList_Lapp(mallID, 0, refidList);
                    if (cruleListRes.Code == Mc.Coupon.API.ClientCode.APIClientCode.Success && cruleListRes.Data != null)
                    {
                        couponList = new List<pr.Promotion_Coupon>();
                        var cruleList = cruleListRes.Data.GetCouponRuleList_LappOutList;
                        foreach (var rule in cruleList)
                        {
                            pr.Promotion_Coupon pro_coupon = new pr.Promotion_Coupon
                            {
                                CouponType = (int)rule.Type,
                                CouponName = rule.Name,
                                //IsFixedDate = rule.IsFixedDate,
                                //FixedDateBegin = rule.FixedDateBegin,
                                //FixedDateEnd = rule.FixedDateEnd,
                                //DelayEffectiveDays = rule.DelayEffectiveDays,
                                //EffectiveDays = rule.EffectiveDays,
                            };
                            couponList.Add(pro_coupon);
                        }
                    }
                }

                var result = ResponseBuilder.Create<pr.PromotionDetailModel>(ClientCode.Success);
                result.Data = new pr.PromotionDetailModel
                {
                    PromotionID = promotion.ID,
                    Name = promotion.Name,
                    SubTitle = promotion.SubTitle,
                    Photo = Mc.Web.Util.ImageUtility.GetPhotoByUrl(promotion.Photo),
                    Article = promotion.Article,
                    Pact = promotion.Pact,
                    StartTime = promotion.StartTime,
                    EndTime = promotion.EndTime,
                    Rank = promotion.Rank,
                    PromotionCategoryID = promotion.CategoryID,
                    PromotionSubCategoryID = promotion.SubCategoryID,
                    CouponList = couponList,
                    MiniPageUrl = String.Format("https://m.mallcoo.cn/a/hui/{0}/promotion/detail?id={1}", mallID, promotion.ID)
                };
                return result;
            }
            catch (Exception ex)
            {
                return ResponseBuilder.Create<pr.PromotionDetailModel>(ClientCode.Error);
            }
        }
        #endregion
    }
}
