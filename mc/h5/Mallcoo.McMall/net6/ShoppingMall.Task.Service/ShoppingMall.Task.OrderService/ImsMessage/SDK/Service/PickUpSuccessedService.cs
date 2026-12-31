using Dop.Api.AfterSaleDetail.Data;
using Newtonsoft.Json;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.Repository;
using ShoppingMall.Task.OrderService.ImsMessage.SDK.Request;
using ShoppingMall.Task.Repository;

namespace ShoppingMall.Task.OrderService.ImsMessage.SDK.Service
{
    public class PickUpSuccessedService : IMSMessageAbstractService, IServiceBase
    {

        #region GetInstance
        private static Lazy<PickUpSuccessedService> lazy => new Lazy<PickUpSuccessedService>(() => { return new PickUpSuccessedService(); });
        public static PickUpSuccessedService GetInstance => lazy.Value;
        private PickUpSuccessedService() { }
        #endregion

        public IMSMessageType GetPublishType()
        {
            return IMSMessageType.PickUpSuccessed;
        }

        public override string GetRouteKey()
        {
            return WebConfig.RabbitMq_ShoppingMall_PickUpSuccessed_RouteKey;
        }


        public void PublishMqMessage(ImsPickUpMessageTask task)
        {
            var request = JsonConvert.DeserializeObject<PickUpSeccessedRequest>(task.JsonStr,settings);
            base.PublishMessage(task, request);
        }

      
    }
}
