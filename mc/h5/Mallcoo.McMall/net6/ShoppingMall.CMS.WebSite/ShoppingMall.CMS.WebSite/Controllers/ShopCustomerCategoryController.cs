using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.WebSite.Core;
using ShoppingMall.CMS.WebSite.Core.APIClient;
using ShoppingMall.CMS.WebSite.Filters;
using ShoppingMall.CMS.WebSite.Models;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.AspNetCore.Mvc;
using Mc.Mall.Enum;

namespace ShoppingMall.CMS.WebSite.Controllers
{
    public class ShopCustomerCategoryController : BaseController
    {
        /// <summary>
        /// 分类首页
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionType.CustomerCategoryList)]
        public ActionResult Index()
        {
            return View();
        }


        /// <summary>
        /// 列表数据
        /// </summary>
        /// <param name="search"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.CustomerCategoryList)]
        public ActionResult CustomerCategorys(CustomerCategorySearch search)
        {
            var result = CMSAPIClient._client.Post<CustomerCategorySearch, Result<CustomerCategoryDomain>>(CMSAPIUrlConfig.CustomerCategory_Search, search);
            var model = new CustomerCategorysModel()
            {
                CustomerCategoryDomain = result.Data,
                Page = new Pager().GetJumperForAjax(search.PageIndex, search.PageSize, result.Data.CustomerCategoryCount, "CustomerCategory.getCustomerCategoryList({0})")
            };
            return View(model);
        }



        /// <summary>
        /// 新增
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionType.CustomerCategoryEdit)]
        public ActionResult Add()
        {
            return View();
        }

        /// <summary>
        /// 新增商品分组
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.CustomerCategoryEdit)]
        public ActionResult Add(CustomerCategoryModel model)
        {
            try
            {
                var entity = model.ToEntity();
                entity.Status = Status.Normal;
                Result result = CMSAPIClient._client.Post<CustomerCategory, Result>(CMSAPIUrlConfig.CustomerCategory_AddUpdate, entity);
                if (result.Code == CodeEnum.Success)
                {
                    return Json(new { });
                }
                else
                {
                    throw result.Exception;
                }
            }
            catch (Exception ex)
            {
                return Json(new { AlertMessage = ex.Message });
            }
        }

        /// <summary>
        /// 更新
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionType.CustomerCategoryEdit)]
        public ActionResult Update(long id)
        {
            var api = string.Format(CMSAPIUrlConfig.CustomerCategory_Get, id) + "?mallId=" + MallID;
            var result = CMSAPIClient._client.Get<Result<CustomerCategory>>(api);
            return View(result.Data);
        }


        /// <summary>
        /// 更新商品分组
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.CustomerCategoryEdit)]
        public ActionResult Update(CustomerCategoryModel model)
        {
            try
            {
                var entity = model.ToEntity();
                Result result = CMSAPIClient._client.Post<CustomerCategory, Result>(CMSAPIUrlConfig.CustomerCategory_AddUpdate, entity);
                if (result.Code == CodeEnum.Success)
                {
                    return Json(new { });
                }
                else
                {
                    throw result.Exception;
                }
            }
            catch (Exception ex)
            {
                return Json(new { AlertMessage = ex.Message });
            }
        }

        ///// <summary>
        ///// 删除商品分组
        ///// </summary>
        ///// <param name="ID">分类ID</param>
        ///// <returns></returns>
        //[CheckPermission(PermissionType.CustomerCategoryDelete)]
        //public ActionResult Delete(long ID)
        //{
        //    var data = new Dictionary<string, string>();
        //    data.Add("ID", ID.ToString());
        //    var result = CMSAPIClient._client.Get<Result>(CMSAPIUrlConfig.CustomerCategory_Delete, data);
        //    if (result.Code == CodeEnum.Error)
        //    {
        //        return Json(new { AlertMessage = result.Exception.Message });
        //    }
        //    return Json(new { });
        //}


        public ActionResult Detail()
        {
            return View();
        }


        /// <summary>
        /// 加载商品分类tree
        /// </summary>
        /// <returns></returns>
        //[Obsolete]
        //public JsonResult GetTree(long shopID)
        //{
        //    var search = new CustomerCategorySearch()
        //    {
        //        ShopID = shopID,
        //        PageIndex = 1,
        //        PageSize = 1000,
        //    };
        //    var result = CMSAPIClient._client.Post<CustomerCategorySearch, Result<CustomerCategoryDomain>>(CMSAPIUrlConfig.CustomerCategory_Search, search);
        //    if (result.Code == CodeEnum.Success)
        //    {
        //        var list = result.Data.CustomerCategorys.OrderByDescending(r => r.Rank).ToList();
        //        var tree = list.Select(r => new TreeData()
        //        {
        //            id = r.ID.ToString(),
        //            pareId = r.ParentID,
        //            name = r.Name,
        //            open = false,
        //            isParent = true,
        //        }).ToList();
        //        tree.Add(new TreeData { id = "0", pareId = -1, name = "商品分组", open = true, isParent = true });
        //        tree.Add(new TreeData { id = "951", pareId = 95, name = "12321321", open = false, isParent = false });


        //        return Json(new APIResult<List<TreeData>>(tree));
        //    }
        //    else
        //    {
        //        throw result.Throw();
        //    }
        //}        
    }
}