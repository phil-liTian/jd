using Raven.Message.RabbitMQ.Abstract;
using ShoppingMall.Task.OrderService.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService.ImsMessage.SDK
{
    public static class PublishHelper
    {
        /// <summary>
        /// 获取消息队列客户端
        /// </summary>
        private static readonly IRabbitClient rabbitClient = MQClient.GetClient();

        /// <summary>
        /// IMS MQ事件发布 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="param"></param>
        /// <param name="routeKey"></param>
        /// <param name="exchange"></param>
        public static bool Publish<T>(T param, string routeKey, string exchange)
        {
            var publishResult = rabbitClient.Publish<T>(param, routeKey, exchange);

            return publishResult;
        }
    }
}
