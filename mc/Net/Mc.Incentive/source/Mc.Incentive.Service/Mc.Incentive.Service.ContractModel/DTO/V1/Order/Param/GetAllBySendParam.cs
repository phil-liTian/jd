using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Incentive.Service.ContractModel.DTO.V1.Order
{
    /// <summary>
    /// 一键补领传入实体
    /// </summary>
    public class GetAllBySendParam : BaseParam
    {
        /// <summary>
        /// 满赠参与记录（订单）ID[必填]
        /// </summary>
        public long OrderID { get; set; }

        /// <summary>
        /// UserID[必填]
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 赠送时间[必填]
        /// </summary>
        public DateTime SendTime { get; set; }

        /// <summary>
        /// 赠品状态（等待发送|1是后台服务发送赠品使用，发放失败|3是一键领取使用）[必填]
        /// </summary>
        public Enum.SendStateType SendState { get; set; }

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
