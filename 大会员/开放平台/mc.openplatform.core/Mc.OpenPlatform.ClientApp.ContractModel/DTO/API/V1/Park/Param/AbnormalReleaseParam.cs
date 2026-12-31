using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Park.Param
{
    public class AbnormalReleaseParam
    {
        /// <summary>
        /// 车场Code
        /// </summary>
        public string ParkCode { get; set; }
        /// <summary>
        /// 批量数据
        /// </summary>
        public List<AbnormalReleaseModel> AbnormalReleases { get; set; }
    }

    public class AbnormalReleaseModel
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
        /// 应收金额
        /// </summary>
        public double AccountNeed { get; set; }

        /// <summary>
        /// 实收金额
        /// </summary>
        public double AmountReceived { get; set; }

        /// <summary>
        /// 放行原因
        /// </summary>
        public string Reason { get; set; }
    }
}
