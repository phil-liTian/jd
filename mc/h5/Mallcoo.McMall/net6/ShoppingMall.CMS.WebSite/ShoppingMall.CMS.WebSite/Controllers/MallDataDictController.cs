using ShoppingMall.CMS.BusinessModel.BatchCustom.Dto;
using ShoppingMall.CMS.BusinessModel.BatchCustom;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.WebSite.Core.APIClient;
using ShoppingMall.CMS.WebSite.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.AspNetCore.Mvc;
using ShoppingMall.CMS.BusinessModel.Request;
using ShoppingMall.Entity.Other;

namespace ShoppingMall.CMS.WebSite.Controllers
{
    /// <summary>
    /// 商场字典数据
    /// </summary>
    public class MallDataDictController : BaseController
    {
        // GET: MallDataDict
        public ActionResult Index()
        {
            ViewBag.MallID = MallID;
            return View();
        }


        /// <summary>
        /// 获取分页数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public JsonResult GetPageList(GetMallDataDictRequest request)
        {
            var result = CMSAPIClient._client.Post<GetMallDataDictRequest, PageResult<List<GetMallDataDictModel>>>(CMSAPIUrlConfig.MallDataDict_GetList, request);
            return Json(result);
        }
        

        /// <summary>
        /// 获取分页数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public JsonResult SaveData(SaveMallDataDictRequest request)
        {
            var result = CMSAPIClient._client.Post<SaveMallDataDictRequest, Result>(CMSAPIUrlConfig.MallDataDict_SaveData, request);
            return Json(result);
        }
        

        /// <summary>
        /// 获取分页数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public JsonResult UpdateDate(UpdMallDataDictRequest request)
        {
            var result = CMSAPIClient._client.Post<UpdMallDataDictRequest, Result>(CMSAPIUrlConfig.MallDataDict_UpdateDate, request);
            return Json(result);
        }

        /// <summary>
        /// 获取下拉选择数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public JsonResult GetSelectData(GetSelectDataRequest request)
        {
            var result = CMSAPIClient._client.Post<GetSelectDataRequest, Result<List<GetSelectDataModel>>>(CMSAPIUrlConfig.MallDataDict_GetSelectData, request);
            return Json(result);
        }


    }
}