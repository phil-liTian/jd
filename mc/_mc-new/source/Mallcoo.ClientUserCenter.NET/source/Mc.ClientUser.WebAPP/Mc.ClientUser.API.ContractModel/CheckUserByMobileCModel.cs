using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.API.ContractModel
{
    public class CheckUserByMobileCModel
    {
        /// <summary>
        /// 是否已存在手机号
        /// </summary>
        public bool IsMobileHas { get; set; }
        /// <summary>
        /// 手机号是否已绑定过微信
        /// </summary>
        public bool IsBindWx { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// MallID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 登陆Token
        /// </summary>
        public string Token { get; set; }

        /// <summary>
        /// 项目类型
        /// </summary>
        public long ProjectType { get; set; }
    }

    public class CheckUserByMobileResponse : ResponseModel<CheckUserByMobileCModel>
    {

    }
}
