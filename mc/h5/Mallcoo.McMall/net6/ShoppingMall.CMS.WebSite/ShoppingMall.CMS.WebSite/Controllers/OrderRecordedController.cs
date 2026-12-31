using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.WebSite.Core;
using ShoppingMall.CMS.WebSite.Core.APIClient;
using ShoppingMall.CMS.WebSite.Models;
using ShoppingMall.Entity.Inventory;
using ShoppingMall.OpenEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.AspNetCore.Mvc;

namespace ShoppingMall.CMS.WebSite.Controllers
{
    //[Obsolete]
    //public class OrderRecordedController : BaseController
    //{
    //    #region 海信电商订单推送专用
    //    /// <summary>
    //    /// 
    //    /// </summary>
    //    /// <returns></returns>
    //    public ActionResult Index()
    //    {
    //        return View();
    //    }

    //    [HttpPost]
    //    public ActionResult OrderRecordedList(PostSalesSearch search)
    //    {
    //        try
    //        {
    //            OrderRecordedModel orModel = new OrderRecordedModel();
    //            var result = CMSAPIClient._client.Post<PostSalesSearch, Result<List<OrderRecorded>, long>>(CMSAPIUrlConfig.OrListBySearch, search);
    //            orModel.OrderRecordedList = result.Data;
    //            orModel.Page = new Pager().GetJumperForAjax(search.PageIndex, search.PageSize, (int)result.Data2, "Search({0})");
    //            return View(orModel);
    //        }
    //        catch (Exception ex)
    //        {
    //            return Json(new { AlertMessage = ex.Message });
    //        }
    //    }

    //    public ActionResult Send()
    //    {
    //        try
    //        {
    //            var api = string.Format(CMSAPIUrlConfig.OrderRecorded_Send);
    //            //var result = CMSAPIClient._client.Post<Result>(api, null);
    //            var result = CMSAPIClient._client.Post<Raven.Rpc.IContractModel.RequestModel, Result>(api, CMSAPIClient.RequestModel);
    //            if (result.Code == CodeEnum.Success)
    //            {
    //                return Json(new { });
    //            }
    //            else
    //            {
    //                throw result.Exception;
    //            }
    //        }
    //        catch (Exception ex)
    //        {
    //            return Json(new { AlertMessage = ex.Message });
    //        }
    //    }

    //    public ActionResult SendSingle(string id)
    //    {
    //        try
    //        {
    //            var api = string.Format(CMSAPIUrlConfig.OrderRecorded_SendSingle, id);
    //            //var result = CMSAPIClient._client.Post<Result>(api, null);
    //            var result = CMSAPIClient._client.Post<Raven.Rpc.IContractModel.RequestModel, Result>(api, CMSAPIClient.RequestModel);
    //            if (result.Code == CodeEnum.Success)
    //            {
    //                return Json(new { });
    //            }
    //            else
    //            {
    //                throw result.Exception;
    //            }
    //        }
    //        catch (Exception ex)
    //        {
    //            return Json(new { AlertMessage = ex.Message });
    //        }
    //    }

    //    #endregion

    //    #region 良食局 销售单推送专用
    //    public ActionResult Index_lsj()
    //    {
    //        return View();
    //    }

    //    public ActionResult PostSalesList(PostSalesSearch search)
    //    {
    //        try
    //        {
    //            PostSalesTaskModel psModel = new PostSalesTaskModel();
    //            var result = CMSAPIClient._client.Post<PostSalesSearch, Result<List<PostSalesTask>, long>>(CMSAPIUrlConfig.OrListBySearch_lsj, search);
    //            psModel.PostSalesTaskList = result.Data;
    //            psModel.Page = new Pager().GetJumperForAjax(search.PageIndex, search.PageSize, (int)result.Data2, "Search({0})");
    //            return View(psModel);
    //        }
    //        catch (Exception ex)
    //        {
    //            return Json(new { AlertMessage = ex.Message });
    //        }
    //    }

    //    public ActionResult SendSingle_lsj(string id)
    //    {
    //        try
    //        {
    //            var api = string.Format(CMSAPIUrlConfig.OrderRecorded_SendSingle_lsj, id);
    //            var result = CMSAPIClient._client.Post<Raven.Rpc.IContractModel.RequestModel, Result>(api, CMSAPIClient.RequestModel);
    //            if (result.Code == CodeEnum.Success)
    //            {
    //                return Json(new { });
    //            }
    //            else
    //            {
    //                throw result.Exception;
    //            }
    //        }
    //        catch (Exception ex)
    //        {
    //            return Json(new { AlertMessage = ex.Message });
    //        }
    //    }
    //    #endregion
    //}
}