using Mc.OpenPlatform.ClientApp.Code;
using Mc.OpenPlatform.ClientApp.ContractModel;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Incentive;
using Mc.OpenPlatform.ClientApp.Service.Customization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.OpenPlatform.ClientApp.WebApi.Area.Customization.Consume.Controllers.V1
{
    /// <summary>
    /// 消费-单据数据
    /// </summary>
    [Route("Customization/Consume/Bills/v1")]
    public class BillsController : BaseController
    {

        /// <summary>
        /// 获取优惠信息 今年都没有访问量，所以先不翻，by wulefu 2023-11-03
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        //[HttpPost]
        //[Route("Data/Get")]
        //public async Task<APIResponse<bool>> DataGet([FromBody]GetForJoinParam request)
        //{
        //    APIResponse<bool> response = new APIResponse<bool> { Code = (int)ClientCode.Success };
        //    if (string.IsNullOrEmpty(request.TradeSerialNo))
        //    {
        //        response.Code = (int)Code.ClientCode.ParamsError;
        //        response.Message = Code.ClientCode.ParamsError.Description();
        //        return response;
        //    }
        //    return await CustomService.GetThirdPartyDiscount(request);
        //}

        /// <summary>
        /// 核销优惠
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        //[HttpPost]
        //[Route("Data/Verify")]
        //public async Task<APIResponse<bool>> DataVerify([FromBody]UploadConsumeParam request)
        //{
        //    APIResponse<bool> response = new APIResponse<bool> { Code = (int)ClientCode.Success };
        //    if (string.IsNullOrEmpty(request.TradeSerialNo))
        //    {
        //        response.Code = (int)Code.ClientCode.ParamsError;
        //        response.Message = Code.ClientCode.ParamsError.Description();
        //        return response;
        //    }
        //    return await CustomService.VerifyThirdPartyDiscount(request);
        //}
    }
}
