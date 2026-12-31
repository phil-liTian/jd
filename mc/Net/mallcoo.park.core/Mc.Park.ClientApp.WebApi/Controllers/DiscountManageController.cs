using Mc.Mall.Code;
using Mc.Park.Service.ContractModel;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Park.ClientApp.WebApi.Controllers
{
    /// <summary>
    /// 优惠管理
    /// </summary>
    public class DiscountManageController : BaseApiController
    {
        /// <summary>
        /// 发放立减优惠
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GrantReductionResponse> GrantReduction(GrantReductionRequest request)
        {
            GrantReductionResponse result = new GrantReductionResponse();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            if (request.UID == 0)
            {
                request.UID = UID;
            }
            result = await discountManageService.GrantReduction(request.MallID, request.UID, request.UUID);
            return result;
        }

        
    }
}
