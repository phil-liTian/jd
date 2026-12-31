using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.Parking
{
    public class ParkingReservationOrderDetailRequest : PageRequestModel
    {
        public long UID { get; set; }
        public long MallID { get; set; }
        public string OrderNo { get; set; }
    }

    public class ParkingReservationOrderDetailResponse : ResponseModel<ParkingReservationOrderDetailModel>
    {

    }

    public class ParkingReservationOrderDetailModel
    {
        /// <summary>
        /// 预约时间
        /// </summary>
        public string Time { get; set; }
        /// <summary>
        /// 订单号
        /// </summary>
        public string OrderNo { get; set; }
        /// <summary>
        /// 订单状态
        /// </summary>
        public int Status { get; set; }
        /// <summary>
        /// 车牌号
        /// </summary>
        public string Plate { get; set; }
        /// <summary>
        /// 预约区域名称
        /// </summary>
        public string AreaName { get; set; }
        /// <summary>
        /// 预约时长(分钟)
        /// </summary>
        public int ReservationMinute { get; set; }
        /// <summary>
        /// 支付类型
        /// </summary>
        public string PayMethod { get; set; }
        /// <summary>
        /// 支付方式(金额)
        /// </summary>
        public string PayType { get; set; }
        /// <summary>
        /// 支付金额
        /// </summary>
        public double Amount { get; set; }
        /// <summary>
        /// 支付积分
        /// </summary>
        public double Bonus { get; set; }
        /// <summary>
        /// 预约区域图片
        /// </summary>
        public string Image { get; set; }
        /// <summary>
        /// 预约规则链接
        /// </summary>
        public string RuleLink { get; set; }
        /// <summary>
        /// 订单创建时间
        /// </summary>
        public string CreateTime { get; set; }
        /// <summary>
        /// 是否有延长
        /// </summary>
        public bool IsRenew { get; set; }
        /// <summary>
        /// 预约到期临近时间
        /// </summary>
        public int ReservationTimeLimitNear { get; set; }
        /// <summary>
        /// 停车状态
        /// </summary>
        public string ParkingStatus { get; set; }
        /// <summary>
        /// 延长时长(分钟)
        /// </summary>
        public int RenewMinute { get; set; }
        /// <summary>
        /// 是否已入场
        /// </summary>
        public bool IsEnter { get; set; }
        /// <summary>
        /// 延长支付单号
        /// </summary>
        public string RenewPayOrderID { get; set; }
        /// <summary>
        /// 后台操作信息
        /// </summary>
        public string MPOperationMessage { get; set; }
    }
}
