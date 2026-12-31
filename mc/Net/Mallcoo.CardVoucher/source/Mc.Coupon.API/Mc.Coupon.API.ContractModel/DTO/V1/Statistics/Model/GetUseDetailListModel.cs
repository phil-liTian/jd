using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.ContractModel.DTO.V1.Statistics
{
    /// <summary>
    /// 核销明细列表 分页，按核销时间倒叙排列 出参
    /// </summary>
    public class GetUseDetailListModel
    {
        /// <summary>
        /// 实体集合
        /// </summary>
        public List<GetUseDetailList_Out> GetUseDetailOutList { get; set; }
    }
}
