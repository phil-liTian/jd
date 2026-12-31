using Jd.Api.Request;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.Task.OrderService.ImsMessage.SDK.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService.ImsMessage.SDK
{
    public class PublishFactory
    {
        /// <summary>
        /// 发送消息工厂
        /// </summary>
        /// <param name="task"></param>
        public static void PublishMessage(ImsPickUpMessageTask task)
        {
            IServiceBase service = GetService(task.IMSMessageType);
            if (service == null) {
                Loger.GetInstance.LogError($"ims消息推送未查询到相关服务--{task.ID}");
                return;
            }
            try
            {
                service.PublishMqMessage(task);
            }
            catch (Exception ex)
            {
                service.TaskUpdate(task.ID, ex.Message);
            }

        }

        /// <summary>
        /// 动态获取service对象
        /// </summary>
        /// <param name="imsMessageType"></param>
        /// <returns></returns>
        public static IServiceBase GetService(IMSMessageType imsMessageType)
        {
            switch (imsMessageType)
            {
                case IMSMessageType.PickUpSuccessed:
                    return PickUpSuccessedService.GetInstance;
                case IMSMessageType.OrderSendSuccess:
                    return OrderSendSuccessService.GetInstance;
                case IMSMessageType.UserAddressChange:
                    return UserAddressChangeService.GetInstance;
                case IMSMessageType.OrderAccept:
                    return ImsMessage.SDK.Service.OrderAcceptService.GetInstance;
                case IMSMessageType.OrderConfirmReceipt:
                    return OrderConfirmReceiptService.GetInstance;
                default:
                    return null;
            }

        }
    }
}
