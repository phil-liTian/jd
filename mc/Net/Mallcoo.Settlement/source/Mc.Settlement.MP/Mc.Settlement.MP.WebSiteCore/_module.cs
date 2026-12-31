namespace Mc.Settlement.MP.WebSite
{
    public static class ext
    {
        internal static bool IsAjaxRequest(this HttpRequest request)
        {
            if (request?.Headers != null)
                return request.Headers["X-Requested-With"] == "XMLHttpRequest";
            return false;
        }
    }
}
