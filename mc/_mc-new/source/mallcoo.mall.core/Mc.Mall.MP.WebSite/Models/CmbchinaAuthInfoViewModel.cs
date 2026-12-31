namespace Mc.Mall.MP.WebSite.Models
{
    /// <summary>
    /// 招商银行开放平台商户账号授权信息ViewModel
    /// </summary>
    public class CmbchinaAuthInfoViewModel
    {
        /// <summary>
        /// 主键Id
        /// </summary>
        public long? ID { get; set; }

        /// <summary>
        /// 是否授权
        /// </summary>
        public bool IsAuthorized { get; set; }
        /// <summary>
        /// 授权账号
        /// </summary>
        public string AppID { get; set; }
        /// <summary>
        /// 秘钥
        /// </summary>
        public string AppSecrect { get; set; }
    }
}