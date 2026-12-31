using Mc.Incentive.ClientApp.ContractModel.DTO.V1.Lapp.Rule;
using Mc.Incentive.ClientApp.Service.Rule;
using Mc.Mobile.WebSite.Util;
using Microsoft.AspNetCore.Mvc;

namespace Mc.Incentive.ClientApp.WebSite.Controllers
{
    /// <summary>
    /// 满赠信息展示
    /// </summary>
    public class IncentiveInfoController : BaseController
    {
        /// <summary>
        /// 满赠首页
        /// </summary>
        /// <returns></returns>
        public async Task<ActionResult> Index()
        {
            var request = new GetIBRByIndexExistOneParam()
            {
                MallID = MallID
            };
            var response = await IncentiveInfoService.GetInstance.GetIBRByIndexExistOne(request);
            //有且只有一个正在进行的满赠，则直接跳转到其对应的详情页
            if (response.Code == Code.ClientCode.Success && response.Data.IsOnlyOne)
            {
                string queryString = Request.QueryString.ToString();
                if (!string.IsNullOrEmpty(queryString)) { queryString = "&" + queryString; }
                string detailUrl = string.Format("{0}{1}/IncentiveInfo/Detail?ibrID={2}{3}", Request.GetCurrentDomain(), MallID, response.Data.IBRID, queryString);
                return Redirect(detailUrl);

                //注：为了兼容在微信小程序中玩此H5页面，需要将 url 上的所有参数都带到新页面上去
                //return RedirectToAction("Detail", queryStringNV);
            }
            //连一个可以展示在首页列表的满赠都没有
            if (response.Code == Code.ClientCode.Success && response.Data.IsNone)
            {
                return GotoError("哎呦，暂时还没有满赠活动哦！", hn: "满赠", type: 1);
            }
            return View();
        }

        /// <summary>
        /// 满赠详情页
        /// </summary>
        /// <param name="ibrID">满赠基础规则主键ID</param>
        /// <returns></returns>
        [Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]
        public ActionResult Detail(long ibrID)
        {
            if (ibrID <= 0)
            {
                return GotoError("参数错误，请刷新后重试或联系系统管理员", type: 2);
            }
            ViewBag.ibrID = ibrID;
            return View();
        }
        
        /// <summary>
        /// 满赠详情参与活动的商场商户列表页
        /// </summary>
        /// <param name="ibrID">满赠基础规则主键ID</param>
        /// <returns></returns>
        [Mobile.WebSite.Util.Filters.ThirdPlatformAuthID]
        public ActionResult DetailForShopList(long ibrID)
        {
            if (ibrID <= 0)
            {
                return GotoError("参数错误，请刷新后重试或联系系统管理员", type: 2);
            }
            ViewBag.ibrID = ibrID;
            return View();
        }
    }
}