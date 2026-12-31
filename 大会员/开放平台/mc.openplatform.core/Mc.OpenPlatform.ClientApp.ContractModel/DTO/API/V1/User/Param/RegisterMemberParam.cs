using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.User
{
    /// <summary>
    /// 会员注册 接口参数
    /// </summary>
    public class RegisterMemberParam
    {
        /// <summary>
        /// 手机号
        /// </summary>
        public String Mobile { get; set; }

        /// <summary>
        /// 会员卡号
        /// </summary>
        public String CardNo { get; set; }

        /// <summary>
        /// 会员卡级id
        /// </summary>
        public string CardTypeId { get; set; }

        /// <summary>
        /// 会员卡级名称
        /// </summary>
        public String CardTypeTitle { get; set; }

        /// <summary>
        /// 注册时间
        /// </summary>
        public DateTime CreateTime { get; set; }
    }
}
