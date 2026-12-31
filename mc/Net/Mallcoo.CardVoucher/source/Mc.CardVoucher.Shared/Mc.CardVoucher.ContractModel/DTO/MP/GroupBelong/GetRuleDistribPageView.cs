using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ContractModel.DTO.MP.GroupBelong
{
    /// <summary>
    /// 集团券分配至商场设置列表分页 入参DTO
    /// </summary>
    public class GetRuleDistribPageView
    {
        /// <summary>
        /// 集团ID
        /// </summary>
        public long GroupID { get; set; }

        /// <summary>
        /// 集团券模板ID
        /// </summary>
        public long GroupRuleID { get; set; }

        /// <summary>
        /// 批量分配库存选择的商场ID集合
        /// </summary>
        public List<long> ChosenMallIDList { get; set; }

        #region 分页
        /// <summary>
        /// 当前页码
        /// </summary>
        public int PageIndex { get; set; }

        /// <summary>
        /// 显示条数
        /// </summary>
        public int PageSize { get; set; }
        #endregion
    }
}
