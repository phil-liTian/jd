using Mc.CardVoucher.API.Business;
using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Entity.Log;
using Mc.CardVoucher.Enum;
using Mc.Coupon.API.ClientCode;
using Mc.Coupon.API.ContractModel;
using Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon;
using Mc.Coupon.API.Repository;
using Mc.Coupon.API.Service.Log;
using MongoDB.Bson.Serialization;
using MongoDB.Repository;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace Mc.Coupon.API.Service
{
    /// <summary>
    /// 获取券信息 service
    /// </summary>
    public class CouponInfoService
    {
        #region GetInstance
        private static Lazy<CouponInfoService> _lazy = new Lazy<CouponInfoService>(() => { return new CouponInfoService(); });
        public static CouponInfoService GetInstance
        {
            get
            {
                return _lazy.Value;
            }
        }
        private CouponInfoService() { }
        #endregion

        #region 初始化
        /// <summary>
        /// 券-异步仓储
        /// </summary>
        private static CardVoucherInfoRepositoryAsync cviRepAsync = RepositoryContainer.Resolve<CardVoucherInfoRepositoryAsync>();

        /// <summary>
        /// 券模板-异步仓储
        /// </summary>
        private static CardVoucherRuleRepositoryAsync cvrRepAsync = RepositoryContainer.Resolve<CardVoucherRuleRepositoryAsync>();
        #endregion

        //#region 获取当前用户的指定一张卡券详细信息
        ///// <summary>
        ///// 获取当前用户的指定一张卡券详细信息
        ///// </summary>
        ///// <param name="request"></param>
        ///// <returns></returns>
        //public async Task<APIResponse<GetCVIDetailByIDAndUserModel>> GetCVIDetailByIDAndUser(GetCVIDetailByIDAndUserParam request)
        //{
        //    APIResponse<GetCVIDetailByIDAndUserModel> response = new APIResponse<GetCVIDetailByIDAndUserModel>();

        //    #region 参数校验
        //    if (request == null || request.MallID <= 0 || request.UserID <= 0 || request.CouponID <= 0)
        //    {
        //        response.Code = APIClientCode.ParamError;
        //        response.Message = response.Code.GetDesc();
        //        return response;
        //    }
        //    #endregion

        //    #region 基础数据获取及校验
        //    //获取当前用户下指定的这张券实体
        //    var cvi = await cviRepAsync.GetAsync(x => x.ID == request.CouponID && x.MallID == request.MallID && x.UserID == request.UserID);
        //    if (cvi == null)
        //    {
        //        response.Code = APIClientCode.DataError;
        //        response.Message = response.Code.GetDesc();
        //        return response;
        //    }

        //    //获取对应券模板的信息
        //    var cvr = await cvrRepAsync.GetAsync(cvi.CardVoucherRuleID);
        //    if (cvr == null)
        //    {
        //        response.Code = APIClientCode.DataError;
        //        response.Message = response.Code.GetDesc();
        //        return response;
        //    }
        //    #endregion

        //    #region 拼接结果集
        //    response.Data = Mc.Util.ModelConverter.ConvertObject<CardVoucherRule, GetCVIDetailByIDAndUserModel>(cvr);

        //    response.Data.ID = cvi.ID;
        //    response.Data.CardVoucherRuleID = cvi.CardVoucherRuleID;
        //    response.Data.OperatorShopID = cvi.OperatorShopID;
        //    response.Data.OperatorShopName = cvi.OperatorShopName;
        //    response.Data.OperatorMallName = cvi.OperatorMallName;
        //    response.Data.OperatorName = cvi.OperatorName;
        //    response.Data.OperatorTime = cvi.OperatorTime;
        //    response.Data.EnableTime = cvi.EnableTime;
        //    response.Data.OverdueTime = cvi.OverdueTime;
        //    response.Data.CreateTime = cvi.CreateTime;
        //    response.Data.UseState = cvi.UseState;
        //    response.Data.State = cvi.State;
        //    response.Data.ReceiveTime = cvi.ReceiveTime;
        //    response.Data.PICMID = cvi.PutInCouponManageID;
        //    response.Data.IsPwdForVerify = cvr.IsPwdForVerify;
        //    response.Data.EntranceVoucherInfo = cvi.EntranceVoucherInfo;

        //    #region 特殊处理字段
        //    response.Data.VCode = CouponBusiness.GetVCodeByShowType(cvi.VCode, cvr.ShowType);
        //    response.Data.VCodeUrl = CouponBusiness.GetCodeUrl(response.Data.VCode, HttpUtility.UrlEncode(response.Data.VCode), cvr.ShowType);
        //    response.Data.CouponDesc = CouponBusiness.GenerateCouponDesc(cvr);
        //    response.Data.TypeName = CouponBusiness.GetTypeDesc(cvr.Type);
        //    //券有效期时间显示格式
        //    string validityPeriodForamtOld = "yyyy-MM-dd HH:mm:ss";
        //    response.Data.ValidityPeriodStartDesc = cvi.EnableTime.ToString(validityPeriodForamtOld);
        //    response.Data.ValidityPeriodEndDesc = cvi.OverdueTime.ToString(validityPeriodForamtOld);
        //    string validityPeriodForamtNew = "yyyy.MM.dd HH:mm";
        //    response.Data.ValidityPeriodStartDescNew = cvi.EnableTime.ToString(validityPeriodForamtNew);
        //    response.Data.ValidityPeriodEndDescNew = cvi.OverdueTime.ToString(validityPeriodForamtNew);

        //    response.Data.ValidityPeriodDesc = CouponBusiness.GetUseSpanDesc_List(cvi.EnableTime, cvi.OverdueTime, cvi.State);

        //    response.Data.OverdueTimeDesc = cvi.OverdueTime.ToString("yyyy.MM.dd HH:mm");
        //    response.Data.OperatorTimeDesc = cvi.OperatorTime.ToString("yyyy.MM.dd HH:mm");
        //    response.Data.PartTimeDesc = CouponBusiness.GetPartTime(cvr.PartTimeList, cvr.DPTList);
        //    //券logo处理
        //    response.Data.LogoList = CouponBusiness.GetLogos(cvr.Verification, cvr.MallLogo, cvr.JoinShopList);
        //    //是否为部分时段可用
        //    response.Data.IsPartTimeUse = CouponBusiness.IsPartTimeUse(cvr.PartTimeList, cvr.DPTList);
        //    #endregion

        //    #endregion

        //    return response;
        //}
        //#endregion

        //#region 我的券列表分页查询（支持多种组合条件，查询某个用户的券列表）
        ///// <summary>
        ///// 我的券列表分页查询（支持多种组合条件，查询某个用户的券列表）
        ///// </summary>
        ///// <param name="request"></param>
        ///// <returns></returns>
        //public async Task<APIResponse<List<GetMyCouponListModel>>> GetMyCouponList(GetMyCouponListParam request)
        //{
        //    APIResponse<List<GetMyCouponListModel>> response = new APIResponse<List<GetMyCouponListModel>>();

        //    #region 基础参数校验及处理
        //    var checkResponse = GetMyCoupon_CheckRequest(request);
        //    response = Mc.Util.ModelConverter.ConvertObject<APIResponse, APIResponse<List<GetMyCouponListModel>>>(checkResponse);
        //    if (response.Code != APIClientCode.Success) { return response; }

        //    if (request.PageSize <= 0) { request.PageSize = 20; }
        //    if (request.MinID < 0) { request.MinID = 0; }
        //    #endregion

        //    #region 基础数据获取及基本校验
        //    //获取券集合
        //    var cviList = await cviRepAsync.GetListByMyCoupon(request);
        //    if (cviList == null || cviList.Count == 0)
        //    {
        //        response.Message = APIClientCode.DataIsNull.GetDesc();
        //        return response;
        //    }
        //    //获取其对应的券模板数据
        //    var cvrIDList = cviList.Select(x => x.CardVoucherRuleID).Distinct().ToList();
        //    var cvrList = await cvrRepAsync.GetListByIDList(cvrIDList);
        //    if (cvrList == null || cvrList.Count == 0)
        //    {
        //        response.Message = APIClientCode.DataIsNull.GetDesc();
        //        return response;
        //    }
        //    #endregion

        //    // "当前有效券" 的查询类别处理
        //    cviList = GetMyCouponList_Usable(cvrList, cviList, request);

        //    #region 拼接结果集
        //    response.Data = new List<GetMyCouponListModel>();
        //    foreach (var cvi in cviList)
        //    {
        //        var cvr = cvrList.FirstOrDefault(x => x.ID == cvi.CardVoucherRuleID);
        //        if (cvr == null) { continue; }
        //        GetMyCouponListModel myCouponModel = Mc.Util.ModelConverter.ConvertObject<CardVoucherRule, GetMyCouponListModel>(cvr);
        //        response.Data.Add(myCouponModel);
        //        myCouponModel.CouponID = cvi.ID;
        //        myCouponModel.EnableTime = cvi.EnableTime;
        //        myCouponModel.OverdueTime = cvi.OverdueTime;
        //        myCouponModel.ValidityPeriodDesc = CouponBusiness.GetUseSpanDesc_List_Old(cvi.EnableTime, cvi.OverdueTime);
        //        myCouponModel.ValidityPeriodDescNew = CouponBusiness.GetUseSpanDesc_List(cvi.EnableTime, cvi.OverdueTime, cvi.State);
        //        myCouponModel.VCode = CouponBusiness.GetVCodeByShowType(cvi.VCode, cvr.ShowType);
        //        myCouponModel.CodeUrl = CouponBusiness.GetCodeUrl(myCouponModel.VCode, HttpUtility.UrlEncode(myCouponModel.VCode), cvr.ShowType);
        //        myCouponModel.UseState = cvi.UseState;
        //        myCouponModel.State = cvi.State;
        //        myCouponModel.PICMID = cvi.PutInCouponManageID;
        //        myCouponModel.ThirdPartyID = cvi.ThirdPartyID;
        //        myCouponModel.ThirdPartyItemID = cvi.ThirdPartyItemID;
        //        myCouponModel.BussinessID = cvi.BussinessID;
        //        myCouponModel.LogoList = CouponBusiness.GetLogos(cvr.Verification, cvr.MallLogo, cvr.JoinShopList);
        //        myCouponModel.IsPartTimeUse = CouponBusiness.IsPartTimeUse(cvr.PartTimeList, cvr.DPTList);
        //    }
        //    #endregion

        //    return response;
        //}

        ///// <summary>
        ///// 我的券列表数量查询（支持多种组合条件，查询某个用户的券数量）
        ///// </summary>
        ///// <param name="request"></param>
        ///// <returns></returns>
        //public async Task<APIResponse<long>> GetMyCouponCount(GetMyCouponListBaseParam request)
        //{
        //    APIResponse<long> response = new APIResponse<long>();

        //    #region 基础参数校验及处理
        //    var checkResponse = GetMyCoupon_CheckRequest(request);
        //    response = Mc.Util.ModelConverter.ConvertObject<APIResponse, APIResponse<long>>(checkResponse);
        //    if (response.Code != APIClientCode.Success)
        //    {
        //        return response;
        //    }
        //    #endregion

        //    if (request.SearchType != 2)
        //    {
        //        response.Data = await cviRepAsync.GetCountByMyCoupon(request);
        //    }
        //    else
        //    {
        //        response = await GetMyCouponCount_Usable(request);
        //    }

        //    return response;
        //}

        ///// <summary>
        ///// “当前有效券”的数据做特殊分页处理
        ///// </summary>
        ///// <param name="cvrList"></param>
        ///// <param name="cviList"></param>
        ///// <param name="request"></param>
        //public List<CardVoucherInfo> GetMyCouponList_Usable(List<CardVoucherRule> cvrList, List<CardVoucherInfo> cviList, GetMyCouponListParam request)
        //{
        //    //当查询 当前有效券时，不能在数据库中直接分页，必须要全部查询出来重新过滤，之后再分页
        //    if (request.SearchType != 2) { return cviList; }

        //    var usableCVRIDList = GetMyCoupon_DataFilter(cvrList, cviList, request.ChangeChannel);
        //    return cviList.Where(x => usableCVRIDList.Contains(x.CardVoucherRuleID)).Take(request.PageSize).ToList();
        //}

        ///// <summary>
        ///// “当前有效期”的数据做特殊数量计算处理
        ///// </summary>
        ///// <param name="request"></param>
        ///// <returns></returns>
        //public async Task<APIResponse<long>> GetMyCouponCount_Usable(GetMyCouponListBaseParam request)
        //{

        //    APIResponse<long> response = new APIResponse<long>();

        //    //当查询 当前有效券时，不能在数据库中直接算数量，必须要全部查询出来重新过滤，之后再算数量
        //    if (request.SearchType != 2)
        //    {
        //        return response;
        //    }

        //    #region 基础数据获取及基本校验
        //    GetMyCouponListParam pageRequest = Mc.Util.ModelConverter.ConvertObject<GetMyCouponListBaseParam, GetMyCouponListParam>(request);
        //    //获取券集合
        //    var cviList = await cviRepAsync.GetListByMyCoupon(pageRequest);
        //    if (cviList == null || cviList.Count == 0)
        //    {
        //        response.Message = APIClientCode.DataIsNull.GetDesc();
        //        return response;
        //    }
        //    //获取其对应的券模板数据
        //    var cvrIDList = cviList.Select(x => x.CardVoucherRuleID).Distinct().ToList();
        //    var cvrList = await cvrRepAsync.GetListByIDList(cvrIDList);
        //    if (cvrList == null || cvrList.Count == 0)
        //    {
        //        response.Message = APIClientCode.DataIsNull.GetDesc();
        //        return response;
        //    }
        //    #endregion

        //    var usableCVRIDList = GetMyCoupon_DataFilter(cvrList, cviList, request.ChangeChannel);
        //    response.Data = cviList.Where(x => usableCVRIDList.Contains(x.CardVoucherRuleID)).Count();

        //    return response;
        //}

        ///// <summary>
        ///// 基础参数校验、去重
        ///// </summary>
        ///// <param name="request"></param>
        ///// <returns></returns>
        //public APIResponse GetMyCoupon_CheckRequest(GetMyCouponListBaseParam request)
        //{
        //    APIResponse response = new APIResponse();

        //    var nowTime = DateTime.Now;

        //    #region 基本的必填参数验证
        //    if (request == null || request.MallID <= 0 || request.UserID <= 0)
        //    {
        //        response.Code = APIClientCode.ParamError;
        //        response.Message = response.Code.GetDesc();
        //        return response;
        //    }
        //    //List<int> searchRangeList = new List<int>() { 1, 2, 3 };
        //    ////查询类别校验
        //    //if (!searchRangeList.Contains(request.SearchType))
        //    //{
        //    //    response.Code = APIClientCode.ParamError;
        //    //    response.Message = "请输入正确的查询类别";
        //    //    return response;
        //    //}
        //    #endregion

        //    #region 集合去重
        //    if (request.CouponTypeList != null && request.CouponTypeList.Count > 0)
        //    {
        //        request.CouponTypeList = request.CouponTypeList.Distinct().ToList();
        //    }
        //    if (request.PICMIDList != null && request.PICMIDList.Count > 0)
        //    {
        //        request.PICMIDList = request.PICMIDList.Distinct().ToList();
        //    }
        //    if (request.ThirdPartyIDList != null && request.ThirdPartyIDList.Count > 0)
        //    {
        //        request.ThirdPartyIDList = request.ThirdPartyIDList.Distinct().ToList();
        //    }
        //    if (request.ThirdPartyItemIDList != null && request.ThirdPartyItemIDList.Count > 0)
        //    {
        //        request.ThirdPartyItemIDList = request.ThirdPartyItemIDList.Distinct().ToList();
        //    }
        //    if (request.BusinessIDList != null && request.BusinessIDList.Count > 0)
        //    {
        //        request.BusinessIDList = request.BusinessIDList.Distinct().ToList();
        //    }
        //    #endregion

        //    return response;
        //}

        ///// <summary>
        ///// 筛选符合要求的券模板ID集合
        ///// </summary>
        ///// <param name="cvrList">券模板集合</param>
        ///// <param name="cviList">券集合</param>
        ///// <param name="ChangeChannel">业务来源</param>
        ///// <returns></returns>
        //public List<long> GetMyCoupon_DataFilter(List<CardVoucherRule> cvrList, List<CardVoucherInfo> cviList, CouponChangeChannelV2? changeChannel)
        //{
        //    //当天所属星期转换为数字
        //    int nowWeek = CouponBusiness.GetDayOfWeek();

        //    List<long> usableCVRIDList = new List<long>();
        //    foreach (var cvr in cvrList)
        //    {
        //        #region 可用时段 校验
        //        //每周可用时段
        //        if (!cvr.PartTimeList.Contains(nowWeek)) { continue; }

        //        //每日可用时段
        //        if (cvr.DPTList != null && cvr.DPTList.Count > 0)
        //        {
        //            string errorMsg = string.Empty;
        //            if (CouponBusiness.VerifyPartTime(cvr.DPTList, out errorMsg)) { continue; }
        //        }
        //        #endregion

        //        #region 券适用业务 校验
        //        if (changeChannel.HasValue && !cvr.IsAllApplyBusiness && cvr.ApplyChannelList.Contains(changeChannel.Value)) { continue; }
        //        #endregion

        //        usableCVRIDList.Add(cvr.ID);
        //    }

        //    return usableCVRIDList;
        //}

        //#endregion
    }
}
