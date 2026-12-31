using ShoppingMall.ThirdParty.Service.Impl.Fulu.Request;
using ShoppingMall.ThirdParty.Service.Impl.Fulu.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.Fulu.Service
{
    /// <summary>
    /// 获取商品详情
    /// </summary>
    public class FuluGetProductDetailService : FuluBaseService<FuluGetProductDetailModel, FuluGetProductDetailRequest>
    {
        #region GetInstance

        private static Lazy<FuluGetProductDetailService> _instance = new Lazy<FuluGetProductDetailService>(() => new FuluGetProductDetailService());
        public static FuluGetProductDetailService GetInstance => _instance.Value;
        private FuluGetProductDetailService()
        { }
        #endregion

        public override string ActionUrl { get => "/product/detail"; set => throw new NotImplementedException(); }
        public override string ApiName { get => "获取商品详情"; set => throw new NotImplementedException(); }
    }
}
