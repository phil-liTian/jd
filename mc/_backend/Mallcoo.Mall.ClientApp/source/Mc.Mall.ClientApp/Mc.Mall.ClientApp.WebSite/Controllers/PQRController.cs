using Mc.Mall.Service.ContractModel.PQRCode;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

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