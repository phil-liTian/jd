using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ContractModel.DTO.MP.Rule
{
    /// <summary>
    /// 适用商户导出Excel 接口入参
    /// </summary>
    public class JoinShopExportRequest
    {
        /// <summary>
        /// 集团ID【集团券必填】
        /// </summary>
        public long GroupID { get; set; }

        /// <summary>
        /// 商场ID【商场券必填】
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 券模板ID【必填】
        /// </summary>
        public long RuleID { get; set; }
    }
}
