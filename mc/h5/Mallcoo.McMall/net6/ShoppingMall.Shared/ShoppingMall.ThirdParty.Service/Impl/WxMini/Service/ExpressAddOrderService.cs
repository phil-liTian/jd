using ShoppingMall.ThirdParty.Service.Impl.WxMini.Request;
using ShoppingMall.ThirdParty.Service.Impl.WxMini.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.WxMini.Service
{

    /// <summary>
    /// 生成运单
    /// </summary>
    public class ExpressAddOrderService : WxMiniService<ExpressAddOrderModel, ExpressAddOrderRequest>
    {
        #region GetInstance

        private static Lazy<ExpressAddOrderService> _instance = new Lazy<ExpressAddOrderService>(() => new ExpressAddOrderService());
        public static ExpressAddOrderService GetInstance => _instance.Value;


        private ExpressAddOrderService()
        { }
        #endregion
        public override string ActionUrl { get => "cgi-bin/express/business/order/add"; set => throw new NotImplementedException(); }
        public override string ApiName { get => "生成运单"; set => throw new NotImplementedException(); }
        public override string Method { get => "post"; set => throw new NotImplementedException(); }
    }
}
