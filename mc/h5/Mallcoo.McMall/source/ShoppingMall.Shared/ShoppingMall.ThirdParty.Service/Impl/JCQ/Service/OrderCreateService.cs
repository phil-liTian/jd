using ShoppingMall.ThirdParty.Service.Common;
using ShoppingMall.ThirdParty.Service.Model.JCQ;
using System;

namespace ShoppingMall.ThirdParty.Service.Impl.JCQ.Service
{
    /// <summary>
    /// 云交易订单创建成功
    /// </summary>
    /// <typeparam name="TEntity"></typeparam>
    public class OrderCreateService : JCQBaseService<CT_Order_Create_Body>
    {
        #region GetInstance
        private static Lazy<OrderCreateService> _instance = new Lazy<OrderCreateService>(() => new OrderCreateService());
        public static OrderCreateService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion

        private string _ApiName = "云交易订单创建成功";

        private string _Topic = JCQTopics.ct_order_create;

        private string _Ack = "false";

        private int _Size = 1;
        public override string ApiName { get => _ApiName; set => _ApiName=value; }
        public override string Topic { get => _Topic; set => _Topic = value; }
        public override string Ack { get => _Ack; set => _Ack=value; }
        public override int Size { get => _Size; set => _Size=value; }
    }
}
