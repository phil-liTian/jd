using Microsoft.AspNetCore.Mvc;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.WebSite.Core.APIClient;
using ShoppingMall.CMS.WebSite.Core;
using ShoppingMall.CMS.WebSite.Models;
using ShoppingMall.CMS.WebSite.Service;
using ShoppingMall.CMS.BusinessModel.Request.PointsCash;
using ShoppingMall.CMS.BusinessModel.DTO.PointsCash;
using ShoppingMall.CMS.WebSite.Filters;
using ShoppingMall.Enum;

namespace ShoppingMall.CMS.WebSite.Controllers
{
    /// <summary>
    /// 积分抵现
    /// </summary>
    public class PointsCashController : BaseController
    {

        [CheckPermission(PermissionType.PointsCashList)]
        public IActionResult Index()
        {
            return View();
        }

        [CheckPermission(PermissionType.PointsCashEdit)]
        public IActionResult Add()
        {
            ViewBag.Id = 0;
            ViewBag.Type = 1;
            return View("Edit");
        }

        [CheckPermission(PermissionType.PointsCashEdit)]
        public IActionResult Edit(long id)
        {
            ViewBag.Id = id;
            ViewBag.Type = 2;
            return View();
        }

        [CheckPermission(PermissionType.PointsCashList)]
        public IActionResult Detail(long id)
        {
            ViewBag.Id = id;
            ViewBag.Type = 3;
            return View("Edit");
        }


        /// <summary>
        /// 获取卡等级
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.PointsCashEdit)]
        public JsonResult GetMallCardLevel([FromQuery] long mallId)
        {
            CardLevelModel cardLevelModel = MallCardService.GetInstance.GetCardLevelByMallID(mallId);

            cardLevelModel.MallCardLevelList = cardLevelModel.MallCardLevelList ?? new List<Mc.ClientUser.Service.ContractModel.MemberCardConfigModel>();
            cardLevelModel.MemberCardConfig = cardLevelModel.MemberCardConfig ?? new Mc.MemberPro.ContractModel.Service.V1.MemberPlus.GetConfigByMallIDModel();
            return Json(cardLevelModel);
        }

        /// <summary>
        /// 获取列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public JsonResult GetList([FromBody]PointsCashGetListRequest request)
        {
            var result = CMSAPIClient._client.Post<PointsCashGetListRequest, PageResult<List<PointsCashGetListDto>>>(CMSAPIUrlConfig.PointsCash_GetList, request);
            return Json(result);
        }

        /// <summary>
        /// 获取活动
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public JsonResult GetInfo([FromQuery] long mallId, [FromQuery] long id)
        {
            string url = string.Format(CMSAPIUrlConfig.PointsCash_Get, mallId, id);
            var result = CMSAPIClient._client.Post<object, Result<PointsCashGetDto>>(url, null);
            return Json(result);
        }

        /// <summary>
        /// 活动上架
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public JsonResult Online([FromQuery] long mallId, [FromQuery] long id)
        {
            string url = string.Format(CMSAPIUrlConfig.PointsCash_Online, mallId, id);
            var result = CMSAPIClient._client.Post<object, Result>(url, null);
            return Json(result);
        }

        /// <summary>
        /// 活动下架
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public JsonResult Offline([FromQuery] long mallId, [FromQuery] long id)
        {
            string url = string.Format(CMSAPIUrlConfig.PointsCash_Offline, mallId, id);
            var result = CMSAPIClient._client.Post<object, Result>(url, null);
            return Json(result);
        }

        /// <summary>
        /// 活动删除
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public JsonResult Del([FromQuery] long mallId, [FromQuery] long id)
        {
            string url = string.Format(CMSAPIUrlConfig.PointsCash_Del, mallId, id);
            var result = CMSAPIClient._client.Post<object, Result>(url, null);
            return Json(result);
        }


        /// <summary>
        /// 活动保存
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public JsonResult Save([FromBody]PointsCashSaveRequest request)
        {
            var result = CMSAPIClient._client.Post<PointsCashSaveRequest, Result>(CMSAPIUrlConfig.PointsCash_Save, request);
            return Json(result);
        }

        /// <summary>
        /// 调整预算
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public JsonResult AdjustBudget([FromBody] PointsCashAdjustBudgetRequest request)
        {
            var result = CMSAPIClient._client.Post<PointsCashAdjustBudgetRequest, Result>(CMSAPIUrlConfig.PointsCash_AdjustBudget, request);
            return Json(result);
        }


        /// <summary>
        /// 导出
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<JsonResult> Export([FromBody] PointsCashGetListRequest request)
        {
            try
            {
                var result = await CMSAPIClient._client.PostAsync<PointsCashGetListRequest, Result>(CMSAPIUrlConfig.PointsCash_Export, request);
                return Json(result);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        /// <summary>
        /// 获取活动配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public JsonResult GetConfig([FromQuery] long mallId)
        {
            string url = string.Format(CMSAPIUrlConfig.PointsCash_GetConfig, mallId);
            var result = CMSAPIClient._client.Post<object, Result<PointsCashConfigGetDto>>(url, null);
            return Json(result);
        }



        /// <summary>
        /// 活动配置保存
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public JsonResult SaveConfig([FromBody] PointsCashConfigSaveRequest request)
        {
            var result = CMSAPIClient._client.Post<PointsCashConfigSaveRequest, Result>(CMSAPIUrlConfig.PointsCash_SaveConfig, request);
            return Json(result);
        }
    }
}
