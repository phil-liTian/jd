

namespace Mc.OpenPlatform.ClientApp.WebSite.Core
{
    /// <summary>
    /// 常见方法
    /// </summary>
    public static class Common
    {
        #region 判断请求是否来自微信客户端

        public static bool IsFromMp(this HttpRequest request)
        {
            string userAgent = request.Headers["User-Agent"].ToString();
            return userAgent.ToLower().Contains("micromessenger");        
        }

        #endregion
    }
}