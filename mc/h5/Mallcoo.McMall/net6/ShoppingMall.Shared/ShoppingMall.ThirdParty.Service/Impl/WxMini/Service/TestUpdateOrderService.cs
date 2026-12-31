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
    /// 模拟更新订单状态
    /// </summary>
    public class TestUpdateOrderService : WxMiniService<BaseResponse, TestUpdateOrderRequest>
    {
        #region GetInstance

        private static Lazy<TestUpdateOrderService> _instance = new Lazy<TestUpdateOrderService>(() => new TestUpdateOrderService());
        public static TestUpdateOrderService GetInstance => _instance.Value;


        private TestUpdateOrderService()
        { }
        #endregion

        public override string ActionUrl { get => "cgi-bin/express/business/test_update_order"; set => throw new NotImplementedException(); }
        public override string ApiName { get => "模拟更新订单状态"; set => throw new NotImplementedException(); }

        public override string Method { get => "post"; set => throw new NotImplementedException(); }

    }
}
