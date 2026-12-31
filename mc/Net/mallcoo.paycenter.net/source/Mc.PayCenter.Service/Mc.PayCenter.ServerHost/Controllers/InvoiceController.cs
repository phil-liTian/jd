using Mc.PayCenter.IService;
using Mc.PayCenter.Protocol;
using Mc.PayCenter.Util;
using Microsoft.AspNetCore.Mvc;

namespace Mc.PayCenter.ServerHost.Controllers
{

    [Route("[controller]/[action]")]
    public class InvoiceController : ApiControllerBase
    {
        readonly IInvoiceService _invoiceService;

        public InvoiceController(Microsoft.Extensions.DependencyInjection.IServiceCollection _services)
        {
            _invoiceService = ObjectFactory.GetInstance<IInvoiceService>(_services);
        }


        /// <summary>
        /// 查询店铺手续费信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<PayResponse<ShopChargeInfoQueryResult>> ShopChargeInfoQuery(ShopChargeInfoRequest request)
        {
            return await _invoiceService.ShopInvoiceInfoQuery(request);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<PayResponse<CreateInvoiceOrderResult>> CreateInvoiceOrder(CreateInvoiceOrderRequest request)
        {
            return await _invoiceService.CreateInvoiceOrder(request);
        }
    }
}
