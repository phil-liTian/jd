using ShoppingMall.ContractModel;
using ShoppingMall.ContractModel.Request;
using ShoppingMall.ContractModel.Response;
using ShoppingMall.Service.Other;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace ShoppingMall.Service.HostCore.Controllers
{
    /// <summary>
    /// 获取省市区相关
    /// </summary>
    public class RegionController : BaseApiController
    {

        /// <summary>
        /// 获取省市区数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public ResponseModel<GetRegionDTO> GetRegions(GetRegionRequest request)
        {
            return RegionService.GetInstance.GetRegions(request);
        }
    }
}
