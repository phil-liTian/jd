using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.ContractModel.DTO.V1.Statistics
{
    /// <summary>
    /// 撤销核销记录列表（分页） 出参
    /// </summary>
    public class GetCancelUseListModel
    {
        /// <summary>
        /// 实体
        /// </summary>
        public List<GetCancelUseList_Out> GetCancelUseOutList { get; set; }
    }
}
