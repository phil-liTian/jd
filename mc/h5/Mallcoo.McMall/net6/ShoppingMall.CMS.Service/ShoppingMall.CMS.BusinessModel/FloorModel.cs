using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel
{
    /// <summary>
    /// 楼层
    /// </summary>
    public class FloorModel
    {
        public long ID { get; set; }

        public string Name { get; set; }
    }

    /// <summary>
    /// 楼层商户
    /// </summary>
    public class FloorShopModel: FloorModel
    { 
    
        public List<FloorShopInfo> ShopList { get; set; }

        public FloorShopModel()
        {
            ShopList=new List<FloorShopInfo>();
        }
    }

    /// <summary>
    /// 楼层商户集合
    /// </summary>
    public class FloorShopInfo
    {
        public long ShopID { get; set; }

        public string Name { get; set; }
    }
}
