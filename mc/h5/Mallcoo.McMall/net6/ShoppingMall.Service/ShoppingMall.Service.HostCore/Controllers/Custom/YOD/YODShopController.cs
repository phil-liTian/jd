using Microsoft.AspNetCore.Mvc;
using ShoppingMall.ContractModel;
using ShoppingMall.ContractModel.Custom.YOD.Request;
using ShoppingMall.ContractModel.Custom.YOD.VO;
using ShoppingMall.Service.YOD;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace ShoppingMall.Service.HostCore.Controllers.Custom.YOD
{

    /// <summary>
    /// 酉无忌分销app  商户相关
    /// </summary>

    [Route("YOD")]
    public class YODShopController : BaseApiController
    {
        /// <summary>
        /// 获取商户品牌列表-分销app
        /// </summary>
        /// <param name="request"></param>
        [HttpPost("Shop/GetList")]
        public ResponseModel<List<YODGetShopListVO>> GetList(YODGetShopListRequest request)
        {
            return YODShopService.GetInstance.GetList(request.MallID);
        }
    }
}
