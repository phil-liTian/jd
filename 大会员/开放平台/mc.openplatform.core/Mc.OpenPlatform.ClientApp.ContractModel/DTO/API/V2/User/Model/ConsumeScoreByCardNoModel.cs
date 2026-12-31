using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V2.User
{
    /// <summary>
    /// 消费增加积分
    /// </summary>
    public class ConsumeScoreByCardNoModel
    {
        /// <summary>
        /// 本次积分
        /// </summary>
        public double Score { get; set; }
        /// <summary>
        /// 当前总积分
        /// </summary>
        public double CurScore { get; set; }
        /// <summary>
        /// 操作时间
        /// </summary>
        public DateTime OperateTime { get; set; }
    }
}
