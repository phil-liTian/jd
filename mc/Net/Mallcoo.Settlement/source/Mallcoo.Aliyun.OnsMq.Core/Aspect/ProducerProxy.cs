using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;

namespace Mallcoo.Aliyun.OnsMq.Core.Aspect
{
    public class ProducerProxy<T> : DispatchProxy where T : class
    {
        private T target;

        private Dictionary<string, IAspect> _aspects = new Dictionary<string, IAspect>();

        public T CreateInstance(T obj)
        {
            var proxy = Create<T, ProducerProxy<T>>() as ProducerProxy<T>;
            if (proxy == null) return null;
            proxy.Aspects = Aspects;
            proxy.target = obj;
            return proxy as T;
        }

        /// <summary>
        /// 注入切面
        /// </summary>
        public Dictionary<string, IAspect> Aspects
        {
            get => _aspects;
            set => _aspects = value;
        }

        protected override object Invoke(MethodInfo targetMethod, object[] args)
        {
            bool hasAspect = _aspects != null && _aspects.Keys.Any();
            var methodInfo = targetMethod;
            var methodCallMethodName = targetMethod.Name;
            try
            {
                #region before

                var context = new Dictionary<string, object> {{"MethodName", methodCallMethodName ?? ""}};
                if (hasAspect)
                {
                    foreach (var aspectsKey in _aspects.Keys)
                    {
                        _aspects[aspectsKey].Before(context);
                    }
                }

                #endregion

                Debug.Assert(methodInfo != null, nameof(methodInfo) + " != null");
                object returnValue = methodInfo.Invoke(target, args);

                #region after

                if (hasAspect)
                {
                    //倒序
                    foreach (var aspectsKey in _aspects.Keys.Reverse())
                    {
                        _aspects[aspectsKey].After(context);
                    }
                }

                #endregion

                return returnValue;
            }
            catch (Exception e)
            {
                #region exception

                if (hasAspect)
                {
                    //倒序
                    foreach (var aspectsKey in _aspects.Keys)
                    {
                        _aspects[aspectsKey].Exception(e);
                    }
                }

                #endregion

                return null;
            }
        }
    }
}