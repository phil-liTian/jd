using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.User.Param
{
    /// <summary>
    /// 根据开放平台用户ID查询付费会员信息入参
    /// </summary>
    public class GetVipByOpenUserIDParam : BaseParam
    {
        /// <summary>
        /// 用户在当前应用下的唯一标识(相当于用户ID)
        /// </summary>
        public string OpenUserID { get; set; }
    }
}
