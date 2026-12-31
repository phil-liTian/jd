using ShoppingMall.ContractModel;
using ShoppingMall.ContractModel.Custom.dto;
using ShoppingMall.ContractModel.Custom.request;
using ShoppingMallService.Business;
using ShoppingMallService.Business.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Service.Custom
{
    /// <summary>
    /// 定制商品相关
    /// </summary>
    public class CustomProductService
    {
        #region GetInstance
        private static Lazy<CustomProductService> _lazy = new Lazy<CustomProductService>(() => { return new CustomProductService(); });
        public static CustomProductService GetInstance
        {
            get { return _lazy.Value; }
        }
        private CustomProductService() { }

        #endregion

        /// <summary>
        /// 获取商品的sku
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel<List<GetProductSkuCodeDTO>> GetProductSkuCode(GetProductSkuCodeRequest request)
        {
            var result = new ResponseModel<List<GetProductSkuCodeDTO>>();
            result.Data = ProductBusiness.GetInstance.GetProductSkuCode(request.MallID, request.ShopID, request.PageIndex, request.PageSize);
            return result;
        }
    }
}
