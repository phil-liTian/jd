using Mc.CardVoucher.ContractModel;
using Mc.Mall.ClientApp.Repository;
using Mc.Mall.ClientApp.Service.ContractModel;
using Mc.Mall.Code;
using Mc.Mall.Entity;
using Mc.Mall.Enum;
using Mc.MessageCenter.Client;
using Mc.MessageCenter.Protocol;
using MongoDB.Driver;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Service
{
    /// <summary>
    /// 优惠、活动列表
    /// </summary>
    public class PromotionService
    {
        /// <summary>
        /// Type
        /// </summary>
        private static PromotionCategoryRepo ptRepo = RepositoryContainer.Resolve<PromotionCategoryRepo>();

        /// <summary>
        /// 活动、优惠
        /// </summary>
        private static PromotionRepo promotionRepo = RepositoryContainer.Resolve<PromotionRepo>();
        private static PromotionSignRepo promotionSignRepo = RepositoryContainer.Resolve<PromotionSignRepo>();
        private static PromotionSignDailyStatRepo promotionSignDailyStatRepo = RepositoryContainer.Resolve<PromotionSignDailyStatRepo>();
        private static PromotionSignTotalStatRepo promotionSignTotalStatRepo = RepositoryContainer.Resolve<PromotionSignTotalStatRepo>();
        private static BasicDictRepo basicDictRepo = RepositoryContainer.Resolve<BasicDictRepo>();
        private static PromotionSignFieldRepo promotionSignFieldRepo = RepositoryContainer.Resolve<PromotionSignFieldRepo>();

        /// <summary>
        /// 领取券记录
        /// </summary>
        private static CouponRepo couponRepo = new CouponRepo();

        /// <summary>
        /// 用户礼包关系
        /// </summary>
        private static UserGiftPackageRepo userGiftPackageRepo = RepositoryContainer.Resolve<UserGiftPackageRepo>();

        private static ActivityPushRecordRepo activityPushRecordRepo
        {
            get
            {
                return MongoDB.Repository.RepositoryContainer.Resolve<ActivityPushRecordRepo>();
            }
        }

        public async Task<UserGiftPackage> UpdateUserGiftPackage(long MallID, long UID, long GiftPackageRefID,long giftPackageID)
        {
            UserGiftPackage userGiftPackage = new UserGiftPackage();
            if (giftPackageID > 0)
            {
                userGiftPackage = await userGiftPackageRepo.FindOneAndUpdateAsync(t => t.MallID == MallID && t.UserID == UID && t.GiftPackageRefID == GiftPackageRefID&&t.GiftPackageID==giftPackageID&&t.IsGet==false, UserGiftPackageRepo.Update.Set("IsGet", true).Set("GetTime", DateTime.Now));
            }
            else
            {
                userGiftPackage = await userGiftPackageRepo.FindOneAndUpdateAsync(t => t.MallID == MallID && t.UserID == UID && t.GiftPackageRefID == GiftPackageRefID && t.IsGet == false, UserGiftPackageRepo.Update.Set("IsGet", true).Set("GetTime", DateTime.Now));
            }

            return userGiftPackage;
        }

        /// <summary>
        /// 获取没有领取新人大礼包的用户礼包信息
        /// </summary>
        /// <param name="MallID"></param>
        /// <param name="UID"></param>
        /// <param name="GiftPackageRefID"></param>
        /// <returns></returns>
        public async Task<UserGiftPackage> GetUserGiftPackage(long MallID, long UID, long GiftPackageRefID,long giftPackageID)
        {
            UserGiftPackage userGiftPackage = null;
            if (giftPackageID > 0)
            {
                userGiftPackage = await userGiftPackageRepo.GetAsync(t => t.MallID == MallID && t.UserID == UID && t.GiftPackageRefID == GiftPackageRefID&&t.GiftPackageID==giftPackageID);
            }
            else
            {
                userGiftPackage = await userGiftPackageRepo.GetAsync(t => t.MallID == MallID && t.UserID == UID && t.GiftPackageRefID == GiftPackageRefID);
            }
            
            return userGiftPackage;
        }



        public async Task<int> GetConfig(long mallId)
        {
            if (mallId <= 0)
            {
                return -1;
            }
            var parm = new Mc.Coupon.API.ContractModel.DTO.V1.GetCouponConfigParam();
            parm.mallID = mallId;

            var result = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetCouponConfigAsync(parm);
            if (result.Code == Coupon.API.ClientCode.APIClientCode.Success)
            {
                return result.Data.CouponSysType;
            }
            else
            {
                return -1;
            }
        }


        #region 查询活动、优惠 列表

        /// <summary>
        /// 查询活动、优惠 列表
        /// </summary>
        /// <param name="request"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<PromotionListResponse> GetList(GetPromotionRequest request)
        {
            PromotionListResponse result = new PromotionListResponse();

            if (request.MallID <= 0 || !request.CategoryID.HasValue)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            result.Data = new PromotionListModel();

            //查询分类的展示方式
            PromotionDisplayStyle promotionDisplayStyle = PromotionDisplayStyle.BigGraphicVerlay;
            long parentID = 0;
            if (request.SubCategoryID.HasValue && request.SubCategoryID.Value > 0)
            {
                parentID = request.SubCategoryID.Value;
            }
            else if (request.CategoryID.HasValue && request.CategoryID.Value > 0)
            {
                parentID = request.CategoryID.Value;
            }
            PromotionCategory pcModel = null;
            if (parentID > 0)
            {
                pcModel = await ptRepo.GetAsync(x => x.ID == parentID);
                pcModel = GetPromotionDisplayStyle(pcModel);
                if (pcModel != null)
                {
                    promotionDisplayStyle = pcModel.PromotionDisplayStyle.Value;
                }
            }
            else
            {
                //查找根结点
                pcModel = await ptRepo.GetAsync(x => x.MallID == request.MallID && x.ParentID == -1 && x.UsedForType == request.Type);
                pcModel = GetPromotionDisplayStyle(pcModel);
                if (pcModel != null)
                {
                    promotionDisplayStyle = pcModel.PromotionDisplayStyle.Value;
                }
            }

            #region 是否在首页展示往期回顾列表（此处要做判断需要多查一次，不判断也没关系）
            //if (!pcModel.IsLookBackShow && request.dataType == 1)
            //{
            //    result.Code = CodeEnum.DataIsNull.GetValue();
            //    result.Message = CodeEnum.DataIsNull.GetDesc();
            //    return result;
            //}
            #endregion

            result.Data.PromotionDisplayStyle = promotionDisplayStyle;
            //获取活动、优惠
            var promotionList = await promotionRepo.GetList(request.MallID, request.Type, null, request.CategoryID, request.SubCategoryID, request.orderField, request.pageIndex, request.pageSize, request.timeType, request.isNeedSign, request.dataType,request.StartDate,request.EndDate);

            if (promotionList != null && promotionList.Count > 0)
            {
                result.Data.PromotionModelList = new List<PromotionLModel>();
                foreach (var item in promotionList)
                {
                    var adModel = GetData(item, promotionDisplayStyle);

                    result.Data.PromotionModelList.Add(new PromotionLModel()
                    {
                        ID = adModel.ID,
                        EndTime = adModel.EndTime,
                        MallID = adModel.MallID,
                        Name = adModel.Name,
                        Photo = adModel.Photo,
                        StartTime = adModel.StartTime,
                        Status = adModel.Status,
                        SubTitle = adModel.SubTitle
                    });
                }
            }

            return result;
        }

        #endregion

        /// <summary>
        /// 兼容老数据的活动/优惠展示方式
        /// </summary>
        /// <param name="result"></param>
        /// <returns></returns>
        public PromotionCategory GetPromotionDisplayStyle(PromotionCategory result)
        {
            #region 兼容原来的老数据（活动/优惠展示模式）
            if (result != null)
            {
                if (!result.PromotionDisplayStyle.HasValue || (result.PromotionDisplayStyle.HasValue && result.PromotionDisplayStyle.Value == 0))
                {
                    if (result.IsSmallType)
                    {
                        result.PromotionDisplayStyle = PromotionDisplayStyle.SmallGraphic;
                    }
                    else
                    {
                        result.PromotionDisplayStyle = PromotionDisplayStyle.BigGraphicVerlay;
                    }
                }
            }
            return result;
            #endregion
        }

        #region 优惠、活动详细
        /// <summary>
        /// 优惠、活动详细
        /// </summary>
        /// <param name="mid">商场ID</param>
        /// <param name="pid">(活动、优惠)ID</param>
        /// <returns></returns>
        public async Task<PromotionResponse> GetPromotionDetail(PromotionRequest request, long UID)
        {
            PromotionResponse result = new PromotionResponse();
            result.Data = new PromotionModel();
            result.Data.ProArticleModelList = new List<ProArticleModel>();
            result.Data.IsMallCard = true;

            if (request == null || request.MallID < 1 || request.PromotionID < 1)
            {
                result.Code = CodeEnum.Error.GetValue();
                result.Message = CodeEnum.Error.GetDesc();
                return result;
            }

            //获取详细
            var promotionEntity = await promotionRepo.Get(request.PromotionID);

            if (promotionEntity == null)
            {
                result.Code = CodeEnum.PromtionAndActivityNotExist.GetValue();
                result.Message = CodeEnum.PromtionAndActivityNotExist.GetDesc();
                return result;
            }
            if (UID == 0)
            {
                result.Data.IsSignUp = false;
            }

            result.Data = GetData(promotionEntity, PromotionDisplayStyle.BigGraphicVerlay, true);
            if (promotionEntity.UsedForType == Enum.PromotionUsedForType.Activity)
            {
                //如果有券，则用券的投放量当作报名的人数限制
                if (promotionEntity.RewardPlanList != null && promotionEntity.RewardPlanList.Count > 0)
                {
                    result.Data.TotalCountLimit = promotionEntity.TotalCountLimit = int.Parse(promotionEntity.RewardPlanList[0].UseNumber.ToString());
                    //查询券（活动只会对应一种类型的券，所以此处肯定是查出一个）
                    //var cruleList = await Mc.CardVoucher.Service.Client.APIClient.GetInstance.GetCouponRuleList_Lapp(request.MallID, 0, promotionEntity.RewardPlanList.Select(x => x.RefID).ToList());
                    //if (cruleList.Code == CardVoucher.Enum.Code.Success && cruleList.Data != null && cruleList.Data.Count == 1)
                    //{
                    //    //前端展示兼容老数据
                    //    result.Data.TotalCountLimit = promotionEntity.TotalCountLimit = cruleList.Data[0].StoreCount;
                    //}
                    //else
                    //{
                    //    result.Code = CodeEnum.PromtionAndActivityNotExist.GetValue();
                    //    result.Message = "没有获取到该活动对应的券信息";
                    //    return result;
                    //}
                }

                //获取活动是否已经参加
                var signUpModel = await promotionSignRepo.SignUpInfo(request.MallID, request.PromotionID, UID);
                if (signUpModel != null)
                {
                    result.Data.IsSignUp = true;
                    result.Data.AuditStatus = signUpModel.AuditStatus;
                    result.Data.CouponID = signUpModel.CouponID;
                    result.Data.Vcode = signUpModel.Vcode;
                }
                else
                {
                    result.Data.IsSignUp = false;
                }
                //result.Data.IsSignUp = await promotionSignRepo.IsSignUp(request.MallID, request.PromotionID, UID);

                //报名人数
                long signCount = await promotionSignRepo.GetCountByPID(request.MallID, request.PromotionID);
                result.Data.SignCount = signCount;

                if ((promotionEntity.TotalCountLimit.HasValue && promotionEntity.TotalCountLimit.Value > signCount) || promotionEntity.TotalCountLimit.HasValue == false)
                {
                    result.Data.IsFulled = false;
                }
                else
                {
                    result.Data.IsFulled = true;
                }

                #region 是否有会员等级限制（前提是该用户已经登陆）
                if ((promotionEntity.IsNeedCardType || promotionEntity.IsDeductionBonus) && UID > 0)
                {
                    //获取当前用户是否为会员和其拥有的积分（真实积分，无延迟）
                    var requestMC = new ClientUser.Service.ContractModel.MallCardGetRequest()
                    {
                        MallID = request.MallID,
                        UserID = UID,
                        ISRealBonus = promotionEntity.IsDeductionBonus //需要扣减积分的时候才需要去获取实时积分
                    };
                    var responseMC = await ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(requestMC);
                    if (responseMC.Code == CodeEnum.Success.GetValue() && responseMC.Data != null)
                    {
                        result.Data.IsMallCard = true;
                        if (promotionEntity.IsDeductionBonus)
                        {
                            result.Data.Bonus = responseMC.Data.Bonus;
                        }
                    }
                    else
                    {
                        result.Data.IsMallCard = false;
                    }
                }
                #endregion

            }

            #region 活动详情图文

            //活动图文
            //List<ProArticleModel> pmodelList = new List<ProArticleModel>();
            //if (promotionEntity.ArticleList != null && promotionEntity.ArticleList.Count > 0)
            //{
            //    foreach (var item in promotionEntity.ArticleList)
            //    {
            //        pmodelList.Add(new ProArticleModel()
            //        {
            //            Desc = item.Desc,
            //            ImgUrl = item.ImgUrl
            //        });
            //    }
            //    result.Data.ProArticleModelList = pmodelList;
            //}
            //else
            //{
            //    result.Data.ProArticleModelList = pmodelList;
            //}

            #endregion


            return result;
        }

        /// <summary>
        /// 获取优惠列表【删除】
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>        
        public async Task<ResponseModel<List<DiscountModel>>> GetDiscountList(PromotionRequest request, long uid)
        {
            var result = new ResponseModel<List<DiscountModel>>();
            var promotionEntity = await promotionRepo.GetAsync(x => x.ID == request.PromotionID);
            #region 获取优惠券列表 
            if (promotionEntity != null && promotionEntity.UsedForType == Enum.PromotionUsedForType.Promotion)
            {
                if (promotionEntity.RewardPlanList != null && promotionEntity.RewardPlanList.Count > 0)
                {
                    var refidList = promotionEntity.RewardPlanList.Select(x => x.RefID).ToList();
                    //奖励计划(后台选择的奖励)
                    var selRewardPlanList = promotionEntity.RewardPlanList;
                    //查询券 GetCouponRuleListSync_Lapp
                    var cruleList = Mc.CardVoucher.Service.Client.APIClient.GetInstance.GetCouponRuleListSync_Lapp(request.MallID, uid, refidList);
                    if (cruleList.Code == CardVoucher.Enum.Code.Success)
                    {
                        //获取显示的优惠券列表
                        var infoList = cruleList.Data;
                        if (infoList != null && infoList.Count > 0)
                        {
                            var disCountList = new List<DiscountModel>();
                            foreach (var item in infoList)
                            {
                                var discountModel = new DiscountModel();
                                discountModel.ID = item.CVIID;
                                discountModel.Name = item.Name;
                                discountModel.Url = item.CoverImage;
                                discountModel.SubTitle = item.Subtitle;

                                #region 状态
                                if (item.IsExpire)
                                {
                                    discountModel.StatusDesc = "已经过期";
                                    discountModel.Status = 0;
                                }
                                else
                                {
                                    if (item.ReceiveState == CardVoucher.Enum.ReceiveState.Receive)
                                    {
                                        discountModel.StatusDesc = "已经领取";
                                        discountModel.Status = 1;
                                    }
                                    else
                                    {
                                        var curentRewardList = selRewardPlanList.Find(x => x.RefID == item.CVRID);
                                        if (curentRewardList != null)
                                        {
                                            if (curentRewardList.BalancePerDayLimite == 0)
                                            {
                                                discountModel.StatusDesc = "已经领光";
                                                discountModel.Status = 0;
                                            }
                                        }
                                        else
                                        {
                                            discountModel.StatusDesc = "";
                                            discountModel.Status = 2;
                                        }
                                    }
                                }
                                #endregion

                                disCountList.Add(discountModel);
                            }
                            result.Data = disCountList;
                        }
                    }
                }
                else
                {
                    result.Code = CodeEnum.Error.GetValue();
                    result.Message = "奖励计划不存在";
                    return result;
                }
            }
            else
            {
                result.Code = CodeEnum.Error.GetValue();
                result.Message = CodeEnum.Error.GetDesc();
                return result;
            }
            #endregion
            return result;
        }

        /// <summary>
        /// 通过ID查询
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public Task<Promotion> GetPromotionByID(long id)
        {
            return promotionRepo.Get(id);
        }

        #endregion 

        /// <summary>
        /// 优惠、活动实体转换
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="isSmallType">（true：图文模式，false：大图模式）</param>
        /// <param name="isDetail">是否详细信息</param>
        /// <returns></returns>
        private PromotionModel GetData(Promotion entity, PromotionDisplayStyle promotionDisplayStyle, bool isDetail = false)
        {
            PromotionModel returnModel = new PromotionModel();
            returnModel.CouponSysType = entity.CouponSysType;
            returnModel.ID = entity.ID;
            returnModel.MallID = entity.MallID;
            returnModel.Name = entity.Name;
            returnModel.SubTitle = entity.SubTitle;
            returnModel.StartTime = entity.StartTime;
            returnModel.EndTime = entity.EndTime;
            returnModel.IsNeedSignUp = entity.IsNeedSign;
            returnModel.SignStartTime = Convert.ToDateTime(entity.SignStartTime);
            returnModel.SignEndTime = Convert.ToDateTime(entity.SignEndTime);
           
            

            var shareModel = entity.WeixinRelay;
            if (shareModel != null)
            {
                returnModel.CanWeixinShare = entity.CanWeixinShare;
                returnModel.ShareContent = entity.WeixinRelay.Content;
                returnModel.SharePhoto = entity.WeixinRelay.Photo;
                returnModel.ShareTitle = entity.WeixinRelay.Title;
            }

            var currentDate = DateTime.Now;
            if (entity.StartTime > currentDate)//即将开始
            {
                returnModel.Status = 2;
            }
            else if (entity.EndTime < currentDate)//已结束
            {
                returnModel.Status = 3;
            }
            else
            {
                returnModel.Status = 1; //进行中
            }

            switch (promotionDisplayStyle)
            {
                case PromotionDisplayStyle.SmallGraphic:
                    returnModel.Photo = string.IsNullOrWhiteSpace(entity.PhotoForList) ? entity.Photo : entity.PhotoForList;
                    break;
                case PromotionDisplayStyle.BigGraphicVerlay:
                case PromotionDisplayStyle.BigImage:
                case PromotionDisplayStyle.BigGraphicSeparate:
                case PromotionDisplayStyle.BigGraphicSeparateWithCenterTitle:
                    returnModel.Photo = entity.Photo;
                    break;
                case PromotionDisplayStyle.TwoGraphic:
                    returnModel.Photo = string.IsNullOrWhiteSpace(entity.MidPhotoForList) ? entity.Photo : entity.MidPhotoForList;
                    break;
            }
            if (isDetail)
            {
                returnModel.Article = entity.Article;
                returnModel.IsNeedCardType = entity.IsNeedCardType;
                returnModel.MallCardTypeIDList = entity.MallCardTypeIDList;
                returnModel.MallCardTypeName = entity.MallCardTypeName;
                returnModel.Pact = entity.Pact;
                returnModel.TotalCountLimit = entity.TotalCountLimit;

                returnModel.IsAllCardType = entity.IsAllCardType;
                returnModel.IsAudit = entity.IsAudit;
                returnModel.IsDeductionBonus = entity.IsDeductionBonus;
                returnModel.DeductionBonus = entity.DeductionBonus;
                returnModel.IsWriteRI = entity.IsWriteRI;

                returnModel.MemberLimit = entity.MemberLimit;

                returnModel.IsBindMobile = entity.IsBindMobile;
            }

            return returnModel;
        }

        /// <summary>
        /// 我参加的活动
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        public async Task<MyPromotionListResponse> MyPromotionList(long mallID, long uid, int pageIndex, int pageSize)
        {
            MyPromotionListResponse result = new MyPromotionListResponse();
            var promotionSignList = await promotionSignRepo.GetListAsync(x => x.MallID == mallID && x.UID == uid, sortExp: s => s.ID, sortType: SortType.Descending, limit: pageSize, skip: (pageIndex - 1) * pageSize);
            var promotionIds = promotionSignList.Select(x => x.PromotionID);

            var promotionList = await promotionRepo.GetListAsync(x => promotionIds.Contains(x.ID));
            result.Data = new List<MyPromotionModel>();
            promotionSignList.ForEach(x =>
            {
                var promotion = promotionList.Find(p => p.ID == x.PromotionID);
                if (promotion != null)
                {
                    var adModel = GetData(promotion, PromotionDisplayStyle.SmallGraphic);
                    result.Data.Add(new MyPromotionModel()
                    {
                        ID = adModel.ID,
                        Name = adModel.Name,
                        SubTitle = adModel.SubTitle,
                        Photo = adModel.Photo,
                        StartTime = adModel.StartTime,
                        EndTime = adModel.EndTime,
                        Status = adModel.Status,
                        AuditStatus = x.AuditStatus.HasValue ? (int)x.AuditStatus : (int)AuditStatus.AuditYes
                    });
                }
            });

            return result;
        }

        /// <summary>
        /// 首页活动优惠列表
        /// </summary>
        /// <param name="request"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<PromotionIndexListResponse> GetProIndexListV2(GetPromotionRequest request)
        {
            PromotionIndexListResponse result = new PromotionIndexListResponse();
            result.Data = new PromotionIndexListModel();

            #region 基础信息获取和判断
            if (request.MallID <= 0)
            {
                result.Code = CodeEnum.Error.GetValue();
                result.Message = CodeEnum.Error.GetDesc();
                return result;
            }
            var model = await ptRepo.GetEntityByID(request.MallID, request.Type, -1);
            model = GetPromotionDisplayStyle(model);
            if (model == null)
            {
                result.Code = CodeEnum.Success.GetValue();
                result.Message = CodeEnum.Success.GetDesc();
                return result;
            }
            #endregion

            #region 是否在首页展示往期回顾列表
            if (!model.IsLookBackShow && request.dataType == 1)
            {
                result.Code = CodeEnum.DataIsNull.GetValue();
                result.Message = CodeEnum.DataIsNull.GetDesc();
                return result;
            }
            #endregion

            result.Data.PromotionDisplayStyle = model.PromotionDisplayStyle.Value;
            #region 获取优惠、活动
            result.Data.PromotionModelList = new List<PromotionLModel>();
            var promotionList = await promotionRepo.GetList(request.MallID, request.Type, null, request.CategoryID, request.SubCategoryID, request.orderField, request.pageIndex, request.pageSize, 0, null, request.dataType,request.StartDate,request.EndDate);
            if (promotionList == null || promotionList.Count == 0)
            {
                result.Code = CodeEnum.Success.GetValue();
                result.Message = CodeEnum.Success.GetDesc();
                return result;
            }
            if (promotionList != null && promotionList.Count > 0)
            {
                foreach (var item in promotionList)
                {
                    var returnEntity = GetData(item, model.PromotionDisplayStyle.Value);
                    result.Data.PromotionModelList.Add(new PromotionLModel()
                    {
                        SubTitle = returnEntity.SubTitle,
                        Status = returnEntity.Status,
                        StartTime = returnEntity.StartTime,
                        EndTime = returnEntity.EndTime,
                        ID = returnEntity.ID,
                        MallID = returnEntity.MallID,
                        Name = returnEntity.Name,
                        Photo = returnEntity.Photo
                    });
                }
            }

            #endregion 
            return result;
        }


        ///// <summary>
        ///// 获取商户相关优惠列表（用于商户详情页）
        ///// 关联关系：优惠带有商户相关的券
        ///// </summary>
        //public async Task<PromotionIndexListResponse> GetShPromotionList(GetShPromotionListRequest request)
        //{
        //    PromotionIndexListResponse result = new PromotionIndexListResponse();
        //    result.Data = new PromotionIndexListModel();
        //    if (request.MallID <= 0)
        //    {
        //        result.Code = CodeEnum.Error.GetValue();
        //        result.Message = CodeEnum.Error.GetDesc();
        //        return result;
        //    }
        //    var model = await ptRepo.GetEntityByID(request.MallID, Enum.PromotionUsedForType.Promotion, -1);
        //    model = GetPromotionDisplayStyle(model);
        //    if (model == null)
        //    {
        //        result.Code = CodeEnum.Success.GetValue();
        //        result.Message = CodeEnum.Success.GetDesc();
        //        return result;
        //    }
        //    result.Data.PromotionDisplayStyle = model.PromotionDisplayStyle.Value;

        //    #region 获取商户优惠列表
        //    List<PromotionModel> promotionModelList = new List<PromotionModel>();
        //    var shopIDList = new List<long> { request.ShopID };
        //    var reqCard = new CouponCardVoucherRuleSearchParam()
        //    {
        //        MallID = request.MallID,
        //        JoinShopIDList = shopIDList
        //    };
        //    //取得商户与券关系
        //    var resCard = await Mc.CardVoucher.Service.Client.APIClient.GetInstance.GetCVRByMallIDAndShopIDList(reqCard);
        //    if (resCard.Code != CardVoucher.Enum.Code.Success)
        //    {
        //        result.Code = 0;
        //        result.Message = "获取券信息失败，" + resCard.Code + resCard.Message;
        //        return result;
        //    }
        //    var cardList = resCard.Data;
        //    if (cardList != null && cardList.Count > 0)
        //    {

        //        //取得优惠与券关系
        //        var promotionList = await promotionRepo.GetPromotionList(request.MallID, cardList.Select(t => t.ID).ToList(), request.DataType);
        //        if (promotionList == null || promotionList.Count == 0)
        //        {
        //            result.Code = CodeEnum.Success.GetValue();
        //            result.Message = CodeEnum.Success.GetDesc();
        //            return result;
        //        }
        //        if (promotionList != null && promotionList.Count > 0)
        //        {
        //            foreach (var item in promotionList)
        //            {
        //                var returnEntity = GetData(item, model.PromotionDisplayStyle.Value);

        //                promotionModelList.Add(returnEntity);
        //            }
        //        }
        //    }
        //    result.Data.PromotionModelList = promotionModelList;
        //    #endregion

        //    return result;
        //}

        #region 活动报名 相关
        public async Task<PromotionSignInfoResponse> GetSignUpInfo(long mallID, long promotionID, long uid)
        {
            PromotionSignInfoResponse result = new PromotionSignInfoResponse();
            DateTime nowTime = DateTime.Now;
            //查询当前这个活动是否存在且可用
            var promotion = await promotionRepo.GetAsync(t => t.UsedForType == Enum.PromotionUsedForType.Activity && t.ID == promotionID && t.Status == Enum.Status.Normal);

            #region 没有查询到或者不在报名时间段里面
            if (promotion == null)
            {
                result.Code = CodeEnum.PromtionAndActivityNotExist.GetValue();
                result.Message = CodeEnum.PromtionAndActivityNotExist.GetDesc();
                return result;
            }
            if (promotion.IsNeedSign && (promotion.SignStartTime >= nowTime || promotion.SignEndTime <= nowTime))
            {
                result.Code = CodeEnum.ActivityNotSignTime.GetValue();
                result.Message = CodeEnum.ActivityNotSignTime.GetDesc();
                return result;
            }
            #endregion

            #region 活动不需要填写报名信息
            if (!promotion.IsWriteRI)
            {
                result.Code = CodeEnum.ActivityNeedNotWirteSignUpInfo.GetValue();
                result.Message = CodeEnum.ActivityNeedNotWirteSignUpInfo.GetDesc();
                return result;
            }
            #endregion

            #region 是否已经成功报名过该活动
            var promotionSign = await promotionSignRepo.GetAsync(x => x.MallID == mallID && x.PromotionID == promotionID && x.UID == uid && x.Status != Status.Deleted);
            if (promotionSign != null && promotionSign.Status == Status.Normal)
            {
                result.Code = CodeEnum.ActivityIsSign.GetValue();
                result.Message = CodeEnum.ActivityIsSign.GetDesc();
                return result;
            }
            #endregion

            result.Data = Mc.Util.ModelConverter.ConvertObject<List<PromotionSignField>, List<PromotionSignInfoModel>>(promotion.PSingleFieldList);
            if (result.Data != null)
            {
                var fieldRefIds = result.Data.Where(f => f.RefID > 0).Select(f => f.RefID);
                var optionsRelations = await basicDictRepo.GetListAsync(x => fieldRefIds.Contains(x.ParentID) && x.Status == Status.Normal);
                foreach (var field in result.Data)
                {
                    field.OptionsRelationsCModel = new List<OptionsRelationsCModel>();
                    var options = optionsRelations.Where(x => x.ParentID == field.RefID);
                    foreach (var option in options)
                    {
                        field.OptionsRelationsCModel.Add(new OptionsRelationsCModel()
                        {
                            ID = option.Code,
                            Name = option.Name
                        });
                    }
                }
            }

            return result;
        }


        /// <summary>
        /// 活动报名
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<SubmitSignInfoResponse> SignUp(PromotionSignRequest request)
        {
            SubmitSignInfoResponse response = new SubmitSignInfoResponse();
            try
            {
                string userName = string.Empty;
                string nickName = string.Empty;
                DateTime nowTime = DateTime.Now;
                //查询当前这个活动是否存在且可用
                var promotionModel = await promotionRepo.GetAsync(t => t.UsedForType == Enum.PromotionUsedForType.Activity && t.ID == request.PromotionID && t.Status == Enum.Status.Normal);
                #region 没有查询到或者不在报名时间段里面
                if (promotionModel == null)
                {
                    response.Code = CodeEnum.PromtionAndActivityNotExist.GetValue();
                    response.Message = CodeEnum.PromtionAndActivityNotExist.GetDesc();
                    return response;
                }
                if (promotionModel.IsNeedSign && (promotionModel.SignStartTime >= nowTime || promotionModel.SignEndTime <= nowTime))
                {
                    response.Code = CodeEnum.ActivityNotSignTime.GetValue();
                    response.Message = CodeEnum.ActivityNotSignTime.GetDesc();
                    return response;
                }
                #endregion

                #region 是否已经成功报名过该活动
                var promotionSign = await promotionSignRepo.GetAsync(x => x.MallID == request.MallID && x.PromotionID == request.PromotionID && x.UID == request.UID && x.Status != Status.Deleted);
                if (promotionSign != null && promotionSign.Status == Status.Normal)
                {
                    response.Code = CodeEnum.ActivityIsSign.GetValue();
                    response.Message = CodeEnum.ActivityIsSign.GetDesc();
                    return response;
                }
                #endregion

                #region 获取用户基本信息
                var userRequest = new ClientUser.Service.ContractModel.UserGetRequest()
                {
                    MallID = request.MallID,
                    UID = request.UID
                };
                var userResponse = await ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(userRequest);
                if (userResponse.Code != CodeEnum.Success.GetValue() || userResponse.Data == null)
                {
                    response.Code = CodeEnum.UserIsNullForLogin.GetValue();
                    response.Message = CodeEnum.UserIsNullForLogin.GetDesc();
                    return response;
                }
                else
                {
                    userName = userResponse.Data.UserName;
                    nickName = userResponse.Data.NickName;
                    request.Mobile = userResponse.Data.Mobile;
                }
                #endregion

                #region 是否需要绑定手机号的判断
                if (promotionModel.IsBindMobile && string.IsNullOrEmpty(request.Mobile))
                {
                    response.Code = CodeEnum.UserMobileNotExist.GetValue();
                    response.Message = CodeEnum.UserMobileNotExist.GetDesc();
                    return response;
                }
                #endregion

                #region 获取会员信息
                var reqMCard = new ClientUser.Service.ContractModel.MallCardGetRequest()
                {
                    MallID = request.MallID,
                    UserID = request.UID
                };
                var resMCard = ClientUser.Service.Client.APIClient.GetInstance.GetMallCard(reqMCard);
                if (resMCard.Code == CodeEnum.Success.GetValue())
                {
                    request.CardNo = resMCard.Data.CardNo;
                    request.CardTypeID = resMCard.Data.CardTypeID.Value;
                }
                #endregion

                #region 是否有会员等级限制
                if (promotionModel.IsNeedCardType)
                {
                    #region 会员报名限制
                    if (resMCard.Code != CodeEnum.Success.GetValue())
                    {
                        response.Code = CodeEnum.MallCardIsNull.GetValue();
                        response.Message = CodeEnum.MallCardIsNull.GetDesc();
                        return response;
                    }
                    #endregion
                    if (!promotionModel.MallCardTypeIDList.Contains(request.CardTypeID))
                    {
                        response.Code = CodeEnum.ActivityCardLevel.GetValue();
                        response.Message = CodeEnum.ActivityCardLevel.GetDesc();
                        return response;
                    }
                }
                #endregion

                #region 填写的报名信息验证 TODO（此功能留待下一期再做）
                #endregion

                #region 是否有人数限制（做支持并发的总人数加法）（兼容老版本的活动数据，新版本的活动舍弃TotalCountLimit和TotalSignCount，改为券的投放量和领取量来控制）
                if (promotionModel.TotalCountLimit.HasValue)
                {
                    var promotion = await promotionRepo.FindOneAndUpdateAsync(x => x.ID == promotionModel.ID && x.TotalSignCount < promotionModel.TotalCountLimit.Value, PromotionRepo.Update.Inc(s => s.TotalSignCount, 1));
                    if (promotion == null)
                    {
                        response.Code = CodeEnum.ActivitySignOut.GetValue();
                        response.Message = CodeEnum.ActivitySignOut.GetDesc();
                        return response;
                    }
                }
                //新版本人数限制（不需要审核时，直接在领券的时候会自动判断名额是否满，需要审核时不会在此发券，需要手动判断名额是否满）
                if (promotionModel.IsAudit)
                {
                    //此判断为兼容老的活动数据（注：老的活动数据是没有券的）
                    if (promotionModel.RewardPlanList != null && promotionModel.RewardPlanList.Count == 1 && promotionModel.RewardPlanList[0].RefID > 0)
                    {
                        //报名人数（旧版的可能没有报名人数限制，但新版的只要需要报名，就肯定有报名人数限制）
                        long signCount = await promotionSignRepo.GetCountByPID(request.MallID, request.PromotionID);
                        if (signCount >= promotionModel.RewardPlanList[0].UseNumber)
                        {
                            response.Code = CodeEnum.ActivitySignOut.GetValue();
                            response.Message = CodeEnum.ActivitySignOut.GetDesc();
                            return response;
                        }
                    }
                }
                #endregion

                var insertEntity = GetData(request);  //实体转换
                insertEntity.UserName = userName;
                insertEntity.Status = Status.Freezed;
                //防止重复提交数据（发券和积分扣减）
                if (promotionSign != null && !string.IsNullOrEmpty(promotionSign.IdentityID))
                {
                    insertEntity.IdentityID = promotionSign.IdentityID;
                }
                else
                {
                    insertEntity.IdentityID = Guid.NewGuid().ToString();
                }

                //添加之前再判断下，
                var promotionSign2 = await promotionSignRepo.GetAsync(x => x.MallID == request.MallID && x.PromotionID == request.PromotionID && x.UID == request.UID && x.Status != Status.Deleted);
                if (promotionSign2 != null && promotionSign2.Status == Status.Normal)
                {
                    response.Code = CodeEnum.ActivityIsSign.GetValue();
                    response.Message = CodeEnum.ActivityIsSign.GetDesc();
                    return response;
                }

                //添加报名（只生成部分报名数据）
                await promotionSignRepo.InsertAsync(insertEntity);

                #region 验证报名信息的必填项
                if (promotionModel.IsWriteRI)
                {
                    insertEntity.PSingleFieldValueList = Newtonsoft.Json.JsonConvert.DeserializeObject<List<Entity.PromotionSignFieldValue>>(request.SignUpInfo);
                    foreach (var item in insertEntity.PSingleFieldValueList)
                    {
                        var itemSign = promotionModel.PSingleFieldList.Find(x => x.ID == item.ID);
                        if (itemSign != null && itemSign.IsMust && string.IsNullOrWhiteSpace(item.Value))
                        {
                            response.Code = CodeEnum.ActivitySignUpInfoIncomplete.GetValue();
                            response.Message = CodeEnum.ActivitySignUpInfoIncomplete.GetDesc();
                            return response;
                        }
                    }
                }
                #endregion

                #region 是否需要做积分扣减
                if (promotionModel.IsDeductionBonus)
                {
                    var bonusRequest = new ClientUser.Service.ContractModel.BonusPostRequest()
                    {
                        UserID = request.UID,
                        MallID = request.MallID,
                        Bonus = -promotionModel.DeductionBonus,
                        BonusAction = ClientUser.Enum.BonusAction.Activity_Redu,
                        BonusTime = DateTime.Now,
                        RefID = insertEntity.IdentityID,
                        Reason = "积分参加活动"
                    };

                    try
                    {
                        var bonusResponse = await ClientUser.Service.Client.APIClient.GetInstance.ModifyVipBonusAsync(bonusRequest);
                        //不属于直接扣除成功和已经扣除成功过的Code都算失败
                        if (bonusResponse.Code != CodeEnum.Success.GetValue() && bonusResponse.Code != CodeEnum.RepeatSubmit.GetValue())
                        {
                            response.Code = CodeEnum.Fail.GetValue();
                            response.Message = bonusResponse.Message;
                            return response;
                        }
                    }
                    catch (Exception ex)
                    {
                        response.Code = CodeEnum.Fail.GetValue();
                        response.Message = ex.Message;
                        return response;
                        throw;
                    }

                    insertEntity.DeductionBonus = promotionModel.DeductionBonus;
                    await promotionSignRepo.UpdateOneAsync(x => x.ID == insertEntity.ID, insertEntity, true);
                }
                #endregion

                //是否需要审核
                if (promotionModel.IsAudit)
                {
                    insertEntity.AuditStatus = AuditStatus.NotAudit;
                    //需要审核的话，到此处报名单的流程就完成了
                    insertEntity.Status = Status.Normal;
                }
                else //不需要审核的时候，到此处就已经基本报名成功，只剩将报名信息存入数据库
                {

                   // var config = await GetCouponConfig(promotionModel.MallID);
                    if (promotionModel .CouponSysType== 2) // 集团
                    {
                        #region 集团券
                        var parmes = new Mc.CouponThird.API.ContractModel.DTO.SendThirdCouponParam();
                        parmes.ChangeChannel = Mc.CouponThird.Enum.CouponPutInChannel.Activity;
                        //  parmes.ChangePeople = Identity.CMSUser.Name;
                        //  parmes.ChangePeopleID = Identity.CMSUser.ID;
                        // IsAllSuccess=true,
                        parmes.MallID = request.MallID;
                        parmes.ThirdType = Mc.CouponThird.Enum.ThirdType.YinLi;
                        parmes.TraceID = insertEntity.IdentityID;
                        parmes.UserList = new List<Mc.CouponThird.API.ContractModel.DTO.SendThirdCoupon_UserInfo>();
                       

                        parmes.UserList.Add(new Mc.CouponThird.API.ContractModel.DTO.SendThirdCoupon_UserInfo()
                        {
                            
                            BussinessID = null,
                            NickName = nickName,
                            UserName = userName,
                            CardNo = request.CardNo,
                            Mobile = request.Mobile,
                            PICMID = promotionModel.RewardPlanList[0].RefID,
                            TraceID = insertEntity.IdentityID,
                            UserID = request.UID
                        });


                        try
                        {

                            var seedRes = await Mc.CouponThird.API.Client.CouponThirdAPIClient.GetInstance.BatchSendCouponAsync(parmes);
                            if (seedRes.Code != Mc.CouponThird.ClientCode.APIClientCode.Success)
                            {
                                response.Code = (int)seedRes.Code;// CodeEnum.Fail.GetValue();
                                response.Message = seedRes.Message;// "发券失败!";
                                return response;
                            }
                            var resModel = seedRes.Data.FirstOrDefault();


                            if (resModel.Code != Mc.CouponThird.ClientCode.APIClientCode.Success)
                            {
                                response.Code = (int)resModel.Code; //CodeEnum.Fail.GetValue();
                                response.Message = resModel.CodeMsg;// "发券失败!";
                                return response;
                            }
                            insertEntity.CouponID = resModel.PICMID;
                            insertEntity.Vcode = resModel.VCode;
                            insertEntity.Status = Status.Normal;
                        }
                        catch (Exception ex)
                        {
                            //发券报错，则流程到此结束，属于未成功状态
                            await promotionSignRepo.UpdateOneAsync(x => x.ID == insertEntity.ID, insertEntity, true);
                            response.Code = CodeEnum.Fail.GetValue();
                            response.Message = ex.Message;
                            return response;
                            throw;
                        } 
                        #endregion
                    }
                    else
                    {
                        #region 将活动对应的券发给用户  ------------2.0发券接口

                        //此判断为兼容老的活动数据（注：老的活动数据是没有券的）
                        if (promotionModel.RewardPlanList != null && promotionModel.RewardPlanList.Count == 1 && promotionModel.RewardPlanList[0].RefID > 0)
                        {
                            var coupReq = new Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCouponParam();
                            coupReq.IsAllSuccess = true;
                            coupReq.MallID = request.MallID;
                            coupReq.ChangeChannel = CardVoucher.Enum.CouponChangeChannelV2.Activity;
                            coupReq.ChangePlatform = CardVoucher.Enum.CouponChangePlatformV2.Web;  // Mc.CardVoucher.Enum.OPType.Web;
                            coupReq.ReceiveState = CardVoucher.Enum.ReceiveState.Receive;
                            coupReq.UserList = new List<Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCoupon_UserInfo>();

                            coupReq.UserList.Add(new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCoupon_UserInfo()
                            {
                                BussinessID = null,
                                NickName = nickName,
                                UserName = userName,
                                CardNo = request.CardNo,
                                Mobile = request.Mobile,
                                PICMID = promotionModel.RewardPlanList[0].RefID,
                                TraceID = insertEntity.IdentityID,
                                UserID = request.UID
                            });

                            try
                            {
                                Coupon.API.ContractModel.APIResponse<List<Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCouponModel>>
                                seedRes = await Coupon.API.Client.V1.CouponAPIClient.GetInstance.SendCoupon(coupReq);
                                if (seedRes.Code != Coupon.API.ClientCode.APIClientCode.Success)
                                {
                                    response.Code = CodeEnum.Fail.GetValue();
                                    response.Message = "发券失败!";
                                    return response;
                                }
                                var resModel = seedRes.Data.FirstOrDefault();

                                if (resModel.Code == Coupon.API.ClientCode.APIClientCode.CouponReceive)
                                {
                                    response.Code = CodeEnum.Fail.GetValue();
                                    response.Message = Coupon.API.ClientCode.APIClientCode.CouponReceive.GetDesc();
                                    return response;
                                }
                                if (resModel.Code != Coupon.API.ClientCode.APIClientCode.Success)
                                {
                                    response.Code = CodeEnum.Fail.GetValue();
                                    response.Message = "发券失败!";
                                    return response;
                                }
                                insertEntity.CouponID = resModel. CVIID;
                                insertEntity.Status = Status.Normal;
                            }
                            catch (Exception ex)
                            {
                                //发券报错，则流程到此结束，属于未成功状态
                                await promotionSignRepo.UpdateOneAsync(x => x.ID == insertEntity.ID, insertEntity, true);
                                response.Code = CodeEnum.Fail.GetValue();
                                response.Message = ex.Message;
                                return response;
                                throw;
                            }
                        }
                        #endregion
                    }



                    #region 将活动对应的券发给用户 1.0（只有单张券）
                    //try
                    //{
                    //    //此判断为兼容老的活动数据（注：老的活动数据是没有券的）
                    //    if (promotionModel.RewardPlanList != null && promotionModel.RewardPlanList.Count == 1 && promotionModel.RewardPlanList[0].RefID > 0)
                    //    {
                    //        var couponParam = new CardVoucher.ContractModel.GetCouponParam()
                    //        {
                    //            mallID = request.MallID,
                    //            picmID = promotionModel.RewardPlanList[0].RefID,
                    //            userID = request.UID,
                    //            userName = userName,
                    //            nickName = nickName,
                    //            cardNo = request.CardNo,
                    //            mobile = request.Mobile,
                    //            getType = CardVoucher.Enum.OPType.Lapp,
                    //            receiveState = CardVoucher.Enum.ReceiveState.Receive,
                    //            traceID = insertEntity.IdentityID
                    //        };
                    //        var couponSyncOne = await Mc.CardVoucher.Service.Client.APIClient.GetInstance.GetCoupon_Lapp(couponParam);
                    //        if (couponSyncOne.Code != CardVoucher.Enum.Code.Success && couponSyncOne.Code != CardVoucher.Enum.Code.CouponReceive)
                    //        {
                    //            if (couponSyncOne.Code == CardVoucher.Enum.Code.StockNotEnough ||
                    //                couponSyncOne.Code == CardVoucher.Enum.Code.EDGetInventoryShortage ||
                    //                couponSyncOne.Code == CardVoucher.Enum.Code.UserGetInventoryShortage)
                    //            {
                    //                throw new Exception(CodeEnum.ActivitySignOut.GetDesc());
                    //            }
                    //            else
                    //            {
                    //                //throw new Exception("活动报名失败，请稍后重试");
                    //                throw new Exception(couponSyncOne.Message);
                    //            }
                    //        }
                    //        else
                    //        {
                    //            insertEntity.CouponID = couponSyncOne.Data.ID;
                    //        }
                    //    }
                    //    //若能执行到此处的话，则表示发券成功了（兼容老数据）
                    //    insertEntity.Status = Status.Normal;
                    //}
                    //catch (Exception ex)
                    //{
                    //    //发券报错，则流程到此结束，属于未成功状态
                    //    await promotionSignRepo.UpdateOneAsync(x => x.ID == insertEntity.ID, insertEntity, true);

                    //    response.Code = CodeEnum.Fail.GetValue();
                    //    response.Message = ex.Message;
                    //    return response;
                    //}
                    #endregion
                }

                //保存报名相关信息（默认当作此数据时不会引发Exception）（报名流程已经完成）
                await promotionSignRepo.UpdateOneAsync(x => x.ID == insertEntity.ID, insertEntity, true);
                //await promotionSignRepo.InsertAsync(insertEntity);
                response.Data = new SubmitSignInfoModel() { SignResult = true, IsNeedAudit = promotionModel.IsAudit, IsNeedDeduBonus = promotionModel.IsDeductionBonus };

                #region 报名成功后推送消息通知（前提是不需要审核）
                if (!promotionModel.IsAudit)
                {
                    #region 推送消息通知
                    try
                    {
                        //消息推送参数
                        Dictionary<string, string> parameters = new Dictionary<string, string>();
                        parameters.Add("activityTime", string.Format("{0:F}", promotionModel.StartTime));
                        parameters.Add("activityId", request.PromotionID.ToString());
                        parameters.Add("activityName", promotionModel.Name);
                        TemplateMessage templateMessage = new TemplateMessage()
                        {
                            BusinessId = request.PromotionID.ToString(),
                            BusinessModuleId = "activity",
                            BusinessNodeId = "activitysignsuccess",
                            MallId = (int)request.MallID,
                            Parameters = parameters,
                            UserId = request.UID
                        };
                        //推送消息
                        TemplateMessageService.Instance.SendAsync(templateMessage);
                    }
                    catch (Exception ex) { }
                    #endregion
                }
                #endregion
            }
            catch (Exception ex)
            {
                response.Code = CodeEnum.Fail.GetValue();
                response.Message = "活动报名失败，请稍后重试";
                return response;
            }

            #region 报名统计
            try
            {
                await DayStat(request.MallID, 0, request.PromotionID, request.UID, GetDaysNumber(), false);
                await TotalStat(request.MallID, 0, request.PromotionID, request.UID, false);
            }
            catch { }
            #endregion

            return response;
        }

        private async Task<Coupon.API.ContractModel.DTO.V1.CouponConfigModel> GetCouponConfig(long mallId)
        {
            var parm = new Mc.Coupon.API.ContractModel.DTO.V1.GetCouponConfigParam();
            parm.mallID = mallId;

            var result = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetCouponConfigAsync(parm);
            if (result.Code == Coupon.API.ClientCode.APIClientCode.Success)
            {
                return result.Data;
            }
            else
            {
                return null;
            }
        }





        ///// <summary>
        ///// 在增加报名总人数之后的流程中，若有某一步失败，则将报名总人数还回来（-1）
        ///// </summary>
        ///// <param name="promoID"></param>
        ///// <returns></returns>
        //private async Task ReturnTotalSignCount(long promoID)
        //{
        //    await promotionRepo.FindOneAndUpdateAsync(x => x.ID == promoID, PromotionRepo.Update.Inc(s => s.TotalSignCount, -1));
        //}

        /// <summary>
        /// 实体转换
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        private PromotionSign GetData(PromotionSignRequest entity)
        {
            return new PromotionSign()
            {
                CardNo = entity.CardNo,
                MallID = entity.MallID,
                Mobile = entity.Mobile,
                PromotionID = entity.PromotionID,
                PromotionName = entity.PromotionName,
                UID = entity.UID,
                SignTime = DateTime.Now
            };
        }

        #region 活动报名统计相关
        /// <summary>
        /// 每日统计
        /// </summary>
        private async Task DayStat(long mallID, long shopID, long activityID, long userID, long createTimeCount, bool isConsume)
        {
            #region 每日统计
            //商场+活动+用户111 今天
            await promotionSignDailyStatRepo.Statistics("111", mallID, shopID, activityID, userID, createTimeCount, isConsume);

            //商场100 今天
            await promotionSignDailyStatRepo.Statistics("100", mallID, shopID, 0, 0, createTimeCount, isConsume);

            //商场+活动110 今天
            await promotionSignDailyStatRepo.Statistics("110", mallID, shopID, activityID, 0, createTimeCount, isConsume);

            //商场+用户101 今天
            await promotionSignDailyStatRepo.Statistics("101", mallID, shopID, 0, userID, createTimeCount, isConsume);

            //用户001 今天
            await promotionSignDailyStatRepo.Statistics("001", 0, 0, 0, userID, createTimeCount, isConsume);
            #endregion
        }

        /// <summary>
        /// 总数统计
        /// </summary>
        private async Task TotalStat(long mallID, long shopID, long activityID, long userID, bool isConsume)
        {
            #region 总数统计
            //商场+活动+用户111 今天
            await promotionSignTotalStatRepo.Statistics("111", mallID, shopID, activityID, userID, isConsume);

            //商场100 今天
            await promotionSignTotalStatRepo.Statistics("100", mallID, shopID, 0, 0, isConsume);

            //商场+活动110 今天
            await promotionSignTotalStatRepo.Statistics("110", mallID, shopID, activityID, 0, isConsume);

            //商场+用户101 今天
            await promotionSignTotalStatRepo.Statistics("101", mallID, shopID, 0, userID, isConsume);

            //用户001 今天
            await promotionSignTotalStatRepo.Statistics("001", 0, 0, 0, userID, isConsume);
            #endregion

        }
        #endregion

        /// <summary>
        /// 获取当前时间的天数
        /// </summary>
        /// <returns></returns>
        private long GetDaysNumber()
        {
            return Convert.ToInt64(Math.Floor(DateTime.Now.Subtract(new DateTime(1970, 1, 1)).TotalDays));
        }

        #endregion
    }
}
