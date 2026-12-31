using Mc.Content.Service.ContractModel.Sales.Params;
using Mc.Content.Service.Sales;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Content.Service.HostWeb.Controllers
{
    public class SalesController : BaseController
    {
        /// <summary>
        /// 销售数据服务初始化
        /// </summary>

        SalesService _service = new SalesService();
        /// <summary>
        /// 查询销售数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<SalesDataResponse> GetSalesDataByTime(GetSalesDataRequest request)
        {
            return await _service.GetSalesDataByTime(request);
        }
    }
}
