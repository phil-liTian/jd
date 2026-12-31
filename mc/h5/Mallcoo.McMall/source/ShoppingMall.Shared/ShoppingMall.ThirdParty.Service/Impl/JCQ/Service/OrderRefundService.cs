using ShoppingMall.ThirdParty.Service.Common;
using ShoppingMall.ThirdParty.Service.Model.JCQ;
using System;

namespace ShoppingMall.ThirdParty.Service.Impl.JCQ.Service
{
    /// <summary>
    /// 退款成功
    /// </summary>
    public class OrderRefundService : JCQBaseService<CT_Order_Refund_Body>
    {
        #region GetInstance
        private static Lazy<OrderRefundService> _instance = new Lazy<OrderRefundService>(() => new OrderRefundService());
        public static OrderRefundService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion

        private string _ApiName = "云交易退款成功";

        private string _Topic = JCQTopics.ct_order_refund;

        private string _Ack = "false";

        private int _Size = 1;
        public override string ApiName { get => _ApiName; set => _ApiName = value; }
        public override string Topic { get => _Topic; set => _Topic = value; }
        public override string Ack { get => _Ack; set => _Ack = value; }
        public override int Size { get => _Size; set => _Size = value; }
    }
}
