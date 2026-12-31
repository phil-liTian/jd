using Mc.Mall.Entity;
using Mc.Mall.Enum;
using Mc.Promotion.Code;
using Mc.Promotion.MPAPI.ContractModel;
using Mc.Promotion.MPAPI.ContractModel.Request_Model;
using Mc.Promotion.MPAPI.ContractModel.Response_Model;
using Mc.Promotion.MPAPI.ContractModel.Response_Model.Model;
using Mc.Promotion.MPAPI.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SPEntity = Mc.Mall.Entity;

namespace Mc.Promotion.MPAPI.Service
{
    /// <summary>
    /// 活动
    /// </summary>
    public class ActivityService
    {
        #region 构造
        private readonly PromotionRepo promotionRepo;
        private readonly ActivityCategoryRepo activityCategoryRepo;
        private readonly ActivitySessionRepo activitySessionRepo;
        private readonly AutoIncrementedRepo autoIncrementedRepo;
        /// <summary>
        /// 构造
        /// </summary>
        public ActivityService(PromotionRepo promotionRepo, ActivityCategoryRepo activityCategoryRepo, ActivitySessionRepo activitySessionRepo,
            AutoIncrementedRepo autoIncrementedRepo)
        {
            this.promotionRepo = promotionRepo;
            this.activityCategoryRepo = activityCategoryRepo;
            this.activitySessionRepo = activitySessionRepo;
            this.autoIncrementedRepo = autoIncrementedRepo;
        }
        #endregion

        #region 查询活动列表
        /// <summary>
        /// 查询活动列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<MPResponse<GetActivityListResponse>> GetActivityList(GetActivityListRequest request)
        {
            var result = new MPResponse<GetActivityListResponse>();
            if (request == null || request.MallID < 1 || request.ShopID < 1)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = "参数错误";
                return result;
            }
            var model = new GetActivityListResponse();
            model.DataList = new List<GetActivityListModel>();
            var tupleItem = await promotionRepo.GetActivityList(request: request, promotionUsedForType: Mall.Enum.PromotionUsedForType.Activity);
            model.TotalCount = tupleItem.Item2;
            if (tupleItem.Item1 != null && tupleItem.Item1.Count > 0)
            {
                foreach(var item in tupleItem.Item1)
                {
                    model.DataList.Add(ChangeGetActivityListModel(item));
                }
                var lastEn = tupleItem.Item1.LastOrDefault() ?? new SPEntity.Promotion() ;
                model.PageID = lastEn.ID;
            }

            result.Data = model;
            return result;
        }
        #endregion

        #region 活动删除
        /// <summary>
        /// 活动删除
        /// </summary>
        /// <param name="request">入参</param>
        /// <returns></returns>
        public async Task<MPResponse> DelActivity(DelActivityRequest request,string userName,long userID)
        {
            var result = new MPResponse();
            if(request == null || request.ActID < 1 || request.MallID < 1 || request.ShopID < 1)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = "参数错误";
                return result;
            }
            var actEntity = await promotionRepo.GetAsync(request.ActID);
            if(actEntity == null || actEntity.ID < 1 || actEntity.UsedForType != PromotionUsedForType.Activity)
            {
                result.Code = CodeEnum.DataIsNull.GetValue();
                result.Message = "活动不存在";
                return result;
            }
            if(actEntity.MallID != request.MallID || actEntity.ShopID != request.ShopID)
            {
                result.Code = CodeEnum.DataIsNull.GetValue();
                result.Message = "活动不属于当前商户";
                return result;
            }
            var isSuccess = await promotionRepo.DelAct(actID: request.ActID, userID: userID, userName: userName);
            if (!isSuccess)
            {
                result.Code = CodeEnum.DataIsNull.GetValue();
                result.Message = "活动删除失败,请稍后再试";
                return result;
            }

            #region 活动删除后场次库存回滚

            var sessionList = await activitySessionRepo.GetActivitySessionList(actID: request.ActID, mallID: request.MallID);
            if(sessionList!=null && sessionList.Count > 0)
            {
                var quantity = sessionList.Sum(x => x.RemainCount);
                if(quantity > 0)
                {
                    await ResetCoupon(actEntity, userID, userName);
                }
            }

            #endregion

