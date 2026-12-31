using MongoDB.Repository;

namespace Mc.ClientUser.MP.WebSite.Tests
{
    public class TestStartup : StartupBase
    {
        private readonly IConfiguration _configuration;

        public TestStartup(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public override void ConfigureServices(IServiceCollection services)
        {
            services.LoadConfigurationLegacy(_configuration);
            services.AddControllersWithViews();
            services.AddHttpContextAccessor();
            services.AddRepositoryContainer();
            GlobalService.Init();
            Mc.MultiMedia.OSS.Client.Core.PubUtil.AddHttpContextAccessor(services.BuildServiceProvider().GetService<IHttpContextAccessor>());

            base.ConfigureServices(services);

        }

        public override void Configure(IApplicationBuilder app)
        {
        }
    }


    public static class extTest
    {

        public static void LoadConfigurationLegacy(this IServiceCollection services, IConfiguration configuration)
        {
            try
            {
                Mallcoo.AspNetCore.ConfigurationManager.Of(configuration);
                foreach (var item in configuration.GetChildren())
                {
                    if (string.IsNullOrWhiteSpace(item.Value))
                    {
                        continue;
                    }
                    System.Configuration.ConfigurationManager.AppSettings[item.Key] = item.Value;
                }
            }
            catch (Exception)
            {

            }
        }

    }
}
