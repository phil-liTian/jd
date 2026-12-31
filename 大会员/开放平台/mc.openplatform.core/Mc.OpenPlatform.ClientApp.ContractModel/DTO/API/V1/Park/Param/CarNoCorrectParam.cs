using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Park.Param
{
    public class CarNoCorrectParam
    {
        /// <summary>
        /// 车场Code
        /// </summary>
        public string ParkCode { get; set; }
        /// <summary>
        /// 批量数据
        /// </summary>
        public List<CarNoCorrectModel> CarNoCorrects { get; set; }
    }
    public class CarNoCorrectModel
    {
        /// <summary>
        /// 位置 1：进口 2：出口
        /// </summary>
        public int Place { get; set; }

        /// <summary>
        /// 识别车牌号
        /// </summary>
        public string OcrCarNo { get; set; }

        /// <summary>
        /// 修改车牌号
        /// </summary>
        public string CorCarNo { get; set; }

        /// <summary>
        /// 修改时间
        /// </summary>
        public DateTime CorTime { get; set; }

        /// <summary>
        /// 停车类型  1：临停 2：月租 3：特殊车辆
        /// </summary>
        public int ParkingType { get; set; }

        /// <summary>
        /// 修改原因
        /// </summary>
        public string Reason { get; set; }

        /// <summary>
        /// 修改人
        /// </summary>
        public string Editor { get; set; }
    }

}
