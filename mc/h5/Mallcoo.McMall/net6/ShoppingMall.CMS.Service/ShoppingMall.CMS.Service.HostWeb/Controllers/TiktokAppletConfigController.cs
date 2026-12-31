using Microsoft.AspNetCore.Mvc;
using ShoppingMall.CMS.Business;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.Service.HostWeb.Filters;
using ShoppingMall.Entity;
using ShoppingMall.Enum;

namespace ShoppingMall.CMS.Service.HostWeb.Controllers
{
    /// <summary>
    /// 抖音配置
    /// </summary>
    public class TiktokAppletConfigController : BaseApiController
    {
        /// <summary>
        /// 保存配置
        /// </summary>
        /// <param name="config"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.TiktokProduct)]
        [CheckUltraVires]
        public Result SaveConfig(TiktokAppletConfig config)
        {
            return TiktokAppletConfigBusiness.GetInstance.SaveConfig(config, CurrentCMSUser);
        }

        /// <summary>
        /// 获取配置
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        [HttpGet]
        [CheckPermission(PermissionType.TiktokProduct)]
        [CheckUltraVires]
        public Result<TiktokAppletConfig> GetOne(long mallId)
        {
            return TiktokAppletConfigBusiness.GetInstance.GetOne(mallId);
        }

        /// <summary>
        ///刷查询任务数据接口
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        [HttpGet]
        [CheckPermission(PermissionType.DevelopOperate)]
        public string UpdateQueryTask(string orderId)
        {
            TiktokAppletConfigBusiness.GetInstance.UpdateQueryTask(orderId);
            return "OK";
        }


        /// <summary>
        /// 账号删除（仅开发人员使用）
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        [HttpGet]
        [CheckPermission(PermissionType.DevelopOperate)]
        public string DeleteConfig(long mallId)
        {
            return TiktokAppletConfigBusiness.GetInstance.DeleteConfig(mallId);
        }


        /// <summary>
        /// 更新版本
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        [HttpGet]
        [CheckPermission(PermissionType.DevelopOperate)]
        public string UpdateVersion(long mallId,int version)
        {
            return TiktokAppletConfigBusiness.GetInstance.UpdateVersion(mallId, version);
        }
    }
}
