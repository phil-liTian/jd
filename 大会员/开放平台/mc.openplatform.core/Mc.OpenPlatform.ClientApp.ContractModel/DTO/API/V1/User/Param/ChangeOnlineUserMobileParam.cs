using Mc.Mall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.User
{
    /// <summary>
    /// [修改线上会员手机号]参数
    /// </summary>
    public class ChangeOnlineUserMobileParam : BaseParam
    {
        /// <summary>
        /// 新手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 旧手机号
        /// </summary>
        public string OldMobile { get; set; }

        /// <summary>
        /// 第三方CRM关联ID
        /// </summary>
        public string RefID { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string Remark { get; set; }

        /// <summary>
        /// 修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        /// 修改人
        /// </summary>
        public string Updator { get; set; }

    }
}
