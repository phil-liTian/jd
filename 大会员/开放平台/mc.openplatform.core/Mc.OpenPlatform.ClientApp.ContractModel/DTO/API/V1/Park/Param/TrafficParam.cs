using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Park.Param
{
    public class TrafficParam
    {
        /// <summary>
        /// 车场编码
        /// </summary>
        public string ParkCode { get; set; }

        /// <summary>
        /// 推送时间
        /// </summary>
        public DateTime SendTime { get; set; } = DateTime.Now;

        /// <summary>
        /// 进场数量
        /// </summary>
        public int InCount { get; set; }

        /// <summary>
        /// 出场数量
        /// </summary>
        public int OutCount { get; set; }

        /// <summary>
        /// 空车位数
        /// </summary>
        public int EmptyCount { get; set; }
    }
}
