using Mallcoo.AspNetCore.Converters;
using Mallcoo.AspNetCore.Formatter;
using Mallcoo.AspNetCore.Mobile.Web;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Newtonsoft.Json.Serialization;
using ShoppingMallcoo.Mobile.WebSite;

var builder = WebApplication.CreateBuilder(args);

// 启用猫酷基础依赖
builder.ConfigureMallcooMvcHosting(options =>
{
    options.EnableMinThreads = true; // 启用最小活跃线程以及记录心跳日志
    options.EnableModelBindFromBodyOrForm = true;
    options.AllowSynchronousIO = true; // 兼容旧版组件中同步读取Request Body问题，不建议
    options.EnableCors = true; // 启用跨域配置，默认不启用（需要在UseMallcooMvcHandler中添加启用使用）
});

// Add services to the container.
builder.Services.AddRazorPages();

builder.Services.InitGlobalService();

builder.Services.AddControllers()
    .ConfigureApiBehaviorOptions(options =>
    {
        // WARNING!!! 兼容旧版（不使用Model参数校验）（如：请求参数中枚举值不存在，则会返回400错误）
        options.SuppressModelStateInvalidFilter = true;
    }).AddNewtonsoftJson(options =>
    {
        // 启用null值和空字符串转换为值类型报错问题的Converter
        options.SerializerSettings.Converters.Add(new CustomNumbericDefaultValueConverter());
        // 修改时间的序列化方式
        options.SerializerSettings.Converters.Add(new IsoDateTimeConverter() { DateTimeFormat = "yyyy/MM/dd HH:mm:ss" });
        options.SerializerSettings.ContractResolver = new DefaultContractResolver();
        options.SerializerSettings.NullValueHandling = NullValueHandling.Ignore;
    })
    // 兼容text/plain和text/html的请求
    .AddTextFormatters();

var app = builder.Build();

// 使用猫酷基础依赖
app.UseMallcooMvcHandler(options =>
{
    options.EnableBuffering = true; // 支持多次读取Request Body问题
    options.EnableFileAuthRedirect = true;
});

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
}
app.UseStaticFiles();

app.UseRouting();
// 对 UseCors 的调用必须放在 UseRouting 之后，但在 UseAuthorization 之前。
// "Cors"为策略名称，与services.AddCors中的策略名称匹配
app.UseCors("Cors");
app.UseAuthorization();

app.MapControllerRoute("Default", "{mid}/{controller=Home}/{action=Index}/{id?}");
app.MapControllerRoute("Lsj", "{mid}/Lsj/{controller=Home}/{action=IndexForShop}/{id?}");
app.MapControllerRoute("TestApi", "Test/{action}/{id?}");

app.MapDefaultControllerRoute();

app.MapRazorPages();

app.Run();
