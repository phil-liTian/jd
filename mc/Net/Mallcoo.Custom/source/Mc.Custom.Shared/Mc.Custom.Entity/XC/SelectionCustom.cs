using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.XC
{
    /// <summary>
    /// 吾悦精选
    /// </summary>
    public class WYSelectionCustom: LBaseMPEntity
    {
        /// <summary>
        /// 头图
        /// </summary>
        public List<Banner> Banners { get; set; }
        /// <summary>
        /// 品牌活动
        /// </summary>
        public  Module BrandModule { get; set; }
        ///// <summary>
        ///// 精选好店
        ///// </summary>
        //public  Module GoodShopModule { get; set; }

    }
    /// <summary>
    /// 品牌推荐 
    /// </summary>

    public    class Module
    {
        /// <summary>
        /// 精选好店选择的类型
        /// </summary>
        public SelectType SelectType { get; set; } = SelectType.GroupBuy;
        /// <summary>
        /// 商铺
        /// </summary>

        public List<Shop> Shops { get; set; }
    }
    public class Shop
    {
        /// <summary>
        /// 商户Id
        /// </summary>
        public long Id { get; set; }
        /// <summary>
        /// 商户名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 商户类型
        /// </summary>
        public int TypeId { get; set; }
        /// <summary>
        /// 店铺logo
        /// </summary>

        public string Logo { get; set; }
    }

    public enum SelectType
    {
        /// <summary>
        /// 团购
        /// </summary>
        GroupBuy,
        /// <summary>
        /// 电商
        /// </summary>
        Ebusiness,

    }
}
