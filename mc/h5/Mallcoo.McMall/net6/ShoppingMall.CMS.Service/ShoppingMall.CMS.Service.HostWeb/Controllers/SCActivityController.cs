using Microsoft.AspNetCore.Mvc;
using ShoppingMall.CMS.Business;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.Service.HostWeb.Filters;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Web.Http;

namespace ShoppingMall.CMS.Service.HostWeb.Controllers
{
    /// <summary>
    /// 补差
    /// </summary>
    public class SCActivityController : BaseApiController
    {
        /// <summary>
        /// 获取列表
        /// </summary>
        [CheckPermission(PermissionType.SCActivityList)]
        [HttpPost]
        [CheckUltraVires]
        public PageResult<List<SCActivityModel>> GetList(SCActivityRequest request)
        {
            return SCActivityBusiness.GetInstance.GetList(request);
        }

        /// <summary>
        /// 保存补差活动
        /// </summary>
        [CheckPermission(PermissionType.SCActivityEdit)]
        [HttpPost]
        [CheckUltraVires]
        public Result<SCActivity> Save(SCActivity entity)
        {
            return SCActivityBusiness.GetInstance.Save(entity);
        }

        /// <summary>
        /// 补差上线
        /// </summary>
        [CheckPermission(PermissionType.SCActivityEdit)]
        [HttpPost]
        [CheckUltraVires]
        public Result Online(SCActivityOnlineRequest request)
        {
            return SCActivityBusiness.GetInstance.Online(request, CurrentUID, CurrentUName);
        }

        /// <summary>
        /// 补差下线
        /// </summary>
        [CheckPermission(PermissionType.SCActivityEdit)]
        [HttpPost]
        [CheckUltraVires]
        public Result Offline(SCActivityOfflineRequest request)
        {
            return SCActivityBusiness.GetInstance.Offline(request, CurrentUID, CurrentUName);
        }

        /// <summary>
        /// 删除
        /// </summary>
        [CheckPermission(PermissionType.SCActivityEdit)]
        [HttpPost]
        [CheckUltraVires]
        public Result Delete(SCActivityDeleteRequest request)
        {
            return SCActivityBusiness.GetInstance.Delete(request, CurrentUID, CurrentUName);
        }

        /// <summary>
        /// 获取补差活动详情
        /// </summary>
        [HttpPost]
        [CheckPermission(PermissionType.SCActivityList)]
        [CheckUltraVires]
        public Result<SCActivity> GetDetail(SCActivityGetDetailRequest request)
        {
            return SCActivityBusiness.GetInstance.GetDetail(request);
        }

        /// <summary>
        /// 查询不同RefType下的活动列表
        /// </summary>
        [HttpPost]
        [CheckPermission(PermissionType.SCActivityList)]
        [CheckUltraVires]
        public Result GetSCRefList(SCRefListRequest request)
        {
            return SCActivityBusiness.GetInstance.GetSCRefList(request);
        }

        /// <summary>
        /// 查询补差优惠项对应活动的商户列表
        /// </summary>
        [HttpPost]
        [CheckPermission(PermissionType.SCActivityList)]
        [CheckUltraVires]
        public Result GetRefShopList(SCRefShopRequest request)
        {
            return SCActivityBusiness.GetInstance.GetRefShopList(request);
        }


        /// <summary>
        /// 补差导出
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.SCActivityList)]
        [CheckUltraVires]
        public async Task<Result> Export(SCActivityRequest request)
        {
            return await SCActivityBusiness.GetInstance.Export(request, this.CurrentCMSUser, Core.WebConfig.Export_MaxCount, Core.WebConfig.UploadUrl, Core.WebConfig.UploadBaseKey);
        }
    }
}
