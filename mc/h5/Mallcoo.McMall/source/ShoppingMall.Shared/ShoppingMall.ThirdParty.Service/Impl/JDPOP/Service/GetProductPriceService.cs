using ShoppingMall.ThirdParty.Service.Impl.JDPOP.Request;
using ShoppingMall.ThirdParty.Service.Impl.JDPOP.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.JDPOP.Service
{
    /// <summary>
    /// 获取SKU价格
    /// </summary>
    public class GetProductPriceService : JDPOPService<GetProductPriceDto, GetProductPriceRequest>
    {
        #region GetInstance

        private static Lazy<GetProductPriceService> _instance = new Lazy<GetProductPriceService>(() => new GetProductPriceService());
        public static GetProductPriceService GetInstance => _instance.Value;
        private GetProductPriceService()
        { }
        #endregion
        public override int MsgType { get =>2; set => throw new NotImplementedException(); }
        public override string ApiName { get => "获取SKU价格"; set => throw new NotImplementedException(); }
    }
}
