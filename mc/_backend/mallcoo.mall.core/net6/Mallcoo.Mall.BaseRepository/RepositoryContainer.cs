using System;
namespace Mallcoo.Mall.BaseRepository 
{ 
    public class RepositoryContainer
    {
        private static IServiceProvider _serviceProvider;

        public static void SetServiceProvider(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        public static T Resolve<T>()
        {
            return (T)_serviceProvider?.GetService(typeof(T));
        }
    }
}
