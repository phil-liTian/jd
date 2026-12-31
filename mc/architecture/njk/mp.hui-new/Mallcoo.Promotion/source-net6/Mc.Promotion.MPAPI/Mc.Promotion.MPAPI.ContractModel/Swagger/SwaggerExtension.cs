using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.OpenApi.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.MPAPI.ContractModel.Swagger
{
    /// <summary>
    /// 服务扩展类
    /// </summary>
    public static class SwaggerExtension
    {
        /// <summary>
        /// 注册 Swagger 服务
        /// </summary>
        /// <param name="services"></param>
        /// <returns></returns>
        public static IServiceCollection AddSwaggerService(this IServiceCollection services)
        {
            var service = services.First(x => x.ServiceType == typeof(IConfiguration));

           // var config = (IConfiguration)service.ImplementationInstance;

          /*  var appOptions = config.GetSection("IdentitySetting").Get<IdentitySetting>();

            var options = config.GetSection("SwaggerSetting").Get<SwaggerSetting>();

            if (options == null)
                throw new ArgumentException("SwaggerConfig配置节点不存在");*/

            services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("huiapi.mp.mallcoo.cn", new OpenApiInfo
                {
                    Title = "huiapi.mp.mallcoo.cn",
                    Version = "v1",
                    License = new OpenApiLicense
                    {
                        Name = "mall@mallcoo.cn",
                        Url = new Uri("http://www.mallcoo.cn")
                    }
                });

                var assemblyName = Assembly.GetEntryAssembly().GetName().Name;
                var baseDirectory = AppContext.BaseDirectory;// + "XML";
                var xmlPath = Path.Combine(baseDirectory, $"{assemblyName}.xml");
                var xmlPathModel = Path.Combine(baseDirectory, "Mc.Promotion.MPAPI.ContractModel.xml");
                c.IncludeXmlComments(xmlPath);
                c.IncludeXmlComments(xmlPathModel);
            });

            return services;
        }

        /// <summary>
        /// 启用 Swagger 服务
        /// </summary>
        /// <param name="app"></param>
        /// <param name="proxy"></param>
        /// <returns></returns>
        public static IApplicationBuilder UseSwaggerService(this IApplicationBuilder app,string proxy)
        {
            //var config = app.ApplicationServices.GetRequiredService<IConfiguration>();

           /* var appOptions = config.GetSection("IdentitySetting").Get<IdentitySetting>();

            var options = config.GetSection("SwaggerSetting").Get<SwaggerSetting>();

            if (options == null)
                throw new ArgumentException("SwaggerConfig配置节点不存在");*/

            app.UseSwagger(c =>
            {
                c.RouteTemplate = "{documentName}/swagger.json";
                /* c.PreSerializeFilters.Add((swagger, httpReq) =>
                 {
                     //swagger.BasePath = options.Proxy;
                     swagger.Paths = options.Proxy;
                 });*/

                /* c.SwaggerEndpoint("/swagger/v1/swagger.json", "V1 Docs");
                 c.RoutePrefix = string.Empty;
                 c.DocExpansion(Swashbuckle.AspNetCore.SwaggerUI.DocExpansion.None);
                 c.DefaultModelsExpandDepth(-1);*/
            });

            app.UseSwaggerUI(c =>
            {
                c.SwaggerEndpoint($"{proxy}/huiapi.mp.mallcoo.cn/swagger.json", "huiapi.mp.mallcoo.cn".ToUpper());
            });

            return app;
        }
    }
}
