using ShoppingMall.Entity.Task;
using ShoppingMall.Task.OrderService.ClientMessage.SDK.Request;
using ShoppingMall.Task.OrderService.ClientMessage.SDK.Service;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.CouponCenter.Enum;

namespace ShoppingMall.Task.OrderService.ClientMessage.SDK
{
    /// <summary>
    /// 发送消息工厂
    /// </summary>
    public static class SendMessageFactory
    {
        /// <summary>
        /// 发送消息工厂
        /// </summary>
        /// <param name="task"></param>
        public static void SendMessage(ClientMessageTask task)
        {
            IServiceBase service = GetService(task.ClientMessageType);
            if (service != null)
            {
                try
                {
                    service.GetParam(task);
                    service.SendClientMessage();
                }
                catch (Exception ex)
                {
                    service.TaskFinish(ex.Message);
                }
            }

        }

        /// <summary>
        /// 动态获取service对象
        /// </summary>
        /// <param name="clientMessageType"></param>
        /// <returns></returns>
        public static IServiceBase GetService(ClientMessageType clientMessageType)
        {
            //获取指定命名空间下的类
            var allTypes = System.Reflection.Assembly.GetExecutingAssembly().GetTypes().Where(o => o.FullName.StartsWith("ShoppingMall.Task.OrderService.ClientMessage.SDK.Service")&&o.IsClass).ToList();
            var interfaceType = typeof(IServiceBase);
            foreach (var t in allTypes)
            {
                Type[] tfs = t.GetInterfaces();  //获取该类型的接口
                foreach (var tf in tfs)
                {
                    if (tf.FullName == interfaceType.FullName)  //判断是否继承接口，是否在一个命名空间下面 
                    {
                        if (t.Name == clientMessageType+"MessageService")
                        {
                           return Activator.CreateInstance(t) as IServiceBase;
                        }
                    }
                }
            }
            return null;
        }
    }
}
