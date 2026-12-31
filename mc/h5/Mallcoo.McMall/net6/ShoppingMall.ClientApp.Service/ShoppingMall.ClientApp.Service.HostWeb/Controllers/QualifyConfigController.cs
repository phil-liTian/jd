using ShoppingMall.ClientApp.ServiceModel.Request;
using ShoppingMall.ClientApp.ServiceModel.Response;
using ShoppingMall.ClientApp.ServiceModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using Microsoft.AspNetCore.Mvc;

namespace ShoppingMall.ClientApp.Service.HostWeb.Controllers
{
    /// <summary>
    /// 资质相关信息
    /// </summary>
    [Route("Config")]
    public class QualifyConfigController : BaseApiController
    {

        /// <summary>
        /// 获取商场资质配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [Route("Mall/Qualify")]
        [HttpPost]
        [Filters.CheckUserToken_NotThrow]
        public ResponseModel<QualifyConfigDto> GetMallQualify(GetQualifyRequest request) {

            if (request.MallId <= 0)
            {
                return new ResponseModel<QualifyConfigDto>
                {
                    Code = Code.CodeEnum.ParameterError,
                    Message = "参数错误"
                };
            }
            return QualifyConfigService.GetInstance.GetQualify(request.MallId,0,Enum.QualifyType.Mall_Licence);
        }

        /// <summary>
        /// 获取商户资质配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [Route("Shop/Qualify")]
        [HttpPost]
        [Filters.CheckUserToken_NotThrow]
        public ResponseModel<QualifyConfigDto> GetShopQualify(GetQualifyRequest request)
        {
            if (request.MallId <= 0 || request.ShopId <= 0) {
                return new ResponseModel<QualifyConfigDto>
                {
                    Code = Code.CodeEnum.ParameterError,
                    Message = "参数错误"
                };
            }
            return QualifyConfigService.GetInstance.GetQualify(request.MallId, request.ShopId, Enum.QualifyType.Shop_Licence);
        }
    }
}
