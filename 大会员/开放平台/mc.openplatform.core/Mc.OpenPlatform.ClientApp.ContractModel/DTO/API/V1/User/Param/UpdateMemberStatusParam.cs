using Mc.Mall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.User
{
    /// <summary>
    /// [更新会员状态接口]参数
    /// </summary>
    public class UpdateMemberStatusParam : BaseParam
    {
        /// <summary>
        /// 第三方会员ID（crm会员ID）
        /// </summary>
        public string ThirdPartyCardID { get; set; }
        /// <summary>
        /// 会员状态，默认-1（ -1|删除 ）
        /// </summary>
        public Status MallCardStatus { get; set; } = Status.Deleted;
    }
}
