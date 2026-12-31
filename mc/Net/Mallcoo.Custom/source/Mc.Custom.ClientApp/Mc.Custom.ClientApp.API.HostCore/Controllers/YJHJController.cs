using Mc.Custom.ClientApp.Service;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.YJHJ;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Custom.ClientApp.API.HostCore.Controllers
{
    public class YJHJController : BaseApiController
    {
        private YJHJService yjhjService => new YJHJService();

        /// <summary>
        /// 获取开票列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<InvoiceSearchResponse> GetInvoiceList(InvoiceSearchRequest request)
        {
            var res = await yjhjService.GetInvoiceList(request);
            return res;
        }
    }
}
