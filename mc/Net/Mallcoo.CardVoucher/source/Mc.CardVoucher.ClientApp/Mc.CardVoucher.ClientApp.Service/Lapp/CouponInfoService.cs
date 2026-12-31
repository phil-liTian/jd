using System;
using Mc.CardVoucher.ClientApp.Service.Shared;

namespace Mc.CardVoucher.ClientApp.Service.Lapp
{
    /// <summary>
    /// 券信息 service
    /// </summary>
    public class CouponInfoService
    {
        #region GetInstance
        private static Lazy<CouponInfoService> _lazy = new Lazy<CouponInfoService>(() => { return new CouponInfoService(); });
        public static CouponInfoService GetInstance => _lazy.Value;
        private CouponInfoService() { }
        #endregion

        #region Init
        ///// <summary>
        ///// 券 - 异步仓储
        ///// </summary>
        //private CardVoucherInfoRepositoryAsync CouponRepAsync => RepositoryContainer.Resolve<CardVoucherInfoRepositoryAsync>();

        ///// <summary>
        ///// 券规则 - 异步仓储
        ///// </summary>
        //private CardVoucherRuleRepositoryAsync CouponRuleAsync => RepositoryContainer.Resolve<CardVoucherRuleRepositoryAsync>();

        private static MallConfigService mcService = new MallConfigService();
        #endregion

        //#region 根据发券订单/券码集合，获取对应的券信息整合
        ///// <summary>
        ///// 根据发券订单/券码集合，获取对应的券信息整合
        ///// </summary>
        ///// <param name="request"></param>
        ///// <param name="userID">用户ID</param>
        ///// <returns></returns>
        //public async Task<LappResponse<List<GetInfoGroupModel>>> GetInfoGroup(long userID, GetInfoGroupParam request)
        //{
        //    LappResponse<List<GetInfoGroupModel>> response = new LappResponse<List<GetInfoGroupModel>>();

        //    #region 基础参数校验
        //    if (request == null || request.MallID <= 0 || request.BusinessIDList == null || request.BusinessIDList.Count == 0)
        //    {
        //        response.Code = ClientCode.Code.ParameterError;
        //        response.Message = response.Code.GetDesc();
        //        return response;
        //    }
        //    #endregion

        //    #region 获取券信息和对应券规则基本信息 及校验
        //    #region 券基本信息获取及验证
        //    List<CardVoucherInfo> couponList = await CouponRepAsync.GetListByBusinessIDs(request.MallID, userID, request.BusinessIDList);
        //    if (couponList == null || couponList.Count == 0)
        //    {
        //        response.Code = ClientCode.Code.DataEmpty;
        //        response.Message = response.Code.GetDesc();
        //        return response;
        //    }
        //    #region 排序：可用券排前面、其次是券规则排在一起，最后是最近过期
        //    List<CardVoucherInfo> allCouponList = new List<CardVoucherInfo>();
        //    IEnumerable<long> normalCouponIDs = null;
        //    //可用券
        //    var normalCouponList = couponList.Where(x => x.UseState == Enum.UseCouponState.Normal && x.State == Enum.State.Normal && x.EnableTime <= DateTime.Now).ToList();
        //    if (normalCouponList != null && normalCouponList.Count > 0)
        //    {
        //        normalCouponList = normalCouponList.OrderBy(x => x.CardVoucherRuleID).OrderBy(x => x.OverdueTime).ToList();
        //        allCouponList.AddRange(normalCouponList);
        //        normalCouponIDs = normalCouponList.Select(x => x.ID);
        //    }
        //    else
        //    {
        //        normalCouponIDs = new List<long>();
        //    }
        //    //除可用券之外的其它券
        //    var otherCouponList = couponList.Where(x => !normalCouponIDs.Contains(x.ID)).ToList();
        //    if (otherCouponList != null && otherCouponList.Count > 0) { allCouponList.AddRange(otherCouponList); }
        //    #endregion
        //    Dictionary<long, List<CardVoucherInfo>> couponDic = allCouponList.GroupBy(x => x.CardVoucherRuleID).ToDictionary(x => x.Key, y => y.ToList());
        //    #endregion
        //    #region  券规则基本信息获取及验证
        //    List<CardVoucherRule> ruleList = null;
        //    if (request.BusinessIDList.Count > 0 && !string.IsNullOrWhiteSpace(request.RuleNo))
        //    {
        //        CardVoucherRule rule = await CouponRuleAsync.GetByRuleNo(request.MallID, request.RuleNo);
        //        if (rule != null) { ruleList = new List<CardVoucherRule>() { rule }; }
        //    }
        //    else
        //    {
        //        List<long> ruleIDs = couponList.Select(x => x.CardVoucherRuleID).ToList();
        //        ruleList = await CouponRuleAsync.GetList(ruleIDs);
        //    }
        //    if (ruleList == null || ruleList.Count == 0)
        //    {
        //        response.Code = ClientCode.Code.DataEmpty;
        //        response.Message = response.Code.GetDesc();
        //        return response;
        //    }
        //    #endregion
        //    #endregion

