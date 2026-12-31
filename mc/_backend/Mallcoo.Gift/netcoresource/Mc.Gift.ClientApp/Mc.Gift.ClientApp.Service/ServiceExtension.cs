using MallCoo.Framework.MongoDB;
using Microsoft.Extensions.Configuration;
using Mc.Gift.ClientApp.Service.Risk;
using Mc.Gift.BaseRepository;
using Mc.Gift.Repository;
using Mc.Redeem.Repository;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;

namespace Mc.Gift.ClientApp.Service
{
    public static class ServiceExtension
    {
        public static IServiceCollection AddBasicServices(this IServiceCollection services)
        {
            services.AddRepositoryOptions(options =>
            {
                options.ConnString = DBConfigHelp.MongoDB_MP_Gift;
                options.DbName = "SP_Gift";
                options.Sequence = new MongoSequence();
            });
            services.AddBasicRepositories();
            services.AddSingleton(provider =>
            {
                var configuration = provider.GetRequiredService<IConfiguration>();
                return new GiftRiskOptions
                {
                    ServiceBaseUrl = configuration["GiftRisk:ServiceBaseUrl"] ?? "http://risk-service.middleware/",
                    SlideCaptchaService = configuration["SlideCaptchaService"] ?? "http://slidecaptcha-service-mallcoo-cn.core-basicservice/",
                    ReportExchange = configuration["GiftRisk:ReportExchange"] ?? "mbp.riskcenter.topic",
                    ReportRoutingKey = configuration["GiftRisk:ReportRoutingKey"] ?? "mbp.riskcenter.RISK_DISPOSAL_RESULT"
                };
            });
            services.AddSingleton<RiskCenterClient>();
            services.AddSingleton<SlideCaptchaClient>();
            services.AddRedeemBasicRepositories();
            #region 注册数据仓储服务
            var implementAssembly = Assembly.GetExecutingAssembly();
            var implementTypes = implementAssembly.GetExportedTypes()
                .Where(t => t.IsClass && t.Name.EndsWith("Service")).ToList();

            foreach (var implementType in implementTypes)
            {
                services.AddSingleton(implementType);
            }
            #endregion

            return services;
        }
    }
}
