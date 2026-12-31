using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using MongoDB.Repository;
using MongoDB.Driver;
using Mc.Mall.MP.Repository;
using System.Xml;
using System.Threading.Tasks;
using Mc.Mall.ViewModel;

namespace Mc.Mall.MP.WebSite.Controllers
{
    public class SelBusinessController : BaseController
    {
        private ShopRepo shopRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ShopRepo>();
            }
        }

        private static string ACCESS_DOMAIN_KEY = "mallcoo.cn";

        /// <summary>
        /// 跨域
        /// </summary>
        /// <param name="filterContext"></param>
        protected override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            #region 解决跨域问题

            var request = filterContext.HttpContext.Request;
            var response = filterContext.HttpContext.Response;

            if (request.UrlReferrer != null && !string.IsNullOrWhiteSpace(request.UrlReferrer.Host) && request.UrlReferrer.Host.EndsWith(ACCESS_DOMAIN_KEY))
            {
                if (request.Headers.AllKeys.FirstOrDefault(x => x == "Origin") != null
                    && !string.IsNullOrWhiteSpace(request.Headers.Get("Origin")))
                {
                    response.Headers.Add("Access-Control-Allow-Origin", request.Headers.Get("Origin"));
                }
                else
                {
                    response.Headers.Add("Access-Control-Allow-Origin", request.UrlReferrer.Scheme + "://" + request.UrlReferrer.Host);
                }
                response.Headers.Add("Access-Control-Allow-Credentials", "true");
            }

            #endregion

            base.OnActionExecuting(filterContext);
        }

        /// <summary>
        /// 获取商户数据
        /// </summary>
        /// <param name="mallId">商场ID</param>
        /// <param name="tpstid">类型</param>
        /// <returns></returns>
        public ActionResult Index(long? mallId)
        {
            if (mallId.HasValue && mallId.Value > 0)
            {
                ViewBag.SellerMallID = mallId.Value;
            }
            else
            {
                ViewBag.SellerMallID = 0;
            }
            return View();
        }


        /// <summary>
        /// 通过商场ID查询商家数据
        /// </summary>
        /// <param name="mallId">商场ID</param>
        /// <param name="tpstid">类型(口碑)</param>
        /// <returns></returns>
        public async Task<JsonResult> GetShopItem(long mallId)
        {

            var shopData = new ShopDataModel();
            // 商场业态
            var resultList = new List<ShopCommercial>();
            //商场下商户数据
            var shopList = new List<ShopSelModel>();
            var list = await shopRepo.GetShopListAsync(mallId: mallId);
            if (list != null && list.Count > 0)
            {
                ShopCommercial commercialEn;
                ShopSelModel shopEn;
                foreach (var item in list)
                {
                    var shopCommEntity = resultList.Find(x => x.ID == item.CommercialTypeID);
                    if (shopCommEntity == null)
                    {
                        commercialEn = new ShopCommercial();
                        commercialEn.ID = item.CommercialTypeID;
                        commercialEn.Name = item.CommercialTypeName;
                        resultList.Add(commercialEn);
                    }
                    var selShop = shopList.Find(x => x.ID == item.ID);
                    if (selShop == null)
                    {
                        shopEn = new ShopSelModel();
                        shopEn.ID = item.ID;
                        shopEn.Name = item.Name;
                        shopEn.Logo = item.Logo;
                        shopEn.TypeID = item.CommercialTypeID;
                        shopList.Add(shopEn);
                    }
                }
            }
            shopData.data2 = resultList;
            shopData.data = shopList;

            return Json(new { data = shopData });

        }
    }
}