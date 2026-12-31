using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace YiJia.Tenant.ContractModel.BI
{
    public class ShopSalesDataModel
    {
        /// <summary>
        /// 商户ID
        /// </summary>
        public string _shop_id_dim { get; set; }
        /// <summary>
        /// 店铺销售的销售坪效（月均）
        /// </summary>
        public float custommeasure209_1001 { get; set; }
        /// <summary>
        /// 店铺销售的实收金额的总和
        /// </summary>
        public float payment_amount_sum_1001 { get; set; }
        /// <summary>
        /// 店铺销售的实收金额-同比/环比
        /// </summary>
        public float? payment_amount_sum_1001_loop { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public string mallid_dim { get; set; }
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



    public class ShopThirdSalesAvgModel
    {
        /// <summary>
        /// 销售坪效（月均）
        /// </summary>
        public float custommeasure209_1001 { get; set; }
        /// <summary>
        /// 商场名
        /// </summary>
        public string mallname_dim { get; set; }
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
    }


    public class ShopSalesAvgModel
    {
        /// <summary>
        /// 商户ID
        /// </summary>
        public string _shop_id_dim { get; set; }
        /// <summary>
        /// 店铺销售的销售坪效（月均）
        /// </summary>
        public float custommeasure209_1001 { get; set; }
        /// <summary>
        /// 店铺销售的销售坪效
        /// </summary>
        public float custommeasure232_1001 { get; set; }
        /// <summary>
        /// 商场名
        /// </summary>
        public string mallname_dim { get; set; }
        /// <summary>
        /// 店铺名(事件)
        /// </summary>
        public string shopname_dim { get; set; }
        /// <summary>
        /// 三级业态(ToB)
        /// </summary>
        public string _third_commercial_type_to_b_dim { get; set; }
    }


    public class FiscalAmountModel
    {
        /// <summary>
        /// 商户ID
        /// </summary>
        public string _shop_id_dim { get; set; }
        /// <summary>
        ///      店铺销售的实收金额的总和
        /// </summary>
        public double payment_amount_sum_1001 { get; set; }
    }

    public class LastFiscalAmountModel
    {
        /// <summary>
        /// 商户ID
        /// </summary>
        public string _shop_id_dim { get; set; }
        /// <summary>
        ///   店铺销售的实收金额的总和
        /// </summary>
        public double payment_amount_sum_1001 { get; set; }
    }

    public class ShopCurrentSalesAvgModel
    {
        /// <summary>
        /// 商户ID
        /// </summary>
        public string _shop_id_dim { get; set; }
        /// <summary>
        /// 店铺销售的销售坪效（月均)
        /// </summary>
        public double custommeasure209_1001 { get; set; }
    }

    public class LastFiscalShopSalesAvgModel
    {
        /// <summary>
        /// 商户ID
        /// </summary>
        public string _shop_id_dim { get; set; }
        /// <summary>
        /// 店铺销售的销售坪效（月均）
        /// </summary>
        public double custommeasure209_1001 { get; set; }
    }

    public class FiscalShopThirdSalesAvgModel
    {
        /// <summary>
        /// 商场名
        /// </summary>
        public string mallname_dim { get; set; }
        /// <summary>
        /// 商户ID
        /// </summary>
        public string _shop_id_dim { get; set; }
        /// <summary>
        /// 三级业态
        /// </summary>
        public string _third_commercial_type_to_b_dim { get; set; }
        /// <summary>
        /// 店铺销售的销售坪效（月均）
        /// </summary>
        public double custommeasure209_1001 { get; set; }
    }

    public class LastFiscalShopThirdSalesAvgModel
    {
        /// <summary>
        /// 商场名
        /// </summary>
        public string mallname_dim { get; set; }
        public string mallid_dim { get; set; }
        /// <summary>
        /// 商户ID
        /// </summary>
        public string _shop_id_dim { get; set; }
        /// <summary>
        /// 三级业态
        /// </summary>
        public string _third_commercial_type_to_b_dim { get; set; }
        /// <summary>
        /// 店铺销售的销售坪效（月均）
        /// </summary>
        public double custommeasure209_1001 { get; set; }
    }
}
