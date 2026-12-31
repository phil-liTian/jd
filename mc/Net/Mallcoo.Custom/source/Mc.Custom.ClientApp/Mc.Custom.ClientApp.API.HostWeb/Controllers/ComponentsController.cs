using Mc.Custom.ClientApp.API.HostCore.Controllers;
using Mc.Custom.ClientApp.API.HostCore.Filter;
using Mc.Custom.ClientApp.Service;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.FYZHLS;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Custom.ClientApp.API.HostWeb.Controllers
{
    public class ComponentsController : BaseApiController
    {
        //定制 组件
        private ComponentsService componentsService => new ComponentsService();

        #region 获取组件内容

        /// <summary>
        /// 获取组件内容(复豫智慧零售 首页组件)
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<List<FYZHLSComponentsConfigModel>>> GetComponentsConfig(FYZHLSComponentsConfigRequest request)
        {
            return await componentsService.GetComponentsConfig(request);
        }
        #endregion


    }
}
