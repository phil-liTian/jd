using Newtonsoft.Json;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.Repository;
using ShoppingMall.Task.OrderService.ImsMessage.SDK.Request;
using ShoppingMall.Task.Repository;

namespace ShoppingMall.Task.OrderService.ImsMessage.SDK.Service
{
    public class OrderSendSuccessService : IMSMessageAbstractService, IServiceBase
    {

        #region GetInstance
        private static Lazy<OrderSendSuccessService> lazy => new Lazy<OrderSendSuccessService>(() => { return new OrderSendSuccessService(); });
        public static OrderSendSuccessService GetInstance => lazy.Value;
        private OrderSendSuccessService() { }
        #endregion

        public IMSMessageType GetPublishType()
        {
            return IMSMessageType.OrderSendSuccess;
        }

        public override string GetRouteKey()
        {
            return WebConfig.RabbitMq_ShoppingMall_OrderSendSuccess_RouteKey;
        }

        public void PublishMqMessage(ImsPickUpMessageTask task)
        {
            var request = JsonConvert.DeserializeObject<OrderSendSuccessRequest>(task.JsonStr);
            base.PublishMessage(task, request);
        }


    }
}
