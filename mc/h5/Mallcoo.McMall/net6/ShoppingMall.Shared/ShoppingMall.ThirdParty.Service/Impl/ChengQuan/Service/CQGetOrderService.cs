using ShoppingMall.ThirdParty.Service.Impl.ChengQuan.Request;
using ShoppingMall.ThirdParty.Service.Impl.ChengQuan.Response;
using ShoppingMall.ThirdParty.Service.Impl.JCQ.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.ChengQuan.Service
{
    /// <summary>
    /// 订单查询
    /// </summary>
    public class CQGetOrderService : CQBaseService<CQGetOrderModel, CQGetOrderRequest>
    {
        #region GetInstance

        private static Lazy<CQGetOrderService> _instance = new Lazy<CQGetOrderService>(() => new CQGetOrderService());
        public static CQGetOrderService GetInstance => _instance.Value;



        private CQGetOrderService()
        { }
        #endregion
        public override string ActionUrl => "order/get";

        public override string ApiName => "订单查询";

    }
}
