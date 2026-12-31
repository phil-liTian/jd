
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.Api.Pgae;
using ShoppingMall.CMS.BusinessModel.Api.Request;
using ShoppingMall.CMS.BusinessModel.Api.Response;
using ShoppingMall.CMS.WebSite.Core;
using ShoppingMall.CMS.WebSite.Core.APIClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ShoppingMall.CMS.WebSite.Controllers
{
    public class ProductModuleController : Controller
    {
        /// <summary>
        /// 允许跨域的域名
        /// </summary>
        private const string ALLOW_DOMAIN = "mallcoo.cn";

        protected override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            #region 解决跨域问题

            var request = filterContext.HttpContext.Request;
            var response = filterContext.HttpContext.Response;
            string origin = request.ServerVariables["HTTP_ORIGIN"];
            if (request.UrlReferrer != null && !string.IsNullOrWhiteSpace(request.UrlReferrer.Host) && request.UrlReferrer.Host.EndsWith(ALLOW_DOMAIN))
            {
                response.Headers.Add("Access-Control-Allow-Origin", origin);
                response.Headers.Add("Access-Control-Allow-Credentials", "true");
            }
            #endregion
            base.OnActionExecuting(filterContext);
        }
        public ActionResult List(long mallID)
        {
            ViewBag.mallID = mallID;
            //获取商场下使用积分商城的商户及其配置的商户展示配置信息列表
            var shopList = CMSAPIClient._client.Post<MallShopRequest, Result<List<MallShopResponse>>>(CMSAPIUrlConfig.MallShop_Get, new MallShopRequest { MallID = mallID });
            ViewBag.ShopList = shopList.Data;
            var channelList = CMSAPIClient._client.Post<ProductChannelRequest, Result<List<ProductChannelResponse>>>(CMSAPIUrlConfig.MallChannels_Get, new ProductChannelRequest());
            ViewBag.ChannelList = channelList.Data;
            return View();
        }

        public ActionResult ListView(MallProductRequest request)
        {

            var productList = CMSAPIClient._client.Post<MallProductRequest, Result<Page<ProductListByMallIdResponse>>>(CMSAPIUrlConfig.MallProductList_Get, request);
            var pager = new Pager().GetJumperForAjax(request.PageIndex, request.PageSize, (int)productList.Data.Count, "getList({0})");
            ViewBag.pager = pager;

            return View(productList.Data.Data);
        }




    }
}