using Mallcoo.AppStore.ClientAPI.Repository;
using Mallcoo.AppStore.ClientAPI.Service;
using Mallcoo.AppStore.ClientAPI.Util;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Newtonsoft.Json.Serialization;
using Raven.Rpc.Tracing.WebHost;
using System.Linq;

namespace Mallcoo.AppStore.ClientAPI
{
    /// <summary>
    /// 启动
    /// </summary>
    public class Startup
    {
        /// <summary>
        /// 启动
        /// </summary>
        /// <param name="configuration"></param>
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }
        /// <summary>
        /// Represents a set of key/value application configuration properties
        /// </summary>
        public IConfiguration Configuration { get; }

        /// <summary>
        /// This method gets called by the runtime. Use this method to add services to the container.
        /// </summary>
        /// <param name="services"></param>
        public void ConfigureServices(IServiceCollection services)
        {
            //Appsettings
            services.AddSingleton(new AppSettings());

            //Repository
            RepositoryExtension.AddRepositoryOptions(services);
            RepositoryExtension.AddBasicRepositories(services);

            //Service
            ServiceExtension.AddBasicServices(services);

            #region Tracing
            TracingConfig.UseTracingContext(
               new Raven.Rpc.Tracing.Record.TracingRecordKafka(AppSettings.Key("TracingLogKafkaBroker")),
               AppSettings.Key("SystemID"),
               AppSettings.Key("SystemName"),
               AppSettings.Key("Environment"));
            #endregion

            services.Remove(services.FirstOrDefault((ServiceDescriptor x) => x.ServiceType == typeof(IConfiguration)));
            services.AddSingleton<IConfiguration>(Configuration);

            #region 注册Swagger
            services.AddSwaggerService();
            #endregion

            /*services.AddMvc().SetCompatibilityVersion(CompatibilityVersion.Version_2_2)
                               .AddJsonOptions(options =>
                               {
                                   options.SerializerSettings.ContractResolver = new DefaultContractResolver();
                                   options.SerializerSettings.DateFormatString = "yyyy-MM-dd HH:mm:ss";
                               });*/
            services.AddControllers().AddNewtonsoftJson(options => {
                options.SerializerSettings.ContractResolver = new CamelCasePropertyNamesContractResolver();
                options.SerializerSettings.DateFormatString = "yyyy-MM-dd HH:mm:ss";
            });

            services.AddControllers().AddNewtonsoftJson(options => options.SerializerSettings.ContractResolver = new DefaultContractResolver());

        }


        /// <summary>
        /// This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        /// </summary>
        /// <param name="app"></param>
        /// <param name="env"></param>
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            else
            {
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            //全局异常处理
            app.UseExceptionHandler(x =>
            {
                x.Run(async context =>
                {
                    var ex = context.Features.Get<Microsoft.AspNetCore.Diagnostics.IExceptionHandlerFeature>()?.Error;
                    string msg = ex == null ? "发生错误。" : "异常：" + ex.Message;
                    context.Response.ContentType = "text/plain;charset=utf-8";
                    await context.Response.WriteAsync(msg);
                });
            });

            #region 启用Swagger
            app.UseSwaggerService();
            #endregion

            //app.UseHttpsRedirection();
            //app.UseMvc();
            app.UseHttpsRedirection();
            app.UseRouting();
            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers(); // API才会用到
            });
        }
    }
}
