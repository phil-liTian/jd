using ShoppingMall.CMS.Business.BatchCustom;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.BatchCustom.Dto;
using ShoppingMall.CMS.BusinessModel.BatchCustom.Request;
using ShoppingMall.CMS.Service.HostWeb.Filters;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace ShoppingMall.CMS.Service.HostWeb.Controllers.BatchCustom
{
    /// <summary>
    /// 批量定制配置
    /// </summary>
    public class BatchCustomConfigController : BaseApiController
    {

        /// <summary>
        /// 获取批量定制配置
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.BatchCustomOrderConfig)]
        public Result<GetBCustomConfigDto> Config(long mallId) {
            return BatchCustomConfigBusiness.GetInstance.GetConfig(mallId);
        }

        /// <summary>
        /// 保存批量定制配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.BatchCustomOrderConfig)]
        public Result SaveConfig(SaveBCustomConfigRequest request) {
            return BatchCustomConfigBusiness.GetInstance.SaveConfig(request,CurrentCMSUser);
        }
    }
}
