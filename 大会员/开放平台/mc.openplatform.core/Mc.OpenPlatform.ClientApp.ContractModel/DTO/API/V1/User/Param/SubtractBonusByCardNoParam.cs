using Mc.OpenPlatform.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.User
{
    /// <summary>
    /// 根据会员卡号扣减积分
    /// </summary>
    public class SubtractBonusByCardNoParam : BaseParam
    { 
        /// <summary>
      /// 会员卡号
      /// </summary>
        public string CardNo { get; set; }

        /// <summary>
        /// 需要扣减的积分
        /// </summary>
        public double Score { get; set; }

        /// <summary>
        /// 事物ID（当前应用下不得重复，保证提交的唯一性）
        /// </summary>
        public string TransID { get; set; }

        /// <summary>
        /// 积分事件
        /// </summary>
        public ScoreEvent ScoreEvent { get; set; }

        /// <summary>
        /// 积分原因
        /// </summary>
        public string Reason { get; set; }
    }
}
