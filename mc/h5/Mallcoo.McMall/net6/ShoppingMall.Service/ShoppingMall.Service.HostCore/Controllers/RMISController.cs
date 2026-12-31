using Microsoft.AspNetCore.Mvc;
using ShoppingMall.ContractModel;

namespace ShoppingMall.Service.HostCore.Controllers
{
    [Route("[controller]")]
    public class RMISController : BaseApiController
    {
        /// <summary>
        /// 昂捷商品扫描 - Hangfire轮询任务
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("ScanRMISProduct")]
        public ResponseModel ScanRMISProduct()
        {
            return RMISService.GetInstance.ScanRMISProduct();
        }
    }
}
