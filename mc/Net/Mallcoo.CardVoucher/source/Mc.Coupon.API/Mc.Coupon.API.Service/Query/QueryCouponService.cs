using Mc.Coupon.API.ContractModel;
using Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon;
using Mc.Coupon.API.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Repository;
using MongoDB.Driver;
using Mc.Coupon.API.ClientCode;
using Mc.CardVoucher.API.Business;
using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Enum;
using Mc.Coupon.API.ContractModel.DTO.V1.QueryCVR;
using Mc.Util;
using System.Web;
using Mc.Coupon.API.ContractModel.DTO.V1;
using System.Linq.Expressions;

namespace Mc.Coupon.API.Service
{
    /// <summary>
    /// 查询卡券相关服务
    /// </summary>
    public class QueryCouponService
    {
        #region 初始化

        /// <summary>
        /// 券信息-异步仓储
        /// </summary>
        private CardVoucherInfoRepositoryAsync cviRep = RepositoryContainer.Resolve<CardVoucherInfoRepositoryAsync>();

        /// <summary>
        /// 券模板信息-异步仓储
        /// </summary>
        private CardVoucherRuleRepositoryAsync cvrRep = RepositoryContainer.Resolve<CardVoucherRuleRepositoryAsync>();

        /// <summary>
        /// 卡券系统配置服务
        /// </summary>
        private CouponConfigRepositoryAsync ccRep = RepositoryContainer.Resolve<CouponConfigRepositoryAsync>();

        /// <summary>
        /// 投放渠道-异步仓储
        /// </summary>
        private PutInChannelRepositoryAsync picRep = RepositoryContainer.Resolve<PutInChannelRepositoryAsync>();

        /// <summary>
        /// 投放券管理-异步仓储
        /// </summary>
        private PutInCouponManageRepositoryAsync picmRep = RepositoryContainer.Resolve<PutInCouponManageRepositoryAsync>();

        /// <summary>
        /// 每日领券记录-异步仓储
        /// </summary>
        private EDGetCouponRecordRepositoryAsync edgcrRep = RepositoryContainer.Resolve<EDGetCouponRecordRepositoryAsync>();

        /// <summary>
        /// 系统配置-异步仓储
        /// </summary>
        private SystemConfigRepository systemConfigRep = RepositoryContainer.Resolve<SystemConfigRepository>();

        /// <summary>
        /// 商户表-异步仓储
        /// </summary>
        private ShopRepositoryReaderAsync shopRep = RepositoryContainer.Resolve<ShopRepositoryReaderAsync>();

        #endregion

        #region 查询当前用户当前时间点可以使用的券列表【废弃】

        ///// <summary>
        ///// 查询当前用户当前时间点可以使用的券列表
        ///// </summary>
        ///// <param name="param"></param>
        ///// <returns></returns>
        //public async Task<APIResponse<QueryCurrentCouponModel>> QueryCurrentUsableCouponList(QueryCurrentCouponParam param)
        //{
        //    #region 初始化

        //    APIResponse<QueryCurrentCouponModel> result = new APIResponse<QueryCurrentCouponModel>();
        //    result.Code = ClientCode.APIClientCode.Success;
        //    result.Message = ClientCode.APIClientCode.Success.GetDesc();
        //    result.Data = new QueryCurrentCouponModel();

        //    #endregion

        //    #region 对基本的参数进行校验商场

        //    if (param.MallID < 1 || param.UserID < 1 || param.PageIndex < 1 || param.PageSize < 1)
        //    {
        //        result.Code = APIClientCode.ParamError;
        //        result.Message = APIClientCode.ParamError.GetDesc();
        //        return result;
        //    }

        //    #endregion

        //    #region 查询当前用户当前时间点可以使用的优惠券列表 

        //    var resultForCVI = await cviRep.QueryCurrentUsableCouponList(param);

        //    #endregion

        //    #region 过滤可以当前可以使用的券模板列表

        //    //由于决定单个卡券是否可以使用，还需关联cardvoucherrule中的每日可用时段和使用时间范围，
        //    //所以需要全部取出来当前条件下的可以使用的优惠券，然后去关联
        //    var ruleids = resultForCVI.Select(l => l.CardVoucherRuleID).Distinct().ToList();
        //    var usableRules = new List<long>();
        //    var rules = await cvrRep.GetCurrentUsableRule(ruleids);
        //    foreach (var cvr in rules)
        //    {
        //        //每周可用时段
        //        if (!cvr.PartTimeList.Contains(CouponBusiness.GetDayOfWeek()))
        //        {
        //            continue;
        //        }
        //        //每日可用时段
        //        if (cvr.DPTList != null && cvr.DPTList.Count > 0)
        //        {
        //            var isError = true;
        //            var time = DateTime.Now.TimeOfDay;
        //            var msg = string.Empty;
        //            foreach (var item1 in cvr.DPTList.FindAll(x => x.Week == CouponBusiness.GetDayOfWeek()))
        //            {
        //                if (time > item1.TimeBegin && time < item1.TimeEnd)
        //                {
        //                    isError = false;
        //                }
        //            }
        //            if (isError)
        //            {
        //                continue;
        //            }
        //        }

        //        usableRules.Add(cvr.ID);
        //    }

        //    #endregion

        //    #region 得到所有可以使用的卡券信息

        //    var allUsableCouponList = resultForCVI.Where(l => usableRules.Contains(l.CardVoucherRuleID));
        //    allUsableCouponList = allUsableCouponList.Skip((param.PageIndex - 1) * param.PageSize).Take(param.PageSize);

        //    #endregion

        //    #region 为卡券字段补充信息

        //    //取出卡券系统相关配置信息
        //    var cc = await ccRep.Get(param.MallID);
        //    cc = cc == null ? new CouponConfig() { IsWXCoupon = false, IsVerifyPhone = false } : cc;
        //    foreach (var cvi in allUsableCouponList)
        //    {
        //        QueryCurrentCouponEntity entity = Util.ModelConverter.ConvertObject<CardVoucherInfo, QueryCurrentCouponEntity>(cvi);
        //        var cvr = rules.First(l => l.ID == cvi.CardVoucherRuleID);

        //        if (cvr == null) { continue; }
        //        entity.Name = cvr.Name;
        //        entity.Subtitle = cvr.Subtitle;
        //        entity.SingleCosts = cvr.SingleCosts;
        //        entity.Color = cvr.Color;
        //        entity.ReduceMoney = cvr.ReduceMoney;
        //        entity.Deductible = cvr.Deductible;
        //        entity.DiscountAmount = cvr.DiscountAmount;
        //        entity.Desc = cvr.Desc;
        //        entity.CoverImage = cvr.CoverImage;
        //        entity.GraphicDescList = Mc.Util.ModelConverter.ConvertObject<List<CardVoucher.Entity.GraphicDesc>, List<ContractModel.DTO.V1.QueryCoupon.GraphicDesc>>(cvr.GraphicDescList);
        //        entity.ConsumerHotline = cvr.ConsumerHotline;
        //        entity.BusineServiceList = cvr.BusineServiceList;
        //        entity.PartTimeList = cvr.PartTimeList;
        //        entity.IsShareLQLink = cvr.IsShareLQLink;
        //        entity.IsDonationUser = cvr.IsDonationUser;
        //        entity.JoinShopList = Mc.Util.ModelConverter.ConvertObject<List<CardVoucher.Entity.JoinShop>, List<ContractModel.DTO.V1.QueryCoupon.JoinShop>>(cvr.JoinShopList);
        //        entity.IsPwdForVerify = cvr.IsPwdForVerify;
        //        entity.OperationTips = cvr.OperationTips;
        //        entity.UseDesc = cvr.UseDesc;
        //        entity.InsteadMoney = cvr.InsteadMoney;
        //        entity.InsteadTime = cvr.InsteadTime;
        //        entity.ExchangeInfo = cvr.ExchangeInfo;
        //        entity.YouHuiInfo = cvr.YouHuiInfo;
        //        entity.Subsidy = cvr.Subsidy;
        //        entity.ShowType = cvr.ShowType;
        //        entity.IsVerifyPhone = cc.IsVerifyPhone;
        //        entity.IsSendWX = ((cvr.WXCheckState == CheckState.Success && cc.IsWXCoupon) ? true : false);
        //        entity.WXCardID = cvr.WXCardID;
        //        result.Data.CouponList.Add(entity);
        //    }

