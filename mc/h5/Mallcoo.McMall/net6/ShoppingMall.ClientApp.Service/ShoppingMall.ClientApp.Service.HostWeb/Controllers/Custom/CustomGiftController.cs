using ShoppingMall.ClientApp.ServiceModel.Custom.Request;
using ShoppingMall.ClientApp.ServiceModel.Custom.Response;
using ShoppingMall.ClientApp.ServiceModel;
using System.Web.Http;
using ShoppingMall.ClientApp.Service.HostWeb.Filters;
using ShoppingMall.ClientApp.BusinessModel.Request;
using System.Collections.Generic;
using ShoppingMall.ClientApp.BusinessModel.Custom;
using ShoppingMall.ClientApp.ServiceModel.Custom.Gift;
using Microsoft.AspNetCore.Mvc;

namespace ShoppingMall.ClientApp.Service.HostWeb.Controllers.Custom
{
    /// <summary>
    /// 转赠相关
    /// </summary>
    [Route("[controller]/[action]")]
    public class CustomGiftController : BaseApiController
    {
        /// <summary>
        /// 转赠
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public ResponseModel<GiftSendResponse> SendAsGift(GiftSendRequest request)
        {
            return GiftService.GetInstance.SendAsGift(request,UID);
        }

        /// <summary>
        /// 获取转赠明细 不需要登录信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public ResponseModel<GiftDetailResponse> GetDetail(GiftGetDetailRequest request)
        {
            return GiftService.GetInstance.GetDetail(request, UID);
        }

        /// <summary>
        /// 接收转赠
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public ResponseModel ReceiveGift(GiftBaseRequest request)
        {
            return GiftService.GetInstance.ReceiveGift(request,UID);
        }

        /// <summary>
        /// 取消转赠
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public ResponseModel Cancel(GiftBaseRequest request)
        {
            return GiftService.GetInstance.Cancel(request,UID);
        }

        /// <summary>
        /// 获取酒窖的转赠记录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public ResponseModel<List<GiftRecordSModel>> GetGiftRecords(GetCellarDetailRequest request)
        {
            return GiftService.GetInstance.GetGiftRecords(request);
        }

        /// <summary>
        /// 更新转赠记录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public ResponseModel UpdateGiftRecord(GiftUpdRequest request) {
            return GiftService.GetInstance.UpdateGiftRecord(request,UID);
        }
    }
}
