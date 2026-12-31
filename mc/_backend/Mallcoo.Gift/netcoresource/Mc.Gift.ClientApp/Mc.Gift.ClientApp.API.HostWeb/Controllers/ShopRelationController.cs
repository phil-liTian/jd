using Mc.Gift.ClientApp.API.HostCore.Controllers;
using Mc.Gift.ClientApp.Service;
using Mc.Gift.ClientApp.ContractModel;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;
using Mc.Mobile.API.Util.Controllers;
using Microsoft.AspNetCore.Mvc;

namespace Mc.Gift.ClientApp.API.HostWeb.Controllers
{

    public class ShopRelationController : BaseApiController
    {
        private ShopRelationService _shopRelationService;

        public ShopRelationController(ShopRelationService shopRelationService)
        {
            this._shopRelationService = shopRelationService;
        }
        /// <summary>
        /// 更新关系
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> UpdateRelation(ShopRelationMqRequest request)
        {
            return await _shopRelationService.UpdateRelation(request);
        }
        /// <summary>
        /// 更新商户
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public ResponseModel shopJob(RequestModel request)
        {
            return _shopRelationService.shopJob(request);
        }
    }
}
