using Mc.Custom.Entity;
using Mc.Custom.Enum.XTD;
using Mc.Mall.Code;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.Custom.MP.WebSite.Models.XTD
{
    public class ReservationOrderModel
    {
        /// <summary>
        /// 用户名
        /// </summary>
        [SubDisplayName("用户名称", 2)]
        public  string UserName { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        [SubDisplayName("用户ID", 3)]
        public  long UserId { get; set; }
        /// <summary>
        /// 手机号
        /// </summary>
        [SubDisplayName("手机号", 4)]
        public  string Mobile { get; set; }
        /// <summary>
        /// 预约时间
        /// </summary>
        [SubDisplayName("预约时间", 5)]
        public DateTime ReservationTime { get; set; }
        /// <summary>
        /// 进场时间
        /// </summary>
        [SubDisplayName("预约进场时间", 5)]
        public DateTime? EnterTime { get; set; }
        /// <summary>
        /// 出场时间
        /// </summary>
        [SubDisplayName("预约进场时间", 5)]
        public DateTime? LeaveTime { get; set; }
        /// <summary>
        /// 订单状态
        /// </summary>
        public XTDParkingReservationOrderStatus Status { get; set; }
        /// <summary>
        /// 状态名称 
        /// </summary>
        public string StatusName { get { return Status.GetDesc(); } }
        /// <summary>
        /// 车牌号
        /// </summary>
        [SubDisplayName("车牌",1)]
        public string PlateNo { get; set; }

        /// <summary>
        /// 操作人
        /// </summary>
        public string Operator { get; set; }
        /// <summary>
        /// 操作ID
        /// </summary>
        public string OperatorID { get; set; }
        /// <summary>
        /// 操作时间
        /// </summary>
        public string OperatorTime { get; set; }
    }
}