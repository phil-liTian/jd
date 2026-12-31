using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ContractModel.DTO.MP.GroupBelong
{
    /// <summary>
    /// 集团分配至商场的可用库存更改接口入参
    /// </summary>
    public class OperatingBelongStoreView
    {
        /// <summary>
        /// 集团ID
        /// </summary>
        public long GroupID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 集团券模板ID
        /// </summary>
        public long GroupRuleID { get; set; }

        /// <summary>
        /// 商场券模板ID
        /// </summary>
        public long MallRuleID { get; set; }

        /// <summary>
        /// 调整库存（正数是加，复数是减）
        /// </summary>
        public int StoreCount { get; set; }
    }
}
