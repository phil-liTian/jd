using System;
using System.Collections.Generic;

namespace Mc.OpenPlatform.Repository
{
    public class RepositoryContainer
    {
        #region Instance

        private static Lazy<RepositoryContainer> _instance = new Lazy<RepositoryContainer>(() => new RepositoryContainer());
        private static RepositoryContainer Instance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion

        private RepositoryContainer()
        {
            Repositorys = new Dictionary<Type, Lazy<object>>();
        }

        private Dictionary<Type, Lazy<object>> Repositorys { get; set; }

        public static void Register<T>(T service)
        {
            Instance.Repositorys[typeof(T)] = new Lazy<object>(() => service);
        }

        public static void Register<T>()
            where T : new()
        {
            Instance.Repositorys[typeof(T)] = new Lazy<object>(() => new T());
        }

        public static void Register<T>(Func<object> function)
        {
            Instance.Repositorys[typeof(T)] = new Lazy<object>(function);
        }

        public static T Resolve<T>()
            where T : new()
        {
            Lazy<object> repository;
            if (Instance.Repositorys.TryGetValue(typeof(T), out repository))
            {
                return (T)repository.Value;
            }
            else
            {
                Instance.Repositorys[typeof(T)] = new Lazy<object>(() => new T());
                return Resolve<T>();
                //throw new KeyNotFoundException(string.Format("Service not found for type '{0}'", typeof(T)));
            }
        }
    }
}
