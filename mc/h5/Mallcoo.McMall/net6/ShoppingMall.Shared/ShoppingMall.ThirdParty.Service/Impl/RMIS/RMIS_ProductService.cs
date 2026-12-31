using Mc.MallCardHelper;
using Mc.MVip.Contract.Model;
using ShoppingMall.ThirdParty.Service.Model.RMIS;
using ShoppingMall.ThirdParty.Service.Model.RMIS.Request.Product;
using ShoppingMall.ThirdParty.Service.Model.RMIS.Response.Product;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.RMIS
{
    /// <summary>
    /// 商品service
    /// </summary>
    public class RMIS_ProductService
    {
        #region GetInstance
        private static Lazy<RMIS_ProductService> _lazy = new Lazy<RMIS_ProductService>(() => { return new RMIS_ProductService(); });
        public static RMIS_ProductService GetInstance => _lazy.Value;
        private RMIS_ProductService() { }
        #endregion

        /// <summary>
        /// 查询商品库存信息（实时库存）
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="request"></param>
        /// <returns></returns>
        public RMISResponse<List<GetProductStore>> GetGdsStoreInfo(long mallID, GetProductStoreRequest request)
        {
            ApiResult<string> apiResult = MallCardOutSideHelper.AnyMallCard(new Mc.MVip.Contract.Param.AnyParam()
            {
                MallID = mallID,
                Method = RMISApiUrl.GET_STORE_PRODUCT_TRUE,
                Args = new List<string>() { Newtonsoft.Json.JsonConvert.SerializeObject(request) }
            });

            RMISResponse<List<GetProductStore>> response = RMISResponse<List<GetProductStore>>.SetBase(apiResult.Code.ToString(), apiResult.Message);
            if (response.Code != "1")
            {
                return response;
            }

            response = Newtonsoft.Json.JsonConvert.DeserializeObject<RMISResponse<List<GetProductStore>>>(apiResult.Data);
            if (response.HasException)
            {
                response.Code = response.Exception?.Code;
                response.Message = response.Exception?.Message;
                return response;
            }

            return response;
        }

        /// <summary>
        /// 获取商品基本信息
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="request"></param>
        /// <returns></returns>
        public RMISResponse<GetPrdBaseInfoResponse> GetPrdBaseInfo(long mallID, GetPrdBaseInfoRequest request)
        {
            ApiResult<string> apiResult = MallCardOutSideHelper.AnyMallCard(new Mc.MVip.Contract.Param.AnyParam()
            {
                MallID = mallID,
                Method = RMISApiUrl.GET_PrdBaseInfo,
                Args = new List<string>() { Newtonsoft.Json.JsonConvert.SerializeObject(request) }
            });

            RMISResponse<GetPrdBaseInfoResponse> response = RMISResponse<GetPrdBaseInfoResponse>.SetBase(apiResult.Code.ToString(), apiResult.Message);
            if (response.Code != "1")
            {
                return response;
            }

            response = Newtonsoft.Json.JsonConvert.DeserializeObject<RMISResponse<GetPrdBaseInfoResponse>>(apiResult.Data);
            if (response.HasException)
            {
                response.Code = response.Exception?.Code;
                response.Message = response.Exception?.Message;
                return response;
            }

            return response;
        }

        /// <summary>
        /// 获取门店商品价格库存
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="request"></param>
        /// <returns></returns>
        public RMISResponse<GetPriceAndStoreResponse> GetPrdPriceAndStore(long mallID, GetProductPriceAndStoreRequest request)
        {
            ApiResult<string> apiResult = MallCardOutSideHelper.AnyMallCard(new Mc.MVip.Contract.Param.AnyParam()
            {
                MallID = mallID,
                Method = RMISApiUrl.GET_STORE_PRODUCT_PRICE_AND_STOCK,
                Args = new List<string>() { Newtonsoft.Json.JsonConvert.SerializeObject(request) }
            });

            RMISResponse<GetPriceAndStoreResponse> response = RMISResponse<GetPriceAndStoreResponse>.SetBase(apiResult.Code.ToString(), apiResult.Message);
            if (response.Code != "1")
            {
                return response;
            }

            response = Newtonsoft.Json.JsonConvert.DeserializeObject<RMISResponse<GetPriceAndStoreResponse>>(apiResult.Data);
            if (response.HasException)
            {
                response.Code = response.Exception?.Code;
                response.Message = response.Exception?.Message;
                return response;
            }

            return response;
        }
    }
}
