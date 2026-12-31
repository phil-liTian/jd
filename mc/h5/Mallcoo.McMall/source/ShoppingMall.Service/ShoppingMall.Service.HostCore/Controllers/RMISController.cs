using ShoppingMall.ContractModel;
using ShoppingMall.ContractModel.ShoppingService.Order;
using System.Threading.Tasks;
using System.Web.Http;
using Mc.HF.ContractModels;
using ShoppingMall.Code;

namespace ShoppingMall.Service.HostCore.Controllers
{
    public class RMISController : BaseApiController
    {
        /// <summary>
        /// 昂捷商品扫描 - Hangfire轮询任务
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("RMIS/ScanRMISProduct")]
        public ResponseModel ScanRMISProduct()
        {
            return RMISService.GetInstance.ScanRMISProduct();
        }
    }
}
