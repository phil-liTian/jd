using ShoppingMall.ContractModel;
using ShoppingMall.ContractModel.Custom.request;
using ShoppingMallService.Business.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Service.Custom
{
    public class CustomService
    {
        #region GetInstance
        private static Lazy<CustomService> _lazy = new Lazy<CustomService>(() => { return new CustomService(); });
        public static CustomService GetInstance
        {
            get { return _lazy.Value; }
        }
        private CustomService() { }

        #endregion

        /// <summary>
        /// 更新订单的收货地址
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel UpdateOrderAddress(UpdateAddressRequest request)
        {
           return CustomBusiness.GetInstance.UpdateOrderAddress(request);
        }


        /// <summary>
        /// 更新出库单的收货地址
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel UpdateDeliveryAddress(UpdateAddressRequest request)
        {
            return CustomBusiness.GetInstance.UpdateDeliveryAddress(request);
        }

        /// <summary>
        /// 定制单发货接口(包括出库单发货)
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel COrderSend(CustomSendRequest request) {
            return CustomBusiness.GetInstance.COrderSend(request);
        }
    }
}
