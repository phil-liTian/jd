using ShoppingMall.ClientApp.ServiceModel.Request;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using ShoppingMall.ClientApp.ServiceModel;
using ShoppingMall.ClientApp.BusinessModel;
using ShoppingMall.ClientApp.Business.Fulu;
using ShoppingMall.ClientApp.Service.HostWeb.Filters;
using Microsoft.AspNetCore.Mvc;

namespace ShoppingMall.ClientApp.Service.HostWeb.Controllers.Fulu
{
    /// <summary>
    /// 福禄卡密
    /// </summary>
    [Route("fulu")]
    public class FuluCardController : BaseApiController
    {

        /// <summary>
        /// 获取卡密信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("get/order/cardlist")]
        [CheckUserToken]
        public ResponseModel<List<CardModel>> GetCardList(GetFuluOrderCardRequest request) {
            return OrderService.GetInstance.GetOrderCardList(request, UID);
        }
    }
}
