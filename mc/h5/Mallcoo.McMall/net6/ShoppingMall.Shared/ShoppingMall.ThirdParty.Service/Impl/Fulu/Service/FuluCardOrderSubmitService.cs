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
    /// 卡密商品下单
    /// </summary>
    public class FuluCardOrderSubmitService : FuluBaseService<FuluCardOrderSubmitModel, FuluCardOrderSubmitRequest>
    {
        #region GetInstance

        private static Lazy<FuluCardOrderSubmitService> _instance = new Lazy<FuluCardOrderSubmitService>(() => new FuluCardOrderSubmitService());
        public static FuluCardOrderSubmitService GetInstance => _instance.Value;
        private FuluCardOrderSubmitService()
        { }
        #endregion

        public override string ActionUrl { get => "/order/card"; set => throw new NotImplementedException(); }
        public override string ApiName { get => "卡密商品下单"; set => throw new NotImplementedException(); }
    }
}
