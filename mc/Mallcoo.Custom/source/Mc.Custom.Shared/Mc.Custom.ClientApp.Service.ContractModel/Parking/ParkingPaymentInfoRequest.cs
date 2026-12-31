using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.Parking
{
    public class ParkingPaymentInfoRequest
    {
        public long MallID { get; set; }
        public DateTime Date { get; set; }
        /// <summary>
        /// 识别车牌
        /// </summary>
        public string CarNoDiscern { get; set; }
        /// <summary>
        /// 修改车牌
        /// </summary>
        public string CarNoModify { get; set; }
        /// <summary>
        /// 进场时间
        /// </summary>
        public DateTime EnterTime { get; set; }
        /// <summary>
        /// 出场时间
        /// </summary>
        public DateTime LeaveTime { get; set; }
        /// <summary>
        /// 停留时间
        /// </summary>
        public float StopTimeSpan { get; set; }
        /// <summary>
        /// 应收金额
        /// </summary>
        public double Money { get; set; }
        /// <summary>
        /// 实收金额
        /// </summary>
        public double PayMoney { get; set; }
        /// <summary>
        /// 放行原因
        /// </summary>
        public string PassReason { get; set; }
    }
}
