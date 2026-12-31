using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Incentive.Service.ContractModel.DTO.V1.Order
{
    /// <summary>
    /// 赠送抽奖机会接口的传入实体
    /// </summary>
    public class GetLotteryOneParam : BaseParam
    {
        /// <summary>
        /// 满赠参与记录主ID[必填]
        /// </summary>
        public long OrderID { get; set; }

        /// <summary>
        /// 用户ID[必填]
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 抽奖机会记录ID[必填]
        /// </summary>
        public string SendID { get; set; }

        /// <summary>
        /// 抽奖ID(Lottery.BasicInformation._id)[必填]
        /// </summary>
        public long BIID { get; set; }

        /// <summary>
        /// 赠送时间[必填]
        /// </summary>
        public DateTime SendTime { get; set; }

        /// <summary>
        /// 操作人ID【MP后台补赠时必填】
        /// </summary>
        public long OperatingID { get; set; }
        /// <summary>
        /// 操作人名称【MP后台补赠时必填】
        /// </summary>
        public string OperatingName { get; set; }
        /// <summary>
        /// 操作 说明/描述
        /// </summary>
        public string OperatingMsg { get; set; }
    }
}
