using Mc.CardVoucher.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.ContractModel.DTO.V1.Statistics
{
    /// <summary>
    /// 获取券核销统计列表（分页，支持按照券名称来查询） 实体
    /// </summary>
    public class GetUseStatisticsList_Out
    {
        /// <summary>
        /// 券模板名称
        /// </summary>
        public long CVRID { get; set; }

        /// <summary>
        /// 券名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 券副标题
        /// </summary>
        public string SubTitle { get; set; }

        /// <summary>
        /// 券类型
        /// </summary>
        public CardVoucherType Type { get; set; }
    }
}
