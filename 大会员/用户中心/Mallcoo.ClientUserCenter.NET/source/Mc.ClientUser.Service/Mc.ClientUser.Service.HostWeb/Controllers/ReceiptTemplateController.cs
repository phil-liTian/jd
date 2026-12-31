using Mc.ClientUser.Service;
using Mc.ClientUser.Service.ContractModel;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Mc.ClientUser.Service.HostWeb.Controllers
{
    public class ReceiptTemplateController : BaseApiController
    {
        /// <summary>
        /// 批量获取指定店铺的小票模板配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ReceiptTemplateGetListResponse> GetShopReceiptTemplateList(ReceiptTemplateGetListRequest request)
        {
            return await ReceiptTemplateService.GetShopReceiptTemplateList(request);
        }
    }
}
