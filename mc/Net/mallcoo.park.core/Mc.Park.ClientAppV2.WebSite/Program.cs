using Mallcoo.AspNetCore.Formatter;
using Mallcoo.AspNetCore.Mobile.Web;
using Mc.Park.ClientApp.WebSite;
using Mc.Park.ClientApp.WebSite.Middleware;
using Newtonsoft.Json;
using System.Text.RegularExpressions;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();
builder.Services.AddControllersWithViews(options =>
{

}).AddNewtonsoftJson(option =>
{
    option.SerializerSettings.NullValueHandling = NullValueHandling.Ignore;
    option.SerializerSettings.DateFormatString = "yyyy'-'MM'-'dd' 'HH':'mm':'ss";
}).AddTextFormatters();
builder.ConfigureMallcooMvcHosting(options =>
{
    //options.EnableGlobalFilter = false;
    options.EnableMinThreads = true;
    options.AllowSynchronousIO = true;
    options.EnableCors = true;
    options.EnableModelBindFromBodyOrForm = true;
});
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
ServiceConfig.Init();

var app = builder.Build();
app.UseMallcooMvcHandler(options =>
{
    options.EnableBuffering = true;
    options.EnableFileAuthRedirect = true;
});

app.MapWhen(context => Regex.IsMatch(context.Request.Path.ToString(), @"^.*_.*$"), appBuilder =>
{
    appBuilder.UseMiddleware<UndLineFixedMiddleware>();
});

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseStaticFiles();
//app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseSwagger();
app.UseSwaggerUI();

app.UseAuthorization();

//app.MapRazorPages();
app.MapControllerRoute(
    name: "Invoke",
    pattern: "Test/{action}",
    defaults: new { controller = "Test", action = "Invoke" }
    );
app.MapControllerRoute(
    name: "ParkV3",
    pattern: "{mid}/ParkV3/{controller=Home}/{action=Index}/{id?}",
    new { area = "ParkV3" }
    );
app.MapControllerRoute(
  name: "Default",
  pattern: "{mid}/{controller=Home}/{action=Index}/{id?}",
    defaults: new { controller = "Home", action = "Index" }
    );
app.Run();
