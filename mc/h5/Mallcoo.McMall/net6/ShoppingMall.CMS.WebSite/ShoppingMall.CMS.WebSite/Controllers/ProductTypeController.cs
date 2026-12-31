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
using SkyApm.Diagnostics;

namespace ShoppingMall.CMS.WebSite.Controllers
{
    /// <summary>
    /// 商品品类
    /// </summary>
    //[Obsolete]
    //public class ProductTypeController : BaseController
    //{
    //    /// <summary>
    //    /// 首页
    //    /// </summary>
    //    /// <param name="mallID"></param>
    //    /// <returns></returns>
    //    [CheckPermission(PermissionType.ProductTypeList)]
    //    public ActionResult Index(long mallID)
    //    {
    //        return View(mallID);
    //    }

    //    /// <summary>
    //    /// 添加商品品类
    //    /// </summary>
    //    /// <param name="ids">品类ids</param>
    //    /// <param name="mallID">商品ID</param>
    //    /// <returns></returns>
    //    [CheckPermission(PermissionType.ProductTypeEdit)]
    //    [HttpPost]
    //    public ActionResult Add(string ids, long mallID)
    //    {
    //        try
    //        {
    //            if (string.IsNullOrWhiteSpace(ids))
    //            {
    //                throw new Exception("请选择商品品类");
    //            }
    //            var pars = new Dictionary<string, string>();
    //            pars.Add("ids", ids);
    //            pars.Add("mallID", mallID.ToString());
    //            var api = string.Format(CMSAPIUrlConfig.ProductTypeAddProductTypes_Post, ids, mallID);
    //            var result = CMSAPIClient._client.Get<Result>(api);
    //            if (result.Code != CodeEnum.Success)
    //            {
    //                result.Throw();
    //            }
    //            return Json(new { });
    //        }
    //        catch (Exception ex)
    //        {
    //            return Json(new { AlertMessage = ex.Message });
    //        }

    //    }

    //    /// <summary>
    //    /// 根据id查询类型信息
    //    /// </summary>
    //    /// <param name="ID"></param>
    //    /// <returns></returns>
    //    [CheckPermission(PermissionType.ProductTypeList)]
    //    public ActionResult ProductTypeBasic(long? ID)
    //    {
    //        List<dynamic> data = new List<dynamic>();
    //        long cid = ID.HasValue ? ID.Value : 0;
    //        Result<List<ProductTypeBasic>> result;
    //        var api = string.Format(CMSAPIUrlConfig.ProductTypeBasicGetSubs_Get, cid);
    //        result = CMSAPIClient._client.Get<Result<List<ProductTypeBasic>>>(api);
    //        if (result.Code == CodeEnum.Success)
    //        {
    //            foreach (var item in result.Data)
    //            {
    //                data.Add(new
    //                {
    //                    id = item.ID,
    //                    text = item.Name,
    //                    icon = "fa fa-folder icon-lg icon-state-success",
    //                    children = true,
    //                });
    //            }
    //        }
    //        else
    //        {
    //            throw result.Exception;
    //        }
    //        return Json(data);
    //    }

    //    /// <summary>
    //    /// 商场的商品品类
    //    /// </summary>
    //    /// <param name="ID"></param>
    //    /// <param name="mallID"></param>
    //    /// <returns></returns>
    //    [CheckPermission(PermissionType.ProductTypeList)]
    //    public ActionResult MyProductType(long? ID, long mallID)
    //    {
    //        var cid = ID.HasValue ? ID.Value : 0;
    //        List<dynamic> data = new List<dynamic>();
    //        Result<List<ProductType>> result;
    //        var api = string.Format(CMSAPIUrlConfig.ProductType_Get, mallID, cid);
    //        result = CMSAPIClient._client.Get<Result<List<ProductType>>>(api);
    //        if (result.Code == CodeEnum.Success)
    //        {
    //            var parentIds = result.Data.Select(r => r.ParentPositionTypeBasicID).ToList();
    //            bool IsDelete = ShoppingMall.CMS.WebSite.Util.CheckLoginUtil.IsHasPermission(ShoppingMall.Enum.PermissionType.ProductTypeDelete);
    //            foreach (var item in result.Data)
    //            {
    //                if (IsDelete)
    //                {
    //                    data.Add(new
    //                    {
    //                        id = item.PositionTypeBasicID,
    //                        text = item.Name + "<a data-toggle=\"modal\" href=\"#delete\" onclick=\"PreDelete(" + item.PositionTypeBasicID + ",'" + item.Name + "')\"><i class=\"fa  fa-trash-o\"></i></a>",
    //                        icon = "fa fa-folder icon-lg icon-state-success",
    //                        children = item.IsParent
    //                    });
    //                }
    //                else
    //                {
    //                    data.Add(new
    //                    {
    //                        id = item.PositionTypeBasicID,
    //                        text = item.Name,
    //                        icon = "fa fa-folder icon-lg icon-state-success",
    //                        children = item.IsParent
    //                    });
    //                }
    //            }
    //        }
    //        else
    //        {
    //            throw result.Exception;
    //        }
    //        return Json(data);
    //    }


    //    /// <summary>
    //    /// 删除商品品类
    //    /// </summary>
    //    /// <param name="ID"></param>
    //    /// <param name="mallID"></param>
    //    /// <returns></returns>
    //    [CheckPermission(PermissionType.ProductTypeDelete)]
    //    public ActionResult Delete(long ID, long mallID)
    //    {
    //        var api = string.Format(CMSAPIUrlConfig.ProductTypeDelete_Get, mallID, ID);
    //        var result = CMSAPIClient._client.Get<Result>(api);
    //        if (result.Code == CodeEnum.Error)
    //        {
    //            return Json(new { AlertMessage = result.Exception.Message });
    //        }
    //        return Json(new { });
    //    }
    //}
}