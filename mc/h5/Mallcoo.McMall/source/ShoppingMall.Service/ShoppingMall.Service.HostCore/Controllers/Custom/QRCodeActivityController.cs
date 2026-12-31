using ShoppingMall.ContractModel;
using ShoppingMall.ContractModel.Custom;
using ShoppingMall.Service.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace ShoppingMall.Service.HostCore.Controllers.Custom
{

    /// <summary>
    /// 私定二维码活动
    /// </summary>
    public class QRCodeActivityController : BaseApiController
    {
        /// <summary>
        /// 获取商品码对应的二维码参数
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public ResponseModel<GetProductQRCodeDTO> GetProductQRCode(GetQRCodeRequest request) {
            return QRCodeActivityService.GetInstance.GetQRCode(request.MallID,request.COrderID,request.COrderDetailID
                ,request.BarCode,request.Type,request.OperatorName,request.OperatorID);
        }
    }
}
