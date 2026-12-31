using ShoppingMall.ThirdParty.Service.Impl.TiktokApplet.Model;
using ShoppingMall.ThirdParty.Service.Impl.TiktokApplet.Request;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.TiktokApplet.Service
{
    /// <summary>
    /// 查询订单详情
    /// </summary>
    public class QueryOrderService : TiktokAppletService<QueryOrderModel, QueryOrderRequest>
    {

        #region GetInstance

        private static Lazy<QueryOrderService> _instance = new Lazy<QueryOrderService>(() => new QueryOrderService());
        public static QueryOrderService GetInstance => _instance.Value;
        private QueryOrderService()
        { }
        #endregion

        public override string ActionUrl { get => "api/apps/trade/v2/order/query_order"; set => throw new NotImplementedException(); }
        public override string ApiName { get => "查询订单信息"; set => throw new NotImplementedException(); }
    }
}
