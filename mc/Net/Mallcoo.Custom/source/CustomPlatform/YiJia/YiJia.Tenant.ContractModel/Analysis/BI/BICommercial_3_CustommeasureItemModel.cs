using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace YiJia.Tenant.ContractModel.Analysis.BI
{
    public class BICommercial_3_CustommeasureItemModel : BIAnalysisBaseModel
    {
        /// <summary>
        /// 一级业态（toB）
        /// </summary>
        public string _commercial_type_to_b_dim { get; set; }
        /// <summary>
        /// 二级业态（toB）
        /// </summary>
        public string _sub_commercial_type_to_b_dim { get; set; }
        /// <summary>
        /// 三级业态(ToB)
        /// </summary>
        public string _third_commercial_type_to_b_dim { get; set; }
        /// <summary>
        /// 店铺销售的销售坪效（月均）
        /// </summary>
        public double custommeasure209_1001 { get; set; }
    }
}