        //    #endregion

        //    return result;
        //}

        #endregion

        //#region 查询当前商场可以使用的券列表

        ///// <summary>
        ///// 查询当前商场可以使用的券列表
        ///// </summary>
        ///// <param name="param"></param>
        ///// <returns></returns>
        //public async Task<APIResponse<QueryShopVerifyCouponMode>> QueryShopVerifyCouponList(QueryShopVerifyCouponParam param)
        //{
        //    APIResponse<QueryShopVerifyCouponMode> result = new APIResponse<QueryShopVerifyCouponMode>();

        //    result.Data = new QueryShopVerifyCouponMode();

        //    //做基本的数据校验
        //    if (param.MallID < 1 || param.OperatorShopID < 1 || param.PageSize < 1 || param.PageIndex < 1)
        //    {
        //        result.Code = APIClientCode.ParamError;
        //        result.Message = APIClientCode.ParamError.GetDesc();
        //        return result;
        //    }

        //    result.Code = APIClientCode.Success;
        //    result.Message = APIClientCode.Success.GetDesc();

        //    //此处返回的模型中并没有卡券模板的名称
        //    var data = await cviRep.QueryShopVerifyCouponList(param);

        //    var ruleids = data.CouponList.Select(l => l.CardVoucherRuleID).Distinct().ToList();
        //    var rules = await cvrRep.GetCurrentUsableRule(ruleids);
        //    data.CouponList.ForEach(l => l.CardVoucherRuleName = rules.First(m => m.ID == l.CardVoucherRuleID).Name);
        //    result.Data = data;
        //    return result;
        //}

        //#endregion

        //#region 查询单张券的基本信息

        ///// <summary>
        ///// 查询单张券的基本信息
        ///// </summary>
        ///// <param name="param"></param>
        ///// <returns></returns>
        //public async Task<APIResponse<QuerySingleCouponModel>> QuerySingleCouponBasicMessage(QuerySingleCouponParam param)
        //{
        //    #region 初始化

        //    APIResponse<QuerySingleCouponModel> result = new APIResponse<QuerySingleCouponModel>();
        //    //result.Data = new QuerySingleCouponModel();

        //    #endregion

        //    #region 数据校验

        //    //卡券ID和VCode不能同时为空
        //    if (param.CardVoucherInfoID < 1 && string.IsNullOrEmpty(param.VCode))
        //    {
        //        result.Code = APIClientCode.ParamError;
        //        result.Message = APIClientCode.ParamError.GetDesc();
        //        return result;
        //    }

        //    //商场ID必传
        //    if (param.MallID < 1)
        //    {
        //        result.Code = APIClientCode.ParamError;
        //        result.Message = APIClientCode.ParamError.GetDesc();
        //        return result;
        //    }
        //    #endregion

        //    //先查询券信息
        //    var cvi = await cviRep.QuerySingleCouponBasicMessage(param);
        //    if (cvi == null)
        //    {
        //        result.Code = APIClientCode.DataIsNull;
        //        result.Message = APIClientCode.DataIsNull.GetDesc();
        //        return result;
        //    }

        //    //补充卡券模板的字段
        //    var cvr = await cvrRep.GetAsync(cvi.CardVoucherRuleID, l => new
        //    {
        //        l.Subtitle,
        //        l.Name,
        //        l.Desc,
        //        l.Verification,
        //        l.Type,
        //        l.DiscountAmount,
        //        l.InsteadTime,
        //        l.InsteadMoney,
        //        l.Deductible,
        //        l.ReduceMoney,
        //        l.ExchangeInfo,
        //        l.YouHuiInfo,
        //        l.IndateType,
        //        l.FixedDateBegin,
        //        l.FixedDateEnd,
        //        l.DelayEffectiveDays,
        //        l.DelayEffectiveTime,
        //        l.EffectiveDays,
        //        l.EffectiveTime,
        //        l.DateCycleType,
        //        l.PartTimeList,
        //        l.DPTList,
        //        l.UseDesc
        //    });

        //    result.Data = Mc.Util.ModelConverter.ConvertObject<CardVoucherInfo, QuerySingleCouponModel>(cvi);
        //    result.Data.Subtitle = cvr.Subtitle;
        //    result.Data.CardVoucherInfoID = cvi.ID;
        //    result.Data.CardVoucherRuleName = cvr.Name;
        //    result.Data.Desc = CouponBusiness.GenerateCouponDesc(cvr);
        //    result.Data.Verification = cvr.Verification;
        //    result.Data.CouponDesc = CouponBusiness.GetUseSpanDsc(cvr.IndateType, cvr.FixedDateBegin, cvr.FixedDateEnd, cvr.DelayEffectiveDays, cvr.DelayEffectiveTime, cvr.EffectiveDays, cvr.EffectiveTime, cvr.DateCycleType);
        //    result.Data.UsePartTime = CouponBusiness.GetPartTime(cvr.PartTimeList, cvr.DPTList);
        //    result.Data.UseDesc = cvr.UseDesc;

        //    return result;
        //}

        //#endregion

        //#region 通过商场ID+券模板ID批量查询券模板接口
        ///// <summary>
        ///// 通过商场ID+券模板ID批量查询券模板接口
        ///// </summary>
        ///// <param name="request"></param>
        ///// <returns></returns>
        //public async Task<APIResponse<CVRByMallIDAndIDsModel>> QueryCVRByMallIDAndIDs(CVRByMallIDAndIDsParam request)
        //{
        //    APIResponse<CVRByMallIDAndIDsModel> response = new APIResponse<CVRByMallIDAndIDsModel>();
        //    #region 数据校验
        //    if (request == null || request.CVRSearchList == null || request.CVRSearchList.Count == 0)
        //    {
        //        response.Code = APIClientCode.ParamError;
        //        response.Message = response.Code.Description();
        //        return response;
        //    }
        //    #endregion

