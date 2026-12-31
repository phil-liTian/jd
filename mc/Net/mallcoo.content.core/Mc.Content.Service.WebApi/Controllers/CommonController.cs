using Mc.Content.Service.ContractModel;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;

namespace Mc.Content.Service.HostWeb.Controllers
{
    /// <summary>
    /// 公共服务
    /// </summary>
    public class CommonController : BaseController
    {
        #region 业务数据
        private static CommonService commonService = new CommonService();
        #endregion

        #region 获取商场的服务列表
        /// <summary>
        /// 获取商场的服务列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetMallServiceModulesResponse> GetMallServiceModules(CommonRequest request)
        {
            return await commonService.GetMallServiceModules(request);
        }
        #endregion

        #region 获取服务详细
        /// <summary>
        /// 获取服务详细
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetMallModuleItemResponse> GetMallModuleItem(GetMallModuleItemRequest request)
        {
            return await commonService.GetMallModuleItem(request);
        }
        #endregion

        #region 查询服务详情
        /// <summary>
        /// 查询服务详情【组件使用】
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<MallModuleItemResponse> GetModule(GetMallModuleItemRequest request)
        {
            return await commonService.GetModule(request);
        }
        #endregion
    }
}