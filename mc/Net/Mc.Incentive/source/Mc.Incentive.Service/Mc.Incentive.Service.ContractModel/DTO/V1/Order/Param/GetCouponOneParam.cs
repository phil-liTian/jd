using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Incentive.Service.ContractModel.DTO.V1.Order
{
    /// <summary>
    /// 领取单份卡券
    /// </summary>
    public class GetCouponOneParam : BaseParam
    {
        /// <summary>
        /// 满赠参与记录主ID[必填]
        /// </summary>
        public long OrderID { get; set; }
        
        /// <summary>
        /// UserID[必填]
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 发券记录ID[必填]
        /// </summary>
        public string SendID { get; set; }

        /// <summary>
        /// 投放ID(Coupon.PutInCouponManage._id)[必填]
        /// </summary>
        public long PICMID { get; set; }

        /// <summary>
        /// 发送赠品时间[必填]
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
