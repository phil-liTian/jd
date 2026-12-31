using System;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ClientApp.Service.Lapp
{
    /// <summary>
    /// 券规则Service
    /// </summary>
    public class CouponRuleService
    {
        #region GetInstance
        private static Lazy<CouponRuleService> _lazy = new Lazy<CouponRuleService>(() => { return new CouponRuleService(); });
        public static CouponRuleService GetInstance => _lazy.Value;
        private CouponRuleService() { }
        #endregion

        #region Init
        ///// <summary>
        ///// 卡券规则-异步仓储
        ///// </summary>
        //private CardVoucherRuleRepositoryAsync CouponRuleRepAsync
        //{
        //    get { return RepositoryContainer.Resolve<CardVoucherRuleRepositoryAsync>(); }
        //}

        ///// <summary>
        ///// 券投放 - 异步仓储
        ///// </summary>
        //private PutInCouponManageRepositoryAsync PICMRepAsync => RepositoryContainer.Resolve<PutInCouponManageRepositoryAsync>();

        ///// <summary>
        ///// 商户 - 异步仓储
        ///// </summary>
        //private ShopRepo ShopRepoAsync => RepositoryContainer.Resolve<ShopRepo>();
        #endregion

        //#region 获取投放的券规则基本信息列表
        ///// <summary>
        ///// 获取投放的券规则基本信息列表
        ///// </summary>
        ///// <param name="request"></param>
        ///// <returns></returns>
        //public async Task<LappResponse<List<GetRuleByPutIDsModel>>> GetRuleByPutIDs(GetRuleByPutIDsParam request)
        //{
        //    //TODO 改为调用券中心接口

        //    LappResponse<List<GetRuleByPutIDsModel>> response = new LappResponse<List<GetRuleByPutIDsModel>>();

        //    #region 基础参数校验
        //    if (request == null || request.MallID <= 0 || request.PICMIDList == null || request.PICMIDList.Count == 0)
        //    {
        //        response.Code = ClientCode.Code.ParameterError;
        //        response.Message = response.Code.GetDesc();
        //        return response;
        //    }
        //    #endregion

        //    #region 投放ID与券规则ID的转换
        //    List<PutInCouponManage> picmList = await PICMRepAsync.GetRuleIDByIDs(request.MallID, request.PICMIDList);
        //    if (picmList == null)
        //    {
        //        response.Code = ClientCode.Code.DataError;
        //        response.Message = response.Code.GetDesc();
        //        return response;
        //    }
        //    //获取对应的券规则集合
        //    List<long> ruleIDList = picmList.Select(x => x.CardVoucherRuleID).ToList();
        //    List<CardVoucherRule> ruleList = await CouponRuleRepAsync.GetList(ruleIDList);
        //    if (ruleList == null || ruleList.Count == 0)
        //    {
        //        response.Code = ClientCode.Code.DataError;
        //        response.Message = response.Code.GetDesc();
        //        return response;
        //    }
        //    #endregion

        //    #region 结果集拼接
        //    response.Code = ClientCode.Code.Success;
        //    response.Data = new List<GetRuleByPutIDsModel>();
        //    foreach (var picm in picmList)
        //    {
        //        CardVoucherRule rule = ruleList.FirstOrDefault(x => x.ID == picm.CardVoucherRuleID);
        //        if (rule == null) { continue; }

        //        GetRuleByPutIDsModel model = ModelConverter.ConvertObject<CardVoucherRule, GetRuleByPutIDsModel>(rule);
        //        response.Data.Add(model);
        //        model.CouponRuleID = rule.ID;
        //        model.PICMID = picm.ID;
        //        model.TypeDesc = CouponBusiness.GetTypeDesc2(model.Type);
        //        //有效期描述
        //        model.ValidityPeriod = CouponBusiness.GetUseSpanDsc(rule.IndateType, rule.FixedDateBegin, rule.FixedDateEnd, rule.DelayEffectiveDays, rule.DelayEffectiveTime, rule.EffectiveDays, rule.EffectiveTime, rule.DateCycleType);
        //        //券logo
        //        model.LogoList = CouponBusiness.GetLogos(rule);
        //    }
        //    #endregion

        //    return response;
        //}
        //#endregion

        //#region 获取券规则模板要展示的数据
        ///// <summary>
        ///// 获取券规则模板要展示的数据
        ///// </summary>
        ///// <param name="request"></param>
        ///// <returns></returns>
        //public async Task<LappResponse<CouponRuleTemplateModel>> GetRuleTemplate(GetRuleTemplateParam request)
        //{
        //    //TODO 改为调用券中心接口

        //    LappResponse<CouponRuleTemplateModel> response = new LappResponse<CouponRuleTemplateModel>();

        //    #region 基础参数校验
        //    if (request == null || (request.RuleID <= 0 && request.PICMID <= 0))
        //    {
        //        response.Code = ClientCode.Code.ParameterError;
        //        response.Message = response.Code.GetDesc();
        //        return response;
        //    }
        //    #endregion

        //    #region 获取券规则实体基本信息及验证
        //    CardVoucherRule rule = await GetRule(request.MallID, request.RuleID, request.PICMID);
        //    if (rule == null)
        //    {
        //        response.Code = ClientCode.Code.DataEmpty;
        //        response.Message = response.Code.GetDesc();
        //        return response;
        //    }
        //    #endregion

        //    #region 实体拼接
        //    response.Data = ModelConverter.ConvertObject<CardVoucherRule, CouponRuleTemplateModel>(rule);
        //    //有效期描述
        //    response.Data.ValidityPeriod = CouponBusiness.GetUseSpanDsc(rule.IndateType, rule.FixedDateBegin, rule.FixedDateEnd, rule.DelayEffectiveDays, rule.DelayEffectiveTime, rule.EffectiveDays, rule.EffectiveTime, rule.DateCycleType);
        //    //券内容描述
        //    response.Data.Desc = CouponBusiness.GenerateCouponDesc(rule);
        //    //券类型的描述
        //    response.Data.TypeDesc = CouponBusiness.GetTypeDesc(rule.Type);
        //    //使用时段描述
        //    response.Data.DailyPartTimeDesc = CouponBusiness.GetPartTime(rule.PartTimeList, rule.DPTList);
        //    //券Logo处理
        //    response.Data.LogoList = CouponBusiness.GetLogos(rule);
        //    //处理业态和商户信息
        //    if (rule.Verification == Enum.VerificationType.ShopVerification)
        //    {
        //        await HandleJoinShop(response.Data.MallID, response.Data.JoinShopList);
        //    }
        //    #endregion

        //    response.Code = ClientCode.Code.Success;
        //    return response;
        //}

        //#region 处理商户对应的业态
        ///// <summary>
        ///// 处理商户对应的业态
        ///// </summary>
        ///// <param name="mallID">商场ID</param>
        ///// <param name="joinShopList">核销商户集合</param>
        ///// <returns></returns>
        //private async Task HandleJoinShop(long mallID, List<ContractModel.DTO.V1.Lapp.Coupon.JoinShop> joinShopList)
        //{
        //    if (joinShopList == null || joinShopList.Count == 0) { return; }

        //    var shopIDs = joinShopList.Select(x => x.ID).ToList();
        //    var shopList = await ShopRepoAsync.GetListByIds(mallID, shopIDs);
        //    if (shopList == null || shopList.Count == 0) { return; }
        //    Dictionary<long, Mc.Mall.Entity.Shop> shopDic = shopList.ToDictionary(x => x.ID);

        //    foreach (var joinShop in joinShopList)
        //    {
        //        if (!shopDic.ContainsKey(joinShop.ID)) { continue; }

        //        joinShop.CommercialTypeID = shopDic[joinShop.ID].CommercialTypeID;
        //        joinShop.CommercialTypeName = shopDic[joinShop.ID].CommercialTypeName;
        //    }
        //}
        //#endregion

        //#endregion

        #region 获取卡券规则信息实体

        /// <summary>
        /// 获取卡券规则信息实体
        /// </summary>
        /// <param name="cvrID">卡券规则ID</param>
        /// <returns></returns>
        public async Task<Coupon.API.ContractModel.DTO.V1.Rule.GetRuleDetailByIDModel> GetCVRInfo(long cvrID)
        {
            var getRuleDetailRequest = new Coupon.API.ContractModel.DTO.V1.Rule.GetRuleDetailByIDParam()
            {
                RuleID = cvrID
            };
            var getRuleDetailResponse = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetRuleDetailByIDAsync(getRuleDetailRequest);
            return getRuleDetailResponse.Data;
        }

        ///// <summary>
        ///// 获取卡券规则信息实体
        ///// </summary>
        ///// <param name="cvrID">卡券规则ID</param>
        ///// <returns></returns>
        //public async Task<CardVoucherRule> GetCVRInfo(long cvrID)
        //{
        //    return await CouponRuleRepAsync.GetByID(cvrID);
        //}

        ///// <summary>
        ///// 获取对应的券规则实体
        ///// </summary>
        ///// <param name="mallID">商场ID</param>
        ///// <param name="ruleID">券规则ID</param>
        ///// <param name="picmID">投放ID</param>
        ///// <returns></returns>
        //public async Task<CardVoucherRule> GetRule(long mallID, long ruleID, long picmID)
        //{
        //    CardVoucherRule rule = null;
        //    if (ruleID <= 0 && picmID > 0)
        //    {
        //        ruleID = await PICMRepAsync.GetRuleIDByID(mallID, picmID);
        //    }
        //    if (ruleID > 0)
        //    {
        //        rule = await CouponRuleRepAsync.GetByID(ruleID);
        //    }
        //    return rule;
        //}
        #endregion
    }
}
