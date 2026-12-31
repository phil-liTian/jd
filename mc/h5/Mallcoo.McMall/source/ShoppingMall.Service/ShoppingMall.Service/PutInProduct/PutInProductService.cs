using ShoppingMall.ContractModel;
using ShoppingMall.ContractModel.PutInProduct;
using ShoppingMallService.Business;
using System;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;

namespace ShoppingMall.Service
{
    public class PutInProductService
    {
        #region GetInstance
        private static Lazy<PutInProductService> _lazy = new Lazy<PutInProductService>(() => { return new PutInProductService(); });
        public static PutInProductService GetInstance
        {
            get { return _lazy.Value; }
        }
        private PutInProductService() { }
        #endregion

        public ResponseModel<PutInProductResponse> PutInProductStock(PutInProductRequest request)
        {
            var result = new ResponseModel<PutInProductResponse>();
            result.Data = PutInProductBusiness.GetInstance.PutInProductStock(request);
            if (result.Data.ErrorList?.Count() > 0)
            {
                result.Code = -1;
            }
            return result;
        }

        public ResponseModel<GetPutInProductResponse> GetPutInProduct(GetPutInProductRequest request)
        {
            var result = new ResponseModel<GetPutInProductResponse>();
            result.Data = new GetPutInProductResponse();
            var res = PutInProductBusiness.GetInstance.GetPutInProduct(request);
            if (res != null && res.Count > 0)
                result.Data.PutInProducts = JsonConvert.DeserializeObject<List<PutInProductItem>>(JsonConvert.SerializeObject(res));
            return result;
        }
    }
}
