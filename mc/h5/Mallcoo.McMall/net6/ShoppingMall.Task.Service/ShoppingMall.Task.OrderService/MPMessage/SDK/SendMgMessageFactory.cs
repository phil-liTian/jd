using ShoppingMall.Entity.Other;
using ShoppingMall.Entity.Task;
using ShoppingMall.Enum;
using ShoppingMall.Task.OrderService.MPMessage.SDK.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService.MPMessage.SDK
{
    public static class SendMgMessageFactory
    {
        /// <summary>
        /// 发送消息工厂
        /// </summary>
        /// <param name="task"></param>
        public static void SendMgMessage(MPMessageTask task, List<long> userIds, Dictionary<string, IServiceBase> serviceList)
        {
            string key = task.TemplateMsgType.ToString() + "MgMsgService";
            IServiceBase service = serviceList.ContainsKey(key)? serviceList[key]:null;
            if (service != null)
            {
                try
                {
                    service.GetParam(task, userIds);
                    service.Send();
                }
                catch (Exception ex)
                {
                    service.TaskFinish(ex.Message);
                }

            }
            else {
                Loger.GetInstance.LogInfo("SendMgMessage：没有找到service");
            }

        }

        /// <summary>
        /// 动态获取service对象
        /// </summary>
        /// <param name="clientMessageType"></param>
        /// <returns></returns>
        public static Dictionary<string,IServiceBase> GetService()
        {
            Dictionary<string, IServiceBase> list = new Dictionary<string, IServiceBase>();
            //获取指定命名空间下的类
            var allTypes = System.Reflection.Assembly.GetExecutingAssembly().GetTypes().Where(o => o.IsClass).ToList();
            var interfaceType = typeof(IServiceBase);
            foreach (var t in allTypes)
            {
                Type[] tfs = t.GetInterfaces();  //获取该类型的接口
                foreach (var tf in tfs)
                {
                    if (tf.FullName == interfaceType.FullName)  //判断是否继承接口，是否在一个命名空间下面 
                    {
                        list.Add(t.Name, Activator.CreateInstance(t) as IServiceBase);
                    }
                }
            }
            return list;
        }
    }
}
