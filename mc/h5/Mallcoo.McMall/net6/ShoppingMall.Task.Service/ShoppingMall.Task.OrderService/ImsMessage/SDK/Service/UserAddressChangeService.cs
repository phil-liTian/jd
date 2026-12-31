using Newtonsoft.Json;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.Repository;
using ShoppingMall.Task.OrderService.ImsMessage.SDK.Request;
using ShoppingMall.Task.Repository;

namespace ShoppingMall.Task.OrderService.ImsMessage.SDK.Service
{
    public class UserAddressChangeService : IMSMessageAbstractService, IServiceBase
    {
        #region GetInstance
        private static Lazy<UserAddressChangeService> lazy => new Lazy<UserAddressChangeService>(() => { return new UserAddressChangeService(); });
        public static UserAddressChangeService GetInstance => lazy.Value;
        private UserAddressChangeService() { }
        #endregion


        public IMSMessageType GetPublishType()
        {
            return IMSMessageType.UserAddressChange;
        }

        public override string GetRouteKey()
        {
            return WebConfig.RabbitMq_ShoppingMall_UserAddressChange_RouteKey;
        }

        public void PublishMqMessage(ImsPickUpMessageTask task)
        {
            var request = JsonConvert.DeserializeObject<UserAddressChangeRequest>(task.JsonStr,settings);
            base.PublishMessage(task, request);
        }

    }
}