        //    #region 基础数据获取
        //    //查询条件
        //    var filterBuilder = CardVoucherRuleRepositoryAsync.Filter;
        //    var filter = filterBuilder.Empty;
        //    for (int i = 0; i < request.CVRSearchList.Count; i++)
        //    {
        //        var item = request.CVRSearchList[i];
        //        var filterI = filterBuilder.And(filterBuilder.Eq(nameof(CardVoucherInfo.MallID), item.MallID), filterBuilder.Eq(nameof(CardVoucherInfo.ID), item.CVRID));
        //        if (i == 0)
        //        {
        //            filter = filterI;
        //        }
        //        else
        //        {
        //            filter = filterBuilder.Or(filter, filterI);
        //        }
        //    }
        //    filter = filterBuilder.And(filter, filterBuilder.Eq(nameof(CardVoucherInfo.State), State.Normal));
        //    //返回字段
        //    var projectionBuilder = CardVoucherRuleRepositoryAsync.Projection;
        //    var projection = projectionBuilder.Include(x => x.ID).Include(x => x.ConsumerHotline).Include(x => x.Deductible).Include(x => x.DelayEffectiveDays)
        //        .Include(x => x.DelayEffectiveTime).Include(x => x.DiscountAmount).Include(x => x.DPTList).Include(x => x.EffectiveDays).Include(x => x.EffectiveTime)
        //        .Include(x => x.ExchangeInfo).Include(x => x.DateCycleType).Include(x => x.FixedDateBegin).Include(x => x.FixedDateEnd).Include(x => x.InsteadMoney)
        //        .Include(x => x.InsteadTime).Include(x => x.IndateType).Include(x => x.IsPwdForVerify).Include(x => x.JoinShopList).Include(x => x.Name)
        //        .Include(x => x.PartTimeList).Include(x => x.ReduceMoney).Include(x => x.RuleNo).Include(x => x.Subtitle).Include(x => x.Type).Include(x => x.UseDesc)
        //        .Include(x => x.Verification).Include(x => x.YouHuiInfo).Include(x => x.IsThirdVCode).Include(x => x.StoreOverCount).Include(x => x.MallID)
        //        .Include(x => x.StoreCount).Include(x => x.StoreOverCount);

        //    //查询并返回结果
        //    var dataList = await cvrRep.GetListAsync(filter, projection: projection);
        //    if (dataList == null || dataList.Count == 0)
        //    {
        //        response.Code = APIClientCode.DataIsNull;
        //        response.Message = response.Code.Description();
        //        return response;
        //    }
        //    #endregion

        //    response.Data = new CVRByMallIDAndIDsModel();
        //    response.Data.CVRModelList = new List<CVRByMallIDAndIDs>();

        //    #region 核销商户的数据获取
        //    List<long> shopIDList = new List<long>();
        //    foreach (var data in dataList)
        //    {
        //        if (data.Verification == VerificationType.ShopVerification && data.JoinShopList != null && data.JoinShopList.Count > 0)
        //        {
        //            shopIDList.AddRange(data.JoinShopList.Select(x => x.ID));
        //        }
        //    }
        //    var shopList = await OtherSysService.GetInstance.GetShopVerification(dataList[0].MallID, shopIDList);
        //    #endregion

        //    #region 中间数据拼接相关
        //    foreach (var data in dataList)
        //    {
        //        #region 卡券描述拼接
        //        string desc = CouponBusiness.GenerateCouponDesc(data);
        //        #endregion

        //        #region 券有效期描述拼接
        //        string yxq = CouponBusiness.GetUseSpanDsc(data.IndateType, data.FixedDateBegin, data.FixedDateEnd, data.DelayEffectiveDays, data.DelayEffectiveTime, data.EffectiveDays, data.EffectiveTime, data.DateCycleType);
        //        #endregion

        //        #region 商家核销数据拼接
        //        List<string> shoplstdic = new List<string>();
        //        Dictionary<string, string> shoplistdic = new Dictionary<string, string>();
        //        if (data.Verification == VerificationType.ShopVerification)
        //        {
        //            //var ShopList = await OtherSysService.GetInstance.GetShopVerification(shopIDList);
        //            if (shopList.Item1 != null)
        //            {
        //                foreach (var item in data.JoinShopList)
        //                {
        //                    var item0 = shopList.Item1.Where(x => x.ID == item.ID).FirstOrDefault();
        //                    if (item0 != null)
        //                    {
        //                        shoplstdic.Add(item0.MCT.Name + ":" + item0.Name);
        //                    }

        //                }
        //            }
        //            if (shoplstdic.Count > 0)
        //            {
        //                foreach (var item in shoplstdic)
        //                {
        //                    try
        //                    {
        //                        shoplistdic.Add(item.Split(':')[0], item.Split(':')[1]);
        //                    }
        //                    catch (Exception)
        //                    {
        //                        shoplistdic[item.Split(':')[0]] = shoplistdic[item.Split(':')[0]] + "、" + item.Split(':')[1];
        //                    }
        //                }
        //            }
        //        }
        //        #endregion

        //        #region 拼接结果集
        //        CVRByMallIDAndIDs model = new CVRByMallIDAndIDs
        //        {
        //            CVRID = data.ID,
        //            Name = data.Name,
        //            Subtitle = data.Subtitle,
        //            ConsumerHotline = data.ConsumerHotline,
        //            UseDesc = data.UseDesc,
        //            Desc = desc,
        //            PartTime = CouponBusiness.GetPartTime(data.PartTimeList, data.DPTList),
        //            expDate = yxq,
        //            shoplistdic = shoplistdic,
        //            RuleNo = data.RuleNo,
        //            Type = data.Type,
        //            IsPwdForVerify = data.IsPwdForVerify,
        //            Verification = data.Verification,
        //            IndateType = data.IndateType,
        //            IsFixedDate = data.IndateType == IndateType.Fixed,
        //            DateCycleType = data.DateCycleType,
        //            FixedDateBegin = data.FixedDateBegin,
        //            FixedDateEnd = data.FixedDateEnd,
        //            DelayEffectiveDays = data.DelayEffectiveDays,
        //            DelayEffectiveTime = data.DelayEffectiveTime,
        //            EffectiveDays = data.EffectiveDays,
        //            EffectiveTime = data.EffectiveTime,
        //            IsThirdVCode = data.IsThirdVCode,
        //        };
        //        response.Data.CVRModelList.Add(model);
        //        #endregion
        //    }
        //    #endregion

        //    return response;
        //}
        //#endregion

        //#region 根据UID查询该用户所有指定的券（分页）
        ///// <summary>
        ///// 根据UID查询该用户所有指定的券（分页）
        ///// </summary>
        ///// <param name="request"></param>
        ///// <param name="CouponMaxPageSize">获取用户券列表的每页最多可获取条数</param>
        ///// <returns></returns>
        //public async Task<APIResponse<CouponPageByUIDModel>> CouponPageByUID(CouponPageByUIDParam request, int CouponMaxPageSize)
        //{
        //    APIResponse<CouponPageByUIDModel> response = new APIResponse<CouponPageByUIDModel>();
        //    #region 参数校验
        //    if (request == null || request.MallID <= 0 || request.UserID <= 0 || request.PageSize <= 0 || request.MinID < 0)
        //    {
        //        response.Code = APIClientCode.ParamError;
        //        response.Message = response.Code.Description();
        //        return response;
        //    }
        //    if (request.PageSize > CouponMaxPageSize)
        //    {
        //        response.Code = APIClientCode.PageSizeOut;
        //        response.Message = response.Code.Description() + "，Max：" + CouponMaxPageSize;
        //        return response;
        //    }
        //    #endregion

