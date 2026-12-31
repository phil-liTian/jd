using Newtonsoft.Json;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.WebSite.Core;
using ShoppingMall.CMS.WebSite.Core.APIClient;
using ShoppingMall.CMS.WebSite.Filters;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.AspNetCore.Mvc;

namespace ShoppingMall.CMS.WebSite.Controllers
{
    /// <summary>
    /// 首页滚屏
    /// </summary>
    public class TemplateController : BaseController
    {
        /// <summary>
        /// 首页
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionType.FocusPhotosList)]
        public ActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// APP滚屏
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionType.FocusPhotosList)]
        public ActionResult FocusPhotosEdit()
        {
            ViewBag.Type = FocusPhotosType.Index;
            var search = new FocusPhotosSearch()
            {
                MallID = this.MallID,
                FocusPhotosType = FocusPhotosType.Index,
            };
            var retFlag = CMSAPIClient._client.Post<FocusPhotosSearch, Result<FocusPhotosCategory>>(CMSAPIUrlConfig.FocusPhotos_Search, search);
            if (retFlag.Code == CodeEnum.Success)
            {
                var focusPhotosCategory = retFlag.Data;
                var focusPhotos = focusPhotosCategory.FocusPhotoEntity;
                if (focusPhotos != null && focusPhotos.PhotoInfoList != null)
                {
                    //权重排序
                    focusPhotos.PhotoInfoList = focusPhotos.PhotoInfoList.OrderByDescending(x => x.Rank).ToList();
                }
                ViewBag.FocusPhotos = focusPhotos;
                ViewBag.customerCatoryList = focusPhotosCategory.CustomerCategoryList;
                return View();
            }
            return RedirectError();
        }


        /// <summary>
        /// 搜索页推荐位
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionType.FocusPhotosList)]
        public ActionResult SearchPhotosEdit()
        {
            ViewBag.Type = FocusPhotosType.Search;
            var search = new FocusPhotosSearch()
            {
                MallID = this.MallID,
                FocusPhotosType = FocusPhotosType.Search,
            };
            var retFlag = CMSAPIClient._client.Post<FocusPhotosSearch, Result<FocusPhotosCategory>>(CMSAPIUrlConfig.FocusPhotos_Search, search);
            if (retFlag.Code == CodeEnum.Success)
            {
                var focusPhotosCategory = retFlag.Data;
                var focusPhotos = focusPhotosCategory.FocusPhotoEntity;
                if (focusPhotos != null && focusPhotos.PhotoInfoList != null)
                {
                    //权重排序
                    focusPhotos.PhotoInfoList = focusPhotos.PhotoInfoList.OrderByDescending(x => x.Rank).ToList();
                }
                ViewBag.FocusPhotos = focusPhotos;
                ViewBag.customerCatoryList = focusPhotosCategory.CustomerCategoryList;
                return View("FocusPhotosEdit");
            }
            return RedirectError();
        }

        /// <summary>
        /// 获取商家商品信息
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="shopID"></param>
        /// <param name="type"></param>
        /// <param name="keyword"></param>
        /// <param name="jsFunc"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public ActionResult ActivityListView(long mallId, long shopID, int type, string keyword, string jsFunc, int pageIndex = 1, int pageSize = 10)
        {
            //获取商家商品信息
            var focusUrl = string.Format(CMSAPIUrlConfig.ProductGetList_Get, mallId, shopID, keyword, PhotoType.ProductPhoto, true, pageIndex, pageSize);
            var retFlag = CMSAPIClient._client.Get<Result<ProductDomain>>(focusUrl);
            if (retFlag.Code == CodeEnum.Success)
            {
                var productList = retFlag.Data.Products;
                ViewBag.ItemList = productList;
                int count = retFlag.Data.ProductCount;
                ViewBag.photoList = retFlag.Data.PhotoUrls;
                var pager = new Pager().GetJumperForAjax(pageIndex, pageSize, (int)count, jsFunc + "({0})");
                ViewBag.pager = pager;

            }

            return View();
        }

        /// <summary>
        /// 提交新增或修改数据
        /// </summary>
        /// <param name="postData"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.FocusPhotosEdit)]
        public ActionResult DoFocusPhotosEdit(string postData)
        {
            var flag = false;
            var err = "";
            try
            {
                if (!string.IsNullOrEmpty(postData))
                {
                    var model = JsonConvert.DeserializeObject<FocusPhotos>(System.Net.WebUtility.HtmlDecode(postData), settings);

                    if (model.ID > 0)
                    {
                        var focusUrl = string.Format(CMSAPIUrlConfig.FocusPhotos_ID_Get, model.ID) + "&mallId=" + model.MallID;
                        var retFlag = CMSAPIClient._client.Get<Result<FocusPhotos>>(focusUrl);
                        if (retFlag.Code == CodeEnum.Success)
                        {
                            var focusPhotos = retFlag.Data;
                            focusPhotos.PhotoInfoList = model.PhotoInfoList;
                            var retFocus = CMSAPIClient._client.Post<FocusPhotos, Result<bool>>(CMSAPIUrlConfig.FocusPhotos_Update_Post, focusPhotos);
                            if (retFocus.Code == CodeEnum.Success)
                            {
                                flag = true;
                            }
                            else
                            {
                                err = "修改失败";
                            }
                        }
                        else
                        {
                            err = "查询首页滚屏数据失败";
                        }
                    }
                    else
                    {
                        var retFocus = CMSAPIClient._client.Post<FocusPhotos, Result<bool>>(CMSAPIUrlConfig.FocusPhotos_Add_Post, model);
                        if (retFocus.Code == CodeEnum.Success)
                        {
                            flag = true;
                        }
                        else
                        {
                            err = "新增失败";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = flag, err = ex.Message });
            }

            return Json(new { success = flag, err = err });
        }

    }
}