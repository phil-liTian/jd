using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.Swagger;

namespace Mallcoo.AppStore.ClientAPI.Util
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
            var config = (IConfiguration)service.ImplementationInstance;

            var appOptions = config.GetSection("IdentitySetting").Get<IdentitySetting>();

            var options = config.GetSection("SwaggerSetting").Get<SwaggerSetting>();

            if (options == null)
                throw new ArgumentException("SwaggerConfig配置节点不存在");

            services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc(appOptions.AppId, new OpenApiInfo
                {
                    Title = options.Title,
                    Version = options.Version,
                    License = new OpenApiLicense
                    {
                        Name = options.ContactName,
                        Url = new Uri(options.ContactUrl)
                    }
                    /* Contact = new Contact
                     {
                         Name = options.ContactName,
                         Email = options.ContactEmail,
                         Url = options.ContactUrl
                     }*/
                });


                /*if (options.IsAuth)
                {
                    c.AddSecurityDefinition("Bearer", new ApiKeyScheme
                    {
                        In = "header",
                        Description = "请输入带有Bearer的Token",
                        Name = "Authorization",
                        Type = "apiKey"
                    });
                    c.AddSecurityRequirement(new Dictionary<string, IEnumerable<string>>
                        {{"Bearer", Enumerable.Empty<string>()}});
                }*/

                var assemblyName = Assembly.GetEntryAssembly().GetName().Name;
                var baseDirectory = AppContext.BaseDirectory + "XML";
                var xmlPath = Path.Combine(baseDirectory, $"{assemblyName}.xml");
                var xmlPathModel = Path.Combine(baseDirectory, $"{assemblyName}.ContractModel.xml");
                c.IncludeXmlComments(xmlPath);
                c.IncludeXmlComments(xmlPathModel);
            });

            return services;
        }

        /// <summary>
        /// 启用 Swagger 服务
        /// </summary>
        /// <param name="app"></param>
        /// <returns></returns>
        public static IApplicationBuilder UseSwaggerService(this IApplicationBuilder app)
        {
            var config = app.ApplicationServices.GetRequiredService<IConfiguration>();

            var appOptions = config.GetSection("IdentitySetting").Get<IdentitySetting>();

            var options = config.GetSection("SwaggerSetting").Get<SwaggerSetting>();

            if (options == null)
                throw new ArgumentException("SwaggerConfig配置节点不存在");

            app.UseSwagger(c =>
            {
                c.RouteTemplate = "{documentName}/swagger.json";
               /* c.PreSerializeFilters.Add((swagger, httpReq) =>
                {
                    swagger.BasePath = options.Proxy;
                });*/
            });

            app.UseSwaggerUI(c =>
            {
                c.SwaggerEndpoint($"{options.Proxy}/{appOptions.AppId}/swagger.json", appOptions.AppId.ToUpper());
            });

            return app;
        }
    }
}