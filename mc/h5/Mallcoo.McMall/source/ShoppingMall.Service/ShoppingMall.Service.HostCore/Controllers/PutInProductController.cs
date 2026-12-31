using ShoppingMall.ContractModel;
using ShoppingMall.ContractModel.PutInProduct;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace ShoppingMall.Service.HostCore.Controllers
{
    public class PutInProductController : BaseApiController
    {

        /// <summary>
        /// 库存投放
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public ResponseModel<PutInProductResponse> PutInProductStock(PutInProductRequest request)
        {
            var result = new ResponseModel<PutInProductResponse>();
            try
            {
                result = PutInProductService.GetInstance.PutInProductStock(request);
            }
            catch (Exception e)
            {
                result.Code = -1;
                result.Message = e.Message;
            }

            return result;
        }

        /// <summary>
        /// 获取投放记录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public ResponseModel<GetPutInProductResponse> GetPutInProduct(GetPutInProductRequest request)
        {
            return PutInProductService.GetInstance.GetPutInProduct(request);
        }

    }
}
