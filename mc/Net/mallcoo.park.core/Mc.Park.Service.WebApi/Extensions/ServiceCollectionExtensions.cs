using MallCoo.Framework.MongoDB;
using Mc.DiscountCore.BaseRepository;
using Mc.Park.BaseRepository.Model;
using Microsoft.Extensions.Options;
using Nest;
using System.Reflection;

namespace Mc.Park.Service.WebApi.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddServices(this IServiceCollection services, IConfiguration configuration)
        {
            //数据库
            InitDbConfig(services, configuration);
            //注入数仓Repo
            var repoDic = GetClassName(new List<string> { "Mc.Park.Service.Repository","Mc.DiscountCore.BaseRepository", "Mc.DiscountCore.Repository" , "Mc.Park.BaseRepository" }, "Repo");
            foreach (var item in repoDic)
            {
                services.AddSingleton(item.Value, item.Key);
            }
            ServiceConfig.Init();

            //注入Service
            InitService(services);

            //var serviceDic = GetClassName(new List<string> { "Mc.Park.Service" }, "Service");
            //foreach (var item in serviceDic)
            //{
            //    services.AddSingleton(item.Value, item.Key);
            //}

            return services;
        }
        private static IServiceCollection InitDbConfig(IServiceCollection services, IConfiguration configuration)
        {
            Action<RepositoryModel> options = app =>
            {
                app.ConnString = configuration["Mongo:MongoDB_SP_Park:ConnString"];
                app.DbName = configuration["Mongo:MongoDB_SP_Park:DbName"];
                app.Sequence = new MongoSequence();
            };
            services.Configure(options);
            services.AddSingleton<IRepositoryModel>(resolver => resolver.GetRequiredService<IOptions<RepositoryModel>>().Value);
            return services;
        } 

        private static IServiceCollection InitService(IServiceCollection services)
        {
            services.AddSingleton(typeof(ShopReductionTaskService));
            services.AddSingleton(typeof(BindCarService));
            services.AddSingleton(typeof(EventUnitFactory));
            services.AddSingleton(typeof(OrderNodeTaskService));
            services.AddSingleton(typeof(ParkThirdService));
            services.AddSingleton(typeof(ParkFeeService));
            services.AddSingleton(typeof(Service.Repository.ParkFeeOrderLogRepo_Backup));
            services.AddSingleton(typeof(AuthChannelsEnterNodeTaskService));
            services.AddSingleton(typeof(ParkOpenService));
            services.AddSingleton(typeof(CalculateDiscountService));
            services.AddSingleton(typeof(WXPayPonitService));
            services.AddSingleton(typeof(ParkService));
            services.AddSingleton(typeof(PorscheService));
            services.AddSingleton(typeof(ShopReductionTaskService));
            services.AddSingleton(typeof(AliPayOrderNodeTaskService));
            services.AddSingleton(typeof(ParkUserService));
            return services;
        }

        /// <summary>
        /// 获取程序集中的类
        /// </summary>
        /// <param name="assemblyName">程序集名</param>
        /// <param name="endWith">类名结尾字符串，符合该条件的才会被注入</param>
        /// <returns></returns>
        private static Dictionary<Type, Type> GetClassName(List<string> assemblyNames, string? endWith)
        {
            var result = new Dictionary<Type, Type>();
            if (assemblyNames.Count>0)
            {
                foreach (var assemblyName in assemblyNames)
                {
                    //排除程序程序集中的接口、私有类、抽象类
                    Assembly assembly = Assembly.Load(assemblyName);
                    var typeList = assembly.GetTypes().Where(t => !t.IsInterface && !t.IsSealed && !t.IsAbstract).ToList();
                    //历遍程序集中的类
                    foreach (var item in typeList)
                    {
                        //返回以 ‘Service’ 结尾的类
                        if (endWith == null)
                        {
                            result.Add(item, item);
                        }
                        else if (item.FullName.EndsWith(endWith, StringComparison.CurrentCultureIgnoreCase))
                        {
                            result.Add(item, item);
                        }
                    }
                }
            }
            return result;
        }
    }
}
