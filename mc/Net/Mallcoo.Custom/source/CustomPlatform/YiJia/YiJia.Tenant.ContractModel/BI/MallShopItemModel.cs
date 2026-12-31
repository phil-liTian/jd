using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace YiJia.Tenant.ContractModel.BI
{
    public class MallShopItemModel
    {
        public int index_count { get; set; }
        public long _mall_id_dim { get; set; }
        public string _shop_id_dim { get; set; }
        public string _shop_code_dim { get; set; }
        public string _floor_id_dim { get; set; }
        public string _floor_name_dim { get; set; }
        public string _commercial_type_to_b_dim { get; set; }
        public string _sub_commercial_type_to_b_dim { get; set; }
        public string _third_commercial_type_to_b_dim { get; set; }
        public string _shop_name_dim { get; set; }
        public string _mall_name_dim { get; set; }
    }
}
