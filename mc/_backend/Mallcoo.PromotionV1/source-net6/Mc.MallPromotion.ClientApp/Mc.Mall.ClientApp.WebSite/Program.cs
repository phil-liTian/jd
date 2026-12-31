using Mallcoo.AspNetCore.Formatter;
using Mallcoo.AspNetCore.Mobile.Web;
using Mc.Mall.ClientApp.WebSite.App_Start;
using Mc.Mall.ClientApp.WebSite.Filters;
using Mc.Mall.ClientApp.WebSite.Middleware;
using Microsoft.AspNetCore.Mvc.Formatters;
using Microsoft.Net.Http.Headers;
using System.Net.Mime;
using System.Text.RegularExpressions;

var builder = WebApplication.CreateBuilder(args);


// 启用猫酷基础依赖
builder.Services.AddControllersWithViews(options =>
{
    //filter顺序放在最前面
    options.Filters.Add<GlobalConfig_ls_Attribute>();
});
builder.ConfigureMallcooMvcHosting(options =>
{
    options.EnableMinThreads = true;
    options.AllowSynchronousIO = true;
    options.EnableExceptionFilter = true;
    options.InitMinThreads = 200;
});

/*if (builder.Environment.IsDevelopment())
{
    builder.WebHost.UseUrls("https://home1.m-t.mallcoo.cn:8080");
}*/

// Add services to the container.
builder.Services.AddControllersWithViews()
  .AddNewtonsoftJson(option =>
  {
      option.SerializerSettings.DateFormatString = "yyyy/MM/dd HH:mm:ss";
  })
  .AddTextFormatters();


// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.InitClient();

var app = builder.Build();

app.UseMallcooMvcHandler(options =>
{
    options.EnableBuffering = true;
    options.EnableFileAuthRedirect = true;
});

// 将Framework IHttpHandler 升级为 AspNetCore Middleware
app.MapWhen(context => Regex.IsMatch(context.Request.Path.ToString(), "MP_verify_{*}.txt"), appBuilder =>
{
    appBuilder.UseMiddleware<MpVerifyMiddleware>();
});

// Configure the HTTP request pipeline.
/*if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
}*/

app.UseStaticFiles();

app.UseRouting();

/*app.UseSwagger();
app.UseSwaggerUI();*/

app.UseAuthorization();

app.MapControllerRoute(
    name: "Invoke",
    pattern: "Test/{action}",
    defaults: new { controller = "Test", action = "Invoke" }
    );

app.MapControllerRoute(
    name: "Default",
    pattern: "{mid}/{controller=Promotion}/{action=List}/{id?}",
     defaults: new { controller = "Promotion", action = "List" }
     );

app.Run();