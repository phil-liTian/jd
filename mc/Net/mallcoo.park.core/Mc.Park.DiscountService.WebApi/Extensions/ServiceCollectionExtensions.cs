using MallCoo.Framework.MongoDB;
using Mc.Park.BaseRepository.Model;
using Mc.Park.DiscountService.WebApi.DiscountCore;
using Mc.Park.DiscountService.WebApi.StandardService;
using Mc.Park.DiscountService.WebApi.ThirdService;
using Mc.Park.Service;
using Microsoft.Extensions.Options;
using System.Reflection;

namespace Mc.Park.DiscountService.WebApi.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddServices(this IServiceCollection services, IConfiguration configuration)
        {
            //数据库
            InitDbConfig(services, configuration);
            //注入数仓Repo
            var repoDic = GetClassName(new List<string> { 
                "Mc.Park.Service.Repository",
                "Mc.DiscountCore.BaseRepository", 
                "Mc.DiscountCore.Repository" ,
                "Mc.Park.BaseRepository",
                "Mc.Cinema.BaseRepository",
                "Mc.Cinema.Repository" ,
                "Mc.Payment.BaseRepository",
                "Mc.Payment.Repository" ,
            }, "Repo");
            foreach (var item in repoDic)
            {
                services.AddSingleton(item.Value, item.Key);
            }
            AddServicesResolve(services, configuration);
            return services;     
        }

        private static IServiceCollection AddServicesResolve(IServiceCollection services, IConfiguration configuration)
        {
            services.AddSingleton(typeof(ReductionFactory));
            services.AddSingleton(typeof(ShopReductionFactory));
            services.AddSingleton(typeof(NewEnergyFactory));
            services.AddSingleton(typeof(BonusProFactory));
            services.AddSingleton(typeof(MemberProFactory));
            services.AddSingleton(typeof(QualificationDicountFactory));
            services.AddSingleton(typeof(ThirdHanldeService));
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

            //电影
            Action<Cinema.Repository.Model.RepositoryModel> cinemaOptions = app =>
            {
                app.ConnString = configuration["Mongo:MongoDB_SP_Cinema:ConnString"];
                app.DbName = configuration["Mongo:MongoDB_SP_Cinema:DbName"];
                app.Sequence = new MongoSequence();
            };
            services.Configure(cinemaOptions);
            services.AddSingleton<Cinema.Repository.Model.IRepositoryModel>(resolver => resolver.GetRequiredService<IOptions<Cinema.Repository.Model.RepositoryModel>>().Value);

            //买单
            Action<MallcooPay.Repository.Model.RepositoryModel> payOptions = app =>
            {
                app.ConnString = configuration["Mongo:MongoDB_SP_MallcooPay:ConnString"];
                app.DbName = configuration["Mongo:MongoDB_SP_MallcooPay:DbName"];
                app.Sequence = new MongoSequence();
            };
            services.Configure(payOptions);
            services.AddSingleton<MallcooPay.Repository.Model.IRepositoryModel>(resolver => resolver.GetRequiredService<IOptions<MallcooPay.Repository.Model.RepositoryModel>>().Value);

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
