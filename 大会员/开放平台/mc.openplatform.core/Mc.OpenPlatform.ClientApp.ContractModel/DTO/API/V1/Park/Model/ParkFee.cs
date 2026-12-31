using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Park.Model
{
    /// <summary>
    /// 缴费信息
    /// </summary>
    public class ParkFee
    {
        /// <summary>
        /// 猫酷车场ID
        /// </summary>
        public long ParkID { get; set; }

        /// <summary>
        /// 车场名称
        /// </summary>
        public string ParkName { get; set; }

        /// <summary>
        ///车牌号
        /// </summary>
        public string PlateNo { get; set; }

        /// <summary>
        /// 小票号
        /// </summary>
        public string Barcode { get; set; }

        /// <summary>
        /// 入场时间
        /// </summary>
        public string EntryTime { get; set; }

        /// <summary>
        /// 停车时长（分钟）
        /// </summary>
        public int ParkingMinutes { get; set; }

        /// <summary>
        /// 停车总费用（分）
        /// </summary>
        public double ParkingTotalFee { get; set; }

        /// <summary>
        /// 本次要支付的停车费用（分）
        /// </summary>
        public double ParkingFee { get; set; }

        /// <summary>
        /// 已支付金额（分）
        /// </summary>
        public double PaidAmount { get; set; }

        /// <summary>
        /// 缴费查询方式 (0:输入车牌号，1:磁卡，2:二维码小票，3:条形码小票)
        /// </summary>
        //public int PayType { get; set; }

        /// <summary>
        /// 缴费Url(跳猫酷轻应用页面)
        /// </summary>
        public string Url { get; set; }

    }
}
