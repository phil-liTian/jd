using Mc.Coupon.Weixin.MP.Service;
using Mc.Coupon.Weixin.MP.WebSite.Filters;
using Mc.Coupon.Weixin.MP.WebSite.Util;
using Mc.Coupon.Weixin.WebApi.ContractModel.V1.Stocks;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using Mc.Coupon.Weixin.WebApi.Code;
using Newtonsoft.Json;

namespace Mc.Coupon.Weixin.MP.WebSite.Controllers
{
    public class CardVoucherRuleController : BaseController
    {
        CardVoucherRuleService ruleService = new CardVoucherRuleService();
        OccupyOrderService occupyService = new OccupyOrderService();

        //券规则列表页
        [CheckPermission(PermissionList.RuleList)]
        public ActionResult List()
        {
            return View();
        }
        /// <summary>
        /// 券规则列表查询
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.RuleList)]
        public async Task<ActionResult> ListView(long mallId, string ruleID, string ruleNo, string ruleName, int? stockStatus, int pageIndex = 1, int pageSize = 10, string jsFunc = "")
        {
            if (mallId <= 0)
            {
                //没有mallid返回一个空结果
                var noneResult = await ruleService.GetNoneResponse();
                noneResult.Page = new Util.Pager().GetJumperForAjax(pageIndex, pageSize, 0, jsFunc + "({0})");
                return View(noneResult);
            }
            else
            {

                var mallList = new List<long> { mallId };
                var result = await ruleService.GetRuleListAsync(mallList, mallId, ruleID, ruleNo, ruleName, stockStatus, pageIndex, pageSize);
                result.Data.ForEach(x =>
                {
                    x.CardVoucherPutInChannelURL = GoToCardVoucherPutInChannel(x.MallID, x.ID);
                });
                result.Page = new Util.Pager().GetJumperForAjax(pageIndex, pageSize, (int)result.Count, jsFunc + "({0})");
                return View(result);
            }
        }

        //券规则列表页
        [CheckPermission(PermissionList.RuleOptionList)]
        public ActionResult OptionList()
        {
            //当前用户是否具有同步所有数据的权限
            ViewBag.SyncAll = MPUserIdentity.AuthService.Client.AuthAPIClient.GetInstance.HavePermission(PermissionList.SyncAllData.ToString());
            return View();
        }
        /// <summary>
        /// 券规则列表查询
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionList.RuleOptionList)]
        public async Task<ActionResult> OptionListView(long mallId, string ruleID, string ruleNo, string ruleName, int? stockStatus, int pageIndex = 1, int pageSize = 10, string jsFunc = "")
        {
            #region 每次查询同步最新的券批次
            try
            {
                await Mc.Coupon.Weixin.WebApi.Client.V1.WxCouponAPIClient.GetInstance.AsyncStockList(
                                     new AsyncStocksParam
                                     {
                                         CreateStartTime = DateTime.Now.AddHours(-24),
                                         CreateEndTime = DateTime.Now
                                     }
                            );
            }
            catch
            {

            }
            #endregion

            //当前用户是否具有操作列的权限
            ViewBag.CanOption = MPUserIdentity.AuthService.Client.AuthAPIClient.GetInstance.HavePermission(PermissionList.RuleOption.ToString());

            var result = await ruleService.GetRuleListAsync(null, mallId, ruleID, ruleNo, ruleName, stockStatus, pageIndex, pageSize);
            result.Page = new Util.Pager().GetJumperForAjax(pageIndex, pageSize, (int)result.Count, jsFunc + "({0})");
            return View(result);
        }
        /// <summary>
        /// 券模板绑定商场
        /// </summary>
        /// <param name="id">券模板id</param>
        /// <param name="mallId">商场id</param>
        /// <param name="mallName">商场名称</param>
        /// <returns></returns>
        [CheckPermission(PermissionList.RuleOptionList)]
        public async Task<JsonResult> BindMall(long id, long mallId, string mallName)
        {
            var rule = await ruleService.GetRuleById(id);
            if (rule == null || rule.StockStatus == Enum.WxCoupon.WxStockStatus.audit || rule.StockStatus == Enum.WxCoupon.WxStockStatus.unactivated)
            {
                //未激活和待审核的券规则不绑定
                return Json(new { success = false, message = "当前券批次无法绑定商场" });
            }

            //清结算订单绑定商场并分组
            var occupyOrderResult = await occupyService.BindMall(id, mallId, Identity.CMSUser.ID, Identity.CMSUser.Name);
            if (occupyOrderResult.Code == Code.MPCode.Fail)
            {
                return Json(new { success = false, message = occupyOrderResult.Message });
            }
            //清结算订单调用
            var settlementResult = await occupyService.SettlementRequest(id, mallId, WebConfig.ServerMchid, Identity.CMSUser.ID, Identity.CMSUser.Name);
            if (settlementResult.Code == Code.MPCode.Fail)
            {
                return Json(new { success = false, message = settlementResult.Message });
            }
            //券模板绑定商场
            var ruleResult = await ruleService.BindMall(id, mallId, mallName, Identity.CMSUser.ID, Identity.CMSUser.Name);
            if (ruleResult.Code == Code.MPCode.Fail)
            {
                return Json(new { success = false, message = ruleResult.Message });
            }

            //同步这张券信息
            await Mc.Coupon.Weixin.WebApi.Client.V1.WxCouponAPIClient.GetInstance.AsyncStockList(
              new AsyncStocksParam { StockId = rule.RuleNo });

            //同步商户
            var asyncShopResult = await Mc.Coupon.Weixin.WebApi.Client.V1.WxCouponAPIClient.GetInstance.AsyncStockJoinShop(
                new AsyncStockJoinShopParam { MallID = mallId, StockID = rule.RuleNo });
            if (asyncShopResult.Code == APIClientCode.Failure)
            {
                //商户同步失败也返回成功，不影响主逻辑
                return Json(new { success = true, message = ruleResult.Message });
            }



            return Json(new { success = true });

        }

        /// <summary>
        /// 同步商户
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.RuleOptionList)]
        public async Task<JsonResult> SyncData(long mallId, string stockId)
        {
            //同步这张券信息
            await Mc.Coupon.Weixin.WebApi.Client.V1.WxCouponAPIClient.GetInstance.AsyncStockList(
              new AsyncStocksParam { StockId = stockId });

            //绑定商户
            var resultAsync = await Mc.Coupon.Weixin.WebApi.Client.V1.WxCouponAPIClient.GetInstance.AsyncStockJoinShop(
                new AsyncStockJoinShopParam { MallID = mallId, StockID = stockId });

            if (resultAsync.Code == APIClientCode.Success)
            {
                return Json(new { success = true });
            }
            else
            {
                return Json(new { success = false, message = resultAsync.Message });
            }

        }

        /// <summary>
        /// 同步所有数据
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [CheckPermission(PermissionList.SyncAllData)]
        public async Task<JsonResult> SyncAll()
        {
            try
            {
                //同步券
                var resultAsync = await Mc.Coupon.Weixin.WebApi.Client.V1.WxCouponAPIClient.GetInstance.AsyncStockList(new AsyncStocksParam());
                //同步商场
                var resultShopAsync = await Mc.Coupon.Weixin.WebApi.Client.V1.WxCouponAPIClient.GetInstance.AsyncStockJoinShop(new AsyncStockJoinShopParam());
                if (resultAsync.Code == APIClientCode.Success)
                {
                    return Json(new { success = true });
                }
                else
                {
                    return Json(new { success = false, message = resultAsync.Message });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = JsonConvert.SerializeObject(ex) });
            }
        }
        /// <summary>
        /// 跳转到券中心投放列表
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="ruleId"></param>
        private string GoToCardVoucherPutInChannel(long mallId, long ruleId)
        {
            var url = WebConfig.SiteDomain_CouponMP + string.Format("CardVoucher/CardVoucherPutInChannel?mallID={0}&groupID=1&PlatformType=3&ruleid={1}", mallId, ruleId);
            return url;
        }

    }
}