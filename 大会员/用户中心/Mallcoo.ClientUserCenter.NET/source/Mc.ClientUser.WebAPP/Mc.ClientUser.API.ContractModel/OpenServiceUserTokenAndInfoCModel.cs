using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.API.ContractModel
{
    public class OpenServiceUserTokenAndInfoCModel
    {
        /// <summary>
        /// 网页授权接口调用凭证,注意：此access_token与基础支持的access_token不同
        /// </summary>
        public string Access_Token { get; set; }

        /// <summary>
        /// Access_Token 的有效时间
        /// </summary>
        public string Expires_In { get; set; }

        /// <summary>
        /// 用户凭证（微信是openid；支付宝是user_id）
        /// </summary>
        public string OpenID { get; set; }

        /// <summary>
        /// 手机号码
        /// </summary>
        public string Mobile { get; set; }
        
        /// <summary>
        /// 性别
        /// </summary>
        public string Sex { get; set; }

        /// <summary>
        /// 姓名
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        /// 生日
        /// </summary>
        public string PersonBirthday { get; set; }
    }

    public class OpenServiceUserTokenAndInfoCModelResponse : ResponseModel<OpenServiceUserTokenAndInfoCModel>
    {

    }
}