        //    #region 获取卡券相关信息
        //    //获取券信息列表
        //    var cvi_Result = await cviRep.GetPageByUIDAndTypeState(request.MallID, request.UserID, request.CardVoucherType, request.UseCouponState, request.MinID, request.PageSize);
        //    if (cvi_Result == null || !cvi_Result.Item1.Any())
        //    {
        //        response.Code = APIClientCode.DataIsNull;
        //        response.Message = response.Code.Description();
        //        return response;
        //    }
        //    //获取其对应的券模板列表
        //    var cvrIDs = cvi_Result.Item1.Select(x => x.CardVoucherRuleID);
        //    var cvrFilter = CardVoucherRuleRepositoryAsync.Filter.Where(x => cvrIDs.Contains(x.ID));
        //    var projection = CardVoucherRuleRepositoryAsync.Projection.Exclude(x => x.UseDesc).Exclude(x => x.JoinShopList);
        //    var cvrList = await cvrRep.GetListAsync(filter: cvrFilter, projection: projection);
        //    if (cvrList == null || !cvrList.Any())
        //    {
        //        response.Code = APIClientCode.DataError;
        //        response.Message = response.Code.Description();
        //        return response;
        //    }
        //    #endregion

        //    #region 拼接返回结果集
        //    response.Data = new CouponPageByUIDModel
        //    {
        //        Count = cvi_Result.Item2,
        //        CouponPageByUIDList = new List<CouponPageByUID_Out>()
        //    };
        //    foreach (var cviInfo in cvi_Result.Item1)
        //    {
        //        var cvrInfo = cvrList.FirstOrDefault(x => x.ID == cviInfo.CardVoucherRuleID);
        //        if (cvrInfo == null)
        //        {
        //            response.Code = APIClientCode.DataError;
        //            response.Message = response.Code.Description();
        //            return response;
        //        }
        //        CouponPageByUID_Out model = new CouponPageByUID_Out()
        //        {
        //            CouponID = cviInfo.ID,
        //            VCode = cviInfo.VCode,
        //            CouponRuleNo = cvrInfo.RuleNo,
        //            Deductible = cvrInfo.Deductible,
        //            DiscountAmount = cvrInfo.DiscountAmount,
        //            EnableTime = cviInfo.EnableTime,
        //            OverdueTime = cviInfo.OverdueTime,
        //            ExchangeInfo = cvrInfo.ExchangeInfo,
        //            InsteadMoney = cvrInfo.InsteadMoney,
        //            InsteadTime = cvrInfo.InsteadTime,
        //            Name = cvrInfo.Name,
        //            ReduceMoney = cvrInfo.ReduceMoney,
        //            Subtitle = cvrInfo.Subtitle,
        //            Type = cvrInfo.Type,
        //            UseState = cviInfo.UseState,
        //            ShowType = cvrInfo.ShowType,
        //            YouHuiInfo = cvrInfo.YouHuiInfo
        //        };
        //        response.Data.CouponPageByUIDList.Add(model);
        //    }
        //    #endregion

        //    return response;

        //}
        //#endregion 根据UID查询该用户所有指定的券（分页）

        //#region 根据CouponID或VCode获取指定券的明细
        ///// <summary>
        ///// 根据CouponID或VCode获取指定券的明细
        ///// </summary>
        ///// <param name="request"></param>
        ///// <returns></returns>
        //public async Task<APIResponse<CouponByIDOrVCodeModel>> CouponByIDOrVCode(CouponByIDOrVCodeParam request)
        //{
        //    APIResponse<CouponByIDOrVCodeModel> response = new APIResponse<CouponByIDOrVCodeModel>();

        //    #region 参数验证
        //    if (request == null || request.MallID <= 0 || (request.CouponID <= 0 && string.IsNullOrWhiteSpace(request.VCode)))
        //    {
        //        response.Code = APIClientCode.ParamError;
        //        response.Message = response.Code.Description();
        //        return response;
        //    }
        //    #endregion

        //    #region 从数据库中查询券相关信息
        //    //获取券信息
        //    var cviInfo = await cviRep.GetByIDOrVCode(request.MallID, request.CouponID, request.VCode);
        //    if (cviInfo == null || cviInfo.ID <= 0)
        //    {
        //        response.Code = APIClientCode.DataIsNull;
        //        response.Message = response.Code.Description();
        //        return response;
        //    }
        //    //获取其对应的券模板信息
        //    var cvrFilter = CardVoucherRuleRepositoryAsync.Filter.Where(x => x.ID == cviInfo.CardVoucherRuleID);
        //    var cvrInfo = await cvrRep.GetAsync(filter: cvrFilter);
        //    if (cvrInfo == null || cvrInfo.ID <= 0)
        //    {
        //        response.Code = APIClientCode.DataError;
        //        response.Message = response.Code.Description();
        //        return response;
        //    }
        //    #endregion

        //    #region 拼接结果集
        //    response.Data = Mc.Util.ModelConverter.ConvertObject<CardVoucherRule, CouponByIDOrVCodeModel>(cvrInfo);
        //    response.Data.CouponID = cviInfo.ID;
        //    response.Data.CouponRuleNo = cvrInfo.RuleNo;
        //    response.Data.EnableTime = cviInfo.EnableTime;
        //    response.Data.OverdueTime = cviInfo.OverdueTime;
        //    #region 核销相关信息
        //    response.Data.Verification = cviInfo.Verification;
        //    response.Data.VerificationSource = cviInfo.VerificationSource;
        //    response.Data.OperatorShopID = cviInfo.OperatorShopID;
        //    response.Data.OperatorShopName = cviInfo.OperatorShopName;
        //    response.Data.OperatorMallID = cviInfo.OperatorMallID;
        //    response.Data.OperatorMallName = cviInfo.OperatorMallName;
        //    response.Data.OperatorID = cviInfo.OperatorID;
        //    response.Data.OperatorName = cviInfo.OperatorName;
        //    response.Data.OperatorTime = cviInfo.OperatorTime;
        //    #endregion
        //    response.Data.UseState = cviInfo.UseState;
        //    response.Data.VCode = cviInfo.VCode;

        //    if (cvrInfo.DPTList != null && cvrInfo.DPTList.Any())
        //    {
        //        response.Data.DPTList = cvrInfo.DPTList.Select(x => ModelConverter.ConvertObject<Mc.CardVoucher.Entity.DailyPartTime, Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon.DailyPartTime>(x)).ToList();
        //    }
        //    if (cvrInfo.JoinShopList != null && cvrInfo.JoinShopList.Any())
        //    {
        //        response.Data.JoinShopList = cvrInfo.JoinShopList.Select(x => ModelConverter.ConvertObject<Mc.CardVoucher.Entity.JoinShop, Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon.JoinShop>(x)).ToList();
        //    }
        //    response.Data.Desc = CouponBusiness.GenerateCouponDesc(cvrInfo);
        //    response.Data.Subsidy = cvrInfo.Subsidy;
        //    response.Data.SingleCosts = cvrInfo.SingleCosts;
        //    #endregion

        //    return response;
        //}
        //#endregion 根据CouponID或VCode获取指定券的明细

