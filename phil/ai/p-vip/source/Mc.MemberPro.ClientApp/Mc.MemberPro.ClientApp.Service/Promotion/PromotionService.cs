using Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon;
using Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon;
using Mc.CouponCenter.Enum;
using Mc.Mall.Enum;
using Mc.MemberPro.ClientApp.Repository;
using Mc.MemberPro.Code;
using Mc.MemberPro.Code.Common;
using Mc.MemberPro.ContractModel;
using Mc.MemberPro.ContractModel.ClientApp;
using Mc.MemberPro.ContractModel.MP.Config;
using Mc.MemberPro.Entity;
using Mc.MemberPro.Enum;
using Mc.Park.DiscountCore.ContractModel;
using Mc.Util;
using MongoDB.Driver;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserService = Mc.ClientUser.Service.ContractModel;

namespace Mc.MemberPro.ClientApp.Service
{
    /// <summary>
    /// 活动优惠核心Service
    /// </summary>
    public class PromotionService
    {
        #region Init
        /// <summary>
        /// 每次最多处理数量
        /// </summary>
        private const int maxCountPerTime = 50;

        /// <summary>
        /// 优惠核心券权益配置 仓储
        /// </summary>
        private readonly CouponRightsSetRepositoryAsync couponRightSetRep;

        /// <summary>
        /// 券使用记录 仓储
        /// </summary>
        private readonly CouponUseInfoRepositoryAsync useCouponRep;

        /// <summary>
        /// 价格规则 仓储
        /// </summary>
        private readonly PriceSpecRepositoryAsync priceSpecRep;

        /// <summary>
        /// 卡级配置 仓储
        /// </summary>
        private readonly CardLevelRepositoryAsync cardLevelRep;

        /// <summary>
        /// 订单 仓储
        /// </summary>
        private readonly OrderRepositoryAsync orderRep;


        public PromotionService(CouponRightsSetRepositoryAsync couponRightsSetRepositoryAsync, CouponUseInfoRepositoryAsync couponUseInfoRepositoryAsync
            , PriceSpecRepositoryAsync priceSpecRepositoryAsync, CardLevelRepositoryAsync cardLevelRepositoryAsync
            , OrderRepositoryAsync orderRepositoryAsync)
        {
            this.couponRightSetRep = couponRightsSetRepositoryAsync;
            this.useCouponRep = couponUseInfoRepositoryAsync;
            this.priceSpecRep = priceSpecRepositoryAsync;
            this.cardLevelRep = cardLevelRepositoryAsync;
            this.orderRep = orderRepositoryAsync;
        }
        #endregion

