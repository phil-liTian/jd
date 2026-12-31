using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace YiJia.Tenant.ContractModel.Analysis.BI
{
    public class BIConsumeAmountItemModel : BIAnalysisBaseModel
    {
        /// <summary>
        /// 店铺销售的总金额的总和
        /// </summary>
        public double total_amount_sum_1001 { get; set; }
        /// <summary>
        /// 店铺销售的销售坪效
        /// </summary>
        public double custommeasure232_1001 { get; set; }
    }
}
