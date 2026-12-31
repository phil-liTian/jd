using Mallcoo.Lib.Enum;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Request
{
    /// <summary>
    /// 新商品搜索接口入参
    /// </summary>
    public class ProductSearchRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 页码
        /// </summary>
        public int PageIndex { get; set; }

        /// <summary>
        /// 每页数量
        /// </summary>
        public int PageSize { get; set; }

        /// <summary>
        /// 搜索关键字
        /// </summary>
        public string KeyWord { get; set; }

        /// <summary>
        /// 排序类型 （1：按照商品配置的“Rank”排序，101：上架时间降序，102：上架时间升序，201：价格降序，202：价格升序，301：积分降序，302：积分升序） 
        /// </summary>
        public int SortType { get; set; }

        /// <summary>
        /// 来源 0 默认 1 餐饮
        /// </summary>
        public int SourceType { get; set; } = 0;

        /// <summary>
        /// 平台默认0,目前仅针对抖音小程序 24
        /// </summary>
        public DeliveryChannelType Platform { get; set; }

        public ProductSearchRequest() {
            PageIndex = 1;
            PageSize = 10;
            SortType = 1;
            SourceType = 0;
        }
    }
}
