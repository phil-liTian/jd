using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.HL
{
    /// <summary>
    /// 港汇 恒隆地锁通知
    /// </summary>
    public class HengLongFloorLockRequest
    {
        /// <summary>
        /// 请求AppID
        /// </summary>
        public string AppID { get; set; }

        /// <summary>
        /// 通知事件
        /// </summary>
        public string Event { get; set; }

        /// <summary>
        /// 地锁状态
        /// </summary>
        public string LockState { get; set; }

        /// <summary>
        /// 车位状态
        /// </summary>
        public string ParkingState { get; set; }


        /// <summary>
        /// 车牌号
        /// </summary>
        public string CarNumber { get; set; }


        /// <summary>
        /// 地锁编号
        /// </summary>
        public string LockNum { get; set; }


        /// <summary>
        /// 商户设备编号（枪编号）
        /// </summary>
        public string OutDeviceNum { get; set; }


        /// <summary>
        /// 是否商户降锁
        /// </summary>
        public string IsOutLift { get; set; }


        /// <summary>
        /// 商户升降锁编号
        /// </summary>
        public string OutLiftNum { get; set; }


        /// <summary>
        /// 地锁升降时间
        /// </summary>
        public string LiftTime { get; set; }


        /// <summary>
        /// 时间戳
        /// </summary>
        public string Timestamp { get; set; }

        /// <summary>
        /// 随机字符串
        /// </summary>
        public string NonceStr { get; set; }

        /// <summary>
        /// 签名
        /// </summary>
        public string Sign { get; set; }

    }
}
