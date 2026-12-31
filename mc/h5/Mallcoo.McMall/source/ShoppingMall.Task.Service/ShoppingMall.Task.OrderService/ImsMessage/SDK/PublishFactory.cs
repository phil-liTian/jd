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
            if (service != null)
            {
                try
                {
                    service.GetParam(task);
                    service.PublishMqMessage();
                }
                catch (Exception ex)
                {
                    service.TaskUpdate(ex.Message);
                }
            }

        }

        /// <summary>
        /// 动态获取service对象
        /// </summary>
        /// <param name="imsMessageType"></param>
        /// <returns></returns>
        public static IServiceBase GetService(IMSMessageType imsMessageType)
        {
            //获取指定命名空间下的类
            var allTypes = System.Reflection.Assembly.GetExecutingAssembly().GetTypes().Where(o => o.FullName.StartsWith("ShoppingMall.Task.OrderService.ImsMessage.SDK.Service") && o.IsClass).ToList();
            var interfaceType = typeof(IServiceBase);
            foreach (var t in allTypes)
            {
                Type[] tfs = t.GetInterfaces();  //获取该类型的接口
                foreach (var tf in tfs)
                {
                    if (tf.FullName == interfaceType.FullName)  //判断是否继承接口，是否在一个命名空间下面 
                    {
                        if (t.Name == imsMessageType + "Service")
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
