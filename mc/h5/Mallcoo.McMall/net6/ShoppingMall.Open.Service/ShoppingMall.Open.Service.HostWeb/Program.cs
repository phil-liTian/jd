using Mallcoo.AspNetCore.Converters;
using Mallcoo.AspNetCore.Formatter;
using Mallcoo.AspNetCore.Mvc;
using Mallcoo.Extensions.Configuration.K8S;
using Mallcoo.Extensions.Hosting.Enums;
using Microsoft.OpenApi.Models;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Newtonsoft.Json.Serialization;
using ShoppingMall.Open.Business.Core;
using ShoppingMall.Open.Business.Model;
using ShoppingMall.Repository;
using System.Globalization;

namespace ShoppingMall.Open.Service.HostWeb
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            builder.InitCustomConfiguration(); // 必须放在CreateBuilder后的首行

            //如果不设置，则拼接字符串时使用DateTime.Now在本地和k8s中的格式会不一样，导致mysql数据异常
            var customCulture = new CultureInfo("zh-CN");
            // 设置自定义的日期时间格式
            customCulture.DateTimeFormat.ShortDatePattern = "yyyy/M/d";
            customCulture.DateTimeFormat.LongTimePattern = "HH:mm:ss";
            CultureInfo.DefaultThreadCurrentCulture = customCulture;
            CultureInfo.DefaultThreadCurrentUICulture = customCulture;


            builder.ConfigureMallcooMvcHosting(options => {
                options.EnableMinThreads = true; // 启用最小活跃线程以及记录心跳日志
                options.InitMinThreads = 200 * Environment.ProcessorCount;
                options.AllowSynchronousIO = true; // 兼容旧版组件中同步读取Request Body问题
            });

            builder.Services.AddSystemWebAdapters();

            // Add services to the container.

            builder.Services.AddControllers()
                .ConfigureApiBehaviorOptions(options => {
                    // 【可选】WARNING!!! 兼容旧版（不使用Model参数校验）（如：请求参数中枚举值不存在，则会返回400错误）
                    options.SuppressModelStateInvalidFilter = true;
                })
                .AddNewtonsoftJson(options => {
                    // 启用null值和空字符串转换为值类型报错问题的Converter
                    options.SerializerSettings.Converters.Add(new CustomNumbericDefaultValueConverter());
                    // 修改时间的序列化方式
                    options.SerializerSettings.Converters.Add(new IsoDateTimeConverter() { DateTimeFormat = "yyyy/MM/dd HH:mm:ss" });
                    options.SerializerSettings.ContractResolver = new DefaultContractResolver();
                    options.SerializerSettings.NullValueHandling = NullValueHandling.Ignore;
                }).AddTextFormatters();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.InitGlobalService();
            builder.Services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo { Title = "Mallcoo Shopping OpenApi", Version = "v1" });

                //不加这个，swagger显示页面可能会报错，主要是旧版的路由重复问题
                c.CustomSchemaIds(t => t.FullName);
            });

            builder.Services.AddRepositoryContainer("ShoppingMall.Open.Repository");
            builder.Services.AddRepositoryContainer("ShoppingMall.ThirdParty.Service");
            builder.Services.AddRepositoryContainer("ShoppingMall.OpenService.Repository");
            builder.Services.AddRepositoryContainer("ShoppingMall.General");
            builder.Services.AddHttpContextAccessor();
            //绑定配置文件
            builder.Services.Configure<AppSettings>(builder.Configuration.GetSection("AppSettings"));
            builder.Services.AddBasicService();
            var app = builder.Build();

            app.UseMallcooMvcHandler(options =>
            {
                options.EnableBuffering = true; // 支持多次读取Request Body问题
                options.EnableDoubleSlashHandler = DoubleSlashHandlerType.ALL;
            });

            
            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseRouting();

            app.UseAuthorization();
            app.UseSystemWebAdapters();

            app.MapControllers();

            app.Run();
        }
    }
}