using Newtonsoft.Json;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.Task.OrderService.ImsMessage.SDK.Request;

namespace ShoppingMall.Task.OrderService.ImsMessage.SDK.Service
{
    /// <summary>
    /// 订单确认事件推送
    /// </summary>
    public class OrderConfirmReceiptService : IMSMessageAbstractService, IServiceBase
    {
        #region GetInstance
        private static Lazy<OrderConfirmReceiptService> lazy => new Lazy<OrderConfirmReceiptService>(() => { return new OrderConfirmReceiptService(); });
        public static OrderConfirmReceiptService GetInstance => lazy.Value;
        private OrderConfirmReceiptService() { }
        #endregion

        public IMSMessageType GetPublishType()
        {
            return IMSMessageType.OrderConfirmReceipt;
        }
        public override string GetRouteKey()
        {
            return "shoppingMall.OrderConfirmReceive";
        }

        public void PublishMqMessage(ImsPickUpMessageTask task)
        {
            var request = JsonConvert.DeserializeObject<OrderConfirmReceiptRequest>(task.JsonStr, settings);
            base.PublishMessage(task, request);
        }

      
    }

}
