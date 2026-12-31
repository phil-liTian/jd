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
    public class UpdateMemberInfoParam : BaseParam
    {
        /// <summary>
        /// 第三方会员ID（crm会员ID）
        /// </summary>
        public string ThirdPartyCardID { get; set; }

        /// <summary>
        /// {当前等级:string VipGrade;当前积分:double Bonus;会员卡ID：ThirdPartyCardID；会员卡号：ThirdPartyCardNo}
        /// </summary>
        public Dictionary<string, string> UpdateDic { get; set; }

    }
}
