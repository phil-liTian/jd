using ShoppingMall.CMS.BusinessModel.Api.Pgae;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.WebSite.Core.APIClient;
using ShoppingMall.CMS.WebSite.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using ShoppingMall.CMS.BusinessModel.Custom.Request;
using ShoppingMall.CMS.BusinessModel.Custom.Response;
using ShoppingMall.CMS.WebSite.Filters;
using ShoppingMall.Enum;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.WebSite.Controllers.Custom
{
    /// <summary>
    /// 员工开单作业活动
    /// </summary>
    public class StaffLaXinActivityController : BaseController
    {
        // GET: StaffLaXinActivity
        [CheckPermission(PermissionType.JiuCustom)]
        public ActionResult Index(long mallId)
        {
            ViewBag.MallID=mallId;
            return View();
        }

        /// <summary>
        /// 活动列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.JiuCustom)]
        public JsonResult GetPageList(StaffLaXinActListRequest request) {

            var result = CMSAPIClient._client.Post<StaffLaXinActListRequest, Result<Page<StaffLaXinActivityModel>>>(CMSAPIUrlConfig.Staff_Act_List, request);
            return Json(result);
        }

        /// <summary>
        /// 参与用户列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.JiuCustom)]
        public JsonResult GetItemList(StaffLaXinActItemListRequest request) {

            var result = CMSAPIClient._client.Post<StaffLaXinActItemListRequest, Result<List<StaffLaXinActItemModel>>>(CMSAPIUrlConfig.Staff_Act_Item_List, request);
            return Json(result);
        }

        /// <summary>
        /// 获取活动配置
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        [HttpGet]
        [CheckPermission(PermissionType.JiuCustom)]
        public JsonResult GetConfig(long mallId) {

            var result = CMSAPIClient._client.Get<Result<StaffLaXinActConfigModel>>(CMSAPIUrlConfig.Staff_Act_Config + "?mallid=" + MallID);
            return Json(result,JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// 保存员工开单作业活动配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.JiuCustom)]
        public JsonResult SaveConfig(StaffLaXinActConfigRequest request) {

            var result = CMSAPIClient._client.Post<StaffLaXinActConfigRequest, Result>(CMSAPIUrlConfig.Staff_Act_Save_Config, request);
            return Json(result);
        }

        /// <summary>
        /// 导出 邀请记录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.JiuCustom)]
        public async Task<JsonResult> ExportExcel(StaffLaXinActListRequest request)
        {
            try
            {
                var result = await CMSAPIClient._client.PostAsync<StaffLaXinActListRequest, Result>(CMSAPIUrlConfig.Staff_Act_List_Export, request);
                return Json(result);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        /// <summary>
        /// 重置库存
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.JiuCustom)]
        public JsonResult ResetActStore(ResetWineActStoreRequest request)
        {
            var result = CMSAPIClient._client.Post<ResetWineActStoreRequest, Result<StaffLaXinActConfigModel>>(CMSAPIUrlConfig.Staff_Act_List_ResetActStore, request);
            return Json(result);
        }
    }
}