        //#region 查询投放渠道信息
        ///// <summary>
        ///// 查询投放渠道信息
        ///// </summary>
        ///// <param name="request"></param>
        ///// <returns></returns>
        //public async Task<APIResponse<List<QueryPutInChannelModel>>> GetPutInChannelList(QueryPutInChannelParam request)
        //{
        //    APIResponse<List<QueryPutInChannelModel>> response = new APIResponse<List<QueryPutInChannelModel>>();
        //    var putChannelList = new List<QueryPutInChannelModel>();
        //    QueryPutInChannelModel putInChannel;
        //    CouponChangeChannelV2 channel = CouponChangeChannelV2.None;
        //    if (request.ChannelEnumValue > 0)
        //    {
        //        //增加转换判断逻辑,如果转换失败，直接跳转出来
        //        if (!System.Enum.IsDefined(typeof(CouponChangeChannelV2), request.ChannelEnumValue))
        //        {
        //            response.Code = APIClientCode.DataError;
        //            response.Message = APIClientCode.DataError.Description();
        //            return response;
        //        }
        //        channel = (CouponChangeChannelV2)request.ChannelEnumValue;
        //    }

        //    #region 查询投放渠道信息
        //    var putInChannelList = await picRep.GetList_Async(channel: channel);
        //    if (putInChannelList != null && putInChannelList.Count > 0)
        //    {
        //        foreach (var item in putInChannelList)
        //        {
        //            putInChannel = new QueryPutInChannelModel();
        //            putInChannel.ChannelEnumValue = (int)item.ChannelEnumValue;
        //            putInChannel.ChannelNo = item.ChannelNo;
        //            putInChannel.ID = item.ID;
        //            putInChannel.Name = item.Name;
        //            putChannelList.Add(putInChannel);
        //        }
        //    }
        //    #endregion 
        //    response.Code = APIClientCode.Success;
        //    response.Data = putChannelList;
        //    return response;
        //}
        //#endregion

        //#region 获取券模板集合【券模板ID必须有值，投放ID为选填如果没有投放ID着不查询对应的投放库存信息】
        ///// <summary>
        ///// 获取券模板集合【券模板ID必须有值，投放ID为选填如果没有投放ID着不查询对应的投放库存信息】
        ///// </summary>
        ///// <param name="request"></param>
        ///// <returns></returns>
        //public async Task<APIResponse<GetCouponRuleListModel>> GetCouponRuleList(GetCouponRuleListParam request)
        //{
        //    APIResponse<GetCouponRuleListModel> response = new APIResponse<GetCouponRuleListModel>();

        //    #region 基础参数校验
        //    if (request == null || request.GetCouponRuleInList == null || request.GetCouponRuleInList.Count == 0)
        //    {
        //        response.Code = APIClientCode.ParamError;
        //        response.Message = response.Code.Description();
        //        return response;
        //    }
        //    #endregion

        //    #region 获取券模板相关基础数据
        //    //取得所有的券模板ID
        //    var crIDList = request.GetCouponRuleInList.Select(p => p.CVRID).ToList();
        //    //通过券模板ID查询券模板信息
        //    var cvrList = await cvrRep.GetList(crIDList);
        //    //判断券模板是否存在
        //    if (cvrList == null || cvrList.Count == 0)
        //    {
        //        response.Code = APIClientCode.DataIsNull;
        //        response.Message = "券模板" + response.Code.Description();
        //        return response;
        //    }
        //    //取得投放ID集合
        //    var picmIDList = request.GetCouponRuleInList.Select(p => p.PutInID).Where(p => p != 0).Distinct().ToList();
        //    int i = 0;

        //    //保存投放相关信息的集合
        //    List<PutInCouponManage> picmList = new List<PutInCouponManage>();
        //    //判断是否存在投放ID
        //    if (picmIDList != null && picmIDList.Count > 0)
        //    {
        //        picmList = await picmRep.GetList(picmIDList);
        //    }

        //    #endregion

        //    response.Data = new GetCouponRuleListModel();
        //    response.Data.GetCouponRuleOutList = new List<GetCouponRuleList_Out>();
        //    foreach (var item in request.GetCouponRuleInList)
        //    {
        //        response.Data.GetCouponRuleOutList.Add(new GetCouponRuleList_Out());
        //    }
        //    #region 结果集处理
        //    //把券模板数据补全到DTO对象中
        //    foreach (var item0 in request.GetCouponRuleInList)
        //    {
        //        #region 券模板信息补全
        //        foreach (var item1 in cvrList)
        //        {
        //            if (item0.CVRID == item1.ID)
        //            {
        //                response.Data.GetCouponRuleOutList[i].CoverImage = string.IsNullOrEmpty(item1.CoverImage) ? null : item1.CoverImage;
        //                response.Data.GetCouponRuleOutList[i].IsPwdForVerify = item1.IsPwdForVerify;
        //                response.Data.GetCouponRuleOutList[i].JoinShopList = Util.ModelConverter.ConvertObject<List<CardVoucher.Entity.JoinShop>, List<ContractModel.DTO.V1.QueryCoupon.JoinShop>>(item1.JoinShopList);
        //                response.Data.GetCouponRuleOutList[i].Name = item1.Name;
        //                response.Data.GetCouponRuleOutList[i].RuleNo = item1.RuleNo;
        //                response.Data.GetCouponRuleOutList[i].StoreCount = item1.StoreCount;
        //                response.Data.GetCouponRuleOutList[i].StoreOverGount = item1.StoreOverCount;
        //                response.Data.GetCouponRuleOutList[i].Subtitle = item1.Subtitle;
        //                response.Data.GetCouponRuleOutList[i].Type = item1.Type;
        //                response.Data.GetCouponRuleOutList[i].Verification = item1.Verification;
        //                response.Data.GetCouponRuleOutList[i].WXCheckState = item1.WXCheckState;
        //                response.Data.GetCouponRuleOutList[i].IsThirdVCode = item1.IsThirdVCode;
        //                response.Data.GetCouponRuleOutList[i].ID = item1.ID;


        //                response.Data.GetCouponRuleOutList[i].SingleCosts = item1.SingleCosts;
        //                response.Data.GetCouponRuleOutList[i].ReduceMoney = item1.ReduceMoney;
        //                response.Data.GetCouponRuleOutList[i].Deductible = item1.Deductible;
        //                response.Data.GetCouponRuleOutList[i].DiscountAmount = item1.DiscountAmount;
        //                response.Data.GetCouponRuleOutList[i].InsteadMoney = item1.InsteadMoney;
        //                response.Data.GetCouponRuleOutList[i].InsteadTime = item1.InsteadTime;
        //                response.Data.GetCouponRuleOutList[i].Subsidy = item1.Subsidy;
        //                response.Data.GetCouponRuleOutList[i].ValidityDateDesc = CouponBusiness.GetUseSpanDsc(item1.IndateType, item1.FixedDateBegin, item1.FixedDateEnd
        //                    , item1.DelayEffectiveDays, item1.DelayEffectiveTime, item1.EffectiveDays, item1.EffectiveTime, item1.DateCycleType);
        //                response.Data.GetCouponRuleOutList[i].LogoList = CouponBusiness.GetLogos(item1);
        //            }
        //        }
        //        #endregion

        //        #region 投放库存信息补全
        //        if (picmList.Count > 0)
        //        {
        //            //查询当天的领取记录
        //            List<EDGetCouponRecord> edgcrList = null;
        //            if (picmList != null && picmList.Count > 0)
        //            {
        //                edgcrList = await edgcrRep.GetList(picmList[0].MallID, picmList.Select(x => x.ID).ToList(), Mc.Web.Util.Common.GetDaysNumber());
        //            }

