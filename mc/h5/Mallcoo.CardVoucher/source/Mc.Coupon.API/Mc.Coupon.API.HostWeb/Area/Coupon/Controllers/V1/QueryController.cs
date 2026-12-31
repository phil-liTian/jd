using Mc.Coupon.API.ContractModel;
using Mc.Coupon.API.ContractModel.DTO.V1.Donation;
using Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon;
using Mc.Coupon.API.ContractModel.DTO.V1.Rule;
using Mc.Coupon.API.Service;
using Mc.Coupon.API.Service.Operating;
using Mc.Coupon.API.Service.PutIn;
using Mc.Coupon.API.Service.Rule;
using Microsoft.AspNetCore.Mvc;

namespace Mc.Coupon.API.HostCore.Area.Coupon.Controllers.V1
{
    /// <summary>
    /// 查询卡券相关功能接口
    /// </summary>
    [Route("Coupon/Query/v1")]
    public class QueryController : BaseController
    {
        #region 初始化

        ///// <summary>
        ///// 查询卡券相关功能接口
        ///// </summary>
        //private static QueryCouponService queryService = new QueryCouponService();

        /// <summary>
        /// 发券相关方法
        /// </summary>
        private static SendCouponService sendCouponService = new SendCouponService();

        /// <summary>
        /// 券模板投放服务
        /// </summary>
        public static CouponRulePutInService putInService = new CouponRulePutInService();

        #endregion

        #region 查询当前用户当前时间点可以使用的优惠券列表【废弃】

        ///// <summary>
        ///// 查询当前用户当前时间点可以使用的券列表
        ///// </summary>
        ///// <param name="param"></param>
        ///// <returns></returns>
        //[HttpPost]
        //[Route("QueryCurrentUsableCouponList/")]
        //public Task<APIResponse<QueryCurrentCouponModel>> QueryCurrentUsableCouponList([FromBody]QueryCurrentCouponParam param)
        //{
        //    return queryService.QueryCurrentUsableCouponList(param);
        //}

        #endregion

        //#region 查询当前商场已被核销的券列表

        ///// <summary>
        ///// 查询当前商场已被核销的券列表
        ///// </summary>
        ///// <param name="param"></param>
        ///// <returns></returns>
        //[HttpPost]
        //[Route("QueryShopVerifyCouponList")]
        //public Task<APIResponse<QueryShopVerifyCouponMode>> QueryShopVerifyCouponList([FromBody]QueryShopVerifyCouponParam param)
        //{
        //    return queryService.QueryShopVerifyCouponList(param);
        //}

        //#endregion

        //#region 查询单张券的基本信息

        ///// <summary>
        ///// 查询单张券的基本信息
        ///// </summary>
        ///// <param name="param"></param>
        ///// <returns></returns>
        //[HttpPost]
        //[Route("QuerySingleCouponBasicMessage")]
        //public Task<APIResponse<QuerySingleCouponModel>> QuerySingleCouponBasicMessage([FromBody] QuerySingleCouponParam param)
        //{
        //    return queryService.QuerySingleCouponBasicMessage(param);
        //}

        //#endregion

        //#region 通过商场ID+券模板ID批量查询券模板接口
        ///// <summary>
        ///// 通过商场ID+券模板ID批量查询券模板接口
        ///// </summary>
        ///// <param name="request"></param>
        ///// <returns></returns>
        //[HttpPost]
        //[Route("CVRByMallIDAndIDs/")]
        //public async Task<APIResponse<CVRByMallIDAndIDsModel>> CVRByMallIDAndIDs([FromBody]CVRByMallIDAndIDsParam request)
        //{
        //    return await queryService.QueryCVRByMallIDAndIDs(request);
        //}
        //#endregion 通过商场ID+券模板ID批量查询券模板接口

        //#region 根据UID查询该用户所有指定的券（分页）
        ///// <summary>
        ///// 根据UID查询该用户所有指定的券（分页）
        ///// </summary>
        ///// <param name="request"></param>
        ///// <returns></returns>
        //[HttpPost]
        //[Route("CouponPageByUID")]
        //public async Task<APIResponse<CouponPageByUIDModel>> CouponPageByUID([FromBody]CouponPageByUIDParam request)
        //{
        //    return await queryService.CouponPageByUID(request, Core.WebConfig.CouponMaxPageSize);
        //}
        //#endregion 根据UID查询该用户所有指定的券（分页）

        //#region 根据CouponID或VCode获取指定券的明细
        ///// <summary>
        ///// 根据CouponID或VCode获取指定券的明细
        ///// </summary>
        ///// <param name="request"></param>
        ///// <returns></returns>
        //[HttpPost]
        //[Route("CouponByIDOrVCode")]
        //public async Task<APIResponse<CouponByIDOrVCodeModel>> CouponByIDOrVCode([FromBody]CouponByIDOrVCodeParam request)
        //{
        //    return await queryService.CouponByIDOrVCode(request);
        //}
        //#endregion 根据CouponID或VCode获取指定券的明细

