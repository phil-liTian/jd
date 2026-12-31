
using Mc.Mall.MP.Repository;
using System.Web;

namespace Mc.Mall.MP.WebSite.Util
{
    public class Server
    {
        public static string MapPath(string path)
        {
            var _env = RepositoryContainer.Resolve<IWebHostEnvironment>();
            string contentRootPath = AppDomain.CurrentDomain.BaseDirectory;
            if (path.StartsWith("/"))
            {
                path=path.Substring(1);
            }
            string fullPath = Path.Combine(contentRootPath, path);
            return fullPath;
        }
    }
}
