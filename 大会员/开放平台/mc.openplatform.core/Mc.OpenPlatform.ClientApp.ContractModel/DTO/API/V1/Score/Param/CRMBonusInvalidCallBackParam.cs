using Mc.ClientUser.Enum;
using Mc.OpenPlatform.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Score.Param
{
    /// <summary>
    /// CRM积分处理结果入参
    /// </summary>
    public class CRMBonusInvalidCallBackParam : BaseParam
    {
        /// <summary>
        /// 积分动作
        /// </summary>
        public ScoreEvent BonusAction { get; set; }
        /// <summary>
        /// 积分申请单号
        /// </summary>
        public string RefID { get; set; }
        /// <summary>
        /// 作废原因
        /// </summary>
        public string Desc { get; set; }
        /// <summary>
        /// 会员ID
        /// </summary>
        public String CardRefID { get; set; }
    }
}
