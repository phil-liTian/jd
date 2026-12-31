using Mallcoo.AspNetCore.Mobile.Web;
using Mc.Mall.ClientApp.WebSite;
using Mc.Mall.ClientApp.WebSite.Filters;
using Mc.Mall.ClientApp.WebSite.Middleware;
using System.Text.RegularExpressions;
using Mallcoo.AspNetCore.Formatter;
using Mc.Mobile.WebSite.Util;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews(options =>
{
    options.Filters.Add<GlobalConfig_ls_Attribute>();
});
builder.ConfigureMallcooMvcHosting(options =>
{
    options.EnableMinThreads = true;
    options.AllowSynchronousIO = true;
    options.EnableExceptionFilter = true;
});


//if (builder.Environment.IsDevelopment())
//{
//    builder.WebHost.UseUrls("http://localhost:8080");
//}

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

// ��Framework IHttpHandler ����Ϊ AspNetCore Middleware
app.MapWhen(context => Regex.IsMatch(context.Request.Path.ToString(), "MP_verify_{*}.txt"), appBuilder =>
{
    appBuilder.UseMiddleware<MpVerifyMiddleware>();
});

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
}

app.UseStaticFiles();

app.UseRouting();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.DocExpansion(Swashbuckle.AspNetCore.SwaggerUI.DocExpansion.None);
    });
}

app.UseAuthorization();

app.MapControllerRoute(
    name: "Invoke",
    pattern: "Test/{action}",
    defaults: new { controller = "Test", action = "Invoke" }
    );

app.MapControllerRoute(
    name: "WXPay",
    pattern: "Pay/{action}",
    defaults: new { controller = "Pay", action = "WXPay" }
    );

app.MapControllerRoute(
    name: "Service",
    pattern: "Service/{action}/{id?}",
    defaults: new { controller = "Service" }
    );

app.MapControllerRoute(
    name: "Default",
    pattern: "{mid}/{controller=Home}/{action=Index}/{id?}",
     defaults: new { controller = "Home", action = "Index" }
     );

app.Run();
