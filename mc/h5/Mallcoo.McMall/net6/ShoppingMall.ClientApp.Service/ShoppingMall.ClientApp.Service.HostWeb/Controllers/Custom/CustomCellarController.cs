using ShoppingMall.ClientApp.ServiceModel.Custom.Request;
using ShoppingMall.ClientApp.ServiceModel.Custom.Response;
using ShoppingMall.ClientApp.ServiceModel;
using System.Web.Http;
using ShoppingMall.ClientApp.Service.HostWeb.Filters;
using ShoppingMall.ClientApp.BusinessModel.Request;
using System.Collections.Generic;
using ShoppingMall.ClientApp.ServiceModel.Custom.WineCellar;
using ShoppingMall.ClientApp.Service.Custom;
using ShoppingMall.ClientApp.Service.HostWeb.Core;
using ShoppingMall.ClientApp.ServiceModel.Custom.WineCellar.Request;
using System.Threading.Tasks;
using ShoppingMall.ClientApp.ServiceModel.Custom.WineCellar.Response;
using Microsoft.AspNetCore.Mvc;

namespace ShoppingMall.ClientApp.Service.HostWeb.Controllers.Custom
{
    /// <summary>
    /// 酒窖相关
    /// </summary>
    [Route("[controller]/[action]")]
    public class CustomCellarController : BaseApiController
    {

        /// <summary>
        /// 获取酒窖列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public ResponseModel<GetWineCellarListResponse> GetCellarList(GetCellarListRequest request)
        {
            return CustomWineCellarService.GetInstance.GetCellarList(MallID, UID, request.pi, request.ps);
        }

        /// <summary>
        /// 获取酒窖详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public ResponseModel<GetWineCellarDetailModel> GetCellarDetail(GetCellarRequest request)
        {
            return CustomWineCellarService.GetInstance.GetCellarDetail(MallID, UID, request);
        }

        /// <summary>
        /// 获取续费记录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public ResponseModel<List<RenewOrderSModel>> GetRenewOrders(GetCellarDetailRequest request)
        {
            return CustomWineCellarService.GetInstance.GetRenewOrders(MallID, UID, request);
        }

        /// <summary>
        /// 获取转库记录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public ResponseModel<List<ChangeOrderSModel>> GetChangeOrders(GetCellarDetailRequest request)
        {
            return CustomWineCellarService.GetInstance.GetChangeOrders(MallID, UID, request);
        }

        /// <summary>
        /// 获取寄送记录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public ResponseModel<List<CellarDeliveryDetailSModel>> GetDeliveries(GetCellarDetailRequest request)
        {
            return CustomWineCellarService.GetInstance.GetDeliveries(MallID, UID, request);
        }

        /// <summary>
        /// 酒窖商品寄送
        /// </summary>
        /// <param name="request">接口入参</param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public ResponseModel<CellarDeliveryModel> CellarDelivery(CellarDeliveryRequest request)
        {
            return CellarDeliveryService.GetInstance.CellarDelivery(request, MallID, UID);
        }

        /// <summary>
        /// 酒窖续费
        /// </summary>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public ResponseModel<CellarRenewModel> CellarRenew(CellarRenewRequest request)
        {
            return CustomWineCellarService.GetInstance.CellarRenew(request, MallID, UID, WebConfig.CustomCompletePay_Url);
        }

        /// <summary>
        /// 酒窖转库
        /// </summary>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public async Task<ResponseModel<CellarRenewModel>> CellarChange(CellarChangeRequest request)
        {
            return await CustomWineCellarService.GetInstance.CellarChange(request, MallID, UID, WebConfig.CustomCompletePay_Url);
        }

        #region 酒窖 寄送时获取 酒标数据

        /// <summary>
        /// 获取酒标
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public ResponseModel<GetWineLabelResponse> GetWineLabel(WineCellarInfoRequest request)
        {
            return CustomWineCellarService.GetInstance.GetWineLabel(request, UID);

        }

        /// <summary>
        /// 获取寄语
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public ResponseModel<GetWishesResponse> GetWishes(WineCellarInfoRequest request)
        {
            return CustomWineCellarService.GetInstance.GetWishes(request, UID);

        }
        #endregion

        /// <summary>
        /// 取消转库
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public ResponseModel CancelCellarChange(CancelCellarChangeRequest request)
        {
            return  CustomWineCellarService.GetInstance.CancelCellarChange(request, UID);
        }



        /// <summary>
        /// 获取续费 弹框数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public ResponseModel<CellarRenewDetailModel> CellarRenewDetail(CellarRenewRequest request) {
            return CustomWineCellarService.GetInstance.CellarRenewDetail(request,MallID, UID);
        }


        /// <summary>
        /// 获取酒窖明细（预览页）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public ResponseModel<GetCellarPreDataModel> GetCellarPreData(GetCellarPreDataRequest request)
        {
            return CustomWineCellarService.GetInstance.GetCellarPreData(request, UID);
        }

        /// <summary>
        /// 更新酒窖单配置信息
        /// </summary>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public ResponseModel UpdateCustomize(UpdCellarCustomizeRequest request) {
            return CustomWineCellarService.GetInstance.UpdateCustomize(request, UID);
        }
    }
}
