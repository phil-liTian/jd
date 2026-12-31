using Mc.CardVoucher.MP.Service;
using Mc.CardVoucher.MP.Service.Common;
using Mc.CardVoucher.MP.WebSite.Core;
using Mc.CardVoucher.MP.WebSite.Filters;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace Mc.CardVoucher.MP.WebSite.Controllers
{
    /// <summary>
    /// 商户券模板Controller
    /// </summary>
    public class ShopRuleController : BaseController
    {
        #region 初始化
        /// <summary>
        /// 卡券模板信息服务
        /// </summary>
        private static readonly CardVoucherRuleService cvrService = new CardVoucherRuleService();

        /// <summary>
        /// CMS相关服务
        /// </summary>
        private static readonly CMSService cmsService = new CMSService();

        #endregion

        #region 商户券模板查看页面
        /// <summary>
        /// 商户券模板查看页面
        /// </summary>
        /// <param name="cvrid">券模板ID</param>
        /// <returns></returns>
        [CheckPermission(PermissionList.cv_CouponList)]
        public async Task<ActionResult> CardVoucherView(long cvrid, int cvTypeID)
        {
            ViewBag.Title = "券管理";
            ViewBag.KLHX = false;
            ViewBag.BSList = null;

            var mallList = await cmsService.GetMallBaseInfoList(0, MallID);
            ViewBag.Mall = new ContractModel.DTO.MP.Rule.MallBaseInfoModel();
            ViewBag.MallList = JsonConvert.SerializeObject(mallList);

            var shopList = await cmsService.GetShopVerifyAndHasPwd(0, MallID);
            ViewBag.ShopList = JsonConvert.SerializeObject(shopList);

            var rs = await cvrService.GetByCVRIDAndMallID(cvrid, MallID, 0);
            ViewBag.isPutIn = RuleHandle.IsPutIn(rs.Data);//此处判断是否进行投放过
            ViewBag.CVRModel = rs.Data;
            ViewBag.Data = JsonConvert.SerializeObject(rs);

            //是否为查看（true：查看）
            ViewBag.IsInfo = true;

            return View("~/Views/CardVoucher/CardVoucherEdit.cshtml");
        }
        #endregion
    }
}