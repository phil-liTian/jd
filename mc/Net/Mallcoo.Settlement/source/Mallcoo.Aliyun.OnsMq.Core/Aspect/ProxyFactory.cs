using System.Reflection;
using Mallcoo.Aliyun.OnsMq.Core.Server.BaseConsumer;

namespace Mallcoo.Aliyun.OnsMq.Core.Aspect
{
    /// <summary>
    /// 代理工厂
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class ProxyFactory<T> where T : class
    {
        private ProducerProxy<T> _proxy;

        public ProxyFactory()
        {
            _proxy = new ProducerProxy<T>();
        }

        public ProxyFactory<T> RegisterAspect(IAspect aspect)
        {
            if (aspect != null) _proxy.Aspects.Add(aspect.GetType().Name, aspect);
            return this;
        }

        public T CreateProducer(T obj)
        {
            return _proxy.CreateInstance(obj);
        }

        /// <summary>
        /// 给消费者实例注册切面
        /// 由于消费者没有实现统一的接口 所以不能使用动态代理
        /// </summary>
        /// <param name="obj"></param>
        /// <param name="aspect"></param>
        /// <returns></returns>
        public static BaseConsumer ConsumerRegisterAspect(BaseConsumer obj, IAspect aspect)
        {
            obj.Aspects.Add(aspect.GetType().Name, aspect);
            return obj;
        }

        /// <summary>
        /// 给顺序消费者实例注册切面
        /// </summary>
        /// <param name="obj"></param>
        /// <param name="aspect"></param>
        /// <returns></returns>
        public static BaseOrderConsumer OrderConsumerRegisterAspect(BaseOrderConsumer obj, IAspect aspect)
        {
            obj.Aspects.Add(aspect.GetType().Name, aspect);
            return obj;
        }
    }
}