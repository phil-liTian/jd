using Mallcoo.Lib.Enum;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.BusinessModel.Request
{
    public class GetProductListRequest
    {
        public long? categoryId { get; set; }

        public int typeId { get; set; }

        public int pi { get; set; }

        public int ps { get; set; }

        public string pNameLike { get; set; }

        public bool iCan { get; set; }

        public decimal myBonus { get; set; }

        /// <summary>
        /// 是否是小程序首页，用于小程序首页瀑布流
        /// </summary>
        public bool miniIndex { get; set; }

        /// <summary>
        /// 分类类型 1： 精选分类 2：一级分类， 默认为1
        /// </summary>
        public int categoryType { get; set; }

        /// <summary>
        /// 一级分类ID，当且仅当categroyType=2时有效，0表示全部一级分类
        /// </summary>
        public long parentCategoryID { get; set; }

        public List<long> refIds { get; set; }


        public long? _sid { get; set; }
        /// <summary>
        /// refIds 的活动类型
        /// </summary>
        public RefType refType { get; set; }

        /// <summary>
        /// product 若传值查找 同店铺同类商品+其他店铺同类的商品。支持瀑布流展示；
        /// </summary>
        public long productID { get; set; }

        /// <summary>
        /// 平台默认0,目前仅针对抖音小程序 24
        /// </summary>
        public DeliveryChannelType Platform { get; set; }

        public GetProductListRequest()
        {
            typeId = 1;
            pi = 1;
            ps = 10;
            pNameLike = null;
            iCan = false;
            myBonus = 0;
            miniIndex = false;
            categoryType = 1;
            parentCategoryID = 0;
            refIds = new List<long>();
            refType = RefType.MoneyOff;
        }
    }

    /// <summary>
    /// 活动类型
    /// </summary>
    public enum RefType
    {
        /// <summary>
        /// 满减活动
        /// </summary>
        MoneyOff = 1,

        /// <summary>
        /// 勋章活动
        /// </summary>
        Medal=10

    }
}
