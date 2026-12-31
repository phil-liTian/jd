using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.User
{
    /// <summary>
    /// 扣减积分记录
    /// </summary>
    public class GetDeductScoreRecordModel
    {
        /// <summary>
        /// 事务（交易）ID
        /// </summary>
        public string TransID { get; set; }
        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        /// 猫酷会员卡号
        /// </summary>
        public string MallCardNo { get; set; }
        /// <summary>
        /// 积分扣减时间
        /// </summary>
        public DateTime TradeTime { get; set; }
        /// <summary>
        /// 积分扣减值
        /// </summary>
        public double Score { get; set; }
    }
}
