using Microsoft.Extensions.DependencyInjection;

namespace Mc.PayCenter.Util
{
    /// <summary>
    /// 对象工厂
    /// </summary>
    public class ObjectFactory
    {
        /// <summary>
        /// 实例缓存
        /// </summary>
        private static Dictionary<Type, object> _instance = new Dictionary<Type, object>();
        private static object _syncObj = new object();
        /// <summary>
        /// 类型缓存
        /// </summary>
        private static Dictionary<Type, Type> _typeMap = new Dictionary<Type, Type>();
        /// <summary>
        /// 带Key的类型缓存
        /// </summary>
        static List<TypeRegisterInfo> _keyMap = new List<TypeRegisterInfo>();


        private static IServiceProvider serviceProvider = null;
        /// <summary>
        /// 注册接口实现类型
        /// </summary>
        /// <param name="interfaceType"></param>
        /// <param name="impType"></param>
        public static void Register(IServiceCollection services, string interfaceType, string impType)
        {
            Type key = Type.GetType(interfaceType);
            Type value = Type.GetType(impType);
            Register(services, key, value);
        }

        public static void Register<TInterface, TImplement>(object key) where TImplement : TInterface
        {
            Type iType = typeof(TInterface);
            Type impl = typeof(TImplement);
            if (key == null)
            {
                Register<TInterface, TImplement>();
                return;
            }
            if (!_typeMap.ContainsKey(iType))
            {
                lock (_typeMap)
                {
                    if (!_typeMap.ContainsKey(iType))
                    {
                        _typeMap.Add(iType, impl);
                    }
                }
            }
        }
        public static void Register<TInterface, TImplement>() where TImplement : TInterface
        {
            Type key = typeof(TInterface);
            Type value = typeof(TImplement);
            if (!_typeMap.ContainsKey(key))
            {
                lock (_typeMap)
                {
                    if (!_typeMap.ContainsKey(key))
                    {
                        _typeMap.Add(key, value);
                    }
                }
            }
        }

        public static void Register(IServiceCollection services, Type interfaceType, Type impType)
        {
            Type key = interfaceType;
            Type value = impType;
            if (interfaceType == null || impType == null)
                throw new ArgumentNullException();
            if (!interfaceType.IsAssignableFrom(impType))
                throw new ArgumentException("interfaceType type is not assignable from impType");
            if (!_typeMap.ContainsKey(key))
            {
                lock (_typeMap)
                {
                    if (!_typeMap.ContainsKey(key))
                    {
                        _typeMap.Add(key, value);
                        services.AddSingleton(interfaceType, impType);
                    }
                }
            }
        }

        public static void Register(IServiceCollection services, Type interfaceType, Type impType, object key)
        {
            if (key == null)
            {
                Register(services, interfaceType, impType);
                return;
            }
            Type iType = interfaceType;
            Type impl = impType;
            if (interfaceType == null || impType == null)
                throw new ArgumentNullException();
            if (!interfaceType.IsAssignableFrom(impType))
                throw new ArgumentException("interfaceType type is not assignable from impType");
            var keyStr = key.ToString();
            if (!_keyMap.Any(c => c.Key == keyStr && c.InterfaceType == interfaceType))
            {
                lock (_typeMap)
                {
                    if (!_keyMap.Any(c => c.Key == keyStr && c.InterfaceType == interfaceType))
                    {
                        var info = new TypeRegisterInfo { InstanceType = impl, Key = keyStr, InterfaceType = iType };
                        _keyMap.Add(info);
                        services.AddSingleton(impType, impType);
                    }
                }
            }
        }

        public static T GetInstance<T>(IServiceCollection services)
        {
            Type tType = typeof(T);
            //return (T)GetInstance(tType);
            return (T)serviceProvider.GetService(tType);
        }
        public static T GetInstance<T>(IServiceCollection services, object key)
        {
            Type tType = typeof(T);
            Type newType = GetInstance(tType, key);
            return (T)serviceProvider.GetService(newType);
        }
        public static object GetInstance(string type)
        {
            if (string.IsNullOrEmpty(type))
                return null;
            return GetInstance(Type.GetType(type));
        }
        public static object GetInstance(string type, object key)
        {
            if (string.IsNullOrEmpty(type))
                return null;
            return GetInstance(Type.GetType(type), key);
        }
        /// <summary>
        /// 获取对象实例
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        public static object GetInstance(Type type)
        {
            if (type == null)
                return null;
            Type instanceType = GetInstanceType(type);
            if (instanceType == null)
            {
                throw new Exception(string.Format("未找到{0}的实现类", type.FullName));
            }
            if (!_instance.ContainsKey(instanceType))
            {
                lock (_syncObj)
                {
                    if (!_instance.ContainsKey(instanceType))
                    {
                        object instance = CreateInstance(instanceType);
                        _instance.Add(instanceType, instance);
                    }
                }
            }
            return _instance[instanceType];
        }
        public static Type GetInstance(Type type, object key)
        {
            if (type == null)
                return null;
            Type instanceType = GetInstanceType(type, key);
            return instanceType;
        }
        private static Type GetInstanceType(Type type)
        {
            if (type.IsInterface)
            {
                if (_typeMap.ContainsKey(type))
                {
                    return _typeMap[type];
                }
                return null;
            }
            else
            {
                return type;
            }
        }
        private static Type GetInstanceType(Type type, object key)
        {
            if (key == null)
            {
                return GetInstanceType(type);
            }
            if (type.IsInterface)
            {
                var keyStr = key.ToString();
                return _keyMap.FirstOrDefault(c => c.Key == keyStr && c.InterfaceType == type)?.InstanceType;
            }
            else
            {
                return type;
            }
        }

        private static object CreateInstance(Type type)
        {
            Type singletonType = Type.GetType("Mallcoo.Transfer.Utils.SingleInstance`1,Mallcoo.Transfer.Utils");
            Type instanceSingletonType = singletonType.MakeGenericType(type);
            return instanceSingletonType.GetProperty("Instance").GetValue(null);
        }



        public static void Init(IServiceCollection services)
        {
            serviceProvider = services.BuildServiceProvider();
        }


        /// <summary>
        /// 带Key的类型注册信息
        /// </summary>
        class TypeRegisterInfo
        {
            public Type InterfaceType { get; set; }
            /// <summary>
            /// Key
            /// </summary>
            public string Key { get; set; }
            /// <summary>
            /// 实例类型
            /// </summary>
            public Type InstanceType { get; set; }
        }
    }
}
