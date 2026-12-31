using Mc.Custom.ClientApp.API.HostCore.Controllers;
using Mc.Custom.ClientApp.API.HostCore.Filter;
using Mc.Custom.ClientApp.Service.ContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Threading.Tasks;
using Mc.Custom.ClientApp.Service;
using Mc.Custom.ClientApp.Service.ContractModel.DianZiYan;

namespace Mc.Custom.ClientApp.API.HostWeb.Controllers
{
    /// <summary>
    /// 电子烟
    /// </summary>
    public class ElectronicCigaretteController : BaseApiController
    {
        #region 电子烟
        /// <summary>
        /// 上传图片
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel> UploadForeverImage(ECigaretteConfigRequest request)
        {
            return await ElectronicCigaretteService.UploadForeverImage(request);
        }

        /// <summary>
        /// 查询商场商户客服图片
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<ECShopListResponse> GetShopList(ECigaretteShopListRequest request)
        {
            return await ElectronicCigaretteService.GetShopList(request);
        }


        /// <summary>
        /// OPService 通知 发送消息接口
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel> SendCustomNews(SendCustomNewsRequest request)
        {
            return await ElectronicCigaretteService.SendCustomNews(request);
        }


        #endregion 
    }
}
