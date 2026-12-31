namespace Mallcoo.LiteApp.ClientApp.WebSite.Models.jd
{
    public class JdUserRegisterAndLoginModel
    {
        //
        // 摘要:
        //     用户ID
        public long UID { get; set; }

        //
        // 摘要:
        //     MallID
        public long MallID { get; set; }

        //
        // 摘要:
        //     登陆Token
        public string Token { get; set; }

        //
        // 摘要:
        //     项目类型
        public long ProjectType { get; set; }

        //
        // 摘要:
        //     手机号
        public string Mobile
        {
            get
            {
                if (!string.IsNullOrWhiteSpace(_Mobile) && _Mobile.StartsWith("Phone"))
                {
                    return "";
                }

                return _Mobile;
            }
            set
            {
                _Mobile = value;
            }
        }

        //
        // 摘要:
        //     手机号
        private string _Mobile { get; set; }


        /// <summary>
        /// 是否是注册
        /// </summary>
        public bool IsRegister { get; set; }
        /// <summary>
        /// jd的唯一标志
        /// </summary>
        public string OpenId { get; set; }

        /// <summary>
        /// 	xid为openId的升级版
        /// </summary>
        public string XId { get; set; }
    }
}
