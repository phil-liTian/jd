using Mc.CardVoucher.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.ContractModel.DTO.V1.Statistics
{
    /// <summary>
    /// 获取券发放统计列表 出参
    /// </summary>
    public class GetSendStatisticsListModel
    {
        /// <summary>
        /// 券发放统计信息列表
        /// </summary>
        public List<GetSendStatisticsList_Out> GetSendStatisticsOutList { get; set; }
    }
}
