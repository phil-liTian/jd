using Mc.Gift.ClientApp.API.HostCore.Controllers;
using Mc.Gift.ClientApp.Service;
using Mc.Gift.ClientApp.Service.ContractModel;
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

    public class ShopRelationController : BaseApiController
    {
        private static ShopRelationService shopRelationService = new ShopRelationService();
        /// <summary>
        /// 更新关系
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> UpdateRelation(ShopRelationMqRequest request)
        {
            return await shopRelationService.UpdateRelation(request);
        }
        /// <summary>
        /// 更新商户
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public ResponseModel shopJob(RequestModel request)
        {
            return shopRelationService.shopJob(request);
        }
    }
}
