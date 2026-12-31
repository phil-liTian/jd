using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace YiJia.Tenant.ContractModel.BI
{
    public class ShopContractAnalysisModel
    {
        /// <summary>
        /// 商户ID
        /// </summary>
        public string _shop_id_dim { get; set; }

        /// <summary>
        /// 店铺销售的实收金额的总和
        /// </summary>
        public float payment_amount_sum_1001 { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public string _mall_id_dim { get; set; }
        /// <summary>
        /// 商场名
        /// </summary>
        public string mallname_dim { get; set; }
        /// <summary>
        /// 店铺名(店铺)
        /// </summary>
        public string _shop_name_dim { get; set; }
        /// <summary>
        /// 楼层名
        /// </summary>
        public string _floor_name_dim { get; set; }
        /// <summary>
        /// 铺位号
        /// </summary>
        public string _door_no_dim { get; set; }
        /// <summary>
        /// 一级业态（toB）
        /// </summary>
        public string _commercial_type_to_b_dim { get; set; }
        /// <summary>
        /// 二级业态（toB）
        /// </summary>
        public string _sub_commercial_type_to_b_dim { get; set; }
        /// <summary>
        /// 三级业态（toB）
        /// </summary>
        public string _third_commercial_type_to_b_dim { get; set; }

        /// <summary>
        /// 门牌号
        /// </summary>
        public string _house_number_dim { get; set; }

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
    }
}
