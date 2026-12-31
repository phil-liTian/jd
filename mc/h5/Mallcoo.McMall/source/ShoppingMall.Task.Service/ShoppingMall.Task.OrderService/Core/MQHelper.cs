using Raven.Message.RabbitMQ.Abstract;
using Raven.Message.RabbitMQ.Configuration;
using ShoppingMall.Task.OrderService.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService
{
    public class MQHelper
    {
        /// <summary>
        /// 获取消息队列客户端
        /// </summary>
        private static readonly IRabbitClient rabbitClient = MQClient.GetClient();

        private static readonly string _EXCHANGE = WebConfig.RabbitMq_ShoppingMall_Exchange;

        /// <summary>
        /// MQ 推送
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="request"></param>
        /// <param name="routeKey"></param>
        /// <param name="exchange"></param>
        /// <returns></returns>
        public static bool Publish<T>(T request,string routeKey,string exchange="") {
            if (string.IsNullOrWhiteSpace(exchange)) {
                exchange = _EXCHANGE;
            }
           var  publishResult = rabbitClient.Publish<T>(request, routeKey, exchange);
            return publishResult;
        }

        /// <summary>
        /// 订阅
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="Queue"></param>
        /// <param name="exchange"></param>
        /// <param name="onRecived"></param>
        /// <returns></returns>
        public static bool Subscribe<T>(string Queue,string bindKey, Func<T, bool> onRecived, string exchange="") {
            if (string.IsNullOrWhiteSpace(exchange)) {
                exchange = _EXCHANGE;
            }
           var IsSubscribe = rabbitClient.Subscribe<T>(Queue, exchange
               , bindKey, onRecived);
            return IsSubscribe;
        }

    }
}
