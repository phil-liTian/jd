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
    public class BonusVerifyInformParam : BaseParam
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
        /// 处理备注
        /// </summary>
        public string Desc { get; set; }
        /// <summary>
        /// 最终获得积分值
        /// </summary>
        public double? Bonus { get; set; }
        /// <summary>
        /// 积分审核状态
        /// </summary>
        public BonusVerifyStatus? BonusVerifyStatus { get; set; }
        /// <summary>
        /// 积分审核时间
        /// </summary>
        public DateTime? BonusVerifyTime { get; set; }
        /// <summary>
        /// 会员当前可用积分
        /// </summary>
        public double? CurrentBonus { get; set; }

        /// <summary>
        /// 异步处理状态[0：未设置,1：成功,2：待处理,3：处理中,4：失败]
        /// </summary>
        public int AsyncStatus { get; set; }
    }
}
