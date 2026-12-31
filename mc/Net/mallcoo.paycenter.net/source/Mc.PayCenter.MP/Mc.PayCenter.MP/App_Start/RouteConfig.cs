namespace Mc.PayCenter.MP
{
    public class RouteConfig
    {
        public static void RegisterRoutes(WebApplication app)
        {
            app.MapControllerRoute(
                name: "Default",
                pattern: "{controller=Home}/{action=Index}/{id?}");
        }
    }
}
