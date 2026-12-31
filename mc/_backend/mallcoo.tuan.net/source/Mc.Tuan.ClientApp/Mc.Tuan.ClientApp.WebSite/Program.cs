using Mallcoo.AspNetCore.Formatter;
using Mallcoo.AspNetCore.Mobile.Web;
using Mallcoo.Extensions.Hosting.Enums;

var builder = WebApplication.CreateBuilder(args);

builder.ConfigureMallcooMvcHosting(options =>
{
    options.EnableMinThreads = true;
    options.AllowSynchronousIO = true;
    options.EnableExceptionFilter = true;
});



builder.Services.AddControllersWithViews()
  .AddNewtonsoftJson(option =>
  {
      option.SerializerSettings.DateFormatString = "yyyy-MM-dd HH:mm:ss";
  })
  .AddTextFormatters();


builder.Services.AddEndpointsApiExplorer();






var app = builder.Build();

app.UseMallcooMvcHandler(options =>
{
    options.EnableBuffering = true;
    options.EnableDoubleSlashHandler = DoubleSlashHandlerType.ALL; // 启用URL中多斜杠问题兼容，默认不启用
    options.EnableFileAuthRedirect = true;
});

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();



app.MapControllerRoute(
    name: "invoke",
    pattern: "test/invoke",
    defaults: new { controller = "Invoke", action = "Index" }
    );

app.MapControllerRoute(
    name: "Default",
    pattern: "{mid}/{controller=Home}/{action=Index}/{id?}");

app.Run();
