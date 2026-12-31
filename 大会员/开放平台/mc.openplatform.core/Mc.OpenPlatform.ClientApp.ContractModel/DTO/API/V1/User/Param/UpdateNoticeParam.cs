using Mc.Mall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.User
{
    /// <summary>
    /// [线下系统会员信息变更通知接口]参数
    /// </summary>
    public class UpdateNoticeParam : BaseParam
    {
        /// <summary>
        /// 第三方会员ID（crm会员ID）
        /// </summary>
        public string ThirdPartyCardID { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }

    }
}
