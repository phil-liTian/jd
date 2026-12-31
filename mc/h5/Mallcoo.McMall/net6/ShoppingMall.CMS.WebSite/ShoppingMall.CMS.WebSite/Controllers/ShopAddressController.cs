using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.WebSite.Core;
using ShoppingMall.CMS.WebSite.Core.APIClient;
using ShoppingMall.CMS.WebSite.Filters;
using ShoppingMall.Entity.Other;
using ShoppingMall.Entity.Store;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.AspNetCore.Mvc;
using Mc.Mall.Enum;

namespace ShoppingMall.CMS.WebSite.Controllers
{
    public class ShopAddressController : BaseController
    {
        /// <summary>
        /// 商户地址首页
        /// </summary>
        /// <returns></returns>
        [CheckPermission(PermissionType.ShopBaseConfigEdit)]
        public ActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// 商户地址库查询
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.ShopBaseConfigEdit)]
        public ActionResult ListView(ShopAddressSearch model)
        {

            var result = CMSAPIClient._client.Post<ShopAddressSearch, Result<ShopAddressDomain>>(CMSAPIUrlConfig.ShopAddress_Search, model);
            if (result.Code == CodeEnum.Error)
            {
                return Json(new { success = false, err = "查询失败" });
            }
            else
            {
                var pager = new Pager().GetJumperForAjax(model.PageIndex, model.PageSize, result.Data.Count, "getList({0})");
                
                ViewBag.pager = pager;
                return View(result.Data);
            }
        }

        /// <summary>
        /// 商户地址库更新
        /// </summary>
        /// <param name="ID"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.ShopBaseConfigEdit)]
        public ActionResult Edit(long shopId,long id = 0)
        {
            var model = new ShopAddress() { MallID = MallID, ShopID = ShopID };

            var regionDomoin = CMSAPIClient.GetRegion();
            ViewBag.Shens = regionDomoin.Data.Shens;
            if (id > 0)
            {
                try
                {
                    var result = CMSAPIClient._client.Get<Result<ShopAddress>>(string.Format(CMSAPIUrlConfig.ShopAddress_Get+"?mallId="+ MallID, id));
                    if (result.Code != CodeEnum.Success)
                    {
                        throw result.Exception;
                    }
                    model = result.Data;
                   

                }
                catch (Exception ex)
                {

                    return Json(new { AlertMessage = ex.Message });
                }
            }

            return View(model);
        }

        /// <summary>
        /// 保存商户地址
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.ShopBaseConfigEdit)]
        public ActionResult Save(ShopAddress model)
        {
            try
            {
                model.Status = Status.Normal;
                var result = CMSAPIClient._client.Post<ShopAddress, Result<long>>(CMSAPIUrlConfig.ShopAddress_Save, model);
                if (result.Code == CodeEnum.Success)
                {
                    return Json(new { success = true, id = result.Data });
                }
                else
                {
                    return Json(new { success = false, err = result.Message });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, err = ex.Message });
            }
        }

        /// <summary>
        /// 获取商户地址接口
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="shopID"></param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult GetShopAddressList(long mallID,long shopID)
        {
            var model = new ShopAddressSearch() {
                MallID= mallID,
                ShopID= shopID,
                PageSize=100//最多取100个
            };

            var result = CMSAPIClient._client.Post<ShopAddressSearch, Result<ShopAddressDomain>>(CMSAPIUrlConfig.ShopAddress_Search, model);

            if (result.Code == CodeEnum.Success)
            {
                return Json(new
                {
                    total = result.Data.Count,
                    shopAddressList = result.Data.ShopAddressList
                });
            }
            else
            {
                throw result.Throw();
            }
        }


        #region 集团层

        [CheckGroup]
        [CheckPermission(PermissionType.GroupBaseConfig)]
        public ActionResult GroupIndex()
        {
            return View("Index");
        }

        [CheckGroup]
        [CheckPermission(PermissionType.GroupBaseConfig)]
        public ActionResult GroupListView(ShopAddressSearch model)
        {

            var result = CMSAPIClient._client.Post<ShopAddressSearch, Result<ShopAddressDomain>>(CMSAPIUrlConfig.Group_ShopAddress_Search, model);
            if (result.Code == CodeEnum.Error)
            {
                return Json(new { success = false, err = "查询失败" });
            }
            else
            {
                var pager = new Pager().GetJumperForAjax(model.PageIndex, model.PageSize, result.Data.Count, "getList({0})");

                ViewBag.pager = pager;
                return View("ListView", result.Data);
            }
        }


        [CheckGroup]
        [CheckPermission(PermissionType.GroupBaseConfig)]
        public ActionResult GroupEdit(long mgroupId, long id = 0)
        {
            var model = new ShopAddress() { MallID = MallID, ShopID = ShopID };

            var regionDomoin = CMSAPIClient.GetRegion();
            ViewBag.Shens = regionDomoin.Data.Shens;
            if (id > 0)
            {
                try
                {
                    var result = CMSAPIClient._client.Get<Result<ShopAddress>>(string.Format(CMSAPIUrlConfig.Group_ShopAddress_Get + "?groupId=" + GroupID, id));
                    if (result.Code != CodeEnum.Success)
                    {
                        throw result.Exception;
                    }
                    model = result.Data;


                }
                catch (Exception ex)
                {

                    return Json(new { AlertMessage = ex.Message });
                }
            }

            return View("Edit",model);
        }

        [HttpPost]
        [CheckGroup]
        [CheckPermission(PermissionType.GroupBaseConfig)]
        public ActionResult SaveForGroup(ShopAddress model)
        {
            try
            {
                model.Status = Status.Normal;
                var result = CMSAPIClient._client.Post<ShopAddress, Result<long>>(CMSAPIUrlConfig.Group_ShopAddress_Save, model);
                if (result.Code == CodeEnum.Success)
                {
                    return Json(new { success = true, id = result.Data });
                }
                else
                {
                    return Json(new { success = false, err = result.Message });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, err = ex.Message });
            }
        }

        /// <summary>
        /// 获取商户地址接口
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="shopID"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckGroup]
        [CheckPermission(PermissionType.GroupBaseConfig)]
        public ActionResult GetShopAddressListForGroup(long mgroupId)
        {
            var model = new ShopAddressSearch()
            {
                MallID = 0,
                ShopID = 0,
                GroupID= mgroupId,
                PageSize = 100//最多取100个
            };

            var result = CMSAPIClient._client.Post<ShopAddressSearch, Result<ShopAddressDomain>>(CMSAPIUrlConfig.Group_ShopAddress_Search, model);

            if (result.Code == CodeEnum.Success)
            {
                return Json(new
                {
                    total = result.Data.Count,
                    shopAddressList = result.Data.ShopAddressList
                });
            }
            else
            {
                throw result.Throw();
            }
        }


        #endregion
    }
}