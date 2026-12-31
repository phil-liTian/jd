using Mc.Promotion.MP.Repository;

namespace Mc.Promotion.MP.WebSite.Util
{
    public class Server
    {
        public static string MapPath(string path)
        {
            var _env = RepositoryContainer.Resolve<IWebHostEnvironment>();
            string contentRootPath = _env.ContentRootPath;
            string fullPath = Path.Combine(contentRootPath, path);
            return fullPath;
        }
    }
}