        #region 查询券权益信息
        /// <summary>
        /// 查询券权益信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetStandardRightsResponse> GetDiscounts(GetStandardRightsRequest request)
        {
            GetStandardRightsResponse result = new GetStandardRightsResponse();
            #region 参数不存在
            if (request == null || request.MallID < 1 || request.UID < 1)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            #endregion
            #region 赋默认值
            result.Data = new RightsRuleModel();
            result.Data.RuleName = request.DiscountName;
            result.Data.ShowType = 2;
            #endregion


            #region 查询商场是否有配置优惠核心券权益
            var couponConfig = await couponRightSetRep.GetByMallID(request.MallID);
            if (couponConfig == null || couponConfig.ID < 1)
            {
                result.Code = CodeEnum.ActivityCouponSetNone.GetValue();
                result.Message = "活动未配置券优惠规则";
                return result;
            }
            #endregion

            #region 查询优惠核心配置状态
            var discountInfo = await Mc.Park.DiscountCore.Client.ServiceClient.GetInstance.GetDSInfo(new Mc.Park.DiscountCore.ContractModel.GetDiscountSettingListRequest() { MallID = request.MallID, BusiType = 5, IsOpen = true });
            if (discountInfo.Code != 1)
            {
                result.Code = CodeEnum.ParkDiscountConfigNone.GetValue();
                result.Message = discountInfo.Message;
                return result;
            }
            if (discountInfo.Data?.Count < 1)
            {
                result.Code = CodeEnum.ParkDiscountConfigNone.GetValue();
                result.Message = "优惠核心未配置活动优惠规则";
                return result;
            }
            var couponConfigEn = discountInfo.Data.Find(x => !string.IsNullOrEmpty(x.BackUrl) && x.BackUrl.Equals("PpreferentialConfig/CouponDeduction"));
            if (couponConfigEn == null)
            {
                result.Code = CodeEnum.ParkDiscountConfigNone.GetValue();
                result.Message = "优惠核心未配置活动券优惠规则";
                return result;
            }
            if (!couponConfigEn.IsOpen)
            {
                result.Code = CodeEnum.ParkDiscountConfigNone.GetValue();
                result.Message = "优惠核心活动券优惠规则未开启";
                return result;
            }
            if (couponConfigEn.Status != 1)
            {
                result.Code = CodeEnum.ParkDiscountConfigNone.GetValue();
                result.Message = "优惠核心活动券优惠非正常状态";
                return result;
            }
            #endregion

            try
            {
                var validRes = await Validate(couponConfig, request.MallID, request.UID);
                if (validRes.Code != 1)
                {
                    if (validRes.Code == Code.CodeEnum.NotUseCoupon.GetValue())
                    {
                        result.Data.IsShow = true;
                        result.Data.Status = false;
                        result.Data.ListTips = "您已享受过优惠了";
                        result.Data.RightsList.Add(new RightsModel());
                    }
                    result.Code = (int)validRes.Code;
                    result.Message = validRes.Message;
                    return result;
                }
                var count = validRes.Data;
                result.Data.IsShow = true;//展示
                var couponListRes = await GetUserCouponList(request.MallID, request.UID);
                if (couponListRes.Code == Coupon.API.ClientCode.APIClientCode.Failure)
                {
                    result.Code = Coupon.API.ClientCode.APIClientCode.Failure.GetValue();
                    result.Message = Coupon.API.ClientCode.APIClientCode.Failure.GetDesc();
                    return result;
                }
                if (couponListRes.Data != null)
                {
                    foreach (var item in couponListRes.Data.OrderByDescending(x => x.InsteadMoney).ThenByDescending(x => x.InsteadTime).ThenBy(x => x.OverdueTime))
                    {
                        //item.Type //1|代金券,3|兑换券
                        RightsModel m = new RightsModel();
                        m.OrderRecord = request.OrderRecord;
                        m.RightsID = item.VCode;
                        if (item.Type == CouponCenter.Enum.CardVoucherType.Vouchers)
                        {
                            if (item.Deductible.HasValue && item.Deductible.Value * 100 > request.NeedPayAmount)
                            {
                                continue;
                            }

                            m.Amount = (int)Math.Round(item.ReduceMoney.Value * 100);
                        }
                        m.AllowanceAmount = item.IsCompensation ? (int)Math.Round(item.Subsidy * 100) : 0;
                        m.RightsType = 0;
                        m.Minutes = 0;
                        m.RightsName = item.Name;
                        result.Data.RightsList.Add(m);
                    }
                }
                result.Data.Status = result.Data.RightsList.Count > 0;
                result.Data.ListTips = result.Data.RightsList.Count > 0 ? result.Data.RightsList.Count + "张券待使用" : "无券可用";
                if (couponConfig.CouponLimitType != 0)
                {
                    result.Data.PanelTips = couponConfig.CouponLimitType == 1
                        ? "每日可使用" + couponConfig.CouponUseNumber + "张券"
                        : "每次可使用" + couponConfig.CouponUseNumberEverytime + "张券";
                    result.Data.SelectedMaxCount = couponConfig.CouponLimitType == 1
                        ? (couponConfig.CouponUseNumber - (int)count < 0 ? 0 : couponConfig.CouponUseNumber - (int)count)
                        : couponConfig.CouponUseNumberEverytime;
                }
                result.Data.IsIntellegent = couponConfig.IsIntellegent;
                result.Data.IntellegentType = 3;
                if (result.Data.RightsList.Count > 0)
                {
                    //根据折扣金额倒排
                    result.Data.RightsList = result.Data.RightsList.OrderByDescending(x => x.Amount).ToList();
                }

                var temp = new
                {
                    canExceed = true
                };
                result.Data.IntellegentParams = Newtonsoft.Json.JsonConvert.SerializeObject(temp);
            }
            catch
            {
                result.Data.IsShow = true;
                result.Data.Status = false;
                result.Data.ListTips = "劵系统异常暂无法为您提供优惠";
                result.Data.RightsList.Add(new RightsModel());
                return result;
            }

            return result;
        }

