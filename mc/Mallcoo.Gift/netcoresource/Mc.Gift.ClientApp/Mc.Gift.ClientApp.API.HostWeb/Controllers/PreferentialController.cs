using Mc.Gift.ClientApp.API.HostCore.Controllers;
using Mc.Gift.ClientApp.Service;
using Mc.Mobile.API.Util.Controllers;
using Mc.Park.DiscountService.ContractModel;
using Microsoft.AspNetCore.Mvc;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Gift.ClientApp.API.HostWeb.Controllers
{
    public class PreferentialController : BaseApiController
    {
        private  PreferentialService _preferentialService;
        public PreferentialController(PreferentialService preferentialService) {
            this._preferentialService = preferentialService;
        }
     
        /// <summary>
        /// 查询券权益信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetStandardRightsResponse> GetDiscounts(GetStandardRightsRequest request)
        {
            return await _preferentialService.GetDiscounts(request);
        }

        /// <summary>
        /// 使用券权益
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
       [HttpPost]
        public async Task<DeductStandardRightsResponse> UseDiscounts(DeductStandardRightsRequest request)
        {
            return await _preferentialService.UseDiscounts(request);
        }

        /// <summary>
        /// 回滚权益
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
         [HttpPost]
        public async Task<RollbackStandardRightsResponse> RollbackDiscounts(RollbackStandardRightsRequest request)
        {
            return await _preferentialService.RollbackDiscounts(request);
        }
       /// <summary>
       /// 刷新状态
       /// </summary>
       /// <param name="request"></param>
       /// <returns></returns>

        [HttpPost]
        public async Task<ResponseModel> RefreshStatus(RequestModel request) {
            return await _preferentialService.RefreshStatus(request);
        }
    }
}
