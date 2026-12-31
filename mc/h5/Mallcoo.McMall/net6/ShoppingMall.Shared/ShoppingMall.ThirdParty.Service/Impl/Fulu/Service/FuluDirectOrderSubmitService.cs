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
    /// 直充商品下单
    /// </summary>
    public class FuluDirectOrderSubmitService : FuluBaseService<FuluDirectOrderSubmitModel, FuluDirectOrderSubmitRequest>
    {
        #region GetInstance

        private static Lazy<FuluDirectOrderSubmitService> _instance = new Lazy<FuluDirectOrderSubmitService>(() => new FuluDirectOrderSubmitService());
        public static FuluDirectOrderSubmitService GetInstance => _instance.Value;
        private FuluDirectOrderSubmitService()
        { }
        #endregion

        public override string ActionUrl { get => "/order/direct"; set => throw new NotImplementedException(); }
        public override string ApiName { get => "直充商品下单"; set => throw new NotImplementedException(); }
    }
}