        #endregion

        #region 使用券权益
        /// <summary>
        /// 使用券权益
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<DeductStandardRightsResponse> UseDiscounts(DeductStandardRightsRequest request)
        {
            DeductStandardRightsResponse result = new DeductStandardRightsResponse();
            result.Data = new DeductRightsModel();

            #region 取原始价格
            if (string.IsNullOrEmpty(request.ExtendFields))
            {
                result.Code = 0;
                result.Message = "业务参数[PromotionID]为空";
                return result;
            }
            var extend = Newtonsoft.Json.Linq.JObject.Parse(request.ExtendFields);
            long totalPriceOriginal = (long)extend["TotalPriceOriginal"];
            #endregion

            #region 查询商场是否有配置优惠核心券权益
            var couponConfig = await couponRightSetRep.GetByMallID(request.MallID);
            if (couponConfig == null || couponConfig.ID < 1)
            {
                result.Code = CodeEnum.ActivityCouponSetNone.GetValue();
                result.Message = "活动未配置券优惠规则";
                return result;
            }
            #endregion

            #region 查询优惠核心配置状态
            var discountInfo = await Mc.Park.DiscountCore.Client.ServiceClient.GetInstance.GetDSInfo(new Mc.Park.DiscountCore.ContractModel.GetDiscountSettingListRequest() { MallID = request.MallID, BusiType = 5, IsOpen = true });
            if (discountInfo.Code != 1)
            {
                result.Code = CodeEnum.ActivityCouponSetNone.GetValue();
                result.Message = discountInfo.Message;
                return result;
            }
            if (discountInfo.Data?.Count < 1)
            {
                result.Code = CodeEnum.ActivityCouponSetNone.GetValue();
                result.Message = "优惠核心未配置活动优惠规则";
                return result;
            }
            var couponConfigEn = discountInfo.Data.Find(x => x.BackUrl.Equals("PpreferentialConfig/CouponDeduction"));
            if (couponConfigEn == null)
            {
                result.Code = CodeEnum.ActivityCouponSetNone.GetValue();
                result.Message = "优惠核心未配置活动券优惠规则";
                return result;
            }
            if (!couponConfigEn.IsOpen)
            {
                result.Code = CodeEnum.ActivityCouponSetNone.GetValue();
                result.Message = "优惠核心活动券优惠规则未开启";
                return result;
            }
            if (couponConfigEn.Status != 1)
            {
                result.Code = CodeEnum.ActivityCouponSetNone.GetValue();
                result.Message = "优惠核心活动券优惠非正常状态";
                return result;
            }
            var count = 0l;
            if (couponConfig.CouponLimitType == 2)
            {
                #region 每次
                if (!string.IsNullOrEmpty(request.RightID))
                {
                    if (couponConfig.CouponUseNumberEverytime < request.RightID.Split(',').Length)
                    {
                        result.Code = CodeEnum.ActivityCouponSetNone.GetValue();
                        result.Message = "券每次使用张数不能大于配置的限制值";
                        return result;
                    }
                }
                #endregion
            }
            else if (couponConfig.CouponLimitType == 1)
            {
                #region 每天
                var validRes = await Validate(couponConfig, request.MallID, request.UID);
                if (validRes.Code != 1)
                {
                    result.Code = (int)validRes.Code;
                    result.Message = validRes.Message;
                    return result;
                }
                count = validRes.Data;
                #endregion
            }
            #endregion

            string rightIds = request.RightID;
            double amount = request.Amount;
            if (!string.IsNullOrEmpty(rightIds))
            {
                var useInfoList = new List<Coupon.API.ContractModel.DTO.V1.OperatingCoupon.UseCoupon_Input>();
                List<string> rightsIdList = rightIds.Split(',').ToList();
                rightsIdList.ForEach(x => useInfoList.Add(new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.UseCoupon_Input() { VCode = x }));
                if (couponConfig.CouponLimitType == 1 && useInfoList.Count + count > couponConfig.CouponUseNumber)
                {
                    result.Code = 0;
                    result.Message = "每日使用张数超出";
                    return result;
                }
                if (couponConfig.CouponLimitType == 2 && useInfoList.Count > couponConfig.CouponUseNumberEverytime)
                {
                    result.Code = 0;
                    result.Message = "每次使用张数超出";
                    return result;
                }
                //验证券优惠金额和补差金额
                var couponListRes = await GetUserCouponList(request.MallID, request.UID);
                if (couponListRes.Code == Coupon.API.ClientCode.APIClientCode.Failure)
                {
                    result.Code = Coupon.API.ClientCode.APIClientCode.Failure.GetValue();
                    result.Message = Coupon.API.ClientCode.APIClientCode.Failure.GetDesc();
                    return result;
                }
                var myCouponList = new List<GetMyCouponListModel>();
                if (couponListRes.Code == Coupon.API.ClientCode.APIClientCode.Success && couponListRes.Data != null)
                {
                    var intersect = couponListRes.Data.Select(x => x.VCode).Intersect(rightsIdList).ToList();
                    if (intersect.Count != rightsIdList.Count)
                    {
                        result.Code = 0;
                        result.Message = "券码未完全匹配";
                        return result;
                    }
                    myCouponList = couponListRes.Data.Where(x => rightsIdList.Contains(x.VCode)).ToList();
                    var totalReduceMoney = 0;
                    foreach (var item in myCouponList)
                    {
                        if (item.Type == CouponCenter.Enum.CardVoucherType.Vouchers)
                        {
                            if (item.Deductible.HasValue && item.Deductible.Value * 100 > Convert.ToInt32(totalPriceOriginal) * 100)
                            {
                                result.Code = 0;
                                result.Message = "抵扣条件未达到";
                                return result;
                            }
                            totalReduceMoney += (int)Math.Round(item.ReduceMoney.Value * 100);

                        }
                    }
                    if (amount > totalReduceMoney)
                    {
                        result.Code = 0;
                        result.Message = "减免金额超出";
                        return result;
                    }
                }
                else
                {
                    result.Code = 0;
                    result.Message = "券系统异常";
                    return result;
                }

                //计算券抵扣逻辑
                ExtendOut extendOut = GetCouponExtendOutResult(myCouponList);
                //extendOut.ExtendOut_Coupons = FilterSurplusCoupon(extendOut.ExtendOut_Coupons, extend);  券计算逻辑，过滤多余不需要核销的券, 本次不做

                var couponPostResponse = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.Use(new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.UseCouponParam()
                {
                    MallID = request.MallID,
                    MallName = "付费会员使用优惠核销",
                    ChangePlatform = CouponCenter.Enum.CouponChangePlatformV2.Web,
                    IsAllSuccess = true,
                    OperatorID = request.UID,
                    OperatorName = "付费会员优惠核心",//核销商场名称
                    UseInfoList = useInfoList,
                    OrderNo = request.BusinessID,
                    ChangeChannel = CouponCenter.Enum.CouponChangeChannelV2.MemberPro,
                });
                result.Code = (int)couponPostResponse.Code;
                result.Message = couponPostResponse.Message;
                if (result.Code == 1)
                {
                    List<CouponInfo> couponInfoList = new List<CouponInfo>();
                    rightsIdList.ForEach(x =>
                    {
                        var myCouponInfo = couponListRes.Data.FirstOrDefault(v => v.VCode == x);
                        couponInfoList.Add(new CouponInfo
                        {
                            CouponCode = string.IsNullOrEmpty(myCouponInfo.RuleNo) ? myCouponInfo.GroupRuleNo : myCouponInfo.RuleNo,
                            PICMID = myCouponInfo.PICMID,
                            VCode = myCouponInfo.VCode,
                            Type = (int)myCouponInfo.Type,
                            UseCouponCode = myCouponInfo.RuleNo
                        });
                    });

                    await useCouponRep.InsertAsync(new CouponUseInfo(request.MallID, request.UID, request.BusinessID, request.OrderRecord, couponList: couponInfoList));

                    if (extendOut != null)
                        result.Data.ExtendFields = JsonConvert.SerializeObject(extendOut);
                }
            }
            else
            {
                result.Code = CodeEnum.Fail.GetValue();
                result.Message = $"订单优惠项{request.OrderRecord}为空";
                return result;
            }
            return result;
        }