        //#region 根据条件查询投放渠道信息
        ///// <summary>
        ///// 查询投放渠道信息
        ///// </summary>
        ///// <param name="request"></param>
        ///// <returns></returns>
        //[HttpPost]
        //[Route("GetPutInChannelList")]
        //public async Task<APIResponse<List<QueryPutInChannelModel>>> GetPutInChannelList([FromBody]QueryPutInChannelParam request)
        //{
        //    return await queryService.GetPutInChannelList(request: request);
        //}

        //#endregion

        //#region 获取券模板集合【券模板ID必须有值，投放ID为选填如果没有投放ID着不查询对应的投放库存信息】
        ///// <summary>
        ///// 获取券模板集合【券模板ID必须有值，投放ID为选填如果没有投放ID着不查询对应的投放库存信息】
        ///// </summary>
        ///// <param name="request"></param>
        ///// <returns></returns>
        //[HttpPost]
        //[Route("CouponRuleList/")]
        //public async Task<APIResponse<GetCouponRuleListModel>> GetCouponRuleList(GetCouponRuleListParam request)
        //{
        //    return await queryService.GetCouponRuleList(request);
        //}
        //#endregion

        //#region 获取可以显示在前台的卡券模板集合【C端接口】
        ///// <summary>
        ///// 获取可以显示在前台的卡券模板集合【C端接口】
        ///// </summary>
        ///// <param name="request"></param>
        ///// <returns></returns>
        //[HttpPost]
        //[Route("CouponRuleList_Lapp")]
        //public async Task<APIResponse<GetCouponRuleList_LappModel>> GetCouponRuleList_Lapp(GetCouponRuleList_LappParam request)
        //{
        //    return await queryService.GetCouponRuleList_Lapp(request);
        //}
        //#endregion

        //#region 获取某商场下用户指定的券
        ///// <summary>
        ///// 获取某商场下用户指定的券
        ///// </summary>
        ///// <param name="request"></param>
        ///// <returns></returns>
        //[HttpPost]
        //[Route("UserAppointCouponList_Lapp")]
        //public async Task<APIResponse<GetUserAppointCouponList_LappModel>> GetUserAppointCouponList_Lapp(GetUserAppointCouponList_LappParam request)
        //{
        //    return await queryService.GetUserAppointCouponList_Lapp(request);
        //}
        //#endregion

        //#region 获取需要升级到新版猫管家的MallID

        ///// <summary>
        ///// 获取需要升级到新版猫管家的MallID
        ///// </summary>
        ///// <returns></returns>
        //[HttpPost]
        //[Route("GetNeedUpdateMallIDs")]
        //public async Task<APIResponse<List<long>>> GetNeedUpdateMallIDs()
        //{
        //    return await queryService.GetNeedUpdateMallIDs();
        //}

        //#endregion

        //#region 根据事务ID集合获取对应的卡券集合
        ///// <summary>
        ///// 根据事务ID集合获取对应的卡券集合
        ///// </summary>
        ///// <param name="request"></param>
        ///// <returns></returns>
        //[HttpPost]
        //[Route("CouponList/ByBusinessIDs")]
        //public async Task<APIResponse<GetCouponListByBusinessIDsModel>> GetCouponListByBusinessIDs(GetCouponListByBusinessIDsParam request)
        //{
        //    return await queryService.GetCouponListByBusinessIDs(request);
        //}
        //#endregion

        //#region 通过发券ID查询券模板信息接口
        ///// <summary>
        ///// 通过发券ID查询券模板信息接口
        ///// </summary>
        ///// <param name="request"></param>
        ///// <returns></returns>
        //[HttpPost]
        //[Route("CardVoucherRule/BySCIID")]
        //public async Task<APIResponse<GetCardVoucherRuleBySCIIDModel>> GetCardVoucherRuleBySCIID(GetCardVoucherRuleBySCIIDParam request)
        //{
        //    return await sendCouponService.GetCardVoucherRuleBySCIID(request);
        //}
        //#endregion

        //#region 根据券模板ID获取其对应商户以及业态基本信息
        ///// <summary>
        ///// 根据券模板ID获取其对应商户以及业态基本信息
        ///// </summary>
        ///// <param name="request"></param>
        ///// <returns></returns>
        //[Route("Shop/ByCVRID")]
        //[HttpPost]
        //public async Task<APIResponse<List<GetShopByCVRIDModel>>> GetShopByCVRID(GetShopByCVRIDParam request)
        //{
        //    return await queryService.GetShopByCVRID(request);
        //}
        //#endregion

        //#region 获取商场关于卡券系统的配置信息

        ///// <summary>
        ///// 获取商场关于卡券系统的配置信息
        ///// </summary>
        ///// <param name="param"></param>
        ///// <returns></returns>
        //[HttpPost]
        //[Route("MallConfig")]
        //public async Task<APIResponse<CouponConfigModel>> GetCouponConfig(GetCouponConfigParam param)
        //{
        //    return await queryService.GetCouponConfig(param);
        //}

