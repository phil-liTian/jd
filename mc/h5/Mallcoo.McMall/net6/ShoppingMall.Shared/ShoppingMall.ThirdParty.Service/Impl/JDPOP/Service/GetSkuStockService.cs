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
    /// 获取SKU库存状态
    /// </summary>
    public class GetSkuStockService : JDPOPService<List<GetSkuStockDto>, GetSkuStockRequest>
    {
        #region GetInstance

        private static Lazy<GetSkuStockService> _instance = new Lazy<GetSkuStockService>(() => new GetSkuStockService());
        public static GetSkuStockService GetInstance => _instance.Value;

        private GetSkuStockService()
        { }
        #endregion

        public override int MsgType { get => 8; set => throw new NotImplementedException(); }
        public override string ApiName { get => "获取SKU库存状态"; set => throw new NotImplementedException(); }

    }
}
