using ShoppingMall.ThirdParty.Service.Impl.JDPOP.Request;
using ShoppingMall.ThirdParty.Service.Impl.JDPOP.Response;
using ShoppingMall.ThirdParty.Service.Impl.JDVOP;
using ShoppingMall.ThirdParty.Service.Impl.ShoppingERP.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.JDPOP.Service
{
    /// <summary>
    /// 获取商品信息
    /// </summary>
    public class GetProductInfoService : JDPOPService<GetProductInfoDto, GetProductInfoRequest>
    {

        #region GetInstance

        private static Lazy<GetProductInfoService> _instance = new Lazy<GetProductInfoService>(() => new GetProductInfoService());
        public static GetProductInfoService GetInstance => _instance.Value;
        private GetProductInfoService()
        { }
        #endregion

        public override int MsgType { get => 1; set => throw new NotImplementedException(); }
        public override string ApiName { get => "获取商品详情"; set => throw new NotImplementedException(); }
    }
}