            return result;
        }
        #endregion

        #region 查询活动详细
        /// <summary>
        /// 查询活动详细
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<MPResponse<GetActInfoResponse>> GetActInfo(GetActInfoRequest request)
        {
            var result = new MPResponse<GetActInfoResponse>();
            if (request == null || request.MallID < 1 || request.ShopID < 1)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = "参数错误";
                return result;
            }
            var actEntity = await promotionRepo.GetAsync(request.ActID);
            if(actEntity == null || actEntity.ID < 1)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = "活动不存在";
                return result;
            }
            if(actEntity.MallID != request.MallID || actEntity.ShopID != request.ShopID)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = "活动与商场或商家不匹配";
                return result;
            }
            // 获取场次信息
            var sessions = await activitySessionRepo.GetActivitySessionList(actID: request.ActID, mallID: request.MallID);

            result.Data = await ChangePromotion(actEntity,sessions);

            return result;
        }
        #endregion

        #region 上线
        /// <summary>
        /// 上线活动
        /// </summary>
        /// <param name="reqeust"></param>
        /// <returns></returns>
        public async Task<MPResponse<bool>> OnLineActivity(MerchantStatusRequest reqeust)
        {
            var result = new MPResponse<bool>();
            var categoryEn = await activityCategoryRepo.GetByMallID(mallID: reqeust.MallID, promotionUsedForType: PromotionUsedForType.Activity);
            if(categoryEn == null || categoryEn.ID < 1)
            {
                result.Code = CodeEnum.DataIsNull.GetValue();
                result.Message = "请先配置活动分类信息";
                return result;
            }
            MerchantReviewStatus status = MerchantReviewStatus.OnLine;
            if(categoryEn.IsSupportMerchantCreation && categoryEn.IsOpenMerchantReview)
            {
                status = MerchantReviewStatus.UnAudited;
            }

            result.Data = await promotionRepo.OnLineActivity(reqeust, status);
            return result;
        }
        #endregion

        #region 下线
        /// <summary>
        /// 下线
        /// </summary>
        /// <param name="reqeust"></param>
        /// <returns></returns>
        public async Task<MPResponse<bool>> OffLineActivity(MerchantStatusRequest reqeust)
        {
            var result = new MPResponse<bool>();
            result.Data = await promotionRepo.OffLineActivity(reqeust);
            return result;
        }
        #endregion

        #region 信息保存
        /// <summary>
        /// 活动信息保存
        /// </summary>
        /// <param name="request"></param>
        /// <param name="mallName"></param>
        /// <param name="shopName"></param>
        /// <param name="userID"></param>
        /// <param name="userName"></param>
        /// <returns></returns>
        public async Task<MPResponse<long>> ActivityRegister(RegisterActivityRequest request, string mallName, string shopName, long userID, string userName)
        {
            var result = new MPResponse<long>();
            if (request == null || request.MallID < 1 || request.ShopID < 1 || string.IsNullOrEmpty(request.Name) || request.CategoryID < 1 ||
                string.IsNullOrEmpty(request.Photo) || string.IsNullOrEmpty(request.Article) || string.IsNullOrEmpty(request.Pact))
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            if(request.SessionList != null && request.SessionList.Count > 0)
            {
                if(request.SessionType == PromotionSessionType.Cycle || request.SessionType == PromotionSessionType.Single)
                {
                    if(request.SessionList.Count != 1)
                    {
                        result.Code = 8008;
                        result.Message = "周期性与单场次活动有且只有一个场次";
                        return result;
                    }
                }
                var isReturn = false;
                foreach(var item in request.SessionList)
                {

                    if(string.IsNullOrEmpty(item.SessionStartDate) || string.IsNullOrEmpty(item.SessionEndDate) ||
                        string.IsNullOrEmpty(item.SessionStartTime) || string.IsNullOrEmpty(item.SessionEndTime))
                    {
                        isReturn = true;
                        break;
                    }
                    if(string.IsNullOrEmpty(item.EnterStartTime) || string.IsNullOrEmpty(item.EnterEndTime))
                    {
                        if (request.SessionType == PromotionSessionType.Cycle)
                        {
                            item.EnterStartTime = item.SessionStartTime;
                            item.EnterEndTime = item.SessionEndTime;
                        }
                        else
                        {
                            isReturn = true;
                        }
                    }
                }
                if (isReturn)
                {
                    result.Code = 8008;
                    result.Message = "请输入正确的场次数据";
                    return result;
                }
            }
            // 查询活动类型下商户设置
            var categoryEn = await activityCategoryRepo.GetByMallID(request.MallID,PromotionUsedForType.Activity);
            if(categoryEn == null || categoryEn.ID < 1)
            {
                result.Code = 8008;
                result.Message = "请先增加活动分类";
                return result;
            }

            #region 转换数据
            MerchantReviewStatus merchantReviewStatus = MerchantReviewStatus.None;
            if (request.IsStaging)
            {
                merchantReviewStatus = MerchantReviewStatus.Staging;
            }
            else
            {
                merchantReviewStatus = MerchantReviewStatus.OffLine;
            }
            var model = ChangeModelToActivity(request: request, mallName: mallName, shopName: shopName, userID: userID, userName: userName,
                isNeedMerchantReview: categoryEn.IsOpenMerchantReview, merchantReviewStatus: merchantReviewStatus);
            #endregion

            if (request.ActID > 0)
            {
                var currentActivityEn = await promotionRepo.GetAsync(request.ActID);
                if (currentActivityEn.MerchantReviewStatus != MerchantReviewStatus.Staging)
                {
                    if (currentActivityEn.IsNeedSign != request.IsNeedSign)
                    {
                        result.Code = 8008;
                        result.Message = "是否报名不能被修改";
                        return result;
                    }
                }

                if (merchantReviewStatus != MerchantReviewStatus.Staging)
                {
                    var declareResult = await DeclareCoupon(request: request, activityEn: currentActivityEn);
                    if (declareResult.Code != 1)
                    {
                        result.Code = declareResult.Code;
                        result.Message = declareResult.Message;
                        return result;
                    }

                    // 是否存在已报名被删除数据
                    if (model.IsNeedSign)
                    {
                        if(request.SessionList == null || request.SessionList.Count< 1)
                        {
                            result.Code = 8008;
                            result.Message = "请填写场次信息";
                            return result;
                        }
                        var delModifySessionList = request.SessionList.FindAll(x => x.SessionID > 0 && x.IsDelete == true).ToList();
                        if(delModifySessionList!=null && delModifySessionList.Count > 0)
                        {
                            var delModifySessionIDList = delModifySessionList.Select(o => o.SessionID).ToList();
                            var delSessionList = await activitySessionRepo.DelSessionList(delModifySessionIDList);
                            if (delSessionList!=null && delSessionList.Count > 0)
                            {
                                var isExists = delSessionList.Exists(x => x.TotalCount != x.RemainCount);
                                if (isExists)
                                {
                                    result.Code = 8008;
                                    result.Message = "已报名的场次不能被删除";
                                    return result;
                                }
                            }
                        }
                    }

                }

                if (currentActivityEn.IsNeedSign)
                {
                    if (request.IsNeedSign)
                    {
                        var sessionCouponResult = await SessionCouponResult(request, mallName, request.ActID, userID: userID, userName: userName,
                                                                           rewardPlan: (currentActivityEn.RewardPlanList != null && currentActivityEn.RewardPlanList.Count == 1) ? currentActivityEn.RewardPlanList[0] : null,
                                                                           activityEn: currentActivityEn);
                        if (sessionCouponResult.Code == 1)
                        {
                            await promotionRepo.ModifyActivityInfo(model);
                        }
                        else
                        {
                            result.Code = sessionCouponResult.Code;
                            result.Message = sessionCouponResult.Message;
                            return result;
                        }
                    }
                    else
                    {
                        // 清理场次数据
                        await activitySessionRepo.DelAllSession(request.ActID);
                        await promotionRepo.ModifyActivityInfo(model);
                    }
                }
                else
                {
                    if (!request.IsNeedSign)
                        await promotionRepo.ModifyActivityInfo(model);
                    else
                    {
                        model.ID = request.ActID;
                        model.MerchantReviewStatus = currentActivityEn.MerchantReviewStatus;
                        var sessionCouponResult = await SessionCouponResult(request, mallName, request.ActID, rewardPlan: null, userID: userID, userName: userName, activityEn: model, isNewAdd: true);
                        if (sessionCouponResult.Code != 1)
                        {
                            result.Code = sessionCouponResult.Code;
                            result.Message = sessionCouponResult.Message;
                            return result;
                        }
                        else
                        {
                            model.MerchantReviewStatus = merchantReviewStatus;
                            await promotionRepo.ModifyActivityInfo(model);
                        }
                    }
                }

                #region 之前是暂存状态时 可修改场次信息
                if(currentActivityEn.MerchantReviewStatus == MerchantReviewStatus.Staging)
                {
                    if (request.IsNeedSign && request.SessionList!=null && request.SessionList.Count>0)
                    {
                        var modifySessionList = request.SessionList.FindAll(x => x.SessionID > 0 && x.IsDelete == false).ToList();
                        if(modifySessionList !=null && modifySessionList.Count > 0)
                        {
                            foreach(var session in modifySessionList)
                            {
                                await activitySessionRepo.UpdateSession(sessiongID: session.SessionID, startDate: Convert.ToDateTime(session.SessionStartDate),
                                                                        endDate: Convert.ToDateTime(session.SessionEndDate), startTime: Convert.ToDateTime(session.SessionStartTime),
                                                                        endTime: Convert.ToDateTime(session.SessionEndTime), enterStartTime: Convert.ToDateTime(session.EnterStartTime),
                                                                        enterEndTime: Convert.ToDateTime(session.EnterEndTime));
                            }
                        }
                    }
                }
                #endregion
            }
            else
            {
                if (merchantReviewStatus != MerchantReviewStatus.Staging)
                {
                    var declareResult = await DeclareCoupon(request: request, activityEn: null);
                    if(declareResult.Code != 1)
                    {
                        result.Code = declareResult.Code;
                        result.Message = declareResult.Message;
                        return result;
                    }
                }
                model.Status = Status.Freezed;
                await promotionRepo.InsertAsync(model);
                if (model.IsNeedSign)
                {
                    var sessionCouponResult = await SessionCouponResult(request, mallName, model.ID, rewardPlan: null, userID: userID, userName: userName,activityEn:model,isNewAdd:true);
                    if (sessionCouponResult.Code != 1)
                    {
                        result.Code = sessionCouponResult.Code;
                        result.Message = sessionCouponResult.Message;
                        return result;
                    }
                }
            }

            result.Data = model.ID;
            return result;
        }

        #endregion

        #region 转换数据--内部

        #region 场次修改以及券投放

        private async Task<MPResponse> SessionCouponResult(RegisterActivityRequest request,string mallName, long activityID, RewardPlan rewardPlan, long userID, string userName,SPEntity.Promotion activityEn,bool isNewAdd = false)
        {
            var result = new MPResponse();
            result.Code = 1; // 默认成功
            var putCount = 0;//投放数量
            var operateList = await OperateSessionStore(request, mallName: mallName, activityID: activityID, userID: userID, userName: userName);
            if (operateList != null && operateList.Count > 0)
            {
                putCount = operateList.Sum(x => x.Quantity); //操作的数量
            }
            
            if (request.ActID > 0)
            {
                if (!request.IsStaging)               
                {
                    if (activityEn.MerchantReviewStatus == MerchantReviewStatus.Staging)
                    {
                        var sessionList = await activitySessionRepo.GetActivitySessionList(actID: activityEn.ID, mallID: activityEn.MallID);
                        if(sessionList!=null && sessionList.Count > 0)
                        {
                            var pCount = sessionList.Sum(x => x.TotalCount);
                            var putCouponAddResult = await PutCouponAdd(request: request, actID: activityID, putCount: pCount, userID: userID, userName: userName);
                            if (putCouponAddResult.Code == 1)
                            {
                                // 修改奖励计划数据
                                await promotionRepo.ModifyRewardPlan(actID: activityEn.ID, rewardPlanList: putCouponAddResult.Data);
                            }
                        }
                    }
                    else
                    {
                        if (rewardPlan != null)
                        {
                            var modifyCouponResult = await PutCouponEdit(request: request, rewardPlan: rewardPlan, actID: request.ActID, putCount: putCount, userID: userID, userName: userName);
                            if (modifyCouponResult.Code == 1)
                            {
                                // 修改奖励计划数据
                                await promotionRepo.ModifyRewardPlan(actID: request.ActID, rewardPlanList: modifyCouponResult.Data);
                            }
                            else
                            {
                                await ResetSessionStore(operateList);
                                result.Code = modifyCouponResult.Code;
                                result.Message = modifyCouponResult.Message;
                            }
                        }
                        else
                        {
                            var putCouponAddResult = await PutCouponAdd(request: request, actID: activityID, putCount: putCount, userID: userID, userName: userName);
                            if (putCouponAddResult.Code == 1)
                            {
                                // 修改奖励计划数据
                                await promotionRepo.ModifyRewardPlan(actID: activityID, rewardPlanList: putCouponAddResult.Data);
                            }
                            else
                            {
                                await ResetSessionStore(operateList);
                                result.Code = putCouponAddResult.Code;
                                result.Message = putCouponAddResult.Message;
                            }
                        }
                    }
                }
            }
            else
            {
                if (!request.IsStaging && isNewAdd)
                {
                    var putCouponAddResult = await PutCouponAdd(request: request, actID: activityID, putCount: putCount, userID: userID, userName: userName);
                    if (putCouponAddResult.Code == 1)
                    {
                        // 修改奖励计划数据
                        await promotionRepo.ModifyRewardPlan(actID: activityID, rewardPlanList: putCouponAddResult.Data);
                    }
                    else
                    {
                        await ResetSessionStore(operateList);
                        result.Code = putCouponAddResult.Code;
                        result.Message = putCouponAddResult.Message;
                    }
                }
            }

            return result;
        }
        #endregion

        #region 修改场次

        #region 修改场次库存
        private async Task<List<OperateSessionModel>> OperateSessionStore(RegisterActivityRequest request,string mallName, long activityID, long userID, string userName)
        {
            var sessionModels = request.SessionList;
            var sessionModifyList = new List<OperateSessionModel>();

            #region 查找出删除的
            var delList = sessionModels.FindAll(x => x.SessionID > 0 && x.IsDelete);
            var operateQuantity = 0; // 减少的库存数量
            if (delList != null && delList.Count > 0)
            {
                foreach (var item in delList)
                {
                    var delActivityEn = await activitySessionRepo.DelSession(item.SessionID);
                    if (delActivityEn != null && delActivityEn.ID > 0)
                    {
                        operateQuantity = operateQuantity - delActivityEn.RemainCount; // 删除就是减少库存数量
                        sessionModifyList.Add(new OperateSessionModel()
                        {
                            SessionID = delActivityEn.ID,
                            Quantity = -delActivityEn.RemainCount,
                            OperateType = 3
                        });
                        await activitySessionRepo.ModifySessionQuantity(item.SessionID,quantity:-delActivityEn.RemainCount);
                    }
                }
            }
            #endregion
            #region 查找修改的
            var modifySessionList = sessionModels.FindAll(x => x.SessionID > 0 && !x.IsDelete && x.OperateCount != 0);
            if (modifySessionList != null && modifySessionList.Count > 0)
            {
                foreach (var item in modifySessionList)
                {
                    var modifyActivityEn = await activitySessionRepo.ModifySessionQuantity(item.SessionID, item.OperateCount);
                    if (modifyActivityEn != null && modifyActivityEn.ID > 0)
                    {
                        operateQuantity += item.OperateCount;
                        sessionModifyList.Add(new OperateSessionModel()
                        {
                            SessionID = modifyActivityEn.ID,
                            Quantity = item.OperateCount,
                            OperateType = 2
                        });
                    }
                }
            }
            #endregion
            #region 新增的
            var addSessionList = sessionModels.FindAll(x => x.SessionID == 0 && !x.IsDelete && x.TotalCount > 0);
            if(addSessionList != null && addSessionList.Count > 0)
            {
                foreach(var item in addSessionList)
                {
                    var sessionEn = new PromotionSession() {
                        MallID = request.MallID,
                        MallName = mallName,
                        PromotionID = activityID,
                        PromotionName = request.Name,
                        FlagID = "", //暂不赋值
                        SessionStartDate = Convert.ToDateTime(item.SessionStartDate),
                        SessionEndDate = Convert.ToDateTime(item.SessionEndDate),
                        SessionStartTime = Convert.ToDateTime(item.SessionStartTime),
                        SessionEndTime = Convert.ToDateTime(item.SessionEndTime),
                        EnterStartTime = Convert.ToDateTime(item.EnterStartTime),
                        EnterEndTime = Convert.ToDateTime(item.EnterEndTime),
                        TotalCount = item.TotalCount,
                        RemainCount = item.TotalCount,
                        IsMultiSession = request.SessionType == PromotionSessionType.Multi,
                        SessionType = request.SessionType,
                        IsDel = false,
                        IsPreDel = false,
                        IsPreEdit = false,
                        ChangeCount = 0,
                        CreateTime = DateTime.Now,
                        Creator = userName,
                        CreatorID = userID
                    };
                    await activitySessionRepo.InsertAsync(sessionEn);
                    operateQuantity += item.TotalCount;
                    sessionModifyList.Add(new OperateSessionModel()
                    {
                        SessionID = sessionEn.ID,
                        Quantity = item.TotalCount,
                        OperateType = 1
                    });
                }
            }
            #endregion
            return sessionModifyList;
        }
        #endregion

        #region 回滚修改的场次
        private async Task ResetSessionStore(List<OperateSessionModel> operateSessionModels)
        {
            if(operateSessionModels != null && operateSessionModels.Count > 0) {
                foreach (var item in operateSessionModels)
                {
                    if (item.OperateType == 1)
                    {
                        await activitySessionRepo.DeleteOneAsync(item.SessionID);
                    }
                    else if (item.OperateType == 2)
                    {
                        await activitySessionRepo.ModifySessionQuantity(sessionID: item.SessionID, quantity: -item.Quantity);
                    }
                    else if (item.OperateType == 3)
                    {
                        await activitySessionRepo.ModifySessionQuantity(sessionID: item.SessionID, quantity: -item.Quantity);
                        //回滚删除的
                        await activitySessionRepo.ResetDelSession(item.SessionID);
                    }
                }
            }
        }
        #endregion

        #endregion

        #region 券投放

        #region 券投放新增
        // 券投放 -- 新增
        private async Task<MPResponse<List<RewardPlan>>> PutCouponAdd(RegisterActivityRequest request, long actID, int putCount, long userID, string userName)
        {
            var result = new MPResponse<List<RewardPlan>>();

            if(putCount < 1)
            {
                result.Message ="请传入投放数量";
                result.Code = 8008;
                return result;
            }

            // 活动只有一张券
            var rewardPlanList = new List<RewardPlan>();
            var rewardPlanEn = new RewardPlan()
            {
                ID = await GetIncValue("Promotion", "RewardPlanID"),
                RefID = 0,
                CardVoucherID = request.CVRID,
                RewardTitle = request.CVRName,
                CardVoucherTypeID = request.CVTypeID,
                UseNumber = putCount,
                IsEDMaxGetInfinite = true,
                IsEPMaxGetInfinite = true,
                RewardType = RewardType.CardVoucher
            };

            var addPutIn = new Coupon.API.ContractModel.DTO.V1.PutIn.PutInCouponEntity()
            {
                CardVoucherRuleID = request.CVRID,
                Type = CouponCenter.Enum.CardVoucherType.EntranceVoucher,
                PutInChannelID = 2,
                StoreCount = putCount,
                IsEPMaxGetInfinite = true,
                IsEDMaxGetInfinite = true,
                IsEPEDMaxGetInfinite = true,
                ThirdPartyID = actID,
                ThirdPartyName = request.Name,
                ThirdPartyItemID = rewardPlanEn.ID
            };
            var putParam = new Coupon.API.ContractModel.DTO.V1.PutIn.PutInCouponsParam()
            {
                MallID = request.MallID,
                ShopID = request.ShopID,
                UserID = userID,
                UserName = userName,
                AddPutInCoupon = new List<Coupon.API.ContractModel.DTO.V1.PutIn.PutInCouponEntity> { addPutIn },
            };
            var putResult = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.PutInCouponBatch(putParam);
            if (putResult.Code == Coupon.API.ClientCode.APIClientCode.Success)
            {
                var resultModel = putResult.Data.ItemResult[addPutIn.ThirdPartyID.ToString() + addPutIn.ThirdPartyItemID.ToString()];
                rewardPlanEn.RefID = resultModel.PutInID;
                rewardPlanList.Add(rewardPlanEn);
                result.Data = rewardPlanList;
                result.Code = 1;
                return result;
            }
            else
            {
                result.Message = putResult.Message;
                result.Code = 8008;
                return result;
            }
        }
        #endregion

        #region 券投放修改
        private async Task<MPResponse<List<RewardPlan>>> PutCouponEdit(RegisterActivityRequest request,RewardPlan rewardPlan, long actID, int putCount, long userID, string userName)
        {
            var result = new MPResponse<List<RewardPlan>>();
            // 活动只有一张券
            var rewardPlanList = new List<RewardPlan>();
            var modifyPutIn = new Coupon.API.ContractModel.DTO.V1.PutIn.PutInCouponEntity()
            {
                CardVoucherRuleID = request.CVRID,
                Type = CouponCenter.Enum.CardVoucherType.EntranceVoucher,
                PutInChannelID = 2,
                StoreCount = putCount,
                IsEPMaxGetInfinite = true,
                IsEDMaxGetInfinite = true,
                IsEPEDMaxGetInfinite = true,
                ThirdPartyID = actID,
                ThirdPartyName = request.Name,
                ThirdPartyItemID = rewardPlan.ID,
                ID = rewardPlan.RefID
            };
            var putParam = new Coupon.API.ContractModel.DTO.V1.PutIn.PutInCouponsParam()
            {
                MallID = request.MallID,
                ShopID = request.ShopID,
                UserID = userID,
                UserName = userName,
                UpdatePutInCoupon = new List<Coupon.API.ContractModel.DTO.V1.PutIn.PutInCouponEntity> { modifyPutIn },
            };
            var putResult = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.PutInCouponBatch(putParam);
            if (putResult.Code == Coupon.API.ClientCode.APIClientCode.Success)
            {
                rewardPlan.UseNumber = rewardPlan.UseNumber + putCount;
                rewardPlanList.Add(rewardPlan);
                result.Data = rewardPlanList;
                return result;
            }
            else
            {
                result.Message = putResult.Message;
                result.Code = 8008;
                return result;
            }
        }
        #endregion

        #region 券回滚
        private async Task ResetCoupon(SPEntity.Promotion activity,long userID,string userName)
        {
            if (activity.RewardPlanList != null && activity.RewardPlanList.Count > 0) {
                RewardPlan rewardPlan = activity.RewardPlanList[0];
            try
                {
                    var delPutIn = new Coupon.API.ContractModel.DTO.V1.PutIn.PutInCouponEntity()
                    {
                        CardVoucherRuleID = rewardPlan.CardVoucherID,
                        Type = CouponCenter.Enum.CardVoucherType.EntranceVoucher,
                        PutInChannelID = 2,
                        IsEPMaxGetInfinite = true,
                        IsEDMaxGetInfinite = true,
                        IsEPEDMaxGetInfinite = true,
                        ThirdPartyID = activity.ID,
                        ThirdPartyName = activity.Name,
                        ThirdPartyItemID = rewardPlan.ID,
                        ID = rewardPlan.RefID
                    };
                    var putParam = new Coupon.API.ContractModel.DTO.V1.PutIn.PutInCouponsParam()
                    {
                        MallID = activity.MallID,
                        ShopID = activity.ShopID,
                        UserID = userID,
                        UserName = userName,
                        DeletePutInCoupon = new List<Coupon.API.ContractModel.DTO.V1.PutIn.PutInCouponEntity> { delPutIn },
                    };
                    var putResult = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.PutInCouponBatch(putParam);
                }
                catch
                {

                }
            }
        }
        #endregion

        #endregion

        #region 活动基础信息
        /// <summary>
        /// 活动基础信息
        /// </summary>
        /// <param name="request"></param>
        /// <param name="mallName"></param>
        /// <param name="shopName"></param>
        /// <param name="userID"></param>
        /// <param name="userName"></param>
        /// <param name="isNeedMerchantReview"></param>
        /// <param name="merchantReviewStatus"></param>
        /// <returns></returns>
        private SPEntity.Promotion ChangeModelToActivity(RegisterActivityRequest request,string mallName,string shopName,long userID,string userName,
            bool isNeedMerchantReview, MerchantReviewStatus merchantReviewStatus)
        {
            var model = new SPEntity.Promotion();
            model.ID = request.ActID;
            model.Name = request.Name;
            model.IsMerchantCreation = true;
            model.IsNeedMerchantReview = isNeedMerchantReview;
            model.MerchantReviewStatus = merchantReviewStatus;
            model.MallID = request.MallID;
            model.MallName = mallName;
            model.ShopID = request.ShopID;
            model.ShopName = shopName;
            model.UsedForType = Mall.Enum.PromotionUsedForType.Activity;
            model.CategoryID = request.CategoryID;
            model.CategoryName = request.CategoryName;
            model.SubCategoryID = request.SubCategoryID.HasValue ? request.SubCategoryID.Value : 0;
            if (request.SubCategoryID.HasValue && request.SubCategoryID.Value > 0)
            {
                model.SubCategoryName = request.SubCategoryName;
            }
            model.SubTitle = "";
            model.Pact = request.Pact;
            model.Photo = request.Photo;
            model.Article = request.Article;
            model.StartTime = Convert.ToDateTime(request.StartTime);
            model.EndTime = Convert.ToDateTime(request.EndTime);
            model.ShowStartTime = string.IsNullOrEmpty(request.ShowStartTime) ? null : Convert.ToDateTime(request.ShowStartTime);
            model.ShowEndTime = string.IsNullOrEmpty(request.ShowEndTime) ? null : Convert.ToDateTime(request.ShowEndTime);
            model.Rank = request.Rank;
            model.IsSupportShare = request.IsSupportShare;
            model.AppletRelay = request.AppletRelay;
            model.IsNeedSign = request.IsNeedSign;
            model.CreateTime = DateTime.Now;
            model.Creator = userName;
            model.CreatorID = userID;
            model.IsIncludeVipCard = request.IsIncludeVipCard;
            model.VipCardTypeIDList = request.VipCardTypeIDList;
            model.VipCardTypeName = request.VipCardTypeName;
            if (request.IsNeedSign)
            {
                model.IsNeedFee = request.IsNeedFee;
                model.SignStartTime = Convert.ToDateTime(request.SignStartTime);
                model.SignEndTime = Convert.ToDateTime(request.SignEndTime);
                model.SessionType = request.SessionType;
                model.IsMultiSession = request.SessionType == Mall.Enum.PromotionSessionType.Multi;
                model.IsAudit = false;
                model.IsBindMobile = false;
                model.IsHideSignCount = false;
                model.IsWriteRI = false;
                model.IsRefundAudit = false;
                model.CouponSysType = 1;

                model.IsNeedCardType = request.IsNeedCardType;
                model.IsAllCardType = (request.IsNeedCardType == true && model.IsAllCardType)?true:false;
                model.MallCardTypeIDList = request.MallCardTypeIDList;
                model.MallCardTypeName = request.MallCardTypeName;
                model.IsSignLimit = request.IsSignLimit;
                model.SignLimitCount = request.SignLimitCount;
                model.SingleSignCount = request.SingleSignCount;
                model.PayType = request.PayType;
                model.IsDeductionBonus = false;
                if (model.PayType == Mall.Enum.PromotionPayType.Mixed)
                {
                    model.TotalAmount = request.TotalAmount;
                    model.PayAmount = request.PayAmount;
                    model.IsDeductionBonus = true;
                    model.DeductionBonus = request.DeductionBonus;
                }else if (model.PayType == Mall.Enum.PromotionPayType.AllMoney)
                {
                    model.PayAmount = request.PayAmount;
                }
                else if (model.PayType == Mall.Enum.PromotionPayType.AllBonus)
                {
                    model.IsDeductionBonus = true;
                    model.DeductionBonus = request.DeductionBonus;
                }
                model.RefundDateType = request.RefundDateType;
                model.IsSupportRefund = request.RefundDateType > 0 ? request.IsSupportRefund : false;
                model.IsAutoExpiredRefund = request.IsSupportRefund?request.IsAutoExpiredRefund:false;

                model.CouponRuleID = request.CVRID > 0 ? request.CVRID.ToString() : "";
            }


            return model;
        }
        #endregion

        #region 转换活动列表数据
        /// <summary>
        /// 转换活动列表数据
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        private GetActivityListModel ChangeGetActivityListModel(SPEntity.Promotion item)
        {
            var activityListModel = new GetActivityListModel()
            {
                ActivityID = item.ID,
                Name = item.Name,
                PromotionSessionType = item.SessionType,
                MerchantReviewStatus = item.MerchantReviewStatus,
                StartTime = item.StartTime,
                EndTime = item.EndTime,
                IsNeedSign = item.IsNeedSign,
                RejectRemark = item.RejectRemark,
                ActivityStatus = 0 // 待确认
            };
            return activityListModel;
        }
        #endregion

        #region 转换活动明细数据
        private async Task<GetActInfoResponse> ChangePromotion(SPEntity.Promotion activity,List<PromotionSession> actSessions)
        {
            var model = new GetActInfoResponse()
            {
                ActID = activity.ID,
                MallID = activity.MallID,
                ShopID = activity.ShopID,
                Name = activity.Name,
                CategoryID = activity.CategoryID.Value,
                CategoryName = activity.CategoryName,
                SubCategoryID = activity.SubCategoryID,
                SubCategoryName = activity.SubCategoryName,
                StartTime = activity.StartTime,
                EndTime = activity.EndTime,
                ShowStartTime = activity.ShowStartTime,
                ShowEndTime = activity.ShowEndTime,
                Rank = activity.Rank,
                Photo = activity.Photo,
                Article = activity.Article,
                Pact = activity.Pact,
                IsSupportShare = activity.IsSupportShare,
                AppletRelay = activity.AppletRelay,
                IsNeedSign = activity.IsNeedSign,
                SignStartTime = activity.SignStartTime,
                SignEndTime = activity.SignEndTime,
                SessionType = activity.SessionType,
                IsSignLimit = (activity.IsSignLimit.HasValue && activity.IsSignLimit.Value) ? true : false,
                SignLimitCount = activity.SignLimitCount,
                SingleSignCount = activity.SingleSignCount,
                IsNeedCardType = activity.IsNeedCardType,
                IsAllCardType = activity.IsAllCardType,
                MallCardTypeIDList = activity.MallCardTypeIDList,
                MallCardTypeName = activity.MallCardTypeName,
                IsIncludeVipCard = activity.IsIncludeVipCard,
                VipCardTypeIDList = activity.VipCardTypeIDList,
                VipCardTypeName = activity.VipCardTypeName,
                IsNeedFee = activity.IsNeedFee,
                PayType = activity.PayType,
                TotalAmount = activity.TotalAmount,
                PayAmount = activity.PayAmount,
                DeductionBonus = activity.DeductionBonus,
                IsSupportRefund = activity.IsAutoExpiredRefund ? true : activity.IsSupportRefund,
                RefundDateType = activity.RefundDateType,
                IsAutoExpiredRefund = activity.IsAutoExpiredRefund,
                IsStaging = (activity.MerchantReviewStatus == MerchantReviewStatus.None || activity.MerchantReviewStatus == MerchantReviewStatus.Staging) ? true : false
            };
            // 获取场次信息数据
            model.SessionList = GetActivitySession(sessions: actSessions);
            //获取券信息
            if (activity.MerchantReviewStatus == MerchantReviewStatus.Staging)
            {
                if (!string.IsNullOrEmpty(activity.CouponRuleID))
                {
                    var ruleRequest = new Coupon.API.ContractModel.DTO.V1.Rule.GetRuleDetailByIDParam()
                    {
                        RuleID = Convert.ToInt64(activity.CouponRuleID)
                    };
                    var ruleResponse = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetRuleDetailByIDAsync(ruleRequest);
                    if(ruleResponse != null && ruleResponse.Code == Coupon.API.ClientCode.APIClientCode.Success)
                    {
                        if(ruleResponse.Data != null)
                        {
                            model.CVRID = ruleResponse.Data.RuleID;
                            model.CVRName = ruleResponse.Data.Name;
                            model.CVRNo = ruleResponse.Data.RuleNo;
                            model.CVTypeID = ruleResponse.Data.Type.GetValue();
                            model.CVTypeName = ruleResponse.Data.Type.GetDesc();
                            //model.PICMID = couponData.PutID;
                            model.TotalQuantity = ruleResponse.Data.StoreCount;
                            model.TotalRemaindQuantity = ruleResponse.Data.StoreOverCount;
                            //model.PutCount = couponData.PutCount;
                            //model.RemaindCount = couponData.RemaindCount;
                        }
                    }
                }
                
            }
            else
            {
                var couponData = await GetCouponInfo(activity: activity);
                if (couponData != null)
                {
                    model.CVRID = couponData.RuleID;
                    model.CVRName = couponData.RuleName;
                    model.CVRNo = couponData.RuleNo;
                    model.CVTypeID = couponData.CVTypeID;
                    model.CVTypeName = couponData.CVTypeName;
                    model.PICMID = couponData.PutID;
                    model.TotalQuantity = couponData.TotalQuantity;
                    model.TotalRemaindQuantity = couponData.TotalRemaindQuantity;
                    model.PutCount = couponData.PutCount;
                    model.RemaindCount = couponData.RemaindCount;
                }
            }
            return model;
        }
        #endregion

        #region 获取场次信息
        private List<SessionEntity> GetActivitySession(List<PromotionSession> sessions)
        {
            var list = new List<SessionEntity>();
            //场次判断
            if(sessions != null && sessions.Count > 0)
            {
                foreach(var item in sessions)
                {
                    list.Add(new SessionEntity()
                    {
                        SessionID = item.ID,
                        SessionStartDate = item.SessionStartDate.ToString("yyyy-MM-dd"),
                        SessionEndDate = item.SessionEndDate.ToString("yyyy-MM-dd"),
                        SessionStartTime = item.SessionStartTime.ToString("yyyy-MM-dd HH:mm:ss"),
                        SessionEndTime = item.SessionEndTime.ToString("yyyy-MM-dd HH:mm:ss"),
                        EnterStartTime = item.EnterStartTime.ToString("yyyy-MM-dd HH:mm:ss"),
                        EnterEndTime = item.EnterEndTime.ToString("yyyy-MM-dd HH:mm:ss"),
                        TotalCount = item.TotalCount,
                        OverCount = item.RemainCount
                    });
                }
            }
            return list;
        }
        #endregion

        #region 获取投放券信息
        private async Task<ActCouponModel> GetCouponInfo(SPEntity.Promotion activity)
        {
            var couponModel = new ActCouponModel();
            // 由于活动就一张券，所以直接写死
            if (activity.RewardPlanList != null && activity.RewardPlanList.Count > 0)
            {
                var couponRuleInList = new List<Coupon.API.ContractModel.DTO.V1.QueryCoupon.GetCouponRuleList_In>();
                foreach(var item in activity.RewardPlanList)
                {
                    couponRuleInList.Add(new Coupon.API.ContractModel.DTO.V1.QueryCoupon.GetCouponRuleList_In()
                    {
                        PutInID = item.RefID,
                        CVRID = item.CardVoucherID
                    });
                }
                var couponRequest = new Coupon.API.ContractModel.DTO.V1.QueryCoupon.GetCouponRuleListParam()
                {
                    GetCouponRuleInList = couponRuleInList
                };
                try
                {
                    var couponResult = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetCouponRuleListAsync(couponRequest);
                    if (couponResult.Code == Coupon.API.ClientCode.APIClientCode.Success && couponResult.Data != null &&
                        couponResult.Data.GetCouponRuleOutList != null && couponResult.Data.GetCouponRuleOutList.Count > 0)
                    {
                        var couponData = couponResult.Data.GetCouponRuleOutList[0];
                        couponModel = new ActCouponModel()
                        {
                            RuleID = couponData.ID,
                            RuleNo = couponData.RuleNo,
                            RuleName = couponData.Name,
                            PutID = couponData.PutInID,
                            TotalQuantity = couponData.StoreCount,
                            TotalRemaindQuantity = couponData.StoreOverGount,
                            PutCount = couponData.PutInStoreCount,
                            RemaindCount = couponData.PutInStoreOverGount,
                            CVTypeID = couponData.Type.GetValue(),
                            CVTypeName = couponData.Type.GetDesc()
                        };
                    }
                }
                catch
                {

                }
            }
            return couponModel;
        }
        #endregion

        #region 获取自增
        private async Task<long> GetIncValue(string collection, string field, long value = 1, long def = 10000001)
        {
            var model = await autoIncrementedRepo.FindOneAndUpdateAsync(t => t.FieldName == field && t.CollectionName == collection, t => t.Inc(s => s.IncrementID, value));
            if (model == null)
            {
                var item = new AutoIncremented() { CollectionName = collection, FieldName = field, IncrementID = def };
                await autoIncrementedRepo.InsertAsync(item);
                return item.IncrementID;
            }
            return model.IncrementID;
        }
        #endregion

        #region 判断券规则是否够本次投放

        private async Task<MPResponse> DeclareCoupon(RegisterActivityRequest request,SPEntity.Promotion activityEn = null)
        {
            var result = new MPResponse();
            if (request.IsNeedSign && request.CVRID > 0)
            {
                var ruleRequest = new Coupon.API.ContractModel.DTO.V1.Rule.GetRuleDetailByIDParam()
                {
                    RuleID = request.CVRID
                };
                var ruleResponse = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetRuleDetailByIDAsync(ruleRequest);
                if (!(ruleResponse != null && ruleResponse.Code == Coupon.API.ClientCode.APIClientCode.Success && ruleResponse.Data != null))
                {
                    result.Code = 8008;
                    result.Message = "查询券规则信息失败";
                    return result;
                }
                if (activityEn == null)
                {
                    //新增传入了场次
                    if (request.SessionList != null && request.SessionList.Count > 0)
                    {
                        var sesionList = request.SessionList.FindAll(x => x.IsDelete == false).ToList();
                        if (sesionList != null && sesionList.Count > 0)
                        {
                            var addQuantity = sesionList.Sum(x => x.TotalCount);
                            if(ruleResponse.Data.StoreOverCount< addQuantity)
                            {
                                result.Code = 8008;
                                result.Message = "券的可投放数量不足";
                                return result;
                            }
                        }
                    }
                }
                else
                {
                    //修改时
                    var selSessionList = await activitySessionRepo.GetActivitySessionList(actID: activityEn.ID, mallID: activityEn.MallID);
                    if(selSessionList != null && selSessionList.Count > 0)
                    {
                        var operateCount = 0;
                        // 1、被删除数量
                        var delSession = request.SessionList.FindAll(x => x.IsDelete && x.SessionID > 0).ToList();
                        // 2、修改的
                        var updateSession = request.SessionList.FindAll(x => x.IsDelete == false && x.SessionID > 0 && x.OperateCount != 0).ToList();
                        // 3、新增的
                        var addSession = request.SessionList.FindAll(x => x.SessionID == 0 && x.IsDelete == false && x.TotalCount > 0).ToList();
                        // 获取总需要投放数量
                        if(delSession!=null && delSession.Count > 0)
                        {
                            var delSessionIDList = delSession.Select(x => x.SessionID).ToList();
                            var delSessionList = selSessionList.FindAll(x => delSessionIDList.Contains(x.ID)).ToList();
                            if(delSessionList!= null && delSessionList.Count > 0)
                            {
                                var delQuantity = delSessionList.Sum(x => x.RemainCount);
                                operateCount -= delQuantity;
                            }
                        }
                        if(updateSession !=null && updateSession.Count > 0)
                        {
                            var updateQuantity = updateSession.Sum(x => x.OperateCount);
                            operateCount += updateQuantity;
                        }
                        if(addSession!=null && addSession.Count > 0)
                        {
                            var addQuantity = addSession.Sum(x => x.TotalCount);
                            operateCount += addQuantity;
                        }

                        if (ruleResponse.Data.StoreOverCount < operateCount)
                        {
                            result.Code = 8008;
                            result.Message = "券的可投放数量不足";
                            return result;
                        }

                    }
                    else
                    {
                        #region 修改时 数据库中没有场次数据
                        var sesionList = request.SessionList.FindAll(x => x.IsDelete == false).ToList();
                        if (sesionList != null && sesionList.Count > 0)
                        {
                            var addQuantity = sesionList.Sum(x => x.TotalCount);
                            if (ruleResponse.Data.StoreOverCount < addQuantity)
                            {
                                result.Code = 8008;
                                result.Message = "券的可投放数量不足";
                                return result;
                            }
                        }
                        #endregion
                    }
                }
            }
            return result;
        }

        #endregion

        #endregion
    }
}
