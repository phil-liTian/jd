using ShoppingMall.ThirdParty.Service.Common;
using ShoppingMall.ThirdParty.Service.Model.JCQ;
using System;

namespace ShoppingMall.ThirdParty.Service.Impl.JCQ.Service
{

    /// <summary>
    /// 云交易订单出库
    /// </summary>
    public class OrderStockOutService : JCQBaseService<CT_Order_StockOut_Body>
    {
        #region GetInstance
        private static Lazy<OrderStockOutService> _instance = new Lazy<OrderStockOutService>(() => new OrderStockOutService());
        public static OrderStockOutService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion

        private string _ApiName = "云交易订单出库";

        private string _Topic = JCQTopics.ct_order_stockout;

        private string _Ack = "false";

        private int _Size = 1;
        public override string ApiName { get => _ApiName; set => _ApiName = value; }
        public override string Topic { get => _Topic; set => _Topic = value; }
        public override string Ack { get => _Ack; set => _Ack = value; }
        public override int Size { get => _Size; set => _Size = value; }
    }
}
