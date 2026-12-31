using ShoppingMall.ContractModel;
using ShoppingMall.Service.Settlement;
using ShoppingMall.ThirdParty.Service.Impl.Settlement.Request;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;

namespace ShoppingMall.Service.HostCore.Controllers
{
    /// <summary>
    /// 清结算中心
    /// </summary>
    public class SettlementController : BaseApiController
    {
        /// <summary>
        /// 反查接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public ResponseModel<int> Check(SettlementCheckRequest request)
        {
            return SettlementService.GetInstance.Check(request);
        }
    }
}