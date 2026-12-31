using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.XTD
{
    /// <summary>
    /// VIP车位
    /// </summary>
    public class VIPParkingAreaModel
    {
        /// <summary>
        /// 车场编号
        /// </summary>
        public string ParkID { get; set; }
        /// <summary>
        /// 预约区域ID
        /// </summary>
        public long AreaID { get; set; }
        /// <summary>
        /// 区域编号
        /// </summary>
        public string ParkAreaCode { get; set; }
        /// <summary>
        /// 预留时间
        /// </summary>
        public long ReservedDuration { get; set; }
        /// <summary>
        /// 预约积分
        /// </summary>
        public double ReservationBonus { get; set; }
        /// <summary>
        /// 预约规则
        /// </summary>
        public string ReservationRule { get; set; }
        /// <summary>
        /// 会员卡类型
        /// </summary>
        public List<MallCardTypeModel> MallCardTypes { get; set; }
        /// <summary>
        /// 预约限制
        /// </summary>
        public long? ReservationLimit { get; set; }
        /// <summary>
        /// 空车位数
        /// </summary>
        public int Inventory { get; set; }
        /// <summary>
        /// 预约状态
        /// 1.可预约
        /// 2.已预约
        /// 3.无车位
        /// 4.已达上限
        /// 5.积分不足
        /// 6.等级不足
        /// 7.当前时段不可预约
        /// </summary>
        public int ReservationStatus{ get; set; }
        /// <summary>
        /// 预约按钮显示文案
        /// </summary>
        public string ReservationBtnText { get; set; }
    }
    /// <summary>
    /// 会员卡类型
    /// </summary>
    public class MallCardTypeModel
    {
        /// <summary>
        /// id
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }
    }
}
