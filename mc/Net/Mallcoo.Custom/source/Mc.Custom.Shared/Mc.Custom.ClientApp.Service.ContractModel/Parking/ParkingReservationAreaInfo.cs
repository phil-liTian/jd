using Mc.Custom.Enum.Parking;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.Parking
{
    public class ParkingReservationAreaInfoRequest : RequestModel
    {
        public long MallID { get; set; }
        public long UID { get; set; }
        public int AreaConfigId { get; set; }
    }
    public class ParkingReservationAreaInfoResponse : ResponseModel<ParkingReservationAreaInfoModel>
    {

    }

    public class ParkingReservationAreaInfoModel
    {
        public long ID { get; set; }
        public string AreaCode { get; set; }
        public string ParkId { get; set; }
        public string AreaId { get; set; }
        public string Name { get; set; }
        public int Inventory { get; set; }
        public string Address { get; set; }
        public IEnumerable<ReservationTimeConfigModel> TimeConfig { get; set; }
        public ReservationTimeConfigModel RenewTimeConfig { get; set; }
        public string RuleLink { get; set; }
        public ParkingReservationOrderStatus LastOrderStatus { get; set; }
        public string OrderNo { get; set; }
        public string PlateNo { get; set; }
        public double Amount { get; set; }
        public string PayOrderID { get; set; }
    }

    public class ReservationTimeConfigModel
    {
        /// <summary>
        /// 时长-分钟
        /// </summary>
        public int Minute { get; set; }
        /// <summary>
        /// 金额
        /// </summary>
        public double Amount { get; set; }
        /// <summary>
        /// 积分
        /// </summary>
        public double Bonus { get; set; }
    }
}
