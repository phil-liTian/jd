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
    /// 查询券状态信息
    /// </summary>
    public class QueryCouponStatusService : TiktokAppletService<QueryCouponStatusModel, QueryCouponStatusRequest>
    {
        #region GetInstance

        private static Lazy<QueryCouponStatusService> _instance = new Lazy<QueryCouponStatusService>(() => new QueryCouponStatusService());
        public static QueryCouponStatusService GetInstance => _instance.Value;
        private QueryCouponStatusService()
        { }
        #endregion

        public override string ActionUrl { get => "api/apps/trade/v2/order/query_item_order_info/"; set => throw new NotImplementedException(); }
        public override string ApiName { get => "查询券状态信息"; set => throw new NotImplementedException(); }
    }
}
