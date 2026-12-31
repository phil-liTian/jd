using Mc.Content.ClientApp.Service;
using Mc.Content.ClientApp.Service.ContractModel;
using Mc.Content.ClientApp.Service.ContractModel.Common;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Content.ClientApp.WebApi.Controllers
{
    /// <summary>
    /// 公共服务
    /// </summary>
    public class CommonController : BaseApiController
    {
        #region 业务
        private CommonService commonService = new CommonService();
       /* public CommonController(CommonService commonService)
        {
            this.commonService = commonService;
        }*/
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

        #region 查询服务详情
        /// <summary>
        /// 查询服务详情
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
