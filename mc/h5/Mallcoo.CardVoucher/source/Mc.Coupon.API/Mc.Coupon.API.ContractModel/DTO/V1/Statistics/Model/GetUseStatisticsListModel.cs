using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.ContractModel.DTO.V1.Statistics
{
    /// <summary>
    /// 获取券核销统计列表（分页，支持按照券名称来查询） 出参
    /// </summary>
    public class GetUseStatisticsListModel
    {
        /// <summary>
        /// 实体集合
        /// </summary>
        public List<GetUseStatisticsList_Out> GetUseStatisticsOutList { get; set; }
    }
}
