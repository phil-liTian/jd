using Mc.Content.Entity;

namespace Mc.Content.MP.ClientApp.WebSite.Util
{
    public class Server
    {
        public static string MapPath(string path)
        {
            var _env = RepositoryContainer.Resolve<IWebHostEnvironment>();
            //string contentRootPath = _env.ContentRootPath;
            string contentRootPath = AppDomain.CurrentDomain.BaseDirectory;
            string fullPath = Path.Combine(contentRootPath, path);
            return fullPath;
        }
    }
}
