using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel
{
    public class ProductChosenSearch
    {
        public string Keyword { get; set; }

        /// <summary>
        /// 第几页
        /// </summary>
        public int PageIndex { get; set; }

        /// <summary>
        /// 每页大小
        /// </summary>
        public int PageSize { get; set; }

        /// <summary>
        /// 商场
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商场
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 渠道
        /// </summary>
        public long ChannnelId { get; set; }

        /// <summary>
        /// 销售渠道 0 全部 1 通用渠道 2 抖音
        /// </summary>
        public int ChannelType { get; set; }

        /// <summary>
        /// 商品来源
        /// </summary>
        public ProductSource ProductSource { get; set; }

        public PhotoType PhotoType { get; set; }

        public string jsFunc { get; set; }

        public ProductChosenSearch()
        {
            this.PageSize = 10;
            this.PhotoType = Enum.PhotoType.ProductPhoto;
        }
    }
}
