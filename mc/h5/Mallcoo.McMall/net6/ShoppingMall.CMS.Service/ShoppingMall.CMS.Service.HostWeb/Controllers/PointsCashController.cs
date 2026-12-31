using Microsoft.AspNetCore.Mvc;
using ShoppingMall.CMS.Business;
using ShoppingMall.CMS.Business.PointsCash;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.DTO.PointsCash;
using ShoppingMall.CMS.BusinessModel.Request.PointsCash;
using ShoppingMall.CMS.Service.HostWeb.Filters;
using ShoppingMall.Enum;

namespace ShoppingMall.CMS.Service.HostWeb.Controllers
{
    /// <summary>
    /// 积分抵现
    /// </summary>
    public class PointsCashController : BaseApiController
    {

        /// <summary>
        /// 获取列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckUltraVires]
        [HttpPost]
        [CheckPermission(PermissionType.PointsCashList)]
        public PageResult<List<PointsCashGetListDto>> GetList(PointsCashGetListRequest request)
        {
            return PointsCashBusiness.GetInstance.GetList(request);
        }
        /// <summary>
        /// 获取详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckUltraVires]
        [HttpPost]
        [CheckPermission(PermissionType.PointsCashList)]
        public Result<PointsCashGetDto> GetInfo([FromQuery] long mallId, [FromQuery] long id)
        {
            return PointsCashBusiness.GetInstance.GetInfo(mallId, id);
        }

        /// <summary>
        /// 上架
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        [CheckUltraVires]
        [HttpPost]
        [CheckPermission(PermissionType.PointsCashEdit)]
        public Result Online([FromQuery] long mallId, [FromQuery] long id)
        {
            return PointsCashBusiness.GetInstance.ChangeOnline(mallId, id, true, CurrentUName, CurrentUID);
        }

        /// <summary>
        /// 下架
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        [CheckUltraVires]
        [HttpPost]
        [CheckPermission(PermissionType.PointsCashEdit)]
        public Result Offline([FromQuery] long mallId, [FromQuery] long id)
        {
            return PointsCashBusiness.GetInstance.ChangeOnline(mallId, id, false, CurrentUName, CurrentUID);
        }

        /// <summary>
        /// 删除
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        [CheckUltraVires]
        [HttpPost]
        [CheckPermission(PermissionType.PointsCashEdit)]
        public Result Del([FromQuery] long mallId, [FromQuery] long id)
        {
            return PointsCashBusiness.GetInstance.DelAct(mallId, id, CurrentUName, CurrentUID);
        }

        /// <summary>
        /// 保存
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        [CheckUltraVires]
        [HttpPost]
        [CheckPermission(PermissionType.PointsCashEdit)]
        public Result Save(PointsCashSaveRequest request)
        {
            return PointsCashBusiness.GetInstance.Save(request, CurrentUName, CurrentUID);
        }

        /// <summary>
        /// 调整预算
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckUltraVires]
        [HttpPost]
        [CheckPermission(PermissionType.PointsCashEdit)]
        public Result AdjustBudget(PointsCashAdjustBudgetRequest request)
        {
            return PointsCashBusiness.GetInstance.AdjustBudget(request, CurrentUName, CurrentUID);
        }


        /// <summary>
        /// 满减活动导出
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUltraVires]
        [CheckPermission(PermissionType.PointsCashEdit)]
        public async Task<Result> Export(PointsCashGetListRequest request)
        {
            return await PointsCashBusiness.GetInstance.Export(request, this.CurrentCMSUser, Core.WebConfig.Export_MaxCount, Core.WebConfig.UploadUrl, Core.WebConfig.UploadBaseKey);
        }


        /// <summary>
        /// 获取活动配置
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUltraVires]
        [CheckPermission(PermissionType.PointsCashList)]
        public Result<PointsCashConfigGetDto> GetConfig(long mallId)
        {

            return PointsCashBusiness.GetInstance.GetConfig(mallId);
        }

        [HttpPost]
        [CheckUltraVires]
        [CheckPermission(PermissionType.PointsCashEdit)]
        public Result SaveConfig(PointsCashConfigSaveRequest request)
        {
            return PointsCashBusiness.GetInstance.SaveConfig(request, CurrentUName, CurrentUID);
        }
    }
}
