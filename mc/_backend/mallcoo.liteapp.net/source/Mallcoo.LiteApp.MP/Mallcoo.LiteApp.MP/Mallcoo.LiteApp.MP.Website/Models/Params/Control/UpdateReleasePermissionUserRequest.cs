namespace Mallcoo.LiteApp.MP.Website.Models.Params.Control
{
    public class UpdateReleasePermissionUserRequest
    {
        /// <summary>
        /// 小程序配置ID
        /// </summary>
        public long MiniAppId { get; set; }
        /// <summary>
        /// 小程序类型
        /// </summary>
        public int MiniAppType { get; set; }
        /// <summary>
        /// 后台账号
        /// </summary>
        public string UserName { get; set; }
    }
}
