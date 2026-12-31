using Mc.Mobile.WebSite.Util.Filters;
using Newtonsoft.Json;
using ShoppingMall.ClientApp.Code;
using ShoppingMall.ClientApp.ServiceModel;
using ShoppingMall.Mobile.WebSite.Core;
using ShoppingMall.Mobile.WebSite.Core.APIClient;
using ShoppingMall.Mobile.WebSite.Filters;
using ShoppingMall.Mobile.WebSite.Results;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using Mc.Mobile.WebSite.Util;
using Microsoft.AspNetCore.Mvc;

namespace ShoppingMall.Mobile.WebSite.Controllers
{
    public class ProductController : BaseController
    {
        #region 商品类别
        /// <summary>
        /// 商品大类列表
        /// </summary>
        /// <returns></returns>
        public ActionResult CategoryList()
        {
            var res = ProductClient.GetCategoryList();
            if (res.Code != CodeEnum.Success)
            {
                return RedirectToAction("~/error.html");
            }
            ViewBag.CategoryList = res.Data.GetCustomerCategoryList;

            return View();
        }
        #endregion

        #region 商品列表

        /// <summary>
        /// 商场的商品列表
        /// </summary>
        /// <returns></returns>
        public ActionResult List(long? cateId, long? cateListId, long? shopID, string key, int typeId = 1, int pi = 0, int ps = 10)
        {
            ViewBag.CateID = cateId.HasValue ? cateId.Value : 0;
            ViewBag.TypeID = typeId;
            ViewBag.ShopId = shopID.HasValue ? shopID.Value : 0;
            ViewBag.Key = key;
            return View();
        }

        /// <summary>
        /// 商户的商品列表页
        /// </summary>
        /// <param name="cateId">商品分类ID</param>
        /// <param name="cateName">商品分类名称</param>
        /// <param name="typeId">排序类别</param>
        /// <param name="pNameLike">商品名关键字</param>
        /// <returns></returns>
        public ActionResult ListForShop(long? cateId, string cateName = "", int typeId = 1, string pNameLike = "")
        {
            #region 商品列表滚屏
            var resFocusPhoto = HomeClient.GetFocusPhoto(Enum.FocusPhotosType.List);
            if (resFocusPhoto.Code == CodeEnum.Success)
            {
                if (resFocusPhoto.Data != null)
                {
                    ViewBag.FocusPhotoList = resFocusPhoto.Data.PhotoInfoList;
                }
            }
            #endregion
            if (cateId.HasValue && string.IsNullOrWhiteSpace(cateName))
            {
                var resCateName = HomeClient.GetCateName(cateId.Value);
                if (resCateName.Code == CodeEnum.Success)
                {
                    ViewBag.CateName = resCateName.Data;
                }
            }
            else
            {
                ViewBag.CateName = cateName;
            }
            ViewBag.CateID = cateId.HasValue ? cateId.Value : 0;
            ViewBag.OrderType = typeId;
            ViewBag.PNameLike = pNameLike;
            return View();
        }
        #endregion

        #region 商品详情
        /// <summary>
        /// 商品详情
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public ActionResult Detail(long id)
        {
            ViewBag.ItemID = id;

            return View();
        }

        /// <summary>
        /// 获取商品详情
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public ActionResult GetDetail(long id)
        {
            #region 获取商品详情
            var response = ProductClient.GetDetail(id);
            #endregion

            #region 获取微信JSSDK配置
            int wxconfigSuccess = 0;
            IDictionary<string, string> dic_wxConfig = null;
            if (Request.IsFromWeiXin())
            {
                try
                {
                    string url = "";
                    if (HttpContext.Request.Headers.ContainsKey("Referer"))
                    {
                        url = HttpContext.Request.Headers["Referer"].ToString();
                    }

                    int index = url.IndexOf("#");
                    if (index != -1)
                    {
                        url = url.Substring(0, index);
                    }

                    dic_wxConfig = GetWxConfig_Async(url);
                }
                catch (Exception ex) { }
            }
            if (dic_wxConfig == null)
            {
                dic_wxConfig = new Dictionary<string, string>();
            }
            #endregion

            return Json(new { m = (int)response.Code, e = response.Message, d = response.Data, wxconfigSuccess = wxconfigSuccess, wxConfig = dic_wxConfig });
        }

        #endregion

        #region 提货券
        /// <summary>
        /// 获取提货券
        /// </summary>
        /// <param name="oid"></param>
        /// <returns></returns>
        [CheckLogin(businessSourceID: "3", businessSourceData: "GetCoupon")]
        public ActionResult GetCoupon(long oid)
        {
            ViewBag.MallID = MallID;
            ViewBag.oid = oid;
            return View();
        }
        #endregion

        #region 商品评价
        #region 添加商品评价
        /// <summary>
        /// 添加商品评价（视图显示）
        /// </summary>
        /// <returns></returns>
        [CheckLogin(businessSourceID: "3", businessSourceData: "CommentAdd")]
        public ActionResult CommentAdd(long orderId)
        {
            ViewBag.orderId = orderId;
            return View();
        }
        #endregion

        #region 评论展示
        /// <summary>
        /// 显示商品评价列表（视图）
        /// </summary>
        /// <param name="productID"></param>
        /// <returns></returns>
        public ActionResult CommentList(long productID)
        {
            ViewBag.productID = productID;
            return View();
        }
        #endregion
        #endregion
    }
}