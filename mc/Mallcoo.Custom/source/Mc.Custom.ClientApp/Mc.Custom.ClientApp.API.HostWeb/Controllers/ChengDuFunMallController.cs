using Mc.Custom.ClientApp.API.HostCore.Controllers;
using Mc.Custom.ClientApp.API.HostCore.Filter;
using Mc.Custom.ClientApp.Service.ChengDuFunMall;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.ChengDuFunMall;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Custom.ClientApp.API.HostWeb.Controllers
{

    /// <summary>
    /// 
    /// </summary>
    [CheckUserToken]
    public class ChengDuFunMallController : BaseController<ChengDuFunMallService>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> BindPlateNumber(FunMallPlateNumberRequest request)
        {
            request.UserID = base.UID;
            return await GetResult(ChengDuFunMallService.BindPlateNumber, request);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> UnBindPlateNumber(FunMallPlateNumberRequest request)
        {
            request.UserID = base.UID;
            return await GetResult(ChengDuFunMallService.UnBindPlateNumber, request);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<FunMallPlateNumberResponse> QueryBindCarNums(FunMallPlateNumberRequest request)
        {
            request.UserID = base.UID;
            return await GetResult(ChengDuFunMallService.QueryBindCarNums, request);
        }
    }
}