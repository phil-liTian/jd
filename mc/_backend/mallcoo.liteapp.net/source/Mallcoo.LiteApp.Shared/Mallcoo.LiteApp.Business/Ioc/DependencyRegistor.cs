using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace Mallcoo.LiteApp.Business.Ioc
{
    public static class DependencyRegistor
    {
            /// <summary>
            /// 注册依赖注入
            /// </summary>
            /// <param name="assemblies"></param>
            public static void Register(IServiceCollection services, params string[] assemblies)
            {
                var assemblys = assemblies.Select(Assembly.Load).ToList(); //AppDomain.CurrentDomain.GetAssemblies().ToList();
                List<Type> types = new List<Type>();
                foreach (var assembly in assemblys)
                {
                    var items = assembly.GetTypes().Where(a => a.GetCustomAttributes<DependencyIocAttribute>().Any()).ToList();
                    if (items.Any())
                        types.AddRange(items);
                }
                foreach (var type in types)
                {
                    var attrs = type.GetCustomAttributes<DependencyIocAttribute>();
                    if (attrs != null && attrs.Count() > 0)
                    {
                        foreach (var attr in attrs)
                        {
                            if (attr.Keys != null && attr.Keys.Any())
                            {
                                attr.Keys.ToList().ForEach(c => ObjectFactory.Register(services, attr.InterFaceType, type, c));
                            }
                            else
                            {
                                ObjectFactory.Register(services, attr.InterFaceType, type);
                            }

                        }
                    }
                }
            }
    }
}
