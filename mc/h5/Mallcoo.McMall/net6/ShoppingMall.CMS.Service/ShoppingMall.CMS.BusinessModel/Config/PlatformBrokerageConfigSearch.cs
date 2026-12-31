using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Config
{
    public class PlatformBrokerageConfigSearch
    {
        /// <summary>
        ///集团ID
        /// </summary>
        public long GroupID { get; set; }

        /// <summary>
        ///商场ID
        /// </summary>
        public long? MallID { get; set; }

        /// <summary>
        ///商场名称
        /// </summary>
        public string MallName { get; set; }

        /// <summary>
        ///商户ID
        /// </summary>
        public long? ShopID { get; set; }

        /// <summary>
        /// 商户名称
        /// </summary>
        public string ShopName { get; set; }

        /// <summary>
        /// 商品渠道ID（ProductChannel.ID）
        /// </summary>
        public long? ProductChannelID { get; set; }

         /// <summary>
        /// 第几页
        /// </summary>
        public int PageIndex { get; set; }

        /// <summary>
        /// 每页大小
        /// </summary>
        public int PageSize { get; set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        public PlatformBrokerageConfigSearch()
        {
            this.PageIndex = 1;
            this.PageSize = 10;
        }
    }
}
