using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Incentive.ClientApp.ContractModel.DTO.V1.Lapp._201704
{
    /// <summary>
    /// [初始化满赠发券接口]参数
    /// </summary>
    public class InitIncentiveParam: LappBaseParam
    {
        /// <summary>
        /// 用户ID【必传】
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 大POS盒子扫描积分记录ID
        /// </summary>
        public string PPRID { get; set; }

        /// <summary>
        /// 是否为新用户
        /// </summary>
        public bool IsNewUser { get; set; }
    }
}
