using Mc.CardVoucher.ContractModel;
using Mc.CardVoucher.ContractModel.DTO.API.CouponsStateChange;
using Mc.CardVoucher.ContractModel.DTO.MP.CardVoucherInfo;
using Mc.CardVoucher.ContractModel.DTO.MP.Rule;
using Mc.CardVoucher.MP.Service;
using Mc.CardVoucher.MP.Service.Shop;
using Mc.CardVoucher.MP.WebSite.Areas.API.Filters;
using Mc.CardVoucher.MP.WebSite.Core;
using Microsoft.AspNetCore.Mvc;

namespace Mc.CardVoucher.MP.WebSite.Areas.API.Controllers
{
    /// <summary>
    /// 商家券模板Api Controller
    /// </summary>
    public class ShopRuleController : BaseController
    {
        #region 初始化
        /// <summary>
        /// 卡券模板信息服务
        /// </summary>
        private static readonly CardVoucherRuleService cvrService = new CardVoucherRuleService();
        #endregion

        #region 模板分页查询
        /// <summary>
        /// 模板分页查询
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckApiPermission(PermissionList.cv_Shop_CouponList)]
        [HttpPost]
        public async Task<Result<List<ShopCardVoucherPageModel>>> CardVoucherPage(GetRulePageRequest request)
        {
            return await ShopRuleService.GetInstance.CardVoucherPage(request);
        }
        #endregion

        #region 操作券模板库存

        /// <summary>
        /// 操作券模板库存
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckApiPermission(PermissionList.cv_Shop_CouponEdit)]
        [HttpPost]
        public async Task<Result> OperatingRuleStore(OperatingRuleStoreRequest request)
        {
            return await ShopRuleService.GetInstance.OperatingRuleStore(request, Identity.CMSUser.ID, Identity.CMSUser.Name);
        }

        #endregion

        #region 获取券模板详情
        /// <summary>
        /// 获取券模板详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckApiPermission(PermissionList.cv_Shop_CouponList)]
        [HttpPost]
        public async Task<Result<GetRuleDetailModel>> GetRuleDetail(GetRuleDetailRequest request)
        {
            return await ShopRuleService.GetInstance.GetRuleDetail(request);
        }
        #endregion

        #region 券模板新增
        /// <summary>
        /// 券模板新增
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckApiPermission(PermissionList.cv_Shop_CouponEdit)]
        [HttpPost]
        public async Task<Result<AddRuleModel>> AddRule(RuleModifyRequest request)
        {
            return await ShopRuleService.GetInstance.AddRule(request, Identity.CMSUser.ID, Identity.CMSUser.Name);
        }


        #endregion

        #region 券模板编辑
        /// <summary>
        /// 券模板编辑
        /// </summary>
        /// <param name="request">券模板</param>
        /// <returns></returns>
        [CheckApiPermission(PermissionList.cv_Shop_CouponEdit)]
        [HttpPost]
        public async Task<Result> ModifyRule(RuleModifyRequest request)
        {
            return await ShopRuleService.GetInstance.ModifyRule(request, Identity.CMSUser.ID, Identity.CMSUser.Name);
        }
        #endregion

    }
}