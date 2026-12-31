using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ShoppingMall.Enum;
using ShoppingMall.Enum.ProductDelivery;

namespace ShoppingMall.CMS.BusinessModel
{
    /// <summary>
    /// 产品查询类
    /// </summary>
    public class ProductSearch
    {
        public int OnSaleStatus { get; set; }

        #region 公共商品库
        /// <summary>
        /// 渠道ID
        /// </summary>
        public long ChannelID { get; set; }

        /// <summary>
        /// 商品分类ID
        /// </summary>
        public long CategoryID { get; set; }

        /// <summary>
        /// 商品来源
        /// </summary>
        public ProductSource ProductSource { get; set; }

        #endregion

        public string Keyword { get; set; }

        public string Name { get; set; }

        public string Code { get; set; }
        public string SkuCode { get; set; }

        public bool? NeedBooking { get; set; }

        public int? Status { get; set; }

        /// <summary>
        /// 是否商场查询
        /// </summary>
        public bool IsMall { get; set; }
        /// <summary>
        /// 是否包含下架的商品
        /// </summary>
        public bool IsIncludeOffline { get; set; }

        /// <summary>
        /// 第几页
        /// </summary>
        public int PageIndex { get; set; }

        /// <summary>
        /// 每页大小
        /// </summary>
        public int PageSize { get; set; }

        /// <summary>
        ///集团
        /// </summary>
        public long GroupID { get; set; }

        /// <summary>
        /// 商场
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商户
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 是否是公共商品库
        /// </summary>
        public bool IsPCL { get; set; }

        /// <summary>
        /// 排序字段
        /// </summary>
        public string sf { get; set; }

        /// <summary>
        /// 排序的方式，正序或者倒序
        /// </summary>
        public string sd { get; set; }

        /// <summary>
        /// 是否排除公共商品库商品
        /// </summary>
        public bool ExcludePublic { get; set; }

        /// <summary>
        /// 楼层
        /// </summary>
        public string Floor { get; set; }

        /// <summary>
        /// 投放渠道
        /// </summary>
        public DeliveryChannelType DeliveryChannelType { get; set; }

        /// <summary>
        /// 投放渠道商品状态
        /// </summary>
        public DeliveryChannelStatus? ChannelSaleStatus { get; set; }

        /// <summary>
        /// 是否仅直播间
        /// </summary>
        public bool? OnlyLiveBroadcast { get; set; }

        /// <summary>
        /// 导出 根据权限来
        /// </summary>
        public List<long> ShopIDList { get; set; }

        public ProductSearch()
        {
            this.PageSize = 10;
            ShopIDList = null;
        }
    }
}
