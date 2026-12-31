namespace Mc.ClientUser.API.Business.Model
{
    public class UserLoginData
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
        /// 猫酷轻用户ID
        /// </summary>
        public string LightUID { get; set; }
    }
}