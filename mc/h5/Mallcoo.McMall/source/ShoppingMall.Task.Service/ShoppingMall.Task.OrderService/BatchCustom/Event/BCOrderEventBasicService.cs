using Mc.ClientUser.Service.ContractModel;
using Mc.HF.ContractModels;
using ShoppingMall.Task.OrderService.BatchCustom.Event.Model;
using ShoppingMall.Task.Repository;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService.BatchCustom.Event
{
    /// <summary>
    /// 团单事件抽象类
    /// </summary>
    public class BCOrderEventBasicService
    {
        /// <summary>
        /// mq exchange
        /// </summary>
        public readonly string Exchange = WebConfig.RabbitMq_ShoppingMall_Exchange;

        /// <summary>
        /// mq routekey
        /// </summary>
        public virtual string RouteKey { get; set; }

        /// <summary>
        /// 生成实体
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="bCOrderNo"></param>
        /// <returns></returns>

        public virtual object GetModel(long mallId, string bCOrderNo)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// 发布消息
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public virtual bool Publish<T>(T model)
        {

            try
            {
                MQHelper.Publish(model, RouteKey, Exchange);
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

    }
}
