using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Service.ContractModel
{
    public class AddOrderStatisticsRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 统计类型 1|秒，2|分，3|时，4|天
        /// </summary>
        public int Category { get; set; }

        public string GetSearchKey()
        {
            return $"{Category}";
        }
    }
    public class GetOrderStatisticsRequest : RequestModel
    {
        /// <summary>
        /// 统计类型 1|秒，2|分，3|时，4|天
        /// </summary>
        public int Category { get; set; }

        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
    }

    public class OrderStatisticModel
    {
        public int ParkOrderStatus { get; set; }

        public string Time { get; set; }

        public long Count { get; set; }
    }
    public class GetOrderStatisticsResponse : ResponseModel<List<OrderStatisticModel>>
    {

    }
}