        //            var data = picmList.Find(
        //               delegate (PutInCouponManage picm)
        //               {
        //                   return picm.ID == item0.PutInID;
        //               });
        //            var edgcr = edgcrList.Find(
        //                delegate (EDGetCouponRecord item)
        //                {
        //                    return item.PICMID == item0.PutInID;
        //                });
        //            if (data != null)
        //            {
        //                response.Data.GetCouponRuleOutList[i].PutInStoreCount = data.StoreCount;
        //                response.Data.GetCouponRuleOutList[i].PutInStoreOverGount = data.StoreOverGount;
        //                response.Data.GetCouponRuleOutList[i].EDMaxGet = data.EDMaxGet;
        //                response.Data.GetCouponRuleOutList[i].EPMaxGet = data.EPMaxGet;
        //                response.Data.GetCouponRuleOutList[i].EPEDMaxGet = data.EPEDMaxGet;
        //                response.Data.GetCouponRuleOutList[i].EDMaxGetOverplus = (edgcr == null ? data.EDMaxGet : (data.EDMaxGet - edgcr.Count));
        //                response.Data.GetCouponRuleOutList[i].IsEDMaxGetInfinite = data.IsEDMaxGetInfinite;
        //                response.Data.GetCouponRuleOutList[i].IsEPMaxGetInfinite = data.IsEPMaxGetInfinite;
        //                response.Data.GetCouponRuleOutList[i].IsEPEDMaxGetInfinite = data.IsEPEDMaxGetInfinite;
        //                response.Data.GetCouponRuleOutList[i].PutInID = data.ID;
        //            }
        //        }
        //        #endregion
        //        i++;
        //    }
        //    #endregion

        //    return response;
        //}
        //#endregion

        //#region 获取可以显示在前台的卡券模板集合【C端接口】
        ///// <summary>
        ///// 获取可以显示在前台的卡券模板集合【C端接口】
        ///// </summary>
        ///// <param name="request"></param>
        ///// <returns></returns>
        //public async Task<APIResponse<GetCouponRuleList_LappModel>> GetCouponRuleList_Lapp(GetCouponRuleList_LappParam request)
        //{
        //    APIResponse<GetCouponRuleList_LappModel> response = new APIResponse<GetCouponRuleList_LappModel>();
        //    #region 基础参数校验
        //    if (request == null || request.MallID <= 0 || request.PICMIDList == null || request.PICMIDList.Count == 0)
        //    {
        //        response.Code = APIClientCode.ParamError;
        //        response.Message = response.Code.Description();
        //        return response;
        //    }
        //    #endregion

        //    #region 获取相关基础信息
        //    //获取券模板投放详情集合
        //    var PICMList = await picmRep.GetList(request.MallID, request.PICMIDList);
        //    if (PICMList == null || PICMList.Count == 0)
        //    {
        //        return response;
        //    }

        //    //通过卡券模板ID查询卡券信息
        //    var CVRList = await cvrRep.GetListByIDList(PICMList.Select(x => x.CardVoucherRuleID).ToList());
        //    //去除其中正常的
        //    CVRList = CVRList.FindAll(x => x.State == State.Normal);
        //    if (CVRList == null || CVRList.Count == 0)
        //    {
        //        return response;
        //    }

        //    //获取CouponConfig
        //    var CVRDic = CVRList.ToDictionary(x => x.ID);
        //    var cc = await ccRep.Get(request.MallID);
        //    cc = cc == null ? new CouponConfig() { IsWXCoupon = false, IsVerifyPhone = false } : cc;
        //    #endregion

        //    #region 结果集拼接
        //    response.Data = new GetCouponRuleList_LappModel();
        //    response.Data.GetCouponRuleList_LappOutList = new List<GetCouponRuleList_Lapp_Out>();
        //    foreach (var item in PICMList)
        //    {
        //        GetCouponRuleList_Lapp_Out crm = new GetCouponRuleList_Lapp_Out();
        //        crm.CVRID = item.CardVoucherRuleID;
        //        if (CVRDic.ContainsKey(item.CardVoucherRuleID))
        //        {
        //            var cvr = CVRDic[item.CardVoucherRuleID];
        //            crm.CoverImage = cvr.CoverImage;
        //            crm.IsExpire = (cvr.IndateType == IndateType.Fixed && cvr.FixedDateEnd < DateTime.Now);
        //            crm.Name = cvr.Name;
        //            crm.RuleNo = cvr.RuleNo;
        //            crm.Subtitle = cvr.Subtitle;
        //            crm.Type = cvr.Type;
        //            crm.SingleCosts = cvr.SingleCosts;
        //            crm.ReduceMoney = cvr.ReduceMoney;
        //            crm.Deductible = cvr.Deductible;
        //            crm.DiscountAmount = cvr.DiscountAmount;
        //            crm.Subsidy = cvr.Subsidy;
        //            crm.StoreCount = item.StoreCount;
        //            crm.StoreOverGount = item.StoreOverGount;
        //            crm.IsSendWX = ((cvr.WXCheckState == CheckState.Success && cc.IsWXCoupon) ? true : false);
        //            crm.IsVerifyPhone = cc.IsVerifyPhone;
        //            //获取券有效期描述
        //            crm.ValidityDateDesc = CouponBusiness.GetUseSpanDsc(cvr.IndateType, cvr.FixedDateBegin, cvr.FixedDateEnd, cvr.DelayEffectiveDays, cvr.DelayEffectiveTime, cvr.EffectiveDays, cvr.EffectiveTime, cvr.DateCycleType);
        //        }
        //        crm.PICMID = item.ID;

        //        if (request.UserID > 0)
        //        {
        //            crm.EPMaxGetCount = item.EPMaxGet;
        //            //获取用户对应商场下的票券
        //            var CVIList = await cviRep.GetMallByUserAll_Part(request.MallID, request.UserID, item.ID);
        //            var cvilist = CVIList.FindAll(x => x.CardVoucherRuleID == item.CardVoucherRuleID && x.PutInCouponManageID == item.ID);
        //            if (cvilist.Count == 0)
        //            {
        //                crm.ReceiveState = ReceiveState.NotReceive;
        //                crm.CVIID = 0;
        //            }
        //            else
        //            {
        //                crm.ReceiveState = ReceiveState.Receive;
        //                crm.CVIID = cvilist.Count == 0 ? 0 : cvilist[0].ID;
        //                crm.UserGetCount = cvilist.Count;
        //            }
        //        }
        //        else
        //        {
        //            crm.ReceiveState = ReceiveState.NotReceive;
        //            crm.CVIID = 0;
        //        }
        //        crm.StoreOverGount = item.StoreOverGount;
        //        crm.IsEDMaxGetInfinite = item.IsEDMaxGetInfinite;
        //        crm.IsEPMaxGetInfinite = item.IsEPMaxGetInfinite;
        //        crm.IsEPEDMaxGetInfinite = item.IsEPEDMaxGetInfinite;

        //        var edgcr = await edgcrRep.Get(item.MallID, crm.PICMID, Mc.Util.TimeHelper.GetDaysNumber());
        //        if (edgcr != null)
        //        {
        //            crm.TodayIssuedQuantity = edgcr.Count;
        //        }
        //        crm.EDMaxGet = item.EDMaxGet;

        //        response.Data.GetCouponRuleList_LappOutList.Add(crm);
        //    }
        //    #endregion

        //    return response;
        //}
        //#endregion

