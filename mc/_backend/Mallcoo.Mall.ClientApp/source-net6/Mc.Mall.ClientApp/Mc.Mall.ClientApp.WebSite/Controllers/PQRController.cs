using Mc.ClientUser.Auth.CacheClient;
using Mc.Mall.Service.ContractModel.PQRCode;
using Microsoft.AspNetCore.Mvc;

namespace Mc.Mall.ClientApp.WebSite.Controllers
{
    public class PQRController : BaseController
    {
        #region 带参二维码-链接处理
        /// <summary>
        /// 带参二维码-扫码后处理
        /// </summary>
        public async Task<ContentResult> PQRLinkDeal(PQRLinkRequest request)
        {
            var result = await Mc.Mall.Client.APIClient.GetInstance.PQRLinkDeal(request);
            return JsonResult(result);
        }
        #endregion
    }
}