using Mc.Mall.ClientApp.Repository;
using Mc.Mall.ClientApp.Service.ContractModel;
using Mc.Mall.Code;
using Mc.Mall.Entity;
using PromotionCategory = Mc.Mall.ClientApp.ActivityEntity.PromotionCategory;
//using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Promotion = Mc.Mall.ClientApp.ActivityEntity.Promotion;

namespace Mc.Mall.ClientApp.Service
{
    /// <summary>
    /// IFS定制
    /// </summary>
    public class IFSActivityService
    {
        #region 仓储
        /// <summary>
        /// 活动、优惠
        /// </summary>
        private readonly PromotionRepo promotionRepo;
        /// <summary>
        /// 场次
        /// </summary>
        private readonly PromotionSessionRepo promotionSessionRepo;
        /// <summary>
        /// 分类
        /// </summary>
        private readonly PromotionCategoryRepo promotionCategoryRepo;

        public IFSActivityService(PromotionRepo promotionRepo, PromotionSessionRepo promotionSessionRepo,
            PromotionCategoryRepo promotionCategoryRepo)
        {
            this.promotionRepo = promotionRepo;
            this.promotionSessionRepo = promotionSessionRepo;
            this.promotionCategoryRepo = promotionCategoryRepo;

        }
        #endregion

        #region 查询活动列表
        /// <summary>
        /// 查询活动列表【进行中、即将开始】
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<IFSActivityResponse> GetActivityList(IFSActivityListRquest request)
        {
            var result = new IFSActivityResponse();

            #region 判断入参 
            if (request == null || request.MallID < 1 || request.DataType < 1 || request.DataType > 2)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            #endregion

            #region 查询数据
            var promotionList = await promotionRepo.GetIFSActivityList(mallID: request.MallID, usedForType: request.Type, 
                                                    categoryID: request.CategoryID, subCategoryID: request.SubCategoryID, 
                                                    dataType: request.DataType,orderField: request.OrderField,
                                                    timeType:request.TimeType,isNeddSign:request.isNeedSign,
                                                    startDate:request.StartDate,endDate:request.EndDate,
                                                    pageIndex: request.pageIndex, pageSize: request.pageSize);
            if (promotionList == null || promotionList.Count == 0)
            {
                result.Code = CodeEnum.Success.GetValue();
                result.Message = CodeEnum.Success.GetDesc();
                return result;
            }
            #endregion

            #region 查询场次数据
            var activityIdList = promotionList.Select(o => o.ID).ToList();
            var sessionList = await promotionSessionRepo.GetIFSSessionList(mallID: request.MallID, activityIdList: activityIdList);
            #endregion

            #region 拼接数据
            result.Data = CombindIFSActivityData(activityList:promotionList,sessionList:sessionList,dataType:request.DataType);
            #endregion

            return result;
        }
        #endregion

        #region 拼接数据
        private IFSActivityListModel CombindIFSActivityData(List<Mc.Mall.ClientApp.ActivityEntity.Promotion> activityList,List<PromotionSession> sessionList,int dataType)        
        {
            var resultData = new IFSActivityListModel();
            resultData.ActivityList = new List<IFSActivityModel>();
            IFSActivityModel model;
            foreach (var item in activityList)
            {
                model = new IFSActivityModel();
                model.CategoryID = item.CategoryID.Value;
                model.CategoryName = item.CategoryName;
                model.ID = item.ID;
                model.IsHideSignCount = item.IsHideSignCount;
                model.IsNeedSign = item.IsNeedSign;
                model.MallID = item.MallID;
                model.Name = item.Name;
                model.Photo = item.Photo;
                model.SessionType = item.SessionType;
                model.StartTime = item.StartTime;
                model.EndTime = item.EndTime;
                model.DataType = dataType;
                model.Version = item.Version >= 2 ? 2 : 1;
                model.SubTitle = item.SubTitle;
                model.PhotoSmall = item.PhotoForList;
                model.MidPhotoForList = item.MidPhotoForList;
                if (item.IsNeedSign)
                {
                    model.SignStartTime = item.SignStartTime.Value;
                    model.SignEndTime = item.SignEndTime.Value;
                    model.RemainingCount = 0;
                    model.TotalCount = 0;
                    try
                    {
                        model.PayType = (int)item.PayType;
                        model.PayAmount = item.PayAmount;
                        model.PayBonus = item.DeductionBonus;
                    }
                    catch
                    {

                    }
                    if (sessionList != null && sessionList.Count > 0)
                    {
                        var totalSessionList = sessionList.FindAll(x => x.PromotionID == item.ID);
                        if(totalSessionList != null && totalSessionList.Count > 0)
                        {
                            model.TotalCount = totalSessionList.Sum(o => o.TotalCount);
                        }
                        var effectSessionList = sessionList.FindAll(x => x.PromotionID == item.ID && x.SessionEndTime > DateTime.Now);
                        if (effectSessionList != null && effectSessionList.Count > 0)
                        {
                            model.RemainingCount = effectSessionList.Sum(o => o.RemainCount);
                        }
                        var invalidSessionList = sessionList.FindAll(x => x.PromotionID == item.ID && x.SessionEndTime < DateTime.Now);
                        if(invalidSessionList !=null && invalidSessionList.Count >0)
                        {
                            model.ExpireCount = invalidSessionList.Sum(o => o.RemainCount);
                        }
                    }
                }
                else
                {
                    
                    if(dataType == 1)
                    {
                        // 即将开始
                        model.SignStartTime = item.StartTime;
                    }
                }
                resultData.ActivityList.Add(model);
            }

            return resultData;
        }
        #endregion

