using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.ContractModel.ClientApp.Order
{
    /// <summary>
    /// 用户基本信息DTO
    /// </summary>
    public class UserInfoModel
    {
        /// <summary>
        /// 用户姓名
        /// </summary>
        public string NickName { get; set; }

        /// <summary>
        /// 会员卡号
        /// </summary>
        public string CardNo { get; set; }

        /// <summary>
        /// 用户手机号
        /// </summary>
        public string Mobile { get; set; }
    }
}
