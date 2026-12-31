using Mc.Content.ClientApp.Service;
using Mc.Content.ClientApp.Service.ContractModel;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Content.ClientApp.WebApi.Controllers
{
    public class SalesController : BaseApiController
    {
        [HttpPost]
        public async Task<ResponseModel<List<SalesCashTypeModel>>> GetSalesCashType(GetSalesCashTypeRequest request)
        {
            var types = await SalesService.GetInstance.GetSalesCashType(request);
            return new ResponseModel<List<SalesCashTypeModel>> { Data = types };
        }

        [HttpPost]
        public async Task<ResponseModel> AddSalesData(AddSalesDataRequest request)
        {
            return await SalesService.GetInstance.AddSalesData(request);
        }

        [HttpPost]
        public async Task<ResponseModel<List<GetSalesDataModel>>> GetSalesData(GetSalesDataRequest request)
        {
            return await SalesService.GetInstance.GetSalesData(request);
        }

        [HttpPost]
        public async Task<ResponseModel<Dictionary<string, List<int>>>> GetReportedStatus(GetReportedStatusRequest request)
        {
            return await SalesService.GetInstance.GetReportedStatus(request);
        }

    }
}
