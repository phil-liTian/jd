using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Customization.Model
{
    public class TrafficModel
    {
        /// <summary>
        /// 车场供应商
        /// </summary>
        public string Supplier { get; set; }
        /// <summary>
        /// 总车位数
        /// </summary>
        public int TotalCount { get; set; }
        /// <summary>
        /// 剩余车位数(只记录当天数据)
        /// </summary>
        public int EmptyCount { get; set; }
        /// <summary>
        /// 进场数量
        /// </summary>
        public int InCount { get; set; }

        /// <summary>
        /// 出场数量
        /// </summary>
        public int OutCount { get; set; }
    }
}
