using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.NoPlateCar
{
    public class ScanEnterModel
    {
        /// <summary>
        /// 场地编号
        /// </summary>
        public string ParkId { get; set; }
        /// <summary>
        /// OpenId
        /// </summary>
        public string OpenId { get; set; }
        /// <summary>
        /// 卡号
        /// </summary>
        public string CardNo { get; set; }
        /// <summary>
        /// 闸机号
        /// </summary>
        public string EnterCode { get; set; }

        /// <summary>
        /// 虚拟车牌号
        /// </summary>
        public string PlateNo { get; set; }
    }


    public class ScanExitModel
    {
        /// <summary>
        /// 场地编号
        /// </summary>
        public string ParkId { get; set; }
        /// <summary>
        /// 虚拟车牌
        /// </summary>
        public string OpenId { get; set; }
        /// <summary>
        /// 虚拟车牌
        /// </summary>
        public string PlateNo { get; set; }
        /// <summary>
        /// 闸机号
        /// </summary>
        public string ExitCode { get; set; }

        /// <summary>
        /// 线下订单号
        /// </summary>
        public string ThirdOrderNo { get; set; }
    }

    public class NoPlateCarModel
    {
        /// <summary>
        /// 车牌号
        /// </summary>
        public string PlateNo { get; set; }
        /// <summary>
        /// 入场时间
        /// </summary>
        public DateTime? EntryTime { get; set; }
        /// <summary>
        /// 出场时间
        /// </summary>
        public DateTime? ExitTime { get; set; }

        /// <summary>
        /// 金额
        /// </summary>
        public decimal? TotalAmount { get; set; }

        /// <summary>
        /// 是否免费
        /// </summary>
        public bool IsFree { get; set; } = false;
    }

    /// <summary>
    /// 出口实时日志
    /// </summary>
    public class RealTimePlate {
        public string PlateNo { get; set; }
    }

    /// <summary>
    /// 出口实时日志
    /// </summary>
    public class CurrentParkFee
    {
        public decimal TotalAmount { get; set; }

        public decimal payable { get; set; }
    }
}