        /// <summary>
        /// 获取券核销 扩展结果
        /// </summary>
        /// <returns></returns>
        public ExtendOut GetCouponExtendOutResult(List<GetMyCouponListModel> usableMyList)
        {
            ExtendOut extendOut = new ExtendOut();
            extendOut.ExtendOut_Coupons = new List<ExtendOut_Coupons>();

            foreach (var item in usableMyList)
            {

                var extendOut_Coupons = new ExtendOut_Coupons
                {
                    CouponID = item.CouponID,
                    RuleNo = item.RuleNo,
                    VCode = item.VCode,
                    CouponType = (int)item.Type,
                    VerificationType = (CouponVerificationType)(int)item.Verification,
                    GroupRuleNo = item.GroupRuleNo
                };
                if (item.Type == Mc.CouponCenter.Enum.CardVoucherType.Vouchers)
                {
                    extendOut_Coupons.Amount = (decimal)Math.Round(item.ReduceMoney.Value, 2);
                }
                extendOut.ExtendOut_Coupons.Add(extendOut_Coupons);
            }
            return extendOut;
        }
        #endregion

        #region 回滚权益
        /// <summary>
        /// 回滚权益
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<RollbackStandardRightsResponse> RollbackDiscounts(RollbackStandardRightsRequest request)
        {
            RollbackStandardRightsResponse result = new RollbackStandardRightsResponse() { Code = 0 };
            result.Data = new RollbackRightsModel();

            if (string.IsNullOrEmpty(request.BusinessID))
            {
                result.Code = 0;
                result.Message = "OrderNo不能为空";
                return result;
            }

            try
            {
                var couponUseRecord = await GetCouponUseInfo(request.MallID, request.UID, request.BusinessID, request.OrderRecord);
                if (couponUseRecord == null)
                {
                    result.Code = (int)Code.CodeEnum.Error;
                    result.Message = "券使用记录不存在";
                    return result;
                }

                var couponInfoList = new List<Coupon.API.ContractModel.DTO.V1.OperatingCoupon.CouponInfo_CancelVerifiParam>();
                couponUseRecord.CouponList.ForEach(x => couponInfoList.Add(new Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon.CouponInfo_CancelVerifiParam()
                {
                    MallID = request.MallID,
                    VCode = x.VCode,
                    CancelDesc = "业务流程失败撤销"
                }));

                var couponPostResponse = await CouponRollBack(request.UID, "付费会员优惠核心", CouponCenter.Enum.CouponChangeChannelV2.MemberPro, couponInfoList);
                result.Code = couponPostResponse.Code;
                result.Message = couponPostResponse.Message;

                if (result.Code == 1)
                {
                    DeleteCouponUseInfo(couponUseRecord.ID);
                }

                result.Data.IsSuc = result.Code == 1;//必填 核销结果
                result.Data.RightsID = request.BusinessID;//必填 核销编号
                result.Data.Msg = result.Message;//非必填 错误信息
            }
            catch (Exception ex)
            {
                result.Code = Code.CodeEnum.TimeOut.GetValue();
                result.Message = ex.Message;
            }

            return result;
        }