        //    #region 商场配置口令核销
        //    bool hasPasswordForVerify = false;
        //    var mallConfig = await mcService.Get(request.MallID);
        //    if (mallConfig != null) { hasPasswordForVerify = mallConfig.HasPasswordForVerify; }
        //    #endregion

        //    #region 拼接结果集
        //    response.Code = ClientCode.Code.Success;
        //    response.Data = new List<GetInfoGroupModel>();
        //    foreach (var rule in ruleList)
        //    {
        //        GetInfoGroupModel model = ModelConverter.ConvertObject<CardVoucherRule, GetInfoGroupModel>(rule);
        //        response.Data.Add(model);

        //        #region 此规则下的券聚合处理
        //        if (!couponDic.ContainsKey(rule.ID)) { continue; }
        //        List<CardVoucherInfo> couponForRuleList = couponDic[rule.ID];
        //        if (couponForRuleList == null) { continue; }
        //        model.GetInfoGroupCouponList = ModelConverter.ConvertObject<List<CardVoucherInfo>, List<GetInfoGroupCoupon>>(couponForRuleList);
        //        foreach (var getInfoGroupCoupon in model.GetInfoGroupCouponList)
        //        {
        //            //Vcode处理
        //            getInfoGroupCoupon.VCode = CouponBusiness.GetVCodeByShowType(getInfoGroupCoupon.VCode, rule.ShowType);
        //            //有效期描述处理
        //            getInfoGroupCoupon.ValidityPeriod = CouponBusiness.GetUseSpanDesc_Info(getInfoGroupCoupon.EnableTime, getInfoGroupCoupon.OverdueTime);
        //            getInfoGroupCoupon.ValidityPeriodNear = CouponBusiness.GetUseSpanDesc_List(getInfoGroupCoupon.EnableTime, getInfoGroupCoupon.OverdueTime, getInfoGroupCoupon.State);
        //        }
        //        #endregion

        //        #region 数量计算
        //        model.SumCount = model.GetInfoGroupCouponList.Count();
        //        model.NormalCount = model.GetInfoGroupCouponList.Count(x => x.UseState == Enum.UseCouponState.Normal && x.State == Enum.State.Normal);
        //        #endregion
        //        //Logo处理
        //        model.LogoList = CouponBusiness.GetLogos(rule);
        //        //口令核销
        //        if (!hasPasswordForVerify) { model.IsPwdForVerify = false; }
        //        //是否部分时段可用
        //        model.IsPartTimeUse = CouponBusiness.IsPartTimeUse(rule.PartTimeList, rule.DPTList);
        //    }
        //    #endregion

        //    return response;
        //}
        //#endregion
    }
}
