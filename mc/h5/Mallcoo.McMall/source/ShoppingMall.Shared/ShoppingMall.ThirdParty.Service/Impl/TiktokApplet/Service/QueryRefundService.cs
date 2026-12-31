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
    /// 查询退款信息
    /// </summary>
    public class QueryRefundService : TiktokAppletService<QueryRefundModel, QueryRefundRequest>
    {
        #region GetInstance

        private static Lazy<QueryRefundService> _instance = new Lazy<QueryRefundService>(() => new QueryRefundService());
        public static QueryRefundService GetInstance => _instance.Value;
        private QueryRefundService()
        { }
        #endregion

        public override string ActionUrl { get => "api/apps/trade/v2/refund/query_refund"; set => throw new NotImplementedException(); }
        public override string ApiName { get => "查询退单信息"; set => throw new NotImplementedException(); }
    }
}