        #endregion

        #region 内部方法

        /// <summary>
        /// 查询券使用记录
        /// </summary>
        /// <returns></returns>
        public async Task<CouponUseInfo> GetCouponUseInfo(long mallID, long uid, string orderNo, string orderRecord)
        {
            var entity = await useCouponRep.GetAsync(x => x.MallID == mallID && x.UID == uid && x.OrderNo == orderNo && x.OrderRecord == orderRecord);
            return entity;

        }
        /// <summary>
        /// 删除使用记录
        /// </summary>
        /// <returns></returns>
        public void DeleteCouponUseInfo(long id)
        {
            useCouponRep.DeleteOneAsync(x => x.ID == id, writeConcern: WriteConcern.Acknowledged);
        }

        #region 判断权益是否超出使用权益次数
        private async Task<Park.DiscountCore.ContractModel.ResponseModel<long>> Validate(CouponRightsSet couponConfig, long mallID, long uid)
        {
            Park.DiscountCore.ContractModel.ResponseModel<long> result = new Park.DiscountCore.ContractModel.ResponseModel<long> { Code = 1 };
            if (couponConfig.CouponLimitType == 1 && couponConfig.CouponUseNumber > 0)
            {
                var userInfoList = await useCouponRep.GetCouponUseNumber(mallID, uid, DateTime.Now);
                var count = userInfoList.SelectMany(x => x.CouponList).ToList().Count;
                result.Data = count;
                if (count >= couponConfig.CouponUseNumber)
                {
                    result.Code = Code.CodeEnum.NotUseCoupon.GetValue();
                    result.Message = Code.CodeEnum.NotUseCoupon.GetDesc();
                    return result;
                }
            }
            else
            {
                result.Data = 0;
            }

            return result;
        }
        #endregion

