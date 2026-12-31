using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace YiJia.Tenant.ContractModel.Analysis.BI
{
    public class BICommercial_3_ShopInfoCustommeasureListItemModel : BIAnalysisBaseModel
    {
        /// <summary>
        /// 开业时间
        /// </summary>
        public string _open_time_dim { get; set; }
        /// <summary>
        /// 结业时间
        /// </summary>
        public string _end_time_dim { get; set; }
        /// <summary>
        /// 店铺建筑面积
        /// </summary>
        public string _shop_structure_area_dim { get; set; }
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
        public double? custommeasure209_1001 { get; set; }
        /// <summary>
        /// 店铺销售的实收金额的总和
        /// </summary>
        public double? payment_amount_sum_1001 { get; set; }
    }
}
