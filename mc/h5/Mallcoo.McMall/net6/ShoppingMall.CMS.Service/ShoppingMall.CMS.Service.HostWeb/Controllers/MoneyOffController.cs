using Microsoft.AspNetCore.Mvc;
using ShoppingMall.CMS.Business;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.Service.HostWeb.Filters;
using ShoppingMall.Entity;
using ShoppingMall.Enum;

namespace ShoppingMall.CMS.Service.HostWeb.Controllers
{
    /// <summary>
    ///     满减/满拆活动。
    /// </summary>
    public class MoneyOffController : BaseApiController
    {
        /// <summary>
        ///     获取满减/满拆活动列表。
        /// </summary>
        [CheckPermission(PermissionType.MoneyOffList)]
        [HttpPost]
        [CheckUltraVires]
        public Result<List<MoneyOff>, long> GetList(MoneyOffRequestModel request)
        {
            return MoneyOffBusiness.GetInstance.GetList(request);
        }

        /// <summary>
        ///     获取满减/满拆活动详情。
        /// </summary>
        [CheckPermission(PermissionType.MoneyOffList)]
        [HttpPost]
        [CheckUltraVires]
        public Result<MoneyOffGetListModel> GetDetail(MoneyOffGetDetailRequest request)
        {
            return MoneyOffBusiness.GetInstance.GetDetail(request);
        }

        /// <summary>
        ///     保存满减/满拆活动。
        /// </summary>
        [CheckPermission(PermissionType.MoneyOffEdit)]
        [HttpPost]
        [CheckUltraVires]
        public Result<MoneyOff> Save(SaveMoneyOffRequest entity)
        {
            return MoneyOffBusiness.GetInstance.Save(entity, CurrentUID, CurrentUName);
        }

        /// <summary>
        ///     满减/满拆活动上线。
        /// </summary>
        [CheckPermission(PermissionType.MoneyOffEdit)]
        [HttpPost]
        [CheckUltraVires]
        public Result Online(MoneyOffOnlineRequest request)
        {
            return MoneyOffBusiness.GetInstance.Online(request, CurrentUID, CurrentUName);
        }

        /// <summary>
        ///     满减/满拆活动下线。
        /// </summary>
        [CheckPermission(PermissionType.MoneyOffEdit)]
        [HttpPost]
        [CheckUltraVires]
        public Result Offline(MoneyOffOfflineRequest request)
        {
            return MoneyOffBusiness.GetInstance.Offline(request, CurrentUID, CurrentUName);
        }

        /// <summary>
        ///     删除。
        /// </summary>
        [CheckPermission(PermissionType.MoneyOffEdit)]
        [HttpPost]
        [CheckUltraVires]
        public Result Delete(MoneyOffDeleteRequest request)
        {
            return MoneyOffBusiness.GetInstance.Delete(request, CurrentUID, CurrentUName);
        }

        /// <summary>
        /// 满减活动导出
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.MoneyOffList)]
        [CheckUltraVires]
        public async Task<Result> Export(MoneyOffRequestModel request) {
            return await MoneyOffBusiness.GetInstance.Export(request, this.CurrentCMSUser, Core.WebConfig.Export_MaxCount, Core.WebConfig.UploadUrl, Core.WebConfig.UploadBaseKey);
        }
    }
}