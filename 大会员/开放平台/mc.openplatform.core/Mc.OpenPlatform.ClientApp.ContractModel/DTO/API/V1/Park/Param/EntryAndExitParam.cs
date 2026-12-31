using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Park.Param
{
    /// <summary>
    /// 进出场纪录
    /// </summary>
    public class EntryAndExitParam
    {
        /// <summary>
        /// 车场编码
        /// </summary>
        public string ParkCode { get; set; }

        /// <summary>
        /// data
        /// </summary>
        public List<EntryAndExitModel> EntryAndExits { get; set; }
    }

    public class EntryAndExitModel
    {
        /// <summary>
        /// 识别车牌号
        /// </summary>
        public string OcrCarNo { get; set; }

        /// <summary>
        /// 修改车牌号
        /// </summary>
        public string CorCarNo { get; set; }

        /// <summary>
        /// 是否员工
        /// </summary>
        public bool IsEmployee { get; set; } = false;

        /// <summary>
        /// 是否商户
        /// </summary>
        public bool IsShop { get; set; } = false;

        /// <summary>
        /// 停车类型  1：临停 2：月租 3：特殊车辆
        /// </summary>
        public int ParkingType { get; set; }

        /// <summary>
        /// 进场时间
        /// </summary>
        public DateTime InTime { get; set; }

        /// <summary>
        /// 出场时间
        /// </summary>
        public DateTime OutTime { get; set; }

        /// <summary>
        /// 停车时长(分钟)
        /// </summary>
        public int ParkingTimes { get; set; }

        /// <summary>
        /// 车牌颜色
        /// </summary>
        public string PlateColor { get; set; }

        /// <summary>
        /// 车辆类型
        /// </summary>
        public string CarType { get; set; }

        /// <summary>
        /// 是否异常放行
        /// </summary>
        public bool IsAbnormalRelease { get; set; } = false;

        /// <summary>
        /// 进出状态 1:正常进场 2:重复进场 3:正常出场 4:重复出场
        /// </summary>
        public int InOutType { get; set; }

        /// <summary>
        /// 车品牌
        /// </summary>
        public string CarBrand { get; set; }

        /// <summary>
        /// 发票号
        /// </summary>
        public string InvoiceNo { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string Remark { get; set; }
    }
}
