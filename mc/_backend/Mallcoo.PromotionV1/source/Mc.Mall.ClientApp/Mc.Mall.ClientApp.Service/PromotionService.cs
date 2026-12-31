using Mc.CardVoucher.ContractModel;
using Mc.ClientUser.Service.ContractModel;
using Mc.Mall.ClientApp.Repository;
using Mc.Mall.ClientApp.Service.CacheUtil;
using Mc.Mall.ClientApp.Service.ContractModel;
using Mc.Mall.Code;
using Mc.Mall.Entity;
using Mc.Mall.Enum;
using Mc.MemberPro.ContractModel.Service.V1.MemberPlus;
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

        private static MallService mallService = new MallService();
        /// <summary>
        /// Type
        /// </summary>
        private static PromotionCategoryRepo ptRepo = RepositoryContainer.Resolve<PromotionCategoryRepo>();

        /// <summary>
        /// 活动、优惠
        /// </summary>
        private static PromotionRepo promotionRepo = RepositoryContainer.Resolve<PromotionRepo>();
        private static PromotionSignRepo promotionSignRepo = RepositoryContainer.Resolve<PromotionSignRepo>();
        private static PromotionSessionRepo promotionSessionRepo = RepositoryContainer.Resolve<PromotionSessionRepo>();
        private static PromotionSignDailyStatRepo promotionSignDailyStatRepo = RepositoryContainer.Resolve<PromotionSignDailyStatRepo>();
        private static PromotionSignTotalStatRepo promotionSignTotalStatRepo = RepositoryContainer.Resolve<PromotionSignTotalStatRepo>();
        private static BasicDictRepo basicDictRepo = RepositoryContainer.Resolve<BasicDictRepo>();
        private static PromotionSignFieldRepo promotionSignFieldRepo = RepositoryContainer.Resolve<PromotionSignFieldRepo>();

        private static PromotionEDReceiveRecordRepo promotionEDReceiveRecordRepo = RepositoryContainer.Resolve<PromotionEDReceiveRecordRepo>();
        private static PromotionUserReceiveRecordRepo promotionUserReceiveRecordRepo = RepositoryContainer.Resolve<PromotionUserReceiveRecordRepo>();
        private static PromotionUserEDReceiveRecordRepo promotionUserEDReceiveRecordRepo = RepositoryContainer.Resolve<PromotionUserEDReceiveRecordRepo>();

        private static PromotionUserReceiveOrderRepo promotionUserReceiveOrderRepo = RepositoryContainer.Resolve<PromotionUserReceiveOrderRepo>();

        private static PromotionUserReceiveDetailRepo promotionUserReceiveDetailRepo = RepositoryContainer.Resolve<PromotionUserReceiveDetailRepo>();
        private static PromotionOrderRepo promotionOrderRepo = RepositoryContainer.Resolve<PromotionOrderRepo>();
        private static PromotionRefundOrderTaskRepo promotionRefundOrderTaskRepo = RepositoryContainer.Resolve<PromotionRefundOrderTaskRepo>();

        /// <summary>
        /// 活动业务数据
        /// </summary>
        private static ActivitySecondService activitySecondSer = new ActivitySecondService();

        /// <summary>
        /// 领取券记录
        /// </summary>
        private static CouponRepo couponRepo = new CouponRepo();

        /// <summary>
        /// 用户礼包关系
        /// </summary>
        private static UserGiftPackageRepo userGiftPackageRepo = RepositoryContainer.Resolve<UserGiftPackageRepo>();
        /// <summary>
        /// redis
        /// </summary>
        private static PromotionSessionRepo_Redis proSessionRepo_Redis = RepositoryContainer.Resolve<PromotionSessionRepo_Redis>();
        private static ActivityPushRecordRepo activityPushRecordRepo
        {
            get
            {
                return MongoDB.Repository.RepositoryContainer.Resolve<ActivityPushRecordRepo>();
            }
        }
        /// <summary>
        /// 优惠核心
        /// </summary>
        private static PromotionResetDiscountTaskRepo promotionDiscountTaskRepo = RepositoryContainer.Resolve<PromotionResetDiscountTaskRepo>();

        public async Task<UserGiftPackage> UpdateUserGiftPackage(long MallID, long UID, long GiftPackageRefID, long giftPackageID)
        {
            UserGiftPackage userGiftPackage = new UserGiftPackage();
            if (giftPackageID > 0)
            {
                userGiftPackage = await userGiftPackageRepo.FindOneAndUpdateAsync(t => t.MallID == MallID && t.UserID == UID && t.GiftPackageRefID == GiftPackageRefID && t.GiftPackageID == giftPackageID && t.IsGet == false, UserGiftPackageRepo.Update.Set("IsGet", true).Set("GetTime", DateTime.Now));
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
        public async Task<UserGiftPackage> GetUserGiftPackage(long MallID, long UID, long GiftPackageRefID, long giftPackageID)
        {
            UserGiftPackage userGiftPackage = null;
            if (giftPackageID > 0)
            {
                userGiftPackage = await userGiftPackageRepo.GetAsync(t => t.MallID == MallID && t.UserID == UID && t.GiftPackageRefID == GiftPackageRefID && t.GiftPackageID == giftPackageID);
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

            //增加活动类型的缓存，二次数据库查询
            var promotionDisplayStyleResponse = await HuiLocalCache<PromotionDisplayStyleResponse>.Instance().GetCache($"{request.MallID}_{request.Type}_{request.SubCategoryID}_{request.CategoryID}_{request.pageIndex}_promotionDisplayStyleResponse", async () =>
            {
                return await GetPromotionDisplayStyleResponse(request);
            }, seconds: 120);

            #region 是否在首页展示往期回顾列表（此处要做判断需要多查一次，不判断也没关系）
            if (!promotionDisplayStyleResponse.IsLookBackShow && request.dataType == 1)
            {
                result.Data = new PromotionListModel();
                return result;
            }
            #endregion

            result.Data.PromotionDisplayStyle = promotionDisplayStyleResponse.PromotionDisplayStyle;
            result.Data.CalendarBgImg = promotionDisplayStyleResponse.CalendarBgImg;

            #region 获取有效分类
            List<long> categoryIdList = null;
            List<long> subCategoryIdList = null;
            // 获取有效分类的缓存，一次数据库查询
            var tupItem = await HuiLocalCache<Tuple<List<long>, List<long>>>.Instance().GetCache($"{request.MallID}_{request.Type}_GetCategoryList", async () =>
            {
                return await GetCategoryList(mallId: request.MallID, type: request.Type);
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
            var promotionList = await HuiLocalCache<List<Promotion>>.Instance().GetCache($"{request.MallID}_{request.Type}_{request.SubCategoryID}_{request.CategoryID}_{request.orderField}_ {request.pageIndex}_{request.pageSize}_{request.timeType}_{request.isNeedSign}_{request.dataType}_{request.StartDate}_{request.EndDate}_{request.KeyWord}_{categoryIdList}_{subCategoryIdList}_promotionList", async () =>
            {
                return await promotionRepo.GetList(request.MallID, request.Type, null, request.CategoryID, request.SubCategoryID, request.orderField, request.pageIndex, request.pageSize, request.timeType, request.isNeedSign, request.dataType, request.StartDate, request.EndDate, request.KeyWord, categoryIdList: categoryIdList, subCategoryIdList: subCategoryIdList);
            }, seconds: 60);

            bool isHasSurplusSession = false;
            if (promotionList != null && promotionList.Count > 0)
            {
                var sessionList = new List<PromotionSession>();
                if (request.Type == PromotionUsedForType.Activity)
                {
                    // 获取有效的场次信息，一次数据库查询,但这是场次列表
                    sessionList = await HuiLocalCache<List<PromotionSession>>.Instance().GetCache($"{request.MallID}_{string.Join("_", promotionList.Select(o => o.ID).ToList())}_sessionList", async () =>
                    {
                        return await promotionSessionRepo.GetAllSessionListV2(mallId: request.MallID, promotionIdList: promotionList.Select(o => o.ID).ToList());
                    }, seconds: 5);
                }
                /// 30秒过期
                var tsSeconds = DateTime.Now.AddSeconds(30) - DateTime.Now;
                /// 两小时过期
                var tsHours = DateTime.Now.AddHours(2) - DateTime.Now;
                result.Data.PromotionModelList = new List<PromotionLModel>();
                foreach (var item in promotionList)
                {
                    isHasSurplusSession = false;
                    //里面没有查询数据库
                    var adModel = GetData(item, promotionDisplayStyleResponse.PromotionDisplayStyle);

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
                    if (request.Type == PromotionUsedForType.Activity)
                    {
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
                        List<PromotionSign> signs = await HuiLocalCache<List<PromotionSign>>.Instance().GetCache($"{request.MallID}_{item.ID}_{avatars.Length}_PromotionSignList", async () =>
                        {
                            return await promotionSignRepo.GetSignListSimple(item.MallID, item.ID, avatars.Length, isNewest: true);
                        }, seconds: 10);
                        if (signs != null && signs.Count > 0)
                        {
                            var signAvatarList = signs.Select(a => a.Avatar ?? "").ToList();
                            avatars = signs.Select(a => a.Avatar ?? "").ToArray();
                        }
                        #endregion



                    }
                    #endregion

                    #region 活动时如果场次时间中有开始得显示进行中
                    var status = adModel.Status;
                    if (item.UsedForType == PromotionUsedForType.Activity && status == 2
                        && item.IsNeedSign && item.SignStartTime.HasValue && item.SignStartTime.Value < DateTime.Now
                        && item.SignEndTime.HasValue && item.SignEndTime.Value > DateTime.Now)
                    {
                        status = 1;
                    }
                    #endregion

                    #endregion

                    result.Data.PromotionModelList.Add(new PromotionLModel()
                    {
                        ID = adModel.ID,
                        Version = adModel.Version >= 2 ? 2 : 1,
                        EndTime = adModel.EndTime,
                        MallID = adModel.MallID,
                        Name = adModel.Name,
                        Photo = adModel.Photo,
                        StartTime = adModel.StartTime,
                        Status = status,
                        SubTitle = adModel.SubTitle,
                        CategoryID = item.CategoryID.HasValue ? item.CategoryID.Value : 0,
                        CategoryName = item.CategoryName,
                        SubCategoryID = item.SubCategoryID.HasValue ? item.SubCategoryID.Value : 0,
                        SubCategoryName = item.SubCategoryName,
                        Rank = item.Rank,
                        PublishTime = item.CreateTime,
                        ExpireCount = expireCount,
                        RemainingCount = remainingCount,
                        Avatars = avatars,
                        PhotoSmall = adModel.PhotoSmall,
                        IsNeedSignUp = adModel.IsNeedSignUp,
                        IsAudit = item.IsAudit,
                        SignCount = signCount,
                        IsHideSignCount = item.IsHideSignCount,
                        PayAmount = (item.PayType == PromotionPayType.AllMoney || item.PayType == PromotionPayType.Mixed) ? item.PayAmount : 0,
                        PayBonus = ((item.PayType == PromotionPayType.AllBonus || item.PayType == PromotionPayType.Mixed) && item.IsDeductionBonus) ? item.DeductionBonus : 0
                        //item.IsDeductionBonus?item.DeductionBonus:0
                        ,
                        IsHasSurplusSession = isHasSurplusSession
                    });
                }
            }

            return result;
        }

        #endregion

        /// <summary>
        /// 获取PromotionDisplayStyleResponse真实数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PromotionDisplayStyleResponse> GetPromotionDisplayStyleResponse(GetPromotionRequest request)
        {
            PromotionDisplayStyleResponse cacheRes = new PromotionDisplayStyleResponse();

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
            var parentPromotionModel = await ptRepo.GetParentCategory(id: 0, mallID: request.MallID, type: request.Type);
            if (parentID > 0)
            {
                // pcModel =await ptRepo.GetAsync(x => x.ID == parentID);
                pcModel = await ptRepo.GetParentCategory(id: parentID, mallID: request.MallID, type: request.Type);
                pcModel = GetPromotionDisplayStyle(pcModel);
                if (pcModel != null)
                {
                    promotionDisplayStyle = pcModel.PromotionDisplayStyle.Value;
                }
            }
            else
            {
                //查找根结点
                //pcModel = await ptRepo.GetAsync(x => x.MallID == request.MallID && x.ParentID == -1 && x.UsedForType == request.Type);
                pcModel = parentPromotionModel;// await ptRepo.GetParentCategory(id: 0, mallID: request.MallID, type: request.Type);
                pcModel = GetPromotionDisplayStyle(pcModel);
                if (pcModel != null)
                {
                    promotionDisplayStyle = pcModel.PromotionDisplayStyle.Value;
                }
            }

            cacheRes.PromotionDisplayStyle = promotionDisplayStyle;
            cacheRes.CalendarBgImg = parentPromotionModel.CalendarBGImg;
            cacheRes.IsLookBackShow = parentPromotionModel.IsLookBackShow;

            return cacheRes;
        }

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

            //获取详细,增加缓存，减少数据库查询
            //var promotionEntity = await promotionRepo.Get(request.PromotionID);
            var promotionEntity = await HuiLocalCache<Promotion>.Instance().GetCache($"{request.PromotionID}_promotionEntity", async () =>
            {
                return await promotionRepo.Get(request.PromotionID);
            }, seconds: 60);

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
            if (promotionEntity.MallID != request.MallID)
            {
                result.Code = CodeEnum.PromtionAndActivityNotExist.GetValue();
                result.Message = CodeEnum.PromtionAndActivityNotExist.GetDesc();
                return result;
            }

            result.Data = GetData(promotionEntity, PromotionDisplayStyle.BigGraphicVerlay, true);

            #region 查询付费会员名称
            if (promotionEntity.IsIncludeVipCard)
            {
                //减少付费会员的访问次数
                var vipResponse = await HuiLocalCache<GetConfigByMallIDModel>.Instance().GetCache($"{request.MallID}_GetMemberProConfigByMallID", async () =>
                {
                    return await GetMemberProConfigByMallID(request.MallID);
                }, seconds: 120);

                if (vipResponse != null)
                {
                    string vipCardName = "";
                    if (vipResponse.CardLevelList != null)
                    {
                        foreach (var card in vipResponse.CardLevelList)
                        {
                            vipCardName += card.CardLevelName + "(" + vipResponse.Name + "),";
                        }
                    }
                    if (vipCardName.EndsWith(","))
                        vipCardName.TrimEnd(',');
                    result.Data.VipCardName = vipCardName;
                    result.Data.IsIncludeVipCard = promotionEntity.IsIncludeVipCard;
                }
                else
                {
                    result.Code = CodeEnum.Error.GetValue();
                    result.Message = "[付费会员]";
                    return result;
                }
            }
            else
            {
                if (!string.IsNullOrEmpty(promotionEntity.VipCardTypeName))
                {
                    result.Data.VipCardName = promotionEntity.VipCardTypeName.TrimEnd(',').TrimStart(',');
                    result.Data.IsIncludeVipCard = true;
                }
            }
            #endregion
            if (promotionEntity.UsedForType == Enum.PromotionUsedForType.Activity)
            {
                //如果有券，则用券的投放量当作报名的人数限制
                if (promotionEntity.RewardPlanList != null && promotionEntity.RewardPlanList.Count > 0)
                {
                    result.Data.TotalCountLimit = promotionEntity.TotalCountLimit = int.Parse(promotionEntity.RewardPlanList[0].UseNumber.ToString());
                }

                //获取活动是否已经参加,这一步暂时不加缓存,因为有可能会用当前这人是否已经报名来做控制，所以就算一秒的缓存可能会超
                //当然此步目前这样写，也会超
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

                //报名人数,这个只做3秒的缓存，太长时间的缓存会对前端影响
                var signCount = await HuiLocalCache<long>.Instance().GetCache($"{request.MallID}_{request.PromotionID}_GetCountByPID", async () =>
                {
                    return await promotionSignRepo.GetCountByPID(request.MallID, request.PromotionID);
                }, seconds: 3);

                result.Data.SignCount = signCount;

                if ((promotionEntity.TotalCountLimit.HasValue && promotionEntity.TotalCountLimit.Value > signCount) || promotionEntity.TotalCountLimit.HasValue == false)
                {
                    result.Data.IsFulled = false;
                }
                else
                {
                    result.Data.IsFulled = true;
                }

                #region 是否有会员等级限制（前提是该用户已经登陆）,这一步很容易超时
                if ((promotionEntity.IsNeedCardType || promotionEntity.IsDeductionBonus) && UID > 0)
                {
                    //获取当前用户是否为会员和其拥有的积分（真实积分，无延迟）
                    //此步暂时不加缓存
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

            result.Data.IsSupportAppletShare = promotionEntity.IsSupportShare;
            if (promotionEntity.AppletRelay != null)
            {
                result.Data.appletShareImg = promotionEntity.AppletRelay.Photo;
                result.Data.appletShareTitle = promotionEntity.AppletRelay.Title;
                result.Data.appletShareContent = promotionEntity.AppletRelay.Content;
            }
            return result;
        }


        /// <summary>
        ///  获取可以显示在前台的票规则集合【C端接口】
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="uid"></param>
        /// <param name="idList"></param>
        /// <returns></returns>
        public async Task<GetConfigByMallIDModel> GetMemberProConfigByMallID(long mallID)
        {
            var vipResponse = Mc.MemberPro.Service.Client.APIClient.GetInstance.GetConfigByMallID(new MemberPro.ContractModel.Service.V1.MemberPlus.GetConfigByMallIDRequest()
            {
                MallID = mallID
            });
            if (vipResponse.Code == 1 && vipResponse.Data != null)
            {
                return vipResponse.Data;
            }

            return null;

        }

        /// <summary>
        /// 获取优惠列表【删除】
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>        
        public async Task<ContractModel.ResponseModel<List<DiscountModel>>> GetDiscountList(PromotionRequest request, long uid)
        {
            var result = new ContractModel.ResponseModel<List<DiscountModel>>();

            // 获取活动的缓存，一次数据库查询
            var promotionEntity = await HuiLocalCache<Promotion>.Instance().GetCache($"{request.PromotionID}_promotionEntity", async () =>
            {
                return await promotionRepo.GetAsync(x => x.ID == request.PromotionID);
            }, seconds: 60);

            #region 获取优惠券列表 
            if (promotionEntity != null && promotionEntity.UsedForType == Enum.PromotionUsedForType.Promotion)
            {
                if (promotionEntity.RewardPlanList != null && promotionEntity.RewardPlanList.Count > 0)
                {
                    var refidList = promotionEntity.RewardPlanList.Select(x => x.RefID).ToList();
                    //奖励计划(后台选择的奖励)
                    var selRewardPlanList = promotionEntity.RewardPlanList;
                    //查询券 GetCouponRuleListSync_Lapp
                    // 获取券的缓存，一次数据库查询
                    var cruleListData = await HuiLocalCache<List<Mc.CardVoucher.ContractModel.DTO.Lapp.CouponRuleInfoModel>>.Instance().GetCache($"{request.MallID}_{uid}_{string.Join("_", refidList)}__cruleList", async () =>
                    {
                        return await GetCouponRuleInfo(request.MallID, uid, refidList);
                    }, seconds: 60);

                    //获取显示的优惠券列表
                    var infoList = cruleListData;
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
        ///  获取可以显示在前台的票规则集合【C端接口】
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="uid"></param>
        /// <param name="idList"></param>
        /// <returns></returns>
        public async Task<List<Mc.CardVoucher.ContractModel.DTO.Lapp.CouponRuleInfoModel>> GetCouponRuleInfo(long mallID, long uid, List<long> idList)
        {
            var cruleList = await Mc.CardVoucher.Service.Client.APIClient.GetInstance.GetCouponRuleList_Lapp(mallID, uid, idList);
            if (cruleList.Code == CardVoucher.Enum.Code.Success)
            {
                return cruleList.Data;
            }

            return null;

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

        /// <summary>
        /// 通过ID查询,返回部分字段
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<Promotion> GetPromotionByIDIncludeField(long id)
        {
            //增加活动类型的缓存，一次数据库查询
            var promotionResponse = await HuiLocalCache<Promotion>.Instance().GetCache($"{id}_GetPromotionByIDIncludeField", async () =>
            {
                return await promotionRepo.GetPromotionByIDIncludeField(id: id);
            }, seconds: 60);

            return promotionResponse;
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
            returnModel.Version = entity.Version >= 2 ? 2 : 1;
            returnModel.NotShowInList = entity.NotShowInList;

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

            #region 20190426紧急添加小图展示

            returnModel.PhotoSmall = entity.PhotoForList;

            #endregion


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
            result.Data = new List<MyPromotionModel>();
            //var promotionSignList = await promotionSignRepo.GetListAsync(x => x.MallID == mallID && x.UID == uid && x.Version != 2, sortExp: s => s.ID, sortType: SortType.Descending, limit: pageSize, skip: (pageIndex - 1) * pageSize);
            var promotionSignList = await promotionSignRepo.GetMySignList(mallID: mallID, userId: uid, pageIndex: pageIndex, pageSize: pageSize);
            if (promotionSignList == null || promotionSignList.Count < 1)
            {
                return result;
            }
            var promotionIds = promotionSignList.Select(x => x.PromotionID);

            var promotionList = await promotionRepo.GetListAsync(x => promotionIds.Contains(x.ID));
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
                        Version = adModel.Version >= 2 ? 2 : 1,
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

            var model = await HuiLocalCache<PromotionCategory>.Instance().GetCache($"{request.MallID}_{request.Type}_GetEntityByID", async () =>
            {
                return await ptRepo.GetEntityByID(request.MallID, request.Type, -1);
            }, seconds: 120);
            if (model == null || model.ID < 1)
            {
                model = await ptRepo.GetEntityByID(request.MallID, request.Type, -1);
                HuiLocalCache<PromotionCategory>.Instance().Set($"{request.MallID}_{request.Type}_GetEntityByID", model);
            }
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
            result.Data.CalendarBgImg = model.CalendarBGImg;
            #region 获取优惠、活动
            result.Data.PromotionModelList = new List<PromotionLModel>();

            #region 获取有效分类
            List<long> categoryIdList = null;
            List<long> subCategoryIdList = null;
            var tupItem = await HuiLocalCache<Tuple<List<long>, List<long>>>.Instance().GetCache($"{request.MallID}_{request.Type}_GetCategoryList", async () =>
            {
                return await GetCategoryList(mallId: request.MallID, type: request.Type);
            }, seconds: 120);
            if (tupItem == null || tupItem.Item1 == null || tupItem.Item1.Count < 2)
            {
                tupItem = await GetCategoryList(mallId: request.MallID, type: request.Type);
                HuiLocalCache<Tuple<List<long>, List<long>>>.Instance().Set($"{request.MallID}_{request.Type}_GetCategoryList", tupItem);
            }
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
            var promotionList = await HuiLocalCache<List<Promotion>>.Instance().GetCache($"{request.MallID}_{request.Type}_{request.SubCategoryID}_{request.CategoryID}_{request.orderField}_ {request.pageIndex}_{request.pageSize}_{request.timeType}_{request.isNeedSign}_{request.dataType}_{request.StartDate}_{request.EndDate}__{categoryIdList}_{subCategoryIdList}_promotionList", async () =>
            {
                return await promotionRepo.GetList(request.MallID, request.Type, null, request.CategoryID, request.SubCategoryID, request.orderField, request.pageIndex, request.pageSize, request.timeType, request.isNeedSign, request.dataType, request.StartDate, request.EndDate, null, categoryIdList: categoryIdList, subCategoryIdList: subCategoryIdList);
            }, seconds: 60);
            if (promotionList == null || promotionList.Count == 0)
            {
                result.Code = CodeEnum.Success.GetValue();
                result.Message = CodeEnum.Success.GetDesc();
                return result;
            }
            if (promotionList != null && promotionList.Count > 0)
            {
                var sessionList = new List<PromotionSession>();
                if (request.Type == PromotionUsedForType.Activity)
                {
                    // 获取有效的场次信息，一次数据库查询,但这是场次列表
                    sessionList = await HuiLocalCache<List<PromotionSession>>.Instance().GetCache($"{request.MallID}_{string.Join("_", promotionList.Select(o => o.ID).ToList())}_sessionList1", async () =>
                    {
                        return await promotionSessionRepo.GetAllSessionListV2(mallId: request.MallID, promotionIdList: promotionList.Select(o => o.ID).ToList());
                    }, seconds: 5);
                }
                /// 30秒过期
                var tsSeconds = DateTime.Now.AddSeconds(30) - DateTime.Now;
                /// 两小时过期
                var tsHours = DateTime.Now.AddHours(2) - DateTime.Now;

                foreach (var item in promotionList)
                {
                    var returnEntity = GetData(item, model.PromotionDisplayStyle.Value);

                    #region 列表页剩余名额及头像展示
                    long remainingCount = 0;
                    // 失效场次名额
                    long expireCount = 0;
                    // 如果有券，则用券的投放量当作报名的人数限制
                    if (item.RewardPlanList != null && item.RewardPlanList.Count > 0)
                    {
                        item.TotalCountLimit = (int)item.RewardPlanList[0].UseNumber;
                    }
                    ////报名人数
                    long signCount = 0;

                    //查找前三报名人头像
                    string[] avatars = new string[3];
                    if (request.Type == PromotionUsedForType.Activity)
                    {
                        #region 仅当前活动时需处理数据

                        //剩余名额计算
                        if (sessionList != null && sessionList.Count > 0)
                        {
                            if (item.IsNeedSign && item.SignEndTime.HasValue && item.SignEndTime.Value < DateTime.Now)
                            {
                                var promotionSessionList = sessionList.FindAll(x => x.PromotionID == item.ID);
                                if (promotionSessionList != null && promotionSessionList.Count > 0)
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
                            }
                            else
                            {
                                var promotionSessionList = sessionList.FindAll(x => x.PromotionID == item.ID);
                                if (promotionSessionList != null && promotionSessionList.Count > 0)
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
                                }
                                //查找剩余名额
                                var totalCouponCount = promotionSessionList.Sum(x => x.TotalCount);
                                var remainCouponCount = promotionSessionList.Sum(x => x.RemainCount);
                                signCount = totalCouponCount - remainCouponCount;
                                signCount = signCount < 0 ? 0 : signCount;
                            }

                        }

                        #region  查找报名者图像 前三名 2021-11-18改为查最新3个

                        // 查找报名者图像 前三名，一次数据库查询,但这是图像列表
                        List<PromotionSign> signs = await HuiLocalCache<List<PromotionSign>>.Instance().GetCache($"{request.MallID}_{item.ID}_{avatars.Length}_PromotionSignList", async () =>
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

                        #region 如果有剩余库存 而活动报名时间已过 则把剩余库存改为0
                        if (remainingCount > 0 && item.SignEndTime.HasValue && item.SignEndTime <= DateTime.Now)
                        {
                            remainingCount = 0;
                        }
                        #endregion
                    }

                    #region  是活动时，如果是未开始的活动中有场次开始的场次，则变为进行中
                    var status = returnEntity.Status;
                    if (item.UsedForType == PromotionUsedForType.Activity && status == 2
                        && item.IsNeedSign && item.SignStartTime.HasValue && item.SignStartTime.Value < DateTime.Now
                        && item.SignEndTime.HasValue && item.SignEndTime.Value > DateTime.Now)
                    {
                        status = 1;
                    }
                    #endregion

                    #endregion

                    result.Data.PromotionModelList.Add(new PromotionLModel()
                    {
                        SubTitle = returnEntity.SubTitle,
                        Status = status,
                        StartTime = returnEntity.StartTime,
                        EndTime = returnEntity.EndTime,
                        ID = returnEntity.ID,
                        CategoryID = item.CategoryID.HasValue ? item.CategoryID.Value : 0,
                        CategoryName = item.CategoryName,
                        SubCategoryID = item.SubCategoryID.HasValue ? item.SubCategoryID.Value : 0,
                        SubCategoryName = item.SubCategoryName,
                        Version = returnEntity.Version >= 2 ? 2 : 1,
                        MallID = returnEntity.MallID,
                        Name = returnEntity.Name,
                        Photo = returnEntity.Photo,
                        RemainingCount = remainingCount,
                        ExpireCount = expireCount,
                        Avatars = avatars,
                        PhotoSmall = returnEntity.PhotoSmall,
                        IsNeedSignUp = returnEntity.IsNeedSignUp,
                        IsAudit = item.IsAudit,
                        SignCount = signCount,
                        IsHideSignCount = item.IsHideSignCount,
                        PayAmount = (item.PayType == PromotionPayType.AllMoney || item.PayType == PromotionPayType.Mixed) ? item.PayAmount : 0,
                        PayBonus = ((item.PayType == PromotionPayType.AllBonus || item.PayType == PromotionPayType.Mixed) && item.IsDeductionBonus) ? item.DeductionBonus : 0
                    });
                }
            }

            #endregion 
            return result;
        }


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
                if (promotionModel.Version >= 2)
                {
                    response.Code = CodeEnum.PromtionAndActivityNotExist.GetValue();
                    response.Message = CodeEnum.PromtionAndActivityNotExist.GetDesc() + "【仅能报名老版本活动】";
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
                    var jsonStr = new { BID = promotionModel.ID, BName = promotionModel.Name };
                    var bonusRequest = new ClientUser.Service.ContractModel.BonusPostRequest()
                    {
                        UserID = request.UID,
                        MallID = request.MallID,
                        Bonus = -promotionModel.DeductionBonus,
                        BonusAction = ClientUser.Enum.BonusAction.Activity_Redu,
                        BonusTime = DateTime.Now,
                        RefID = insertEntity.IdentityID,
                        Reason = "积分参加活动",
                        Other = Newtonsoft.Json.JsonConvert.SerializeObject(jsonStr)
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
                    if (promotionModel.CouponSysType == 2) // 集团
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
                            coupReq.ChangeChannel = CouponCenter.Enum.CouponChangeChannelV2.Activity;
                            coupReq.ChangePlatform = CouponCenter.Enum.CouponChangePlatformV2.Web;  // Mc.CardVoucher.Enum.OPType.Web;
                            coupReq.ReceiveState = CouponCenter.Enum.ReceiveState.Receive;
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
                                insertEntity.CouponID = resModel.CVIID;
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
                        var mallListResponse = await mallService.GetListByMidList(new List<long> { promotionModel.MallID });
                        var mallName = mallListResponse.Data?.MallList?.FirstOrDefault()?.Address;

                        //消息推送参数
                        Dictionary<string, string> parameters = new Dictionary<string, string>();
                        parameters.Add("activityTime", string.Format("{0:F}", promotionModel.StartTime));
                        parameters.Add("activityId", request.PromotionID.ToString());
                        parameters.Add("activityName", promotionModel.Name);
                        parameters.Add("activityAddress", mallName);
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
                        //推送消息
                        var msgReq = new MessageCenter2.Client.contract.SendMessageRequest
                        {
                            Event = "activitysignsuccess",
                            Module = "activity",
                            MallId = (int)request.MallID,
                            Parameters = parameters,
                            UserAuth = new MessageCenter2.Client.contract.UserAuth { UserId = request.UID },
                        };
                        var sendMsgResult = MessageCenter2.Client.MessageService.Instance.SendMessageSync(msgReq);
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
                //await DayStat(request.MallID, 0, request.PromotionID, request.UID, GetDaysNumber(), false);
                //await TotalStat(request.MallID, 0, request.PromotionID, request.UID, false);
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


        #region 获取券信息

        private async Task GetCouponInfo(Promotion promotion)
        {
            List<Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon.GetCouponRuleList_In> putInIDList = new List<Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon.GetCouponRuleList_In>();
            if (promotion.RewardPlanList != null && promotion.RewardPlanList.Count > 0)
            {
                foreach (var rpvm in promotion.RewardPlanList)
                {
                    putInIDList.Add(new Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon.GetCouponRuleList_In()
                    {
                        CVRID = rpvm.CardVoucherID,
                        PutInID = rpvm.RefID
                    });
                }
                var d = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetCouponRuleListAsync(new Coupon.API.ContractModel.DTO.V1.QueryCoupon.GetCouponRuleListParam()
                {
                    GetCouponRuleInList = putInIDList
                });

                if (d.Code == Mc.Coupon.API.ClientCode.APIClientCode.Success)
                {
                    //优惠投放券剩余总量
                    var putPromotionCouponCount = 0;
                    #region 拼接券信息
                    foreach (var t in d.Data.GetCouponRuleOutList)
                    {
                        putPromotionCouponCount += t.PutInStoreOverGount;



                    }
                    #endregion
                }

            }
        }

        #endregion

        #region 优惠Redis 操作 如果中途直接因某个条件不满足直接返回 需要回退Redis库存

        #region 回退每人每日以及每日
        /// <summary>
        /// 回退每人每日以及每日
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="promotionID"></param>
        /// <param name="dayLimitList"></param>
        /// <param name="userDayLimitList"></param>
        /// <param name="userID"></param>
        private void ReturnDayAndEveryOneDayLimit(long mallID, long promotionID, List<long> dayLimitList, List<long> userDayLimitList, long userID, long? cvrID = 0)
        {
            if (dayLimitList != null && dayLimitList.Count > 0)
            {
                for (var i = 0; i < dayLimitList.Count; i++)
                {
                    var dayLimitCountKey = $"YH_DayLimit_{mallID}_{promotionID}_{dayLimitList[i]}";
                    proSessionRepo_Redis.OperationSessionCount(key: dayLimitCountKey, value: 1);
                }
            }

            if (userDayLimitList != null && userDayLimitList.Count > 0)
            {
                for (int i = 0; i < userDayLimitList.Count; i++)
                {
                    var userDayLimitCountKey = $"YH_UserDay_{mallID}_{promotionID}_{userDayLimitList[i]}_{userID}";
                    proSessionRepo_Redis.OperationSessionCount(key: userDayLimitCountKey, value: 1);
                }
            }

            if (cvrID != null && cvrID.HasValue && cvrID.Value > 0)
            {
                if (dayLimitList != null && dayLimitList.Count > 0)
                {
                    if (dayLimitList.Contains(cvrID.Value))
                    {
                        var dayLimitCountKey = $"YH_DayLimit_{mallID}_{promotionID}_{cvrID.Value}";
                        proSessionRepo_Redis.OperationSessionCount(key: dayLimitCountKey, value: 1);
                    }
                }

                if (userDayLimitList != null && userDayLimitList.Count > 0)
                {
                    if (userDayLimitList.Contains(cvrID.Value))
                    {
                        var userDayLimitCountKey = $"YH_UserDay_{mallID}_{promotionID}_{cvrID.Value}_{userID}";
                        proSessionRepo_Redis.OperationSessionCount(key: userDayLimitCountKey, value: 1);
                    }
                }
            }
        }

        #endregion

        #region 退所有的

        private void ReturnAllStock(long mallID, long promotionID, List<long> dayLimitList, List<long> userDayLimitList, long userID)
        {
            // 退入户库存
            ReturnParentStock(mallID: mallID, promotionID: promotionID, plusCount: 1);
            // 退子集
            ReturnDayAndEveryOneDayLimit(mallID: mallID, promotionID: promotionID, dayLimitList: dayLimitList, userDayLimitList: userDayLimitList, userID: userID);

        }

        #endregion

        #region 回退入口库存【除非全部领取失败，否则不退此库存】
        /// <summary>
        /// 回退入口库存【除非全部领取失败，否则不退此库存】
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="promotionID"></param>
        /// <param name="plusCount">回退数量</param>
        private void ReturnParentStock(long mallID, long promotionID, int plusCount)
        {
            // 这个key是 最外层控制
            var key = $"YH_Entrance_Day_{mallID}_{promotionID}";
            // 回退时直接增加就可以了
            proSessionRepo_Redis.OperationSessionCount(key: key, value: 1);
        }
        #endregion

        #endregion

        #region 领券
        /// <summary>
        /// 领券2.0 接口
        /// </summary>
        /// <param name="request"></param>
        /// <param name="UID">用户ID</param>
        /// <returns></returns>
        public async Task<Service.ContractModel.ResponseModel<CouponResponseModel>> CouponInsert(CouponRequest request, long UID)
        {
            #region 信息校验
            Service.ContractModel.ResponseModel<CouponResponseModel> result = new Service.ContractModel.ResponseModel<CouponResponseModel>();
            CouponResponseModel returnModel = new CouponResponseModel();
            returnModel.IsAllSuccess = true;
            result.Data = returnModel;

            if (request == null || request.MallID == 0 || request.PromotionID == 0 || request.RefIDList == "" || UID == 0)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            //request.UserToken = Mc.Web.Util.XSSHelper.XSSFilter(request.UserToken);
            //request.RefIDList = Mc.Web.Util.XSSHelper.XSSFilter(request.RefIDList);
            //request.PromotionName = Mc.Web.Util.XSSHelper.XSSFilter(request.PromotionName);
            #endregion

            #region 获取 优惠信息 判断优惠信息
            //查询优惠信息
            var promotion = await GetPromotionByID(request.PromotionID);
            if (promotion == null || promotion.MallID != request.MallID)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            //优惠活动未开始
            if (promotion.StartTime > DateTime.Now)
            {
                result.Code = CodeEnum.PromotionNotStart.GetValue();
                result.Message = CodeEnum.PromotionNotStart.GetDesc();
                return result;
            }
            //优惠活动已结束
            if (promotion.EndTime <= DateTime.Now)
            {
                result.Code = CodeEnum.PromotionIsEnd.GetValue();
                result.Message = CodeEnum.PromotionIsEnd.GetDesc();
                return result;
            }
            //优惠是否包含券信息
            if (promotion.RewardPlanList == null || promotion.RewardPlanList.Count < 1)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = "优惠下没有配置券信息";
                return result;
            }
            #endregion

            #region 传入的投放ID集合判断  --参数判断 由于用到了优惠数据 所以需要查询优惠之后判断
            List<long> _refIDList = new List<long>();
            var strList = request.RefIDList.Split(',');
            var strNameList = request.PromotionName.Split(',');
            for (int i = 0; i < strList.Length; i++)
            {
                long longResult = 0;
                bool isInt = long.TryParse(strList[i], out longResult);
                if (isInt)
                    _refIDList.Add(longResult);
                else
                {
                    result.Code = CodeEnum.ParamsError.GetValue();
                    result.Message = CodeEnum.ParamsError.GetDesc();
                    return result;
                }
            }
            //取得此优惠的所有投放ID
            var picmIDList = promotion.RewardPlanList.Select(x => x.RefID.ToString()).ToList();
            //客户端传来的投放ID
            var picmIDList_client = strList.ToList();
            var differList = picmIDList_client.Except(picmIDList).ToList();
            //判断客户端传入的投放ID是否有问题
            if (differList.Count > 0)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            if (_refIDList.Count <= 0)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            #endregion

            #region 读Redis

            #region 首先读redis优惠当天总库存即为每天剩余库存

            // 此活动当前可进入人数
            var key = $"YH_Entrance_Day_{request.MallID}_{request.PromotionID}";
            // 过期时间（因为是当日 所以有效时间是今日最大减当前时间）
            TimeSpan ts = (Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd")).AddDays(1).AddSeconds(-1) - DateTime.Now);
            if (ts.TotalSeconds < 0)
            {
                ts = new TimeSpan(0, 0, 1);
            }
            // 获取当前最多可领取数量
            var dayTotalUserCount = promotion.RewardPlanList.Sum(o => o.PerDayLimite);
            // 可进入人数增加10%
            dayTotalUserCount += Convert.ToInt64(dayTotalUserCount * 0.1);
            // 不管结果如何 说明redis中都已经存在 
            /*意思时不存在时就设置，设置成功返回True,所以在返回True时代表此key不存在；false代表key存在 */
            proSessionRepo_Redis.IsKeyExists(key: key, value: (int)dayTotalUserCount, ts: ts);

            // 减少redis库存 进入人数每次减少1
            bool isReduce = proSessionRepo_Redis.OperationSessionCount(key: key, value: -1);
            if (!isReduce)
            {
                //减少失败 则提示今日已领取完了
                result.Code = CodeEnum.PromotionFiery.GetValue();
                result.Message = "今天已领完，明天再来吧";
                return result;
            }

            #endregion           
            // 获取领取了多少张券
            var putCouponCount = _refIDList.Count;

            #region 减少的券每日，与每天每人
            // 减少的每日库存限制
            var dayLimitReduceList = new List<long>();
            // 减少的每人每日库存限制
            var dayUserLimitReduceList = new List<long>();
            #endregion

            // 达到每日券限制数
            var dayCouponCount = 0;
            // 达到每人每日限制数
            var userDayCouponCount = 0;
            if (_refIDList.Count > 0)
            {
                #region 设置与判断Redis 券的每日限制 与 每人每日最多领取限制
                // 设置 券的每日限制 与 每人每日最多领取限制
                foreach (var item in promotion.RewardPlanList)
                {
                    // 如果领取的券包含此券则需判断
                    if (_refIDList.Contains(item.RefID))
                    {
                        #region 券每日限制是必填的
                        var dayLimitCountKey = $"YH_DayLimit_{request.MallID}_{request.PromotionID}_{item.CardVoucherID}";
                        // 判断redis中是否存在  不存在则新增
                        proSessionRepo_Redis.IsKeyExists(key: dayLimitCountKey, value: (int)item.PerDayLimite, ts: ts);
                        // 因进来就是领取券的 所以进来时就扣减 Redis 中的库存数  在后面发券如果失败了再加回来
                        var isReducDayLimit = proSessionRepo_Redis.OperationSessionCount(key: dayLimitCountKey, value: -1);
                        if (!isReducDayLimit)
                        {
                            // 减失败了  说明库存不够了
                            dayCouponCount++;
                        }
                        else
                        {
                            dayLimitReduceList.Add(item.CardVoucherID);
                        }

                        #endregion

                        #region 每人每日限制

                        if (item.EPEDMaxGet > 0)
                        {
                            // 每人每日 当前用户此券当天是否可以领取
                            var userDayLimitCountKey = $"YH_UserDay_{request.MallID}_{request.PromotionID}_{item.CardVoucherID}_{UID}";
                            proSessionRepo_Redis.IsKeyExists(key: userDayLimitCountKey, value: (int)item.EPEDMaxGet, ts: ts);
                            // 每人每日减少
                            var isReducUserDayLimit = proSessionRepo_Redis.OperationSessionCount(key: userDayLimitCountKey, value: -1);
                            if (!isReducUserDayLimit)
                            {
                                userDayCouponCount++;
                            }
                            else
                            {
                                dayUserLimitReduceList.Add(item.CardVoucherID);
                            }
                        }

                        #endregion
                    }
                }
                #endregion

                #region Redis 判断

                #region 如果券每日库存已经到了,或则达到了每人每日上限 则直接返回当日库存已领完

                if (putCouponCount == dayCouponCount)
                {
                    ReturnAllStock(mallID: request.MallID, promotionID: request.PromotionID, dayLimitList: dayLimitReduceList, userDayLimitList: dayUserLimitReduceList, userID: UID);

                    result.Code = CodeEnum.PromotionFiery.GetValue();
                    result.Message = "今天已领完，明天再来吧";
                    return result;
                }

                if (putCouponCount == userDayCouponCount)
                {
                    ReturnAllStock(mallID: request.MallID, promotionID: request.PromotionID, dayLimitList: dayLimitReduceList, userDayLimitList: dayUserLimitReduceList, userID: UID);
                    //减少失败 则提示
                    result.Code = CodeEnum.PromotionFiery.GetValue();
                    result.Message = "今天已领完，明天再来吧";
                    return result;
                }

                #endregion

                #endregion

            }
            var timeStamp = IdBuilder.GetTimestamp();
            #endregion

            #region 查询用户是否达到了券的领取限制
            var tupleLimit = await MaxGetInfiniteCheck(promotion: promotion, refIDList: _refIDList, timeStamp: timeStamp, userID: UID);
            if (tupleLimit.Item1)
            {
                // 达到了领取限制 退库存
                ReturnAllStock(mallID: request.MallID, promotionID: request.PromotionID, dayLimitList: dayLimitReduceList, userDayLimitList: dayUserLimitReduceList, userID: UID);

                result.Code = CodeEnum.ReceiveLimit.GetValue();
                result.Message = tupleLimit.Item2;
                return result;
            }
            #endregion

            #region 用户信息-开卡信息-礼包信息
            //获取用户信息
            var resUser = await ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new UserGetRequest() { UID = UID, MallID = request.MallID });
            //获取用户开卡信息
            var resCard = await ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest() { UserID = UID, MallID = request.MallID });
            string uName = null, nickName = null, cardNo = null, mobile = null;
            if (resUser.Code != CodeEnum.Success.GetValue())
            {
                //ReturnToStock(mallID: request.MallID, promotion: promotion, refIDList: _refIDList, userId: UID);
                ReturnAllStock(mallID: request.MallID, promotionID: request.PromotionID, dayLimitList: dayLimitReduceList, userDayLimitList: dayUserLimitReduceList, userID: UID);

                result.Code = resUser.Code;
                result.Message = resUser.Message;
                return result;
            }
            else
            {
                uName = resUser.Data.UserName;
                nickName = resUser.Data.NickName;
                cardNo = resCard.Code == CodeEnum.Success.GetValue() ? resCard.Data.CardNo : null;
                mobile = resUser.Data.Mobile;
            }

            //是否是用户大礼包
            if (promotion.IsGiftPackage)
            {
                var userGiftPackage = await GetUserGiftPackage(request.MallID, resUser.Data.ID, promotion.ID, request.GiftPackageID);
                if (userGiftPackage == null)
                {
                    ReturnAllStock(mallID: request.MallID, promotionID: request.PromotionID, dayLimitList: dayLimitReduceList, userDayLimitList: dayUserLimitReduceList, userID: UID);
                    result.Data.IsAllSuccess = false;
                    result.Data.ErrName = "此优惠为专享礼包，您不符合领取条件哦！";
                    return result;
                }
            }
            #endregion

            #region 有领取限制
            if (promotion.MemberLimit.IsGetLimit)
            {
                //是否需要有手机号
                if (promotion.IsBindMobile && string.IsNullOrWhiteSpace(resUser.Data.Mobile))
                {
                    ReturnAllStock(mallID: request.MallID, promotionID: request.PromotionID, dayLimitList: dayLimitReduceList, userDayLimitList: dayUserLimitReduceList, userID: UID);
                    result.Code = CodeEnum.UserMobileNotExist.GetValue();
                    result.Message = CodeEnum.UserMobileNotExist.GetDesc();
                    return result;
                }

                if (promotion.IsIncludeVipCard || (promotion.VipCardTypeIDList != null && promotion.VipCardTypeIDList.Count > 0))
                {
                    var vipRequst = new MemberPro.ContractModel.Service.V1.MemberPlus.GetInfoByUIDRequest()
                    {
                        MallID = request.MallID,
                        UserID = resUser.Data.ID
                    };
                    var vipResponse = Mc.MemberPro.Service.Client.APIClient.GetInstance.GetInfoByUID(request: vipRequst);
                    if (vipResponse.Code != 1 || vipResponse.Data == null || vipResponse.Data.MemberPlusStatus != MemberPro.Code.Common.MemberPlusStatusC.Take_Effect)
                    {
                        ReturnAllStock(mallID: request.MallID, promotionID: request.PromotionID, dayLimitList: dayLimitReduceList, userDayLimitList: dayUserLimitReduceList, userID: UID);
                        result.Code = CodeEnum.ActivityCardLevel.GetValue();
                        result.Message = "您不符合领取条件哦[付费会员]";
                        result.Data.IsAllSuccess = false;
                        return result;
                    }
                    if (promotion.VipCardTypeIDList != null && promotion.VipCardTypeIDList.Count > 0 && !promotion.VipCardTypeIDList.Contains(vipResponse.Data.CardLevelID))
                    {
                        ReturnAllStock(mallID: request.MallID, promotionID: request.PromotionID, dayLimitList: dayLimitReduceList, userDayLimitList: dayUserLimitReduceList, userID: UID);
                        result.Code = CodeEnum.ActivityCardLevel.GetValue();
                        result.Message = "您不符合领取条件哦[付费会员]";
                        result.Data.IsAllSuccess = false;
                        return result;
                    }
                }

                if (promotion.IsNeedCardType)
                {
                    //没有会员信息时，返回给前端并引导去开通会员卡
                    if (resCard.Code != CodeEnum.Success.GetValue())
                    {
                        ReturnAllStock(mallID: request.MallID, promotionID: request.PromotionID, dayLimitList: dayLimitReduceList, userDayLimitList: dayUserLimitReduceList, userID: UID);
                        result.Code = resCard.Code;
                        result.Data.IsAllSuccess = false;
                        return result;
                    }

                    //不符合会员等级要求时，则返回错误提示
                    if (!promotion.MemberLimit.MallCardTypeIDList.Contains(resCard.Data.CardTypeID.Value))
                    {
                        ReturnAllStock(mallID: request.MallID, promotionID: request.PromotionID, dayLimitList: dayLimitReduceList, userDayLimitList: dayUserLimitReduceList, userID: UID);
                        result.Data.IsAllSuccess = false;
                        result.Data.ErrName = promotion.MemberLimit.MallCardTypeName.TrimStart(',').TrimEnd(',');
                        return result;
                    }
                }
            }
            #endregion

            //    var config = await GetCouponConfig(request.MallID);
            if (promotion.CouponSysType == 2) // 集团
            {
                #region 集团券
                var traceId = Guid.NewGuid().ToString();//可以发多张的
                var parmes = new Mc.CouponThird.API.ContractModel.DTO.SendThirdCouponParam();
                parmes.ChangeChannel = Mc.CouponThird.Enum.CouponPutInChannel.Activity;
                //  parmes.ChangePeople = Identity.CMSUser.Name;
                //  parmes.ChangePeopleID = Identity.CMSUser.ID;
                // IsAllSuccess=true,
                parmes.MallID = request.MallID;
                parmes.ThirdType = Mc.CouponThird.Enum.ThirdType.YinLi;
                parmes.TraceID = traceId;
                parmes.UserList = new List<Mc.CouponThird.API.ContractModel.DTO.SendThirdCoupon_UserInfo>();

                foreach (var item in _refIDList)
                {
                    parmes.UserList.Add(new Mc.CouponThird.API.ContractModel.DTO.SendThirdCoupon_UserInfo()
                    {
                        BussinessID = null,
                        NickName = nickName,
                        UserName = uName,
                        CardNo = cardNo,
                        Mobile = mobile,
                        PICMID = item,
                        TraceID = traceId,
                        UserID = resUser.Data.ID
                    });
                }
                if (_refIDList.Count == 1)
                {
                    try
                    {
                        #region 单发
                        //parmes.IsAllSuccess = true;
                        var seedRes1 = await Mc.CouponThird.API.Client.CouponThirdAPIClient.GetInstance.BatchSendCouponAsync(parmes);
                        if (seedRes1.Code != Mc.CouponThird.ClientCode.APIClientCode.Success)
                        {
                            result.Code = CodeEnum.Fail.GetValue();
                            result.Message = seedRes1.Message;// "发券失败!";
                            return result;
                        }
                        var resModel1 = seedRes1.Data.FirstOrDefault();
                        if (resModel1.Code == Mc.CouponThird.ClientCode.APIClientCode.Success)
                        {
                            result.Data.IsAllSuccess = true;
                            //判断是否是用户大礼包
                            //if (promotion.IsGiftPackage)
                            //{
                            await UpdateUserGiftPackage(request.MallID, resUser.Data.ID, promotion.ID, request.GiftPackageID);
                            //}
                        }
                        else
                        {
                            result.Data.IsAllSuccess = false;
                            result.Data.IsPartSuccess = false;
                            result.Code = (int)resModel1.Code;
                            result.Data.ErrName = resModel1.CodeMsg;
                            //if (resModel1.Code == Mc.CouponThird.ClientCode.APIClientCode.StockNotEnough)
                            //{
                            //    result.Data.ErrName = "您来晚啦！券被领光啦！";
                            //}
                            //else if (resModel1.Code == Mc.CouponThird.ClientCode.APIClientCode.ReachApieceLimit || resModel1.Code == Mc.CouponThird.ClientCode.APIClientCode.ReachDailyLimit)
                            //{
                            //    result.Data.ErrName = "您已经领过啦！不能太贪心哦！";
                            //}
                            //else
                            //{
                            //    result.Data.ErrName = "当前遇到一点小问题，领取失败啦！";
                            //}
                            return result;
                        }

                        #endregion
                    }
                    catch (Exception ex)
                    {
                        result.Data.IsAllSuccess = false;
                        result.Data.ErrName = request.PromotionName + "  " + ex.ToString();
                        return result;
                        throw;
                    }

                }
                else
                {
                    var errName = "";
                    var successName = "";
                    try
                    {
                        #region 多发
                        var seedRes2 = await Mc.CouponThird.API.Client.CouponThirdAPIClient.GetInstance.BatchSendCouponAsync(parmes);
                        if (seedRes2.Code != Mc.CouponThird.ClientCode.APIClientCode.Success)
                        {
                            result.Code = CodeEnum.Fail.GetValue();
                            result.Message = "发券失败!";
                            return result;
                        }
                        var returnResult = seedRes2.Data;

                        bool editUserGBBool = true;
                        foreach (var item in returnResult)
                        {
                            if (item.Code != Mc.CouponThird.ClientCode.APIClientCode.Success)
                            {
                                result.Data.IsAllSuccess = false;
                                long _picmid = Convert.ToInt64(item.PICMID);
                                int index = _refIDList.IndexOf(_picmid);
                                if (!string.IsNullOrEmpty(errName))
                                {
                                    errName += "、";
                                }
                                errName += strNameList[index];
                            }
                            else
                            {
                                long _picmid = Convert.ToInt64(item.PICMID);
                                int index = _refIDList.IndexOf(_picmid);
                                if (!string.IsNullOrEmpty(successName))
                                {
                                    successName += "、";
                                }
                                successName += strNameList[index];
                                //判断是否是用户大礼包
                                if (editUserGBBool)
                                {
                                    await UpdateUserGiftPackage(request.MallID, resUser.Data.ID, promotion.ID, request.GiftPackageID);
                                    editUserGBBool = false;
                                }
                            }
                        }
                        if (!string.IsNullOrEmpty(errName) && !string.IsNullOrEmpty(successName))
                        {
                            result.Data.IsPartSuccess = true;
                            result.Data.ErrName = successName + "领取成功；" + errName + "领取失败";
                        }
                        else if (!string.IsNullOrEmpty(errName) && string.IsNullOrEmpty(successName))
                        {
                            result.Data.IsPartSuccess = false;
                            result.Data.ErrName = "全部领取失败！";
                        }
                        return result;
                        #endregion

                    }
                    catch (Exception)
                    {
                        if (!string.IsNullOrEmpty(errName) && !string.IsNullOrEmpty(successName))
                        {
                            result.Data.IsPartSuccess = true;
                            result.Data.ErrName = successName + "领取成功；" + errName + "领取失败";
                        }
                        else if (!string.IsNullOrEmpty(errName) && string.IsNullOrEmpty(successName))
                        {
                            result.Data.IsPartSuccess = false;
                            result.Data.ErrName = "全部领取失败！";
                        }
                        return result;
                        throw;
                    }


                }
                #endregion
            }
            else
            {
                #region 开始发券2.0

                var coupReq = new Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCouponParam();
                coupReq.IsAllSuccess = false;
                coupReq.MallID = request.MallID;
                coupReq.ChangeChannel = CouponCenter.Enum.CouponChangeChannelV2.Promotion;
                coupReq.ChangePlatform = CouponCenter.Enum.CouponChangePlatformV2.Web;  // Mc.CardVoucher.Enum.OPType.Web;
                coupReq.ReceiveState = CouponCenter.Enum.ReceiveState.Receive;
                coupReq.UserList = new List<Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCoupon_UserInfo>();
                //"YH"+优惠ID+用户ID+当前的时分秒
                var bussionID = "YH" + request.PromotionID + resUser.Data.ID + DateTime.Now.ToString("HHmmss");
                foreach (var item in _refIDList)
                {
                    coupReq.UserList.Add(new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCoupon_UserInfo()
                    {
                        BussinessID = bussionID,
                        NickName = nickName,
                        UserName = uName,
                        CardNo = cardNo,
                        Mobile = mobile,
                        PICMID = item,
                        TraceID = Guid.NewGuid().ToString(),  //可以发多张的
                        UserID = resUser.Data.ID,
                    });
                }
                if (_refIDList.Count == 1)
                {
                    try
                    {
                        #region 发单个券
                        coupReq.IsAllSuccess = true;
                        Coupon.API.ContractModel.APIResponse<List<Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCouponModel>> seedRes1 = await Coupon.API.Client.V1.CouponAPIClient.GetInstance.SendCoupon(coupReq);
                        if (seedRes1.Code != Coupon.API.ClientCode.APIClientCode.Success)
                        {
                            if (seedRes1.Code == Coupon.API.ClientCode.APIClientCode.PartOfTheSuccessOfTheFailure)
                            {
                                if (seedRes1.Data != null && seedRes1.Data.Count == 1)
                                {
                                    result.Code = CodeEnum.Fail.GetValue();
                                    result.Message = seedRes1.Data[0].CodeMsg;
                                    if (seedRes1.Data[0].Code == Mc.Coupon.API.ClientCode.APIClientCode.EDGetInventoryShortage)
                                    {
                                        result.Message = "今天已领完，明天再来吧";
                                    }
                                    if (seedRes1.Data[0].Code == Mc.Coupon.API.ClientCode.APIClientCode.UserGetInventoryShortage)
                                    {
                                        result.Message = "已达领取上限，快去购物吧";
                                    }
                                    if (seedRes1.Data[0].Code == Mc.Coupon.API.ClientCode.APIClientCode.UserEDGetInventoryShortage)
                                    {
                                        result.Message = "今天已领完，明天再来吧";
                                    }

                                    ReturnAllStock(mallID: request.MallID, promotionID: request.PromotionID, dayLimitList: dayLimitReduceList, userDayLimitList: dayUserLimitReduceList, userID: UID);

                                    return result;
                                }
                            }

                            ReturnAllStock(mallID: request.MallID, promotionID: request.PromotionID, dayLimitList: dayLimitReduceList, userDayLimitList: dayUserLimitReduceList, userID: UID);
                            result.Code = CodeEnum.Fail.GetValue();
                            result.Message = "发券失败!";
                            return result;
                        }
                        var resModel1 = seedRes1.Data.FirstOrDefault();
                        if (resModel1.Code == Coupon.API.ClientCode.APIClientCode.Success)
                        {
                            result.Data.IsAllSuccess = true;
                            //判断是否是用户大礼包
                            //if (promotion.IsGiftPackage)
                            //{
                            await UpdateUserGiftPackage(request.MallID, resUser.Data.ID, promotion.ID, request.GiftPackageID);
                            //}
                            /// 单券领取成功
                            await AddReceiveLimit(mallID: request.MallID, promotionID: promotion.ID, picmID: _refIDList[0], userID: resUser.Data.ID, timeStamp: timeStamp);
                        }
                        else
                        {
                            result.Data.IsAllSuccess = false;
                            result.Data.IsPartSuccess = false;
                            if (resModel1.Code == Coupon.API.ClientCode.APIClientCode.EDGetInventoryShortage)
                            {
                                result.Data.ErrName = "您来晚啦！券被领光啦！";
                            }
                            else if (resModel1.Code == Coupon.API.ClientCode.APIClientCode.CouponReceive)
                            {
                                result.Data.ErrName = "您已经领过啦！不能太贪心哦！";
                            }
                            else
                            {
                                result.Data.ErrName = "当前遇到一点小问题，领取失败啦！";
                            }
                            // 单个退所有
                            ReturnAllStock(mallID: request.MallID, promotionID: request.PromotionID, dayLimitList: dayLimitReduceList, userDayLimitList: dayUserLimitReduceList, userID: UID);
                            return result;
                        }

                        #endregion
                    }
                    catch (Exception ex)
                    {
                        ReturnAllStock(mallID: request.MallID, promotionID: request.PromotionID, dayLimitList: dayLimitReduceList, userDayLimitList: dayUserLimitReduceList, userID: UID);
                        result.Data.IsAllSuccess = false;
                        result.Data.ErrName = request.PromotionName + "  " + ex.ToString();
                        return result;
                    }
                }
                else
                {
                    #region 多张券
                    var errName = "";
                    var successName = "";
                    // 发券成功数量
                    var sendCouponFailCount = 0;
                    try
                    {
                        Coupon.API.ContractModel.APIResponse<List<Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCouponModel>> seedRes2 = await Coupon.API.Client.V1.CouponAPIClient.GetInstance.SendCoupon(coupReq);
                        if (seedRes2.Code != Coupon.API.ClientCode.APIClientCode.Success)
                        {
                            if (seedRes2.Code == Coupon.API.ClientCode.APIClientCode.PartOfTheSuccessOfTheFailure)
                            {
                                if (seedRes2.Data != null && seedRes2.Data.Count > 0)
                                {
                                    string codeErr = string.Empty;
                                    foreach (var item in seedRes2.Data)
                                    {
                                        if (item.Code != Coupon.API.ClientCode.APIClientCode.Success)
                                        {
                                            sendCouponFailCount++;
                                            var _returnRefIdList = new List<long>() { item.CVRID };

                                            ReturnDayAndEveryOneDayLimit(mallID: request.MallID, promotionID: request.PromotionID, dayLimitList: dayLimitReduceList,
                                                userDayLimitList: dayUserLimitReduceList, userID: UID, cvrID: item.CVRID);
                                            codeErr = item.CodeMsg;
                                            break;
                                        }
                                    }
                                    if (!string.IsNullOrEmpty(codeErr))
                                    {

                                        result.Code = CodeEnum.Fail.GetValue();
                                        result.Message = codeErr;
                                        return result;
                                    }
                                }
                            }
                            // 此处为全部失败的
                            ReturnDayAndEveryOneDayLimit(mallID: request.MallID, promotionID: request.PromotionID, dayLimitList: dayLimitReduceList, userDayLimitList: dayUserLimitReduceList, userID: UID);
                            result.Code = CodeEnum.Fail.GetValue();
                            //result.Message = "发券失败!";
                            result.Message = "已达领取上限，快去购物吧";
                            return result;
                        }
                        var returnResult = seedRes2.Data;

                        bool editUserGBBool = true;
                        foreach (var item in returnResult)
                        {
                            if (item.Code != Coupon.API.ClientCode.APIClientCode.Success)
                            {
                                result.Data.IsAllSuccess = false;
                                long _picmid = Convert.ToInt64(item.PICMID);
                                int index = _refIDList.IndexOf(_picmid);
                                if (!string.IsNullOrEmpty(errName))
                                {
                                    errName += "、";
                                }
                                errName += strNameList[index];

                                // 进入此表示此券领取失败了
                                ReturnDayAndEveryOneDayLimit(mallID: request.MallID, promotionID: request.PromotionID, dayLimitList: dayLimitReduceList,
                                             userDayLimitList: dayUserLimitReduceList, userID: UID, cvrID: item.CVRID);

                                sendCouponFailCount++;
                            }
                            else
                            {
                                long _picmid = Convert.ToInt64(item.PICMID);
                                int index = _refIDList.IndexOf(_picmid);
                                if (!string.IsNullOrEmpty(successName))
                                {
                                    successName += "、";
                                }
                                successName += strNameList[index];
                                //判断是否是用户大礼包
                                if (editUserGBBool)
                                {
                                    await UpdateUserGiftPackage(request.MallID, resUser.Data.ID, promotion.ID, request.GiftPackageID);
                                    editUserGBBool = false;
                                }

                                // 增加领取限制统计记录
                                await AddReceiveLimit(mallID: request.MallID, promotionID: promotion.ID, picmID: _picmid, userID: resUser.Data.ID, timeStamp: timeStamp);

                            }
                        }
                        if (!string.IsNullOrEmpty(errName) && !string.IsNullOrEmpty(successName))
                        {
                            result.Data.IsPartSuccess = true;
                            result.Data.ErrName = successName + "领取成功；" + errName + "领取失败";
                        }
                        else if (!string.IsNullOrEmpty(errName) && string.IsNullOrEmpty(successName))
                        {
                            if (sendCouponFailCount > 0)
                            {
                                ReturnParentStock(mallID: request.MallID, promotionID: request.PromotionID, plusCount: sendCouponFailCount);
                            }
                            result.Data.IsPartSuccess = false;
                            //result.Data.ErrName = "全部领取失败！";
                            result.Data.ErrName = "已达领取上限，快去购物吧";
                        }

                        return result;
                    }
                    catch (Exception)
                    {
                        if (!string.IsNullOrEmpty(errName) && !string.IsNullOrEmpty(successName))
                        {
                            result.Data.IsPartSuccess = true;
                            result.Data.ErrName = successName + "领取成功；" + errName + "领取失败";
                        }
                        else if (!string.IsNullOrEmpty(errName) && string.IsNullOrEmpty(successName))
                        {
                            if (sendCouponFailCount > 0)
                            {
                                ReturnParentStock(mallID: request.MallID, promotionID: request.PromotionID, plusCount: sendCouponFailCount);
                            }
                            result.Data.IsPartSuccess = false;
                            result.Data.ErrName = "全部领取失败！";
                        }
                        return result;
                        throw;
                    }
                    #endregion
                }
                #endregion
            }
            return result;
        }
        #endregion


        #region 异步领取优惠
        /// <summary>
        /// 领券【走后台任务】
        /// </summary>
        /// <param name="request"></param>
        /// <param name="UserID"></param>
        /// <returns></returns>
        public async Task<Service.ContractModel.ResponseModel<ReceiveCouponResponseModel>> ReceiveCoupon(CouponRequest request, long UID)
        {
            var model = new ReceiveCouponResponseModel();
            #region 信息校验
            // 获取当前时间的时间戳
            var timeStamp = IdBuilder.GetTimestamp();
            var commPageRightID = "";
            long cardTypeID = 0; //用户卡等级
            Service.ContractModel.ResponseModel<ReceiveCouponResponseModel> result = new Service.ContractModel.ResponseModel<ReceiveCouponResponseModel>();
            ReceiveCouponResponseModel returnModel = new ReceiveCouponResponseModel();
            result.Data = returnModel;

            if (request == null || request.MallID == 0 || request.PromotionID == 0 || request.RefIDList == "" || UID == 0)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            #endregion

            #region 获取 优惠信息 判断优惠信息
            //查询优惠信息
            var promotion = await HuiLocalCache<Promotion>.Instance().GetCache($"{request.PromotionID}_GetPromotionByID_coupon", async () =>
            {
                return await GetPromotionByID(request.PromotionID);
            }, seconds: 60);
            if (promotion == null || promotion.MallID != request.MallID)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            //优惠活动未开始
            if (promotion.StartTime > DateTime.Now)
            {
                result.Code = CodeEnum.PromotionNotStart.GetValue();
                result.Message = CodeEnum.PromotionNotStart.GetDesc();
                return result;
            }
            //优惠活动已结束
            if (promotion.EndTime <= DateTime.Now)
            {
                result.Code = CodeEnum.PromotionIsEnd.GetValue();
                result.Message = CodeEnum.PromotionIsEnd.GetDesc();
                return result;
            }
            //优惠是否包含券信息
            if (promotion.RewardPlanList == null || promotion.RewardPlanList.Count < 1)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = "优惠下没有配置券信息";
                return result;
            }
            #endregion

            #region 传入的投放ID集合判断  --参数判断 由于用到了优惠数据 所以需要查询优惠之后判断
            List<long> _refIDList = new List<long>();
            var _dayLimitRefIDList = new List<long>(); //券每人每日触发限制
            var strList = request.RefIDList.Split(',');
            var strNameList = request.PromotionName.Split(',');
            for (int i = 0; i < strList.Length; i++)
            {
                long longResult = 0;
                bool isInt = long.TryParse(strList[i], out longResult);
                if (isInt)
                    _refIDList.Add(longResult);
                else
                {
                    result.Code = CodeEnum.ParamsError.GetValue();
                    result.Message = CodeEnum.ParamsError.GetDesc();
                    return result;
                }
            }
            //取得此优惠的所有投放ID
            var picmIDList = promotion.RewardPlanList.Select(x => x.RefID.ToString()).ToList();
            //客户端传来的投放ID
            var picmIDList_client = strList.ToList();
            var differList = picmIDList_client.Except(picmIDList).ToList();
            //判断客户端传入的投放ID是否有问题
            if (differList.Count > 0)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = "优惠投放中，请稍后再试";
                return result;
            }

            if (_refIDList.Count <= 0)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            #endregion


            #region 读Redis

            #region 首先读redis优惠当天总库存即为每天剩余库存

            // 此活动当前可进入人数
            var key = $"YH_Entrance_Day_{request.MallID}_{request.PromotionID}";
            // 过期时间（因为是当日 所以有效时间是今日最大减当前时间）
            TimeSpan ts = (Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd")).AddDays(1).AddSeconds(-1) - DateTime.Now);
            if (ts.TotalSeconds < 0)
            {
                ts = new TimeSpan(0, 0, 1);
            }
            // 获取当前最多可领取数量
            var totalReceiveCount = promotion.RewardPlanList.Sum(o => o.PerDayLimite);
            var dayTotalUserCount = promotion.RewardPlanList.Sum(o => o.PerDayLimite);
            // 可进入人数增加10%
            dayTotalUserCount += Convert.ToInt64(dayTotalUserCount * 0.1);
            // 不管结果如何 说明redis中都已经存在 
            /*意思时不存在时就设置，设置成功返回True,所以在返回True时代表此key不存在；false代表key存在 */
            proSessionRepo_Redis.IsKeyExists(key: key, value: (int)dayTotalUserCount, ts: ts);

            #region 增加判断
            // 有效时间 30秒
            TimeSpan ets = (DateTime.Now.AddSeconds(30) - DateTime.Now);
            // 有效时间1分钟
            TimeSpan tsMinutes = (DateTime.Now.AddMinutes(1) - DateTime.Now);
            var key1 = $"YH_Entrance_Day1_{request.MallID}_{request.PromotionID}";
            // true 不存在，key存在
            var isRedisExists = proSessionRepo_Redis.IsKeyExists(key: key1, value: 1, ts: ets);
            if (isRedisExists)
            {
                #region 进户库存
                var isHasValue = proSessionRepo_Redis.IsHaveValue(key);
                if (!isHasValue)
                {
                    var receiveQuantity = await HuiLocalCache<long>.Instance().GetCache($"{request.MallID}_{request.PromotionID}_GetReceiveCount", async () =>
                    {
                        return await promotionUserReceiveDetailRepo.GetReceiveCount(mallId: request.MallID, promotionID: request.PromotionID);
                    }, seconds: 5);
                    if (totalReceiveCount > receiveQuantity)
                    {
                        proSessionRepo_Redis.OperationSessionCount(key, Convert.ToInt32(totalReceiveCount - receiveQuantity));
                    }
                    else
                    {
                        proSessionRepo_Redis.IsKeyExists(key: key1, value: 1, ts: tsMinutes);
                    }
                }
                #endregion

                #region 券每日发放
                foreach (var item in promotion.RewardPlanList)
                {
                    // 如果领取的券包含此券则需判断
                    if (_refIDList.Contains(item.RefID))
                    {
                        var day1LimitCountKey = $"YH_DayLimit1_{request.MallID}_{request.PromotionID}_{item.CardVoucherID}";
                        var isRedisDayExists = proSessionRepo_Redis.IsKeyExists(key: day1LimitCountKey, value: 1, ts: ets);
                        if (isRedisDayExists)
                        {
                            var keyDayLimitKey = $"YH_DayLimit_{request.MallID}_{request.PromotionID}_{item.CardVoucherID}";
                            proSessionRepo_Redis.IsKeyExists(key: keyDayLimitKey, value: (int)item.PerDayLimite, ts: ts);
                            var isKeyHasValue = proSessionRepo_Redis.IsHaveValue(keyDayLimitKey);
                            if (!isKeyHasValue)
                            {
                                var receiveDayQuantity = await HuiLocalCache<long>.Instance().GetCache($"{request.MallID}_{request.PromotionID}_{item.RefID}_GetReceiveCount", async () =>
                                {
                                    return await promotionUserReceiveDetailRepo.GetReceiveCount(mallId: request.MallID, promotionID: request.PromotionID, picmid: item.RefID);
                                }, seconds: 5);
                                if (item.PerDayLimite > receiveDayQuantity)
                                {
                                    proSessionRepo_Redis.OperationSessionCount(keyDayLimitKey, Convert.ToInt32(item.PerDayLimite - receiveDayQuantity));
                                }
                                else
                                {
                                    proSessionRepo_Redis.IsKeyExists(key: day1LimitCountKey, value: 1, ts: tsMinutes);
                                }
                            }

                        }
                    }
                }
                #endregion

            }
            #endregion

            // 减少redis库存 进入人数每次减少1
            bool isReduce = proSessionRepo_Redis.OperationSessionCount(key: key, value: -1);
            if (!isReduce)
            {
                //减少失败 则提示今日已领取完了
                result.Code = CodeEnum.PromotionFiery.GetValue();
                result.Message = "今天已领完，明天再来吧";
                return result;
            }

            #endregion           
            // 获取领取了多少张券
            var putCouponCount = _refIDList.Count;

            #region 减少的券每日，与每天每人
            // 减少的每日库存限制
            var dayLimitReduceList = new List<long>();
            // 减少的每人每日库存限制
            var dayUserLimitReduceList = new List<long>();
            #endregion

            // 达到每日券限制数
            var dayCouponCount = 0;
            // 达到每人每日限制数
            var userDayCouponCount = 0;
            if (_refIDList.Count > 0)
            {
                #region 设置与判断Redis 券的每日限制 与 每人每日最多领取限制
                // 设置 券的每日限制 与 每人每日最多领取限制
                foreach (var item in promotion.RewardPlanList)
                {
                    // 如果领取的券包含此券则需判断
                    if (_refIDList.Contains(item.RefID))
                    {
                        #region 券每日限制是必填的
                        var dayLimitCountKey = $"YH_DayLimit_{request.MallID}_{request.PromotionID}_{item.CardVoucherID}";
                        // 判断redis中是否存在  不存在则新增
                        proSessionRepo_Redis.IsKeyExists(key: dayLimitCountKey, value: (int)item.PerDayLimite, ts: ts);

                        // 因进来就是领取券的 所以进来时就扣减 Redis 中的库存数  在后面发券如果失败了再加回来
                        var isReducDayLimit = proSessionRepo_Redis.OperationSessionCount(key: dayLimitCountKey, value: -1);
                        if (!isReducDayLimit)
                        {
                            // 减失败了  说明库存不够了
                            dayCouponCount++;
                        }
                        else
                        {
                            dayLimitReduceList.Add(item.CardVoucherID);
                        }

                        #endregion

                        #region 每人每日限制

                        if (item.EPEDMaxGet > 0)
                        {
                            // 每人每日 当前用户此券当天是否可以领取
                            var userDayLimitCountKey = $"YH_UserDay_{request.MallID}_{request.PromotionID}_{item.CardVoucherID}_{UID}";
                            proSessionRepo_Redis.IsKeyExists(key: userDayLimitCountKey, value: (int)item.EPEDMaxGet, ts: ts);
                            // 每人每日减少
                            var isReducUserDayLimit = proSessionRepo_Redis.OperationSessionCount(key: userDayLimitCountKey, value: -1);
                            if (!isReducUserDayLimit)
                            {
                                _dayLimitRefIDList.Add(item.RefID);
                                userDayCouponCount++;
                            }
                            else
                            {
                                dayUserLimitReduceList.Add(item.CardVoucherID);
                            }
                        }

                        #endregion
                    }
                }
                #endregion

                #region Redis 判断

                #region 如果券每日库存已经到了,或则达到了每人每日上限 则直接返回当日库存已领完

                if (putCouponCount == dayCouponCount)
                {
                    ReturnAllStock(mallID: request.MallID, promotionID: request.PromotionID, dayLimitList: dayLimitReduceList, userDayLimitList: dayUserLimitReduceList, userID: UID);

                    result.Code = CodeEnum.PromotionFiery.GetValue();
                    result.Message = "今天已领完，明天再来吧";
                    return result;
                }

                if (putCouponCount == userDayCouponCount)
                {
                    ReturnAllStock(mallID: request.MallID, promotionID: request.PromotionID, dayLimitList: dayLimitReduceList, userDayLimitList: dayUserLimitReduceList, userID: UID);
                    //减少失败 则提示
                    result.Code = CodeEnum.PromotionFiery.GetValue();
                    result.Message = "今天已领完，明天再来吧";
                    return result;
                }

                #endregion

                #endregion

            }
            #endregion


            #region 领取判断

            var isExists = await promotionUserReceiveOrderRepo.IsExists(mallID: request.MallID, promotionID: promotion.ID, userID: UID,
                                                                          picmIdList: _refIDList);
            if (isExists)
            {
                // 达到了领取限制 退库存
                ReturnAllStock(mallID: request.MallID, promotionID: request.PromotionID, dayLimitList: dayLimitReduceList, userDayLimitList: dayUserLimitReduceList, userID: UID);

                #region 能搜索到则说明已经存在了正在进行的任务
                result.Code = CodeEnum.SendReceiveCoupon.GetValue();
                result.Message = "优惠发放中,请稍后再试";
                return result;
                #endregion
            }

            #endregion

            //获取用户开卡信息
            var cardNo = "";
            var cardCode = 0;
            try
            {
                var resCard = await ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest() { UserID = UID, MallID = request.MallID });
                cardTypeID = resCard.Code == 1 ? (resCard.Data.CardTypeID.HasValue ? resCard.Data.CardTypeID.Value : 0) : 0;
                cardNo = resCard.Code == CodeEnum.Success.GetValue() ? resCard.Data.CardNo : "";
                cardCode = resCard.Code;
            }
            catch
            {
                // 达到了领取限制 退库存
                ReturnAllStock(mallID: request.MallID, promotionID: request.PromotionID, dayLimitList: dayLimitReduceList, userDayLimitList: dayUserLimitReduceList, userID: UID);

                result.Code = CodeEnum.TimeOut.GetValue();
                result.Message = "获取用户卡信息超时,请稍后再试";
                return result;
            }
            #region 优惠核心查询
            var isCanDeducDiscount = false;//是否需要核销优惠核心
            if (promotion.UsedForType == PromotionUsedForType.Promotion && !string.IsNullOrEmpty(promotion.CommpageID) && promotion.Version == 4)
            {
                isCanDeducDiscount = true; //说明后台有配置优惠核心或者历史配置了
                var commPageRequest = new Park.DiscountService.ContractModel.DiscountCore.QueryRequest()
                {
                    MallID = promotion.MallID,
                    BusiType = Park.Enum.QualificationDiscount.BusiType.Discount,
                    SceneID = Park.Enum.QualificationDiscount.SceneType.Preferential,
                    BusinessID = promotion.ID.ToString(),
                    UID = UID,
                    SerialNo = Guid.NewGuid().ToString(),
                    CardTypeID = cardTypeID
                };
                var commPageResult = await Mc.Park.DiscountService.Client.ServiceClient.GetInstance.DiscountQuery(commPageRequest);
                if (commPageResult.Code != 1 || commPageResult.Data == null)
                {
                    // 达到了领取限制 退库存
                    ReturnAllStock(mallID: request.MallID, promotionID: request.PromotionID, dayLimitList: dayLimitReduceList, userDayLimitList: dayUserLimitReduceList, userID: UID);

                    result.Code = CodeEnum.ParkDiscount.GetValue();
                    result.Message = $"{commPageResult.Message}";
                    return result;
                }
                if (commPageResult.Code == 1)
                {
                    // 优惠设置  领取一批也只算一次领取
                    if (!commPageResult.Data.CanUse)
                    {
                        if (commPageResult.Data.IsEnabled) //开启了限制才判断，不开启则直接通过
                        {
                            // 达到了领取限制 退库存
                            ReturnAllStock(mallID: request.MallID, promotionID: request.PromotionID, dayLimitList: dayLimitReduceList, userDayLimitList: dayUserLimitReduceList, userID: UID);

                            result.Code = CodeEnum.ParkDiscount.GetValue();
                            result.Message = "暂无该优惠领取权限，详情可查看优惠详情或咨询商场";
                            return result;
                        }
                        else
                        {
                            isCanDeducDiscount = false;
                        }
                    }
                    else if(commPageResult.Data.CanUse && commPageResult.Data.Count.HasValue && commPageResult.Data.Count.Value < 1)
                    { 
                        // 达到了领取限制 退库存
                        ReturnAllStock(mallID: request.MallID, promotionID: request.PromotionID, dayLimitList: dayLimitReduceList, userDayLimitList: dayUserLimitReduceList, userID: UID);

                        result.Code = CodeEnum.ParkDiscount.GetValue();
                        result.Message = "超出优惠参与次数限制，详情可查看优惠详情或咨询商场";
                        return result;
                    }
                }
            }
            #endregion


            #region 优惠投放券的限制
            var tupleLimit = await MaxGetInfiniteCheck(promotion: promotion, refIDList: _refIDList, timeStamp: timeStamp, userID: UID);
            if (tupleLimit.Item1)
            {
                // 达到了领取限制 退库存
                ReturnAllStock(mallID: request.MallID, promotionID: request.PromotionID, dayLimitList: dayLimitReduceList, userDayLimitList: dayUserLimitReduceList, userID: UID);

                result.Code = CodeEnum.ReceiveLimit.GetValue();
                result.Message = tupleLimit.Item2;
                return result;
            }
            #endregion

            #region 用户信息-开卡信息-礼包信息
            //获取用户信息
            var resUser = await ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new UserGetRequest() { UID = UID, MallID = request.MallID });

            string uName = null, nickName = null, mobile = null;
            if (resUser.Code != CodeEnum.Success.GetValue())
            {
                //ReturnToStock(mallID: request.MallID, promotion: promotion, refIDList: _refIDList, userId: UID);
                ReturnAllStock(mallID: request.MallID, promotionID: request.PromotionID, dayLimitList: dayLimitReduceList, userDayLimitList: dayUserLimitReduceList, userID: UID);

                result.Code = resUser.Code;
                result.Message = resUser.Message;
                return result;
            }
            else
            {
                uName = resUser.Data.UserName;
                nickName = resUser.Data.NickName;

                mobile = resUser.Data.Mobile;
            }

            //是否是用户大礼包
            if (promotion.IsGiftPackage)
            {
                var userGiftPackage = await GetUserGiftPackage(request.MallID, resUser.Data.ID, promotion.ID, request.GiftPackageID);
                if (userGiftPackage == null)
                {
                    ReturnAllStock(mallID: request.MallID, promotionID: request.PromotionID, dayLimitList: dayLimitReduceList, userDayLimitList: dayUserLimitReduceList, userID: UID);
                    result.Code = CodeEnum.SpecialGift.GetValue();
                    result.Message = "此优惠为专享礼包，您不符合领取条件哦！";
                    return result;
                }
            }
            #endregion

            #region 有领取限制
            if (promotion.MemberLimit.IsGetLimit)
            {
                string vipCardName = promotion.VipCardTypeName?.TrimStart(',')?.TrimEnd(',');
                string memberCardName = promotion.MemberLimit.MallCardTypeName?.TrimStart(',')?.TrimEnd(',');
                string cardName = memberCardName;// memberCardName + "," + vipCardName;
                if (!string.IsNullOrEmpty(cardName))
                {
                    if (!string.IsNullOrEmpty(vipCardName))
                    {
                        cardName = cardName + "," + vipCardName;
                    }
                }
                else
                {
                    cardName =  vipCardName;
                }
                if (!string.IsNullOrEmpty(cardName))
                {
                    cardName = cardName.Replace(",", "、");
                }
                //是否需要有手机号
                if (promotion.IsBindMobile && string.IsNullOrWhiteSpace(resUser.Data.Mobile))
                {
                    ReturnAllStock(mallID: request.MallID, promotionID: request.PromotionID, dayLimitList: dayLimitReduceList, userDayLimitList: dayUserLimitReduceList, userID: UID);
                    result.Code = CodeEnum.UserMobileNotExist.GetValue();
                    result.Message = CodeEnum.UserMobileNotExist.GetDesc();
                    return result;
                }

                if (promotion.IsIncludeVipCard || (promotion.VipCardTypeIDList != null && promotion.VipCardTypeIDList.Count > 0))
                {
                    var vipRequst = new MemberPro.ContractModel.Service.V1.MemberPlus.GetInfoByUIDRequest()
                    {
                        MallID = request.MallID,
                        UserID = resUser.Data.ID
                    };
                    var vipResponse = Mc.MemberPro.Service.Client.APIClient.GetInstance.GetInfoByUID(request: vipRequst);
                    if (vipResponse.Code != 1 || vipResponse.Data == null || vipResponse.Data.MemberPlusStatus != MemberPro.Code.Common.MemberPlusStatusC.Take_Effect)
                    {
                        ReturnAllStock(mallID: request.MallID, promotionID: request.PromotionID, dayLimitList: dayLimitReduceList, userDayLimitList: dayUserLimitReduceList, userID: UID);
                        if (promotion.VipCardTypeIDList == null || promotion.VipCardTypeIDList.Count == 0)
                        {
                            List<CardLevel> cardLevels = new List<CardLevel>();
                            var vipCardResponse = Mc.MemberPro.Service.Client.APIClient.GetInstance.GetConfigByMallID(new MemberPro.ContractModel.Service.V1.MemberPlus.GetConfigByMallIDRequest
                            {
                                MallID = request.MallID
                            });
                            if (vipCardResponse.Code == 1)
                            {
                                cardLevels = vipCardResponse.Data.CardLevelList;
                                if (cardLevels != null && cardLevels.Count > 0)
                                {
                                    var cardLevelList = cardLevels.Select(o => o.CardLevelName).ToList();
                                    cardName = cardName + "、" + string.Join("、", cardLevelList);
                                }
                            }
                        }
                        result.Code = CodeEnum.ActivityCardLevel.GetValue();
                        result.Message = cardName;
                        return result;
                    }
                    else if (!promotion.VipCardTypeIDList.Contains(vipResponse.Data.CardLevelID))
                    {
                        ReturnAllStock(mallID: request.MallID, promotionID: request.PromotionID, dayLimitList: dayLimitReduceList, userDayLimitList: dayUserLimitReduceList, userID: UID);
                        result.Code = CodeEnum.ActivityCardLevel.GetValue();
                        result.Message = cardName;
                        return result;
                    }
                }

                if (promotion.IsNeedCardType)
                {
                    //没有会员信息时，返回给前端并引导去开通会员卡
                    if (cardCode != CodeEnum.Success.GetValue())
                    {
                        ReturnAllStock(mallID: request.MallID, promotionID: request.PromotionID, dayLimitList: dayLimitReduceList, userDayLimitList: dayUserLimitReduceList, userID: UID);
                        result.Code = cardCode;
                        result.Message = "获取会员卡等级失败";
                        return result;
                    }

                    //不符合会员等级要求时，则返回错误提示
                    if (!promotion.MemberLimit.MallCardTypeIDList.Contains(cardTypeID))
                    {
                        ReturnAllStock(mallID: request.MallID, promotionID: request.PromotionID, dayLimitList: dayLimitReduceList, userDayLimitList: dayUserLimitReduceList, userID: UID);
                        result.Code = CodeEnum.ActivityCardLevel.GetValue();
                        result.Message = cardName;
                        return result;
                    }
                }
            }
            #endregion

            #region 核销优惠核心配置
            var commPageGuid = Guid.NewGuid().ToString();
            if (promotion.UsedForType == PromotionUsedForType.Promotion && !string.IsNullOrEmpty(promotion.CommpageID) && promotion.Version == 4)
            {
                if (isCanDeducDiscount)
                {
                    var commPageOffRequest = new Park.DiscountService.ContractModel.DiscountCore.DeductRequest()
                    {
                        MallID = request.MallID,
                        BusiType = Park.Enum.QualificationDiscount.BusiType.Discount,
                        SceneID = Park.Enum.QualificationDiscount.SceneType.Preferential,
                        BusinessID = promotion.ID.ToString(),
                        SerialNo = commPageGuid,
                        UID = UID,
                        CardTypeID = cardTypeID
                    };

                    var tupleItem = await DiscountDeduct(commPageOffRequest: commPageOffRequest, mallID: request.MallID, promotionID: promotion.ID,
                                                         dayLimitList: dayLimitReduceList, userDayLimitList: dayUserLimitReduceList,
                                                         userID: UID, cardTypeID: cardTypeID);
                if (tupleItem.Item1.Code == CodeEnum.Success.GetValue())
                    {
                        commPageRightID = tupleItem.Item2;
                    }
                    else if (tupleItem.Item1.Code == CodeEnum.ParkDiscountTimeOut.GetValue())
                    {
                        #region 如果超时则重试一次
                        tupleItem = await DiscountDeduct(commPageOffRequest: commPageOffRequest, mallID: request.MallID, promotionID: promotion.ID,
                                                         dayLimitList: dayLimitReduceList, userDayLimitList: dayUserLimitReduceList,
                                                         userID: UID, cardTypeID: cardTypeID);
                    if (tupleItem.Item1.Code == CodeEnum.Success.GetValue())
                        {
                            commPageRightID = tupleItem.Item2;
                        }
                        else
                        {
                            #region 第二次核销资格核销还是超时则直接回滚优惠以及资格核心
                            // 优惠
                            ReturnAllStock(mallID: request.MallID, promotionID: request.PromotionID, dayLimitList: dayLimitReduceList, userDayLimitList: dayUserLimitReduceList, userID: UID);
                            // 资格核心回滚
                            await ReceiveRollBack(promotion: promotion, userID: UID, cardTypeID: cardTypeID, commPageRightID: commPageRightID, commPageGuid: commPageGuid);
                            #endregion
                            return tupleItem.Item1;
                        }
                        #endregion
                    }
                    else
                    {
                        // 优惠
                        ReturnAllStock(mallID: request.MallID, promotionID: request.PromotionID, dayLimitList: dayLimitReduceList, userDayLimitList: dayUserLimitReduceList, userID: UID);
                        // 资格核心回滚
                        await ReceiveRollBack(promotion: promotion, userID: UID, cardTypeID: cardTypeID, commPageRightID: commPageRightID, commPageGuid: commPageGuid);
                        return tupleItem.Item1;
                    }
                }
            }
            #endregion

            if (promotion.CouponSysType == 2)
            {
                #region 集团印力券 已经去掉支持

                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = "暂不支持集团印力券的发放";
                return result;

                #endregion
            }
            else
            {
                #region 插入任务数据
                #region 拼接一个此次领取的唯一值
                var bussinessID = $"YH{request.MallID}{request.PromotionID}{resUser.Data.ID}";
                if (_refIDList.Count > 1)
                {
                    bussinessID = $"{bussinessID}{_refIDList.Count}";
                }
                else
                {
                    bussinessID = $"{bussinessID}{_refIDList[0]}";
                }
                #endregion
                var _sendRefIDList = new List<long>();
                if (_dayLimitRefIDList != null && _dayLimitRefIDList.Count > 0)
                {
                    _refIDList.ForEach(item =>
                    {
                        if (!_dayLimitRefIDList.Contains(item))
                        {
                            _sendRefIDList.Add(item);
                        }
                    });
                }
                else
                {
                    _sendRefIDList = _refIDList;
                }
                if (_sendRefIDList == null || _sendRefIDList.Count < 1)
                {
                    #region 能搜索到则说明已经存在了正在进行的任务
                    ReturnAllStock(mallID: request.MallID, promotionID: request.PromotionID, dayLimitList: dayLimitReduceList, userDayLimitList: dayUserLimitReduceList, userID: UID);
                    // 回滚优惠核心
                    await ReceiveRollBack(promotion: promotion, userID: UID, cardTypeID: cardTypeID, commPageRightID: commPageRightID, commPageGuid: commPageGuid);

                    result.Code = CodeEnum.PromotionFiery.GetValue();
                    result.Message = "今天已领完，明天再来吧!";
                    return result;
                    #endregion
                }

                var orderEn = new PromotionUserReceiveOrder
                {
                    MallID = request.MallID,
                    PromotionID = promotion.ID,
                    BussinessID = bussinessID,
                    NickName = nickName,
                    UserName = uName,
                    CardNo = cardNo,
                    Mobile = mobile,
                    PICMIDList = _sendRefIDList,
                    UserID = resUser.Data.ID,
                    CommPageRightsID = commPageRightID,
                    GiftPackageID = promotion.IsGiftPackage ? request.GiftPackageID : 0,
                    ExecuteStatus = PromotionExecuteStatus.Queue,
                    TryCount = 3,
                    RetryOverCount = 3,
                    BusinessTaskID = request.TaskID,
                    BusinessShareID = request.ShareUserID
                };
                isExists = await promotionUserReceiveOrderRepo.IsExists(mallID: request.MallID, promotionID: promotion.ID, userID: resUser.Data.ID,
                                                                           picmIdList: _sendRefIDList);
                if (isExists)
                {
                    #region 能搜索到则说明已经存在了正在进行的任务
                    ReturnAllStock(mallID: request.MallID, promotionID: request.PromotionID, dayLimitList: dayLimitReduceList, userDayLimitList: dayUserLimitReduceList, userID: UID);
                    // 回滚优惠核心
                    await ReceiveRollBack(promotion: promotion, userID: UID, cardTypeID: cardTypeID, commPageRightID: commPageRightID, commPageGuid: commPageGuid);

                    result.Code = CodeEnum.SendReceiveCoupon.GetValue();
                    result.Message = "优惠发放中,请稍后再试";
                    return result;
                    #endregion
                }
                else
                {
                    await promotionUserReceiveOrderRepo.InsertAsync(orderEn);

                    #region 增加领取详细记录
                    await PlusUserReceiveDetai(order: orderEn, userID: resUser.Data.ID, promotion: promotion, picmIdList: _refIDList, unSendRefIDList: _dayLimitRefIDList);
                    #endregion
                    model.BussinessID = bussinessID;
                    model.ReceiveOrderID = orderEn.ID;
                    result.Data = model;
                    return result;
                }

                #endregion
            }
        }

        #endregion

        #region 回滚领取的优惠核心

        private async Task ReceiveRollBack(Promotion promotion, long userID, long cardTypeID, string commPageRightID, string commPageGuid)
        {
            var rollBackRequest = new Park.DiscountService.ContractModel.DiscountCore.RollbackRequest()
            {
                MallID = promotion.MallID,
                BusiType = Park.Enum.QualificationDiscount.BusiType.Discount,
                SceneID = Park.Enum.QualificationDiscount.SceneType.Preferential,
                BusinessID = promotion.ID.ToString(),
                SerialNo = commPageGuid,
                UID = userID,
                RightsID = commPageRightID
            };
            try
            {
                var result = await Mc.Park.DiscountService.Client.ServiceClient.GetInstance.DiscountRollBack(rollBackRequest);
                if (result.Code != 1)
                {
                    result = await Mc.Park.DiscountService.Client.ServiceClient.GetInstance.DiscountRollBack(rollBackRequest);
                    if (!(result.Code == 1 && result.Data != null && result.Data.IsSuc))
                    {
                        #region 第二次回滚失败
                        await CommPageResetTask(mallID: promotion.MallID, busiType: Park.Enum.QualificationDiscount.BusiType.Discount.GetValue(),
                                                sceneID: Park.Enum.QualificationDiscount.SceneType.Preferential.GetValue(),
                                                businessID: promotion.ID.ToString(),
                                                serialNo: commPageGuid, userID: userID, rightsID: commPageRightID);
                        #endregion
                    }
                }
            }
            catch
            {
                #region 回滚超时
                await CommPageResetTask(mallID: promotion.MallID, busiType: Park.Enum.QualificationDiscount.BusiType.Discount.GetValue(),
                                                sceneID: Park.Enum.QualificationDiscount.SceneType.Preferential.GetValue(),
                                                businessID: promotion.ID.ToString(),
                                                serialNo: commPageGuid, userID: userID, rightsID: commPageRightID);
                #endregion
            }
        }

        #endregion

        #region 增加回滚任务
        /// <summary>
        /// 增加回滚任务
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="busiType">类型</param>
        /// <param name="sceneID">场景ID</param>
        /// <param name="businessID">业务ID</param>
        /// <param name="serialNo">唯一值</param>
        /// <param name="userID">用户ID</param>
        /// <param name="rightsID">回滚ID</param>
        /// <returns></returns>
        private async Task CommPageResetTask(long mallID, int busiType, int sceneID, string businessID, string serialNo,
                                             long userID, string rightsID)
        {
            var discountTask = new PromotionResetDiscountTask()
            {
                MallID = mallID,
                BusiType = busiType,
                SceneID = sceneID,
                BusinessID = businessID,
                SerialNo = serialNo,
                UserID = userID,
                RightsID = rightsID,
                Status = PromotionTaskStatus.Queue,
                TryCount = 3,
                RetryOverCount = 3,
                CreateTime = DateTime.Now
            };
            await promotionDiscountTaskRepo.InsertAsync(discountTask);
        }

        #endregion

        #region 核销优惠核心
        private async Task<Tuple<Service.ContractModel.ResponseModel<ReceiveCouponResponseModel>, string>> DiscountDeduct
            (Park.DiscountService.ContractModel.DiscountCore.DeductRequest commPageOffRequest, long mallID, long promotionID,
            List<long> dayLimitList, List<long> userDayLimitList, long userID, long cardTypeID)
        {
            var result = new Service.ContractModel.ResponseModel<ReceiveCouponResponseModel>();
            try
            {
                var commPageOffResult = await Mc.Park.DiscountService.Client.ServiceClient.GetInstance.DiscountDeduct(commPageOffRequest);
                if (commPageOffResult.Code == 1 && commPageOffResult.Data != null)
                {
                    // 核销优惠设置
                    if (commPageOffResult.Data.DeductStates == 1 && commPageOffResult.Data.IsSuc)
                    {
                        result.Code = CodeEnum.Success.GetValue();
                        return new Tuple<ContractModel.ResponseModel<ReceiveCouponResponseModel>, string>(result, commPageOffResult.Data.RightsID);
                    }
                    else
                    {
                        if (commPageOffResult.Data.DeductStates == 0)
                        {
                            // 回滚
                            ReturnAllStock(mallID: mallID, promotionID: promotionID, dayLimitList: dayLimitList, userDayLimitList: userDayLimitList, userID: userID);
                            #region 核销结果失败
                            result.Code = CodeEnum.ParkDiscount.GetValue();
                            result.Message = commPageOffResult.Data.Msg;
                            return new Tuple<ContractModel.ResponseModel<ReceiveCouponResponseModel>, string>(result, "");
                            #endregion
                        }
                        else if (commPageOffResult.Data.DeductStates == 2)
                        {
                            #region 超时 
                            result.Code = CodeEnum.ParkDiscountTimeOut.GetValue();
                            result.Message = "核销资格核心失败";
                            return new Tuple<ContractModel.ResponseModel<ReceiveCouponResponseModel>, string>(result, "");
                            #endregion
                        }
                        else
                        {
                            // 回滚
                            ReturnAllStock(mallID: mallID, promotionID: promotionID, dayLimitList: dayLimitList, userDayLimitList: userDayLimitList, userID: userID);
                            #region 核销结果失败
                            result.Code = CodeEnum.ParkDiscount.GetValue();
                            result.Message = commPageOffResult.Data.Msg;
                            return new Tuple<ContractModel.ResponseModel<ReceiveCouponResponseModel>, string>(result, "");
                            #endregion
                        }
                    }
                }
                else
                {
                    // 回滚数据
                    ReturnAllStock(mallID: mallID, promotionID: promotionID, dayLimitList: dayLimitList, userDayLimitList: userDayLimitList, userID: userID);
                    result.Code = CodeEnum.ParkDiscount.GetValue();
                    result.Message = $"{commPageOffResult.Message}";
                    return new Tuple<ContractModel.ResponseModel<ReceiveCouponResponseModel>, string>(result, "");
                }
            }
            catch
            {
                #region 超时 
                result.Code = CodeEnum.ParkDiscountTimeOut.GetValue();
                result.Message = "核销资格核心失败";
                return new Tuple<ContractModel.ResponseModel<ReceiveCouponResponseModel>, string>(result, "");
                #endregion
            }
        }
        #endregion


        #region 领券限制判断
        /// <summary>
        /// 领取限制判断,如果领取的每一张券都达到了领取限制则不需要去调用券接口
        /// </summary>
        /// <param name="promotion"></param>
        /// <param name="refIDList"></param>
        /// <param name="timeStamp"></param>
        /// <param name="userID"></param>
        /// <returns>是否达到限制，达到后提示信息</returns>
        private async Task<Tuple<bool, string>> MaxGetInfiniteCheck(Promotion promotion, List<long> refIDList, long timeStamp, long userID)
        {
            int errorCount = 0;//达到了限制的券
            string mess = "";// 达到了什么限制【错误描述】
            foreach (var refID in refIDList)
            {
                var rewardPlanEn = promotion.RewardPlanList.Find(x => x.RefID == refID);
                #region 每日库存限制
                if (!rewardPlanEn.IsEDMaxGetInfinite)
                {
                    var isPassed = await promotionEDReceiveRecordRepo.IsAchieveReceiveCountLimit(mallID: promotion.MallID,
                       promotionID: promotion.ID, picmID: refID, timeStamp: timeStamp, maxCount: rewardPlanEn.PerDayLimite);
                    if (isPassed)
                    {
                        errorCount++;
                        mess += $"{rewardPlanEn.RewardTitle}已达到每日发放限制,";
                        continue;
                    }

                }
                #endregion

                #region 每人领取限制
                if (!rewardPlanEn.IsEPMaxGetInfinite)
                {
                    var isPassed = await promotionUserReceiveRecordRepo.IsAchieveUserReceiveCountLimit(mallID: promotion.MallID,
                       promotionID: promotion.ID, picmID: refID, userID: userID, maxCount: rewardPlanEn.PerLimit);
                    if (isPassed)
                    {
                        errorCount++;
                        mess += $"{rewardPlanEn.RewardTitle}已达到每人发放限制,";
                        continue;
                    }
                }
                #endregion

                #region 每人每日领取限制
                if (rewardPlanEn.EPEDMaxGet > 0)
                {
                    var isPassed = await promotionUserEDReceiveRecordRepo.IsAchieveUserDayReceiveCountLimit(mallID: promotion.MallID,
                       promotionID: promotion.ID, picmID: refID, userID: userID, timeStamp: timeStamp, maxCount: rewardPlanEn.EPEDMaxGet);
                    if (isPassed)
                    {
                        errorCount++;
                        mess += $"{rewardPlanEn.RewardTitle}已达到每人每日发放限制,";
                        continue;
                    }
                }
                #endregion
            }

            #region 如果达到上限的数量与领券的券数量一致,则说明此次领取的券全部都达到了上限，否则说明领取的券中有没有达到上限的 可继续领取
            if (errorCount == refIDList.Count)
            {
                mess = mess.TrimEnd(',');
                return new Tuple<bool, string>(true, mess);
            }
            else
            {
                return new Tuple<bool, string>(false, "");
            }
            #endregion
        }
        #endregion

        #region 增加领券限制数据
        /// <summary>
        /// 增加领券限制统计数据
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="promotionID">优惠ID</param>
        /// <param name="picmID">投放ID</param>
        /// <param name="userID">用户ID</param>
        /// <param name="timeStamp">时间戳</param>
        /// <returns></returns>
        private async Task AddReceiveLimit(long mallID, long promotionID, long picmID, long userID, long timeStamp)
        {
            // 每日库存
            await promotionEDReceiveRecordRepo.UpdateGetCount(mallID: mallID, promotionID: promotionID, picmID: picmID, timeStamp: timeStamp);
            // 每人库存
            await promotionUserReceiveRecordRepo.UpdateUserGetCount(mallID: mallID, promotionID: promotionID, picmID: picmID, userID: userID);
            // 每人每日
            await promotionUserEDReceiveRecordRepo.UdpateUserGetCountByDay(mallID: mallID, promotionID: promotionID, picmID: picmID, userID: userID, timeStamp: timeStamp);
        }

        #endregion

        #region 增加领取详细记录
        /// <summary>
        /// 增加领取详细记录
        /// </summary>
        /// <param name="orderId">订单ID</param>
        /// <param name="userID">用户ID</param>
        /// <param name="promotion">优惠</param>
        /// <param name="picmIdList">领取投放ID集合</param>
        /// <param name="unSendRefIDList">无须发放的投放ID集合</param>
        /// <returns></returns>
        private async Task PlusUserReceiveDetai(PromotionUserReceiveOrder order, long userID, Promotion promotion, List<long> picmIdList, List<long> unSendRefIDList = null)
        {
            var receiveList = new List<PromotionUserReceiveDetail>();
            PromotionUserReceiveDetail entity;
            foreach (var picmID in picmIdList)
            {
                var rewardPlanEn = promotion.RewardPlanList.Find(x => x.RefID == picmID);
                if (rewardPlanEn != null)
                {
                    entity = new PromotionUserReceiveDetail();
                    entity.CVRName = string.IsNullOrEmpty(rewardPlanEn.RewardTitle) ? "--" : rewardPlanEn.RewardTitle;
                    entity.MallID = promotion.MallID;
                    entity.OrderID = order.ID;
                    entity.Photo = string.IsNullOrEmpty(promotion.PhotoForList) ? promotion.Photo : promotion.PhotoForList;
                    entity.PICMID = picmID;
                    entity.UserMobile = order.Mobile;
                    entity.UserName = order.UserName;
                    entity.PromotionID = promotion.ID;
                    entity.PromotionName = promotion.Name;
                    if (unSendRefIDList != null && unSendRefIDList.Count > 0 && unSendRefIDList.Contains(picmID))
                    {
                        entity.ReceiveStatus = PromotionExecuteStatus.Failure;
                        entity.ErrMess = "今天已领完，明天再来吧";
                    }
                    else
                    {
                        entity.ReceiveStatus = PromotionExecuteStatus.Queue;
                    }
                    entity.ReceiveTime = DateTime.Now;
                    entity.UserID = userID;
                    receiveList.Add(entity);
                }
            }
            if (receiveList.Count > 0)
            {
                await promotionUserReceiveDetailRepo.InsertBatchAsync(receiveList);
            }
        }
        #endregion

        #region 查询用户领券记录
        /// <summary>
        /// 查询用户领券记录
        /// </summary>
        /// <param name="param">入参</param>
        /// <param name="userID">当前登录用户</param>
        /// <returns></returns>
        public async Task<Service.ContractModel.ResponseModel<GetUserReceiveResponse>> GetUserReveiveRecordList(GetUserReceiveRequest param, long userID)
        {
            Service.ContractModel.ResponseModel<GetUserReceiveResponse> result = new Service.ContractModel.ResponseModel<GetUserReceiveResponse>();
            var returnModel = new GetUserReceiveResponse();

            #region 参数判断
            if (param == null || param.MallID < 1 || param.PageIndex < 1 || param.PageSize < 1)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            #endregion

            #region 查询领取记录
            var tupleItem = await HuiLocalCache<Tuple<List<PromotionUserReceiveDetail>, long>>.Instance().GetCache($"{param.MallID}_{param.PromotionID}_{userID}_{param.PageIndex}_{param.PageSize}_GetUserReceiveList", async () =>
            {
                return await promotionUserReceiveDetailRepo.GetUserReceiveList(mallId: param.MallID,
                                                                                    promotionID: param.PromotionID,
                                                                                    userID: userID,
                                                                                    pageIndex: param.PageIndex,
                                                                                    pageSize: param.PageSize);
            }, seconds: 2);
            #endregion

            #region 查询有数据时
            if (tupleItem.Item1.Count > 0)
            {
                #region 数据转换
                returnModel.Count = tupleItem.Item2;
                returnModel.UserReceiveList = Mc.Util.ModelConverter.ConvertObject<List<PromotionUserReceiveDetail>, List<GetUserReceiveModel>>(tupleItem.Item1);
                result.Data = returnModel;
                #endregion
                return result;
            }
            #endregion
            #region 查询没有数据返回时
            else
            {
                returnModel.Count = tupleItem.Item2;
                returnModel.UserReceiveList = new List<GetUserReceiveModel>();
                result.Data = returnModel;
                return result;
            }
            #endregion


        }

        #endregion

        #region 获取展示的活动优惠分类
        /// <summary>
        /// 获取展示的活动优惠分类
        /// </summary>
        /// <param name="mallId">商场ID</param>
        /// <param name="type">类型【活动 | 优惠】</param>
        /// <returns></returns>
        private async Task<Tuple<List<long>, List<long>>> GetCategoryList(long mallId, PromotionUsedForType type)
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

        #endregion

        #region 去掉

        #endregion

        #region 给12569的自动退款的定制
        /// <summary>
        /// 创建自动退款任务
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<Service.ContractModel.ResponseModel<Tuple<string, long>>> CreateRefundTask(long mallID)
        {
            PromotionResponse result = new PromotionResponse();
            string taskKey = $"CreateRefundTask_{mallID}";
            long promotionID = 0;
            long.TryParse(proSessionRepo_Redis.GetKeyValue(key: taskKey), out promotionID);

            //获取详细,增加缓存，减少数据库查询
            var promotionEntity = await promotionRepo.GetAsync(x => x.MallID == mallID && x.ID > promotionID && x.Status == Status.Normal);// && x.CategoryID == 16090

            if (promotionEntity != null)
            {
                //取完了以后，立即设置新的值
                proSessionRepo_Redis.SetKeyValue(key: taskKey, value: promotionEntity.ID.ToString(), ts: TimeSpan.FromSeconds(60 * 60 * 2));
    }
            else
            {
                HuiLocalCache<long>.Instance().Set(taskKey, promotionID);
                return new Service.ContractModel.ResponseModel<Tuple<string, long>>() { Data = new Tuple<string, long>("失败,当前id为", promotionID), Code = 1 };
            }
            //再取过期的场次
            var promotionSessionList = await promotionSessionRepo.GetListAsync(x => x.MallID == mallID && x.PromotionID == promotionEntity.ID && x.SessionEndTime <= DateTime.Now && x.SessionStartTime >= DateTime.Now.AddDays(-1));

            var idList = promotionSessionList.Select(x => x.ID).ToList();


            var temp = await CreateRefundTaskBySessionID(mallID, promotionEntity.ID, idList);

            return temp;
        }

        /// <summary>
        /// 通过SessionID来退
        /// </summary>
        /// <param name="sessionID"></param>
        /// <returns></returns>
        public async Task<Tuple<string, long>> CreateRefundTaskBySessionID(long sessionID)
        {
            var promotionOrderCount = await promotionOrderRepo.CountAsync(x => x.SessionID == sessionID);
            if (promotionOrderCount > 0)
            {
                for (int i = 0; i <= promotionOrderCount / 100; i++)
                {
                    var promotionOrderList = await promotionOrderRepo.GetListAsync(x => x.SessionID == sessionID, skip: i * 100, limit: 100);
                    if (promotionOrderList != null && promotionOrderList.Count > 0)
                    {
                        List<Mc.Mall.SPEntity.Promotion.PromotionRefundOrderTask> taskList = new List<Mc.Mall.SPEntity.Promotion.PromotionRefundOrderTask>();

                        foreach (var item in promotionOrderList)
                        {
                            Mc.Mall.SPEntity.Promotion.PromotionRefundOrderTask model = new SPEntity.Promotion.PromotionRefundOrderTask();
                            model.UID = item.UserID;
                            model.OrderID = item.ID;
                            model.ActivityID = item.PromotionID;
                            model.CreateTime = DateTime.Now;
                            model.MallID = item.MallID;
                            taskList.Add(model);
                        }

                        await promotionRefundOrderTaskRepo.InsertBatchAsync(taskList, WriteConcern.W1);
                    }
                }
            }
            return new Tuple<string, long>("成功,条数为", promotionOrderCount);
        }

        /// <summary>
        /// 根据PromotionID和SessionID生成退款任务
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<Service.ContractModel.ResponseModel<Tuple<string, long>>> CreateRefundTaskBySessionID(long mallID, long promotionID, IEnumerable<long> idList)
        {
            long promotionOrderCount = 0;
            foreach (var id_item in idList)
            {
                promotionOrderCount = await promotionOrderRepo.CountAsync(x => x.MallID == mallID && x.PromotionID == promotionID && x.SessionID == id_item);
                if (promotionOrderCount > 0)
                {
                    for (int i = 0; i <= promotionOrderCount / 100; i++)
                    {
                        var promotionOrderList = await promotionOrderRepo.GetListAsync(x => x.MallID == mallID && x.PromotionID == promotionID && x.SessionID == id_item, skip: i * 100, limit: 100);
                        if (promotionOrderList != null && promotionOrderList.Count > 0)
                        {
                            List<Mc.Mall.SPEntity.Promotion.PromotionRefundOrderTask> taskList = new List<Mc.Mall.SPEntity.Promotion.PromotionRefundOrderTask>();

                            foreach (var item in promotionOrderList)
                            {
                                Mc.Mall.SPEntity.Promotion.PromotionRefundOrderTask model = new SPEntity.Promotion.PromotionRefundOrderTask();
                                model.UID = item.UserID;
                                model.OrderID = item.ID;
                                model.ActivityID = item.PromotionID;
                                model.CreateTime = DateTime.Now;
                                model.MallID = item.MallID;
                                taskList.Add(model);
                            }

                            await promotionRefundOrderTaskRepo.InsertBatchAsync(taskList, WriteConcern.W1);
                        }
                    }
                }
            }
           
            return new Service.ContractModel.ResponseModel<Tuple<string, long>>() { Data = new Tuple<string, long>("成功,条数为：", promotionOrderCount), Code = 1 };
        }
        /// <summary>
        /// 执行退款
        /// </summary>
        /// <returns></returns>
        public async Task<Service.ContractModel.ResponseModel<Tuple<string, long>>> ExcuteRefundTask(long mallID)
        {

            var model = await promotionRefundOrderTaskRepo.FindOneAndDeleteAsync(x => x.MallID == mallID);

            if (model != null)
            {
                try
                {
                    RefundOrderRequest request = new RefundOrderRequest() { ActivityID = model.ActivityID, MallID = model.MallID, OrderID = model.OrderID };
                    await activitySecondSer.RefundOrder(request: request, userID: model.UID);
                    return new Service.ContractModel.ResponseModel<Tuple<string, long>>() { Data = new Tuple<string, long>("成功,orderid=", model.OrderID), Code = 1 };
                }
                catch (Exception e)
                {
                    return new Service.ContractModel.ResponseModel<Tuple<string, long>>() { Data = new Tuple<string, long>("失败", model.OrderID), Code = 1 };
                }
            }
            return new Service.ContractModel.ResponseModel<Tuple<string, long>>() { Data = new Tuple<string, long>("成功,没获取到数据", 1), Code = 1 };
            #endregion
        }
    }
}
