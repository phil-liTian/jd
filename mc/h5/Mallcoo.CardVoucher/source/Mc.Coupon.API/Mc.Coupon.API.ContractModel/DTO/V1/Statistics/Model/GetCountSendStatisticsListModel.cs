using Mc.CardVoucher.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.ContractModel.DTO.V1.Statistics
{
    /// <summary>
    /// 券发放统计数量（分页，每日/每月 数量统计） 出参
    /// </summary>
    public class GetCountSendStatisticsListModel
    {
        /// <summary>
        /// 券模板ID
        /// </summary>
        public long CVRID { get; set; }

        /// <summary>
        /// 券模板名
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 副标题
        /// </summary>
        public string Subtitle { get; set; }

        /// <summary>
        /// 券类别
        /// </summary>
        public CardVoucherType Type { get; set; }

        /// <summary>
        /// 总发券量
        /// </summary>
        public long TotalCount { get; set; }

        /// <summary>
        /// 集合实体
        /// </summary>
        public List<GetCountSendStatisticsList_Out> GetCountSendStatisticsOutList { get; set; }

    }
}