        #region 优惠活动列表
        /// <summary>
        /// 优惠活动列表
        /// </summary>
        /// <param name="request">入参</param>
        /// <returns></returns>
        public async Task<IFSPromotionResponse> GetPromotionList(IFSPromotionListRquest request)
        {
            var result = new IFSPromotionResponse();

            #region 判断入参 
            if (request == null || request.MallID < 1 )
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            #endregion

            #region 查询数据
            var promotionList = await promotionRepo.GetIFSPromotionList(mallID: request.MallID,categoryID: request.CategoryID, 
                                                                        subCategoryID: request.SubCategoryID,orderField: request.OrderField,
                                                                        pageIndex: request.pageIndex,pageSize: request.pageSize);
            if (promotionList == null || promotionList.Count == 0)
            {
                result.Code = CodeEnum.Success.GetValue();
                result.Message = CodeEnum.Success.GetDesc();
                return result;
            }
            #endregion

            #region 拼接数据
            result.Data = await CombindPromotionList(list: promotionList, mallID: request.MallID);             
            #endregion

            return result;
        }
        #endregion

        #region  拼接优惠数据
        private async Task<IFSPromotionListModel> CombindPromotionList(List<Mc.Mall.ClientApp.ActivityEntity.Promotion> list,long mallID)
        {
            var couponOverList = new List<IFSCouponModel>();
            var result = new IFSPromotionListModel();
            result.PromotionList = new List<IFSPromotionModel>();
            var refidList = new List<long>();
            foreach(var item in list)
            {
                if(item.RewardPlanList!=null && item.RewardPlanList.Count > 0)
                {
                    // 优惠只有券  所以无须判断
                    refidList.AddRange(item.RewardPlanList.Select(o =>o.RefID).ToList());
                }
            }
            if(refidList.Count >0)
            {
                try
                {
                    var couponResult = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetCouponRuleList_LappAsync(new Coupon.API.ContractModel.DTO.V1.QueryCoupon.GetCouponRuleList_LappParam
                    {
                        MallID = mallID,
                        PICMIDList = refidList
                    });
                    if (couponResult.Code == Coupon.API.ClientCode.APIClientCode.Success && 
                        couponResult.Data.GetCouponRuleList_LappOutList!=null &&
                        couponResult.Data.GetCouponRuleList_LappOutList.Count > 0)
                    {
                        couponOverList = couponResult.Data.GetCouponRuleList_LappOutList.Select(o => new IFSCouponModel
                        {
                            PICMID = o.PICMID,
                            StoreOverGount = o.StoreOverGount
                        }).ToList();
                    }
                }
                catch
                {

                }
            }

            IFSPromotionModel model;
            var totalCount = 0;
            foreach (var item in list)
            {
                totalCount = 0;
                model = new IFSPromotionModel();
                model.ID = item.ID;
                model.MallID = item.MallID;
                model.Name = item.Name;
                model.Photo = item.Photo;
                if(item.RewardPlanList!=null && item.RewardPlanList.Count > 0 && couponOverList.Count > 0)
                {
                    foreach(var itemChild in item.RewardPlanList)
                    {
                        var findEn = couponOverList.Find(x => x.PICMID == itemChild.RefID);
                        if(findEn!=null && findEn.StoreOverGount>0)
                        {
                            totalCount += findEn.StoreOverGount;
                        }
                    }
                }
                model.RemainingCount = totalCount;
                result.PromotionList.Add(model);
            }

            return result;
        }
        #endregion

        #region 根据ID查询活动-优惠
        public async Task<InformationResponse> GetInformation(InformationRequest request)
        {
            var result = new InformationResponse();
            var model = new InformationModel();
            if (request.MallID < 1 || request.PromotionID < 1)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            var entity =await promotionRepo.GetByID(id: request.PromotionID, mallID: request.PromotionID);
            if(entity == null || entity.ID < 1)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = "商场与活动不匹配";
                return result;
            }
            model.Name = entity.Name;
            model.Status = entity.Status.GetValue();
            return result;
        }
        #endregion
    }
}