        #region 获取券中心我可用的券
        private async Task<Coupon.API.ContractModel.APIResponse<List<GetMyCouponListModel>>> GetUserCouponList(long mallID, long uid)
        {
            var couponListRes = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetMyCouponListAsync(new GetMyCouponListParam()
            {
                MallID = mallID,
                UserID = uid,
                CouponTypeList = new List<CouponCenter.Enum.CardVoucherType>() { CouponCenter.Enum.CardVoucherType.Vouchers },
                UseState = CouponCenter.Enum.UseCouponState.Normal,
                SearchType = 2,
                MinID = 0,
                PageSize = 200,
                Verification = CouponCenter.Enum.VerificationType.MallVerification,
                ChangeChannel = CouponCenter.Enum.CouponChangeChannelV2.MemberPro,
                PlatformTypeList = new List<CouponCenter.Enum.PlatformType>() { CouponCenter.Enum.PlatformType.Mallcoo }
            });
            return couponListRes;

        }
        #endregion

        #region 回滚券
        private async Task<Common.Service.ContractModel.ResponseModel> CouponRollBack(long UID, string ChangePeople, CouponChangeChannelV2 couponChangeChannelV2
            , List<CouponInfo_CancelVerifiParam> couponInfoList, CouponChangePlatformV2 couponChangePlatformV2 = CouponChangePlatformV2.Web)
        {
            var res = new Common.Service.ContractModel.ResponseModel();

            if (couponInfoList?.Count > 0)
            {
                if (couponInfoList.Count <= 50)
                {
                    var couponPostResponse = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.CancelVerifi(new CancelVerifiParam()
                    {
                        ChangeChannel = couponChangeChannelV2,
                        ChangePlatform = couponChangePlatformV2,
                        ChangePeopleID = UID,
                        ChangePeople = ChangePeople,
                        CouponInfoList = couponInfoList,
                    });
                    res.Code = (int)couponPostResponse.Code;
                    res.Message = couponPostResponse.Message;
                }
                else
                {
                    var totalCount = couponInfoList.Count;
                    var count = totalCount / maxCountPerTime + (totalCount % maxCountPerTime == 0 ? 0 : 1);
                    bool isTrue = true;
                    StringBuilder sbString = new StringBuilder();
                    List<CouponInfo_CancelVerifiParam> hasSuc = new List<CouponInfo_CancelVerifiParam>();
                    for (int i = 1; i <= count && isTrue; i++)
                    {
                        var maxCount = Math.Min(maxCountPerTime, (totalCount - (i - 1) * maxCountPerTime));
                        var nList = couponInfoList.GetRange((i - 1) * maxCountPerTime, maxCount);
                        var tempRes = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.CancelVerifi(new CancelVerifiParam()
                        {
                            ChangeChannel = couponChangeChannelV2,
                            ChangePlatform = couponChangePlatformV2,
                            ChangePeopleID = UID,
                            ChangePeople = ChangePeople,
                            CouponInfoList = nList,
                        });
                        if (tempRes.Code == Mc.Coupon.API.ClientCode.APIClientCode.Success)
                        {
                            hasSuc.AddRange(nList);
                        }
                        else if (tempRes.Code == Mc.Coupon.API.ClientCode.APIClientCode.StateNotUseException)
                        {

                        }
                        else
                        {
                            isTrue = false;
                            sbString.AppendFormat($"{tempRes.Message}");
                        }
                    }

                    res.Code = isTrue ? 1 : -1;
                    res.Message = sbString.ToString();
                }
            }
            return res;
        }
        #endregion
        #endregion
    }
}
