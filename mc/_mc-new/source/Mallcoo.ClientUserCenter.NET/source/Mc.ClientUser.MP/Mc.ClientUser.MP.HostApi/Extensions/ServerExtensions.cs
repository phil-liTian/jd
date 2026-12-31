namespace Mc.ClientUser.MP.HostApi
{
    // Request.GetServerMapPath
    public static class ServerExtensions
    {
        public static string GetServerMapPath(this HttpRequest request, string filePath)
        {
            if (filePath == null)
            {
                throw new ArgumentNullException(nameof(filePath));
            }
            var webHostEnvironment = request.HttpContext.RequestServices.GetService<IWebHostEnvironment>();
            if (webHostEnvironment == null)
            {
                throw new ArgumentNullException(nameof(webHostEnvironment));
            }
            var fullFilePath = $"{webHostEnvironment.ContentRootPath.TrimEnd('/')}/{filePath.TrimStart('~').TrimStart('/')}";
            //if (!Directory.Exists(fullFilePath))
            //{
            //    Directory.CreateDirectory(fullFilePath);
            //}
            return fullFilePath;
        }
    }
}
