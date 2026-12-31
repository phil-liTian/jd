using Mc.ClientUser.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Business.ReturnConsumerCenter.Model
{
    /// <summary>
    /// 消费积分Model
    /// </summary>
    public class ReturnConsumeBonusDModel:BaseModel
    {
        #region 积分部分
        /// <summary>
        /// 积分异步处理状态
        /// </summary>
        public SyncState BonusSyncState { get; set; }
        /// <summary>
        /// 积分差值
        /// </summary>
        public double BonusDifference { get; set; }
        /// <summary>
        /// 扣除消费积分
        /// </summary>
        public double ComsumeBonus { get; set; }
        /// <summary>
        /// 实际扣除积分
        /// </summary>
        public double RealBonus { get; set; }
        /// <summary>
        /// 退积分异常提示
        /// </summary>
        public string BonusErrMsg { get; set; }
        /// <summary>
        /// 当前处理的退单ID
        /// </summary>
        public long CurrentReturnID { get; set; }
        #endregion

        public ReturnConsumeBonusDModel()
        {
            BonusSyncState = SyncState.Success;
        }
    }
}
