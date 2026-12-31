using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ShoppingMall.CMS.WebSite
{
    public class GroupActivityRequest<T>
    {
        public GAType GAType { get; set; }
        public int GroupCount { get; set; }
        public bool IsParentDisCount { get; set; }
        /// <summary>
        /// 数据
        /// </summary>
        public T Products { get; set; }
    }


    public class ItemListRequest
    {
        public string ShopName { get; set; }
        public long ProductID { get; set; }
        public string ProductName { get; set; }
        public string ProductCode { get; set; }
        public string PhotoUrl { get; set; }
        public string PhotoFullUrl { get; set; }
        public decimal MarketPrice { get; set; }
        public long StoreCount { get; set; }
        public string PropertyValueNames { get; set; }
        public string PropertyValueIds { get; set; }
        public long Rank { get; set; }
        public List<ItemPriceList> GroupLadderItems { get; set; }
    }
    public class ItemPriceList
    {
        /// <summary>
        /// 拼团价
        /// </summary>
        public decimal GroupPrice { get; set; }
        /// <summary>
        /// 需支付价格
        /// </summary>
        public decimal Price { get; set; }
        /// <summary>
        /// 需支付积分
        /// </summary>
        public int Points { get; set; }
        public GLItemType GLItemType { get; set; }
    }
}