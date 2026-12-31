using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace YiJia.Tenant.ContractModel
{
    public class MallShopListResponse : ResponseModel<MallShopFloorItemModel>
    {

    }
    public class MallShopFloorItemModel
    {
        public List<KeyValuePair<string, string>> Floors { get; set; } = new List<KeyValuePair<string, string>>();

        public List<ShopItemModel> Shops { get; set; } = new List<ShopItemModel>();

        /// <summary>
        /// 一级业态
        /// </summary>
        public List<string> Commercials { get; set; } = new List<string>();
    }


    public class ShopItemModel
    {
        public string ID;
        public string Name;
        public string Code;
    }
}
