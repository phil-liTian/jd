namespace Mallcoo.LiteApp.MP.Website.Models.Params
{
    public class VersionDeleteRequest
    {
        /// <summary>
        /// 小程序的appid
        /// </summary>
        public long MiniAppId { get; set; }

        /// <summary>
        /// 小程序AppId
        /// </summary>
        public string AppId { get; set; }

        /// <summary>
        /// 需要退回的版本号
        /// </summary>
        public string AppVersion { get; set; }
    }
}
