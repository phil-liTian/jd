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
    /// 商品库存校验
    /// </summary>
    public class FuluProductStokeCheckService : FuluBaseService<FuluProductStokeCheckModel, FuluProductStokeCheckRequest>
    {
        #region GetInstance

        private static Lazy<FuluProductStokeCheckService> _instance = new Lazy<FuluProductStokeCheckService>(() => new FuluProductStokeCheckService());
        public static FuluProductStokeCheckService GetInstance => _instance.Value;
        private FuluProductStokeCheckService()
        { }
        #endregion

        public override string ActionUrl { get => "/product/stock/check"; set => throw new NotImplementedException(); }
        public override string ApiName { get => "商品库存校验"; set => throw new NotImplementedException(); }
    }
}
