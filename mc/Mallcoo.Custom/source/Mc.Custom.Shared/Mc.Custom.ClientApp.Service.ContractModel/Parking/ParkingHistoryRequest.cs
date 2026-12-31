using Mc.Custom.Enum.Parking;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.Parking
{
    public class ParkingHistoryRequest
    {
        /// <summary>
        /// 广场
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 日期（年月日）
        /// </summary>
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
        /// 用户手机
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        /// 会员卡号
        /// </summary>
        public string CardNo { get; set; }
        /// <summary>
        /// 用户姓名
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 是否员工
        /// </summary>
        public bool IsStaff { get; set; }
        /// <summary>
        /// 是否商户
        /// </summary>
        public bool IsShop { get; set; }
        /// <summary>
        /// 是否临时车
        /// </summary>
        public bool IsTemporary { get; set; }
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
        /// 车牌颜色（黄，蓝，绿，黑，白，未知）
        /// </summary>
        public CarNoColor CarNoColor { get; set; }
        /// <summary>
        /// 车辆类型
        /// </summary>
        public string CarType { get; set; }
        /// <summary>
        /// 是否异常放行
        /// </summary>
        public bool IsException { get; set; }
        /// <summary>
        /// 进出状态 （正常进出，重复进场，重复出场）
        /// </summary>
        public int Status { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        public string Remarks { get; set; }
        /// <summary>
        /// 车品牌
        /// </summary>
        public string CarBrands { get; set; }
        /// <summary>
        /// 发票号
        /// </summary>
        public string InvoiceNo { get; set; }
    }
}
