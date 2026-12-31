using ShoppingMall.ClientApp.ServiceModel.Custom.Response;
using ShoppingMall.ClientApp.ServiceModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using ShoppingMall.ClientApp.Service.Custom;
using ShoppingMall.ClientApp.Service.HostWeb.Filters;
using ShoppingMall.ClientApp.ServiceModel.Custom.Request;
using Microsoft.AspNetCore.Mvc;

namespace ShoppingMall.ClientApp.Service.HostWeb.Controllers.Custom
{
    /// <summary>
    /// 私定二维码相关
    /// </summary>
    [Route("[controller]/[action]")]
    public class QRCodeActivityController : BaseApiController
    {


        /// <summary>
        /// 获取私定二维码商品相关信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public ResponseModel<GetQRProductInfoModel> GetQRProductInfo(GetQRRequest request) {

            return QRCodeActivityService.GetInstance.GetQRProductInfo(request.MallID,request.Code,UID);
        }

        /// <summary>
        /// 获取二维码券活动信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public ResponseModel<GetQRActivityInfoModel> GetQRActivityInfo(GetQRRequest request)
        {
            return QRCodeActivityService.GetInstance.GetQRActivityInfo(request.MallID, request.Code);
        }


        /// <summary>
        /// 领取
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public ResponseModel UserReceive(GetQRRequest request)
        {
            return QRCodeActivityService.GetInstance.UserReceive(request.MallID, request.Code,UID, request.OpenID);
        }


        /// <summary>
        /// 获取落地页交易曲线图数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public ResponseModel<List<GetCurveDataModel>> GetCurveData(GetCurveDataRequest request) {
            return QRCodeActivityService.GetInstance.GetCurveData(request.MallID, request.Code,request.DataType);
        }
    }
}
