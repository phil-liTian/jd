using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;
using Mc.OpenPlatform.ClientApp.Code;
using Mc.OpenPlatform.ClientApp.ContractModel;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Sales.Model;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Sales.Param;
using Mc.OpenPlatform.ClientApp.Service.Sales;

namespace Mc.OpenPlatform.ClientApp.WebApi.Area.Sales.Controllers.V1
{
    /// <summary>
    /// 销售数据
    /// </summary>
    [Route("Sales/v1")]
    public class SalesController: BaseController
    {
        private SalesService saleService = new SalesService();
        [HttpPost]
        [Route("GetSalesData/ByTime")]
        public async Task<APIResponse<List<SalesDataModel>>> GetSalesDataByTime([FromBody] GetSalesDataParam param)
        {
            if (param == null || param.StartTime == null || param.EndTime == null)
            {
                return ResponseBuilder.Create<List<SalesDataModel>>(ClientCode.ParamsError);
            }
            if (param.StartTime.Value.ToString("yyyyMMdd") != param.EndTime.Value.ToString("yyyyMMdd")) {
                return ResponseBuilder.Create<List<SalesDataModel>>(ClientCode.ParamsError,"仅能查同一天内的数据");
            }
            //获取基础信息
            var basicInfo = GetBasicInfo();
            if (basicInfo == null)
                return ResponseBuilder.Create<List<SalesDataModel>>(ClientCode.BasicInfoIsNull);

            var result = await saleService.GetSalesDataByTime(basicInfo.MallID, param.StartTime, param.EndTime);

            return result;
        }
    }
}
