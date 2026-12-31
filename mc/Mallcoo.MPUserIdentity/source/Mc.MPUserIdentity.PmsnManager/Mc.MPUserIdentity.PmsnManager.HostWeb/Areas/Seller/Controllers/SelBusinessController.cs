using Mc.MPUserIdentity.Business;
using Mc.MPUserIdentity.Business.model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Xml;

namespace Mc.MPUserIdentity.PmsnManager.HostWeb.Areas.Seller.Controllers
{
    /// <summary>
    /// 选择商家数据
    /// </summary>
    public class SelBusinessController : Controller
    {
        /// <summary>
        /// 商家
        /// </summary>
        private SPShopBiz shopBiz = new SPShopBiz();

        /// <summary>
        /// 跨域
        /// </summary>
        /// <param name="filterContext"></param>
        protected override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            #region 解决跨域问题

            var request = filterContext.HttpContext.Request;
            var response = filterContext.HttpContext.Response;
            XmlNodeList NodeList = Util.CommomBLL.GetCrossDomainHosts();

            for (int i = 0; i < NodeList.Count; i++)
            {
                if (request.UrlReferrer != null && !string.IsNullOrWhiteSpace(request.UrlReferrer.Host) && request.UrlReferrer.Host.EndsWith(NodeList[i].InnerText))
                {
                    if (request.Headers.AllKeys.FirstOrDefault<string>(x => x == "Origin") != null 
                        && !string.IsNullOrWhiteSpace(request.Headers.Get("Origin")))
                    {
                        response.Headers.Add("Access-Control-Allow-Origin", request.Headers.Get("Origin"));
                    }
                    else
                    {
                        response.Headers.Add("Access-Control-Allow-Origin", request.UrlReferrer.Scheme + "://" + request.UrlReferrer.Host);
                        //response.Headers.Add("Access-Control-Allow-Origin", request.Headers["Origin"]);
                    }
                    //response.Headers.Add("Access-Control-Allow-Origin", request.Headers.Get("Origin"));
                    response.Headers.Add("Access-Control-Allow-Credentials", "true");
                    break;
                }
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
        public ActionResult Index(long? mallId,string tpstid="")
        {
            if(mallId.HasValue && mallId.Value>0)
            {
                ViewBag.SellerMallID = mallId.Value;
            }
            else
            {
                ViewBag.SellerMallID = 0;
            }
            ViewBag.TPSTID = tpstid;
            return View();
        }


        /// <summary>
        /// 通过商场ID查询商家数据
        /// </summary>
        /// <param name="mallId">商场ID</param>
        /// <param name="tpstid">类型(口碑)</param>
        /// <returns></returns>
        public JsonResult GetShopItem(long mallId, string tpstid = "")
        {
            var shopData = shopBiz.GetShopListByMallId(mallId: mallId);
            //如果类型不为空  则需查询相关类型数据
            if (!string.IsNullOrEmpty(tpstid))
            {
                ShopDataModel shopDataModel = new ShopDataModel();
                var request = new OpenPlatform.Service.ContractModel.DTO.Service.V1.ThirdParty.GetShopIDListByThirdParam();
                request.MallID = mallId;
                request.TPSTID = tpstid.ToLower();
                var response = Mc.OpenPlatform.Service.Client.APIClient.GetInstance.GetShopIDListByThird(request);
                if (response.Code == 1)
                {
                    var shopCodeList = response.Data;
                    if(shopCodeList!=null && shopCodeList.Count > 0)
                    {
                        //开放平台返回的商户数据
                        var returnShopList = shopCodeList.Select(o => o.ShopID).ToList();
                        //与当前平台对比之后存在的商户数据
                        var shopList = shopData.data.FindAll(x => returnShopList.Contains(x.ID));
                        shopDataModel.data = shopList;
                        List<ShopCommercial> commercialList = new List<ShopCommercial>();
                        //找出存在的业态列表
                        if (shopList!=null && shopList.Count > 0 && shopData.data2!=null && shopData.data2.Count>0)
                        {
                            var comercialIdList = shopList.Select(o => o.TypeID).ToList();
                            commercialList = shopData.data2.FindAll(x => comercialIdList.Contains(x.ID));
                        }
                        shopDataModel.data2 = commercialList;
                        return Json(new { data = shopDataModel });
                    }
                    else
                    {
                        return Json(new { data = shopDataModel });
                    }

                }
                else
                {
                    return Json(new { data = shopDataModel });
                }
            }
            else
            {
                return Json(new { data = shopData });
            }
        }
    }
}