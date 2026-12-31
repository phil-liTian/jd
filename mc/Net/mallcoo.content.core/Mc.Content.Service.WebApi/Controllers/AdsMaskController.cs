using Mc.Content.Service.Advers;
using Mc.Content.Service.ContractModel.Advers.Model;
using Mc.Content.Service.ContractModel.Advers.Params;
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
    /// 遮罩广告
    /// </summary>
    public class AdsMaskController : BaseController
    {
        #region 业务
        /// <summary>
        /// 
        /// </summary>
        private static PageLocationService pageLocationService = new PageLocationService();
        #endregion

        #region 获取支持遮罩广告的页面列表
        /// <summary>
        /// 获取支持遮罩广告的页面列表
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<PageLocationListResponse> GetList(GetAdsMaskListRequest request)
        {
            return await pageLocationService.GetList(request: request);
        }
        #endregion

        #region 弹出遮罩广告
        /// <summary>
        /// 弹出遮罩广告
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<AdsMaskResponse> GetAdsMask(GetAdsMaskDetailRequest request)
        {
            return await pageLocationService.GetAdsMask(request: request);
        }
        #endregion
    }
}