        //#endregion

        //#region 获取当前用户的指定一张卡券详细信息
        ///// <summary>
        ///// 获取当前用户的指定一张卡券详细信息
        ///// </summary>
        ///// <param name="request"></param>
        ///// <returns></returns>
        //[HttpPost]
        //[Route("CouponDetail/ByIDAndUser")]
        //public async Task<APIResponse<GetCVIDetailByIDAndUserModel>> GetCVIDetailByIDAndUser(GetCVIDetailByIDAndUserParam request)
        //{
        //    return await CouponInfoService.GetInstance.GetCVIDetailByIDAndUser(request);
        //}
        //#endregion

        //#region 我的券列表查询（支持多种组合条件，查询某个用户的券列表）
        ///// <summary>
        ///// 我的券列表查询（支持多种组合条件，查询某个用户的券列表）
        ///// </summary>
        ///// <param name="request"></param>
        ///// <returns></returns>
        //[HttpPost]
        //[Route("MyCouponList/BySearch")]
        //public async Task<APIResponse<List<GetMyCouponListModel>>> GetMyCouponList(GetMyCouponListParam request)
        //{
        //    return await CouponInfoService.GetInstance.GetMyCouponList(request);
        //}

        ///// <summary>
        ///// 我的券数量查询（支持多种组合条件，查询某个用户的券数量）
        ///// </summary>
        ///// <param name="request"></param>
        ///// <returns></returns>
        //[HttpPost]
        //[Route("MyCouponCount/BySearch")]
        //public async Task<APIResponse<long>> GetMyCouponCount(GetMyCouponListBaseParam request)
        //{
        //    return await CouponInfoService.GetInstance.GetMyCouponCount(request);
        //}
        //#endregion

        //#region 获取投放信息集合（根据投放ID集合）
        ///// <summary>
        ///// 获取投放信息集合（根据投放ID集合）
        ///// </summary>
        ///// <param name="request">接口入参</param>
        ///// <returns></returns>
        //[HttpPost]
        //[Route("GetPutList/ByIDs")]
        //public async Task<APIResponse<List<GetPutListByIDsModel>>> GetPutListByIDs(GetPutListByIDsParam request)
        //{
        //    return await putInService.GetPutListByIDs(request);
        //}
        //#endregion

        #region 根据券模板ID集合获取对应的券模板完整信息集合
        /// <summary>
        /// 根据券模板ID集合获取对应的券模板完整信息集合
        /// </summary>
        /// <param name="request">接口入参</param>
        /// <returns></returns>
        [HttpPost]
        [Route("GetRuleList/ByIDs")]
        public async Task<APIResponse<List<GetRuleListByIDsModel>>> GetRuleListByIDs(GetRuleListByIDsParam request)
        {
            return await CardVoucherRuleService.GetInstance.GetListByIDs(request);
        }
        #endregion

        #region 根据后台查询条件获取券模板

        /// <summary>
        /// 根据后台查询条件获取券模板
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("GetRules")]
        public async Task<APIResponse<GetRulesModel>> GetRules(GetRulesParam request)
        {
            return await CardVoucherRuleService.GetInstance.GetRules(request);
        }

        #endregion

        #region 根据第三方券码，批量获取其对应的券ID信息
        /// <summary>
        /// 根据第三方券码，批量获取其对应的券ID信息
        /// </summary>
        /// <param name="request">接口入参</param>
        /// <returns></returns>
        [HttpPost]
        [Route("GetTPVCodeInfoList/ByVCodes")]
        public async Task<APIResponse<List<GetTPVCodeInfoListModel>>> GetTPVCodeInfoList(GetTPVCodeInfoListParam request)
        {
            return await ThirdPartyVCodeService.GetInstance.GetTPVCodeInfoList(request);
        }
        #endregion

        #region 获取指定转赠信息
        /// <summary>
        /// 获取指定转赠信息
        /// </summary>
        /// <param name="request">接口入参</param>
        /// <returns></returns>
        [HttpPost]
        [Route("Donation/GetInfo/ByNo")]
        public async Task<APIResponse<GetDonationInfoByNoModel>> GetDonationInfoByNo(GetDonationInfoByNoParam request)
        {
            return await DonationService.GetInstance.GetDonationInfoByNo(request);
        }
        #endregion


        #region 获取指定集团券模板下分配到商场的券模板基础信息
        /// <summary>
        /// 获取指定集团券模板下分配到商场的券模板基础信息
        /// </summary>
        /// <param name="request">接口入参</param>
        /// <returns></returns>
        [HttpPost]
        [Route("Rule/GetDistributionForGroupRule")]
        public async Task<APIResponse<List<GetDistributionForGroupRuleModel>>> GetDistributionForGroupRule(GetDistributionForGroupRuleRequest request)
        {
            return await CardVoucherRuleService.GetInstance.GetDistributionForGroupRule(request);
        }
        #endregion
    }
}
