namespace Mc.ClientUser.API.Business.Model
{
    public class WechatLoginByAuthCodeData
    {
        /// <summary>
        /// 猫酷用户ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 猫酷商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 猫酷登录Token
        /// </summary>
        public string Token { get; set; }

        /// <summary>
        /// 猫酷项目类型
        /// </summary>
        public long ProjectType { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 第三方平台用户ID（微信）
        /// </summary>
        public string OpenID { get; set; }
        
        /// <summary>
        /// OpenID加密字符串
        /// </summary>
        public string SignID { get; set; }
    }
}