        //#region 获取某商场下用户指定的券
        ///// <summary>
        ///// 获取某商场下用户指定的券
        ///// </summary>
        ///// <param name="request"></param>
        ///// <returns></returns>
        //public async Task<APIResponse<GetUserAppointCouponList_LappModel>> GetUserAppointCouponList_Lapp(GetUserAppointCouponList_LappParam request)
        //{
        //    APIResponse<GetUserAppointCouponList_LappModel> response = new APIResponse<GetUserAppointCouponList_LappModel>();

        //    #region 基础参数校验
        //    if (request == null || request.CVIIDList == null || request.CVIIDList.Count == 0 || request.MallID <= 0 || request.UserID <= 0)
        //    {
        //        response.Code = APIClientCode.ParamError;
        //        response.Message = response.Code.Description();
        //        return response;
        //    }
        //    #endregion

        //    //通过券ID集合获取券详情集合
        //    var cviList = await cviRep.GetListAsync(x => request.CVIIDList.Contains(x.ID), limit: request.CVIIDList.Count);
        //    //通过条件过滤数据
        //    cviList = cviList == null ? null : cviList.FindAll(x => x.MallID == request.MallID && x.UserID == request.UserID);
        //    //判断是否存在券
        //    if (cviList == null || cviList.Count == 0)
        //    {
        //        return response;
        //    }

        //    //获取券模板信息
        //    var cvrlist = await cvrRep.GetListByIDList(cviList.Select(x => x.CardVoucherRuleID).ToList());
        //    if (cvrlist == null)
        //    {
        //        response.Code = APIClientCode.DataError;
        //        response.Message = response.Code.Description() + "；券信息里面的券模板ID在券模板表中查询不到数据！";
        //    }

        //    var cc = await ccRep.Get(request.MallID);
        //    cc = cc == null ? new CouponConfig() { IsWXCoupon = false, IsVerifyPhone = false } : cc;

        //    #region 结果集拼接
        //    response.Data = new GetUserAppointCouponList_LappModel();
        //    response.Data.GetUserAppointCoupon_LappOutList = new List<GetUserAppointCouponList_Lapp_Out>();
        //    foreach (var item in cviList)
        //    {
        //        GetUserAppointCouponList_Lapp_Out outModel = Mc.Util.ModelConverter.ConvertObject<CardVoucherInfo, GetUserAppointCouponList_Lapp_Out>(item);
        //        var cvr = cvrlist.FirstOrDefault(x => x.ID == item.CardVoucherRuleID);
        //        if (cvr == null)
        //        {
        //            continue;
        //        }
        //        outModel.Name = cvr.Name;
        //        outModel.Subtitle = cvr.Subtitle;
        //        outModel.SingleCosts = cvr.SingleCosts;
        //        outModel.Color = cvr.Color;
        //        outModel.ReduceMoney = cvr.ReduceMoney;
        //        outModel.Deductible = cvr.Deductible;
        //        outModel.DiscountAmount = cvr.DiscountAmount;
        //        outModel.Desc = cvr.Desc;
        //        outModel.CoverImage = cvr.CoverImage;
        //        outModel.GraphicDescList = Mc.Util.ModelConverter.ConvertObject<List<CardVoucher.Entity.GraphicDesc>, List<ContractModel.DTO.V1.QueryCoupon.GraphicDesc>>(cvr.GraphicDescList);
        //        outModel.ConsumerHotline = cvr.ConsumerHotline;
        //        outModel.BusineServiceList = cvr.BusineServiceList;
        //        outModel.PartTimeList = cvr.PartTimeList;
        //        outModel.IsShareLQLink = cvr.IsShareLQLink;
        //        outModel.IsDonationUser = cvr.IsDonationUser;
        //        outModel.JoinShopList = Mc.Util.ModelConverter.ConvertObject<List<CardVoucher.Entity.JoinShop>, List<ContractModel.DTO.V1.QueryCoupon.JoinShop>>(cvr.JoinShopList);
        //        outModel.IsPwdForVerify = cvr.IsPwdForVerify;
        //        outModel.OperationTips = cvr.OperationTips;
        //        outModel.UseDesc = cvr.UseDesc;
        //        outModel.InsteadMoney = cvr.InsteadMoney;
        //        outModel.InsteadTime = cvr.InsteadTime;
        //        outModel.ExchangeInfo = cvr.ExchangeInfo;
        //        outModel.YouHuiInfo = cvr.YouHuiInfo;
        //        outModel.Subsidy = cvr.Subsidy;
        //        outModel.ShowType = cvr.ShowType;
        //        outModel.IsVerifyPhone = cc.IsVerifyPhone;
        //        outModel.IsSendWX = ((cvr.WXCheckState == CheckState.Success && cc.IsWXCoupon) ? true : false);
        //        outModel.WXCardID = cvr.WXCardID;

        //        response.Data.GetUserAppointCoupon_LappOutList.Add(outModel);
        //    }

        //    #endregion

        //    return response;
        //}
        //#endregion

        //#region 获取需要升级到新版猫管家的MallID

        ///// <summary>
        ///// 获取需要升级到新版猫管家的MallID
        ///// </summary>
        ///// <returns></returns>
        //public async Task<APIResponse<List<long>>> GetNeedUpdateMallIDs()
        //{
        //    APIResponse<List<long>> result = new APIResponse<List<long>>();
        //    result.Code = APIClientCode.Success;
        //    result.Message = APIClientCode.Success.Description();
        //    result.Data = await systemConfigRep.GetMallIDs();
        //    return result;
        //}

        //#endregion

        //#region 根据事务ID集合获取对应的卡券集合
        ///// <summary>
        ///// 根据事务ID集合获取对应的卡券集合
        ///// </summary>
        ///// <param name="request"></param>
        ///// <returns></returns>
        //public async Task<APIResponse<GetCouponListByBusinessIDsModel>> GetCouponListByBusinessIDs(GetCouponListByBusinessIDsParam request)
        //{
        //    APIResponse<GetCouponListByBusinessIDsModel> response = new APIResponse<GetCouponListByBusinessIDsModel>();

        //    #region 基础参数校验
        //    //if (request == null || request.MallID <= 0 || request.UID <= 0 || request.BusinessIDList == null || request.BusinessIDList.Count == 0)
        //    if (request == null || request.MallID <= 0 || request.BusinessIDList == null || request.BusinessIDList.Count == 0)
        //    {
        //        response.Code = APIClientCode.ParamError;
        //        response.Message = response.Code.Description();
        //        return response;
        //    }
        //    #endregion

        //    #region 获取券相关信息
        //    var cviFilter = CardVoucherInfoRepositoryAsync.Filter.Where(x => x.MallID == request.MallID && request.BusinessIDList.Contains(x.BussinessID));
        //    if (request.UID > 0)
        //    {
        //        cviFilter = CardVoucherInfoRepositoryAsync.Filter.And(cviFilter, CardVoucherInfoRepositoryAsync.Filter.Where(x => x.UserID == request.UID));
        //    }
        //    var cviProjection = CardVoucherInfoRepositoryAsync.Projection.Include(x => x.ID).Include(x => x.CardVoucherRuleID).Include(x => x.BussinessID)
        //        .Include(x => x.Name).Include(x => x.VCode).Include(x => x.EnableTime).Include(x => x.OverdueTime).Include(x => x.Type).Include(x => x.UseState).Include(x => x.State);
        //    var cviList = await cviRep.GetListAsync(filter: cviFilter, projection: cviProjection);
        //    if (cviList == null || cviList.Count == 0)
        //    {
        //        response.Code = APIClientCode.DataIsNull;
        //        response.Message = response.Code.Description();
        //        return response;
        //    }

