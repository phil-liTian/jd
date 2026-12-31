using Mallcoo.AspNetCore.Mobile.Api;
using Newtonsoft.Json.Serialization;
using Newtonsoft.Json;
using Mallcoo.AspNetCore.Formatter;
using Microsoft.OpenApi.Models;
using Mc.Park.ClientApp.WebApi.Extensions;
using Mc.Park.Entity;
using Mallcoo.AspNetCore.Converters;
using Mc.Park.ClientApp.WebApi.Filter;
using Mallcoo.Extensions.Hosting;
using Mallcoo.Liteapp.Intercept.Filter;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.ConfigureMallcooMvcHosting(options =>
{
    options.EnableMinThreads = true;
    options.InitMinThreads = Environment.ProcessorCount * 200;
    options.AllowSynchronousIO = true;
    options.EnableCors = true;
    options.EnableModelBindFromBodyOrForm = true;
    //options.EnableTracing = false;
    //options.EnableTracingFilter = false;
});
builder.Services.AddControllers().ConfigureApiBehaviorOptions(options =>
{
    // WARNING!!! 兼容旧版（不使用Model参数校验）（如：请求参数中枚举值不存在，则会返回400错误）
    options.SuppressModelStateInvalidFilter = true;
})
    .AddNewtonsoftJson(option =>
    {
        option.SerializerSettings.Converters.Add(new CustomNumbericDefaultValueConverter());
        option.SerializerSettings.DateFormatString = "yyyy-MM-dd HH:mm:ss";
        option.SerializerSettings.ContractResolver = new DefaultContractResolver();
        option.SerializerSettings.NullValueHandling = NullValueHandling.Ignore;

    })
    .AddTextFormatters();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo { Title = "mc park api", Version = "v1" });
    options.CustomSchemaIds(t => t.FullName);
});
builder.Services.AddServices(builder.Configuration);

var app = builder.Build();
RepositoryContainer.SetServiceProvider(app.Services);

app.UseMiddleware<CustomMiddleware>();

app.UseMallcooMvcHandler(options =>
{
    options.EnableBuffering = true;
    options.EnableCors = true;
    // 方式一：默认返回{m=-1,e=ex.Message}
    options.CustomExceptionOptions = CustomExceptionOptions.Default();
    // 方式二：自定义返回的内容
    // options.CustomExceptionOptions = CustomExceptionOptions.Of<object>(ex => new
    // {
    //     code = -1,
    //     data = new {},
    //     message = ex?.Message ?? string.Empty
    // });
});
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.DocExpansion(Swashbuckle.AspNetCore.SwaggerUI.DocExpansion.None);
    });
}
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllers();

app.MapControllerRoute(
    name: "DefaultApi",
    pattern: "{controller}/{action}/{id?}"
);
//风险接口拦截
InterceptManager.Init();
InterceptConstant.GroupName = "Park";

Mc.Park.Service.TDIdentifyUtil.AddHttpContextAccessor(builder.Services.BuildServiceProvider().GetService<IHttpContextAccessor>());

app.Run();
