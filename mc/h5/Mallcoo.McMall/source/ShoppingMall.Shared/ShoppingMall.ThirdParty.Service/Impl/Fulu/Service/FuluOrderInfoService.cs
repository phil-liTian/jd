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
    /// 订单查询
    /// </summary>
    public class FuluOrderInfoService : FuluBaseService<FuluOrderInfoModel, FuluOrderInfoRequest>
    {
        #region GetInstance

        private static Lazy<FuluOrderInfoService> _instance = new Lazy<FuluOrderInfoService>(() => new FuluOrderInfoService());
        public static FuluOrderInfoService GetInstance => _instance.Value;
        private FuluOrderInfoService()
        { }
        #endregion

        public override string ActionUrl { get => "/order/info"; set => throw new NotImplementedException(); }
        public override string ApiName { get => "订单查询"; set => throw new NotImplementedException(); }
    }
}
