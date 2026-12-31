using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.Parking
{
    public class ParkingReservationOrderListRequest : PageRequestModel
    {
        public long UID { get; set; }
        public long MallID { get; set; }
    }

    public class ParkingReservationOrderListResponse : ResponseModel<IEnumerable<ParkingReservationOrderListModel>>
    {

    }

    public class ParkingReservationOrderListModel
    {
        /// <summary>
        /// 订单创建时间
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
        /// 订单状态
        /// </summary>
        public string StatusName { get; set; }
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
        /// 支付单号
        /// </summary>
        public string PayOrderID { get; set; }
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
