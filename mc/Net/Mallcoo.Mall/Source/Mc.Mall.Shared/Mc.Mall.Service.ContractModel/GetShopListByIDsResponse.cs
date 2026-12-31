using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Service.ContractModel
{
    /// <summary>
    /// 根据商户ID集合获取其对应的商户基本信息 出参
    /// </summary>
    public class GetShopListByIDsResponse
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID;
        /// <summary>
        /// 商户集合
        /// </summary>
        public List<GetShopListByIDs> ShopList;
    }

    /// <summary>
    /// 根据商户ID集合获取其对应的商户基本信息 Model
    /// </summary>
    public class GetShopListByIDs
    {
        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID;
        /// <summary>
        /// 商户名
        /// </summary>
        public String Name;

        /// <summary>
        /// 商户Logo
        /// </summary>
        public string Logo { get; set; }

        /// <summary>
        /// 一级业态ID
        /// </summary>
        public int CommercialTypeID { get; set; }

        /// <summary>
        /// 一级业态名称
        /// </summary>
        public string CommercialTypeName { get; set; }

        /// <summary>
        /// 楼层系统id
        /// </summary>
        public int FloorID;

        /// <summary>
        ///所在楼层
        /// </summary>
        public string FloorName;

        /// <summary>
        /// 铺位号
        /// </summary>
        public string DoorNo { get; set; }
    }
}