        //    var cvrIDs = cviList.Select(x => x.CardVoucherRuleID);
        //    var cvrList = await cvrRep.GetListAsync(x => cvrIDs.Contains(x.ID), m => new { m.ID, m.ShowType });
        //    if (cvrList == null || cvrList.Count == 0)
        //    {
        //        response.Code = APIClientCode.DataError;
        //        response.Message = response.Code.Description();
        //        return response;
        //    }
        //    #endregion

        //    #region 处理结果集并拼接
        //    response.Data = new GetCouponListByBusinessIDsModel { GetCouponListByBusinessIDsDic = new Dictionary<string, List<GetCouponListByBusinessIDs_Out>>() };
        //    var cviDic = cviList.GroupBy(x => x.BussinessID).ToDictionary(x => x.Key);
        //    foreach (var cviDicKey in cviDic.Keys)
        //    {
        //        response.Data.GetCouponListByBusinessIDsDic[cviDicKey] = new List<GetCouponListByBusinessIDs_Out>();
        //        CardVoucherRule cvr = null;
        //        foreach (var cviDicValue in cviDic[cviDicKey])
        //        {
        //            var outModel = new GetCouponListByBusinessIDs_Out()
        //            {
        //                CouponRuleID = cviDicValue.CardVoucherRuleID,
        //                CouponID = cviDicValue.ID,
        //                CVIID = cviDicValue.ID,
        //                VCode = cviDicValue.VCode,
        //                Name = cviDicValue.Name,
        //                Type = cviDicValue.Type,
        //                UseState = cviDicValue.UseState,
        //                State = cviDicValue.State,
        //                ValidityPeriodDesc = CouponBusiness.GetUseSpanDesc_List(cviDicValue.EnableTime, cviDicValue.OverdueTime, cviDicValue.State)
        //            };
        //            response.Data.GetCouponListByBusinessIDsDic[cviDicKey].Add(outModel);
        //            if (cvr == null || cvr.ID != cviDicValue.CardVoucherRuleID) { cvr = cvrList.FirstOrDefault(x => x.ID == cviDicValue.CardVoucherRuleID); }
        //            outModel.ShowType = cvr.ShowType;
        //            outModel.VCode = CouponBusiness.GetVCodeByShowType(outModel.VCode, outModel.ShowType);
        //            outModel.CodeUrl = CouponBusiness.GetCodeUrl(outModel.VCode, HttpUtility.UrlEncode(outModel.VCode), outModel.ShowType);
        //        }
        //    }
        //    #endregion

        //    return response;
        //}
        //#endregion

        //#region 根据券模板ID获取其对应商户以及业态基本信息
        ///// <summary>
        ///// 根据券模板ID获取其对应商户以及业态基本信息
        ///// </summary>
        ///// <param name="request"></param>
        ///// <returns></returns>
        //public async Task<APIResponse<List<GetShopByCVRIDModel>>> GetShopByCVRID(GetShopByCVRIDParam request)
        //{
        //    APIResponse<List<GetShopByCVRIDModel>> response = new APIResponse<List<GetShopByCVRIDModel>>();

        //    #region 传入参数验证
        //    if (request == null || request.CVRID <= 0)
        //    {
        //        response.Code = APIClientCode.ParamError;
        //        response.Message = response.Code.Description();
        //        return response;
        //    }
        //    #endregion

        //    #region 基础数据获取及验证
        //    //通过券模板ID获取券模板信息
        //    var cvr = await cvrRep.GetAsync(request.CVRID, x => new { x.ID, x.Verification, x.JoinShopList });
        //    if (cvr == null || cvr.ID <= 0)
        //    {
        //        response.Code = APIClientCode.ParamError;
        //        response.Message = response.Code.Description();
        //        return response;
        //    }
        //    //判断当前券模板的核销方式及商户信息
        //    if (cvr.Verification != VerificationType.ShopVerification || cvr.JoinShopList == null || cvr.JoinShopList.Count == 0)
        //    {
        //        return response;
        //    }
        //    #endregion

        //    #region 获取其对应的商户和业态信息
        //    var shopIDs = cvr.JoinShopList.Select(x => x.ID);
        //    var shopList = await shopRep.GetListAsync(x => shopIDs.Contains(x.ID) && x.Status == Mall.Enum.Status.Normal
        //    , m => new { m.ID, m.Name, m.CommercialTypeID, m.CommercialTypeName });
        //    if (shopList == null || shopList.Count == 0)
        //    {
        //        return response;
        //    }
        //    var shopDic = shopList.GroupBy(x => x.CommercialTypeID).ToDictionary(x => x.Key);
        //    #endregion

        //    #region 拼接结果集
        //    response.Data = new List<GetShopByCVRIDModel>();
        //    foreach (var shopDicKey in shopDic.Keys)
        //    {
        //        GetShopByCVRIDModel model = new GetShopByCVRIDModel()
        //        {
        //            TypeID = shopDicKey,
        //            ShopList = new List<GetShopByCVRID_Out>()
        //        };
        //        response.Data.Add(model);
        //        foreach (var shopDicValue in shopDic[shopDicKey])
        //        {
        //            model.TypeName = shopDicValue.CommercialTypeName;
        //            model.ShopList.Add(new GetShopByCVRID_Out()
        //            {
        //                ShopID = shopDicValue.ID,
        //                ShopName = shopDicValue.Name
        //            });
        //        }
        //    }
        //    return response;
        //    #endregion
        //}
        //#endregion


        //#region 获取商场关于卡券系统的配置信息

        ///// <summary>
        ///// 获取商场关于卡券系统的配置信息
        ///// </summary>
        ///// <param name="param"></param>
        ///// <returns></returns>
        //public async Task<APIResponse<CouponConfigModel>> GetCouponConfig(GetCouponConfigParam param)
        //{
        //    APIResponse<CouponConfigModel> result = new APIResponse<CouponConfigModel>();

        //    if (param.mallID < 1)
        //    {
        //        result.Code = APIClientCode.DataError;
        //        result.Message = APIClientCode.DataError.GetDesc();
        //        return result;
        //    }

        //    var cc = await ccRep.Get(param.mallID);
        //    if (cc == null)
        //    {
        //        result.Code = APIClientCode.DataIsNull;
        //        result.Message = APIClientCode.DataIsNull.GetDesc();
        //        return result;
        //    }

        //    result.Data = new CouponConfigModel();
        //    result.Data.AllowRevokeCount = cc.AllowRevokeCount;
        //    result.Data.AllowRevokeHours = cc.AllowRevokeHours;
        //    result.Data.CouponSysType = cc.CouponSysType == 0 ? 1 : cc.CouponSysType;
        //    result.Data.IsAllowCancelRecord = cc.IsAllowCancelRecord;
        //    result.Data.IsVerifyPhone = cc.IsVerifyPhone;
        //    result.Data.IsWXAPN = cc.IsWXAPN;
        //    result.Data.IsWXCoupon = cc.IsWXCoupon;
        //    result.Data.MallID = cc.MallID;
        //    result.Data.TypeList = cc.TypeList;
        //    return result;

        //}

        //#endregion

    }
}
