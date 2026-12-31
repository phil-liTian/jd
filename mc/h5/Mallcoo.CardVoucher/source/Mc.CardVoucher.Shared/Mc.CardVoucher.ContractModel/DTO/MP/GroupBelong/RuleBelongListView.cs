using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ContractModel.DTO.MP.GroupBelong
{
    /// <summary>
    /// 券分配管理列表查询条件DTO
    /// </summary>
    public class RuleBelongListView
    {
        /// <summary>
        /// 集团券模板ID
        /// </summary>
        public long GroupRuleID { get; set; }

        /// <summary>
        /// 券模板主键ID
        /// </summary>
        public long RuleID { get; set; }
        
        /// <summary>
        /// 接受分配商场ID集合
        /// </summary>
        public List<long> DistributeMallIDList { get; set; }

        /// <summary>
        /// 集团ID
        /// </summary>
        public long GroupID { get; set; }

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
