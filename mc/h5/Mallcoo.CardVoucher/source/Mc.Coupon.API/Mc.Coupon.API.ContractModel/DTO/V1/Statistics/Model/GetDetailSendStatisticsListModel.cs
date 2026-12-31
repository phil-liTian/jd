using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.ContractModel.DTO.V1.Statistics
{
    /// <summary>
    /// 券发放统计明细（分页，每日发放明细） 出参
    /// </summary>
    public class GetDetailSendStatisticsListModel
    {
        /// <summary>
        /// 券发放统计明细 实体
        /// key：所属日期
        /// value：该所属日期下对应的发放券集合
        /// </summary>
        public Dictionary<string,List<GetDetailSendStatisticsList_Out>> GetDetailSendStatisticsDic { get; set; }
    }
}
