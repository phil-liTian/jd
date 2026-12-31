using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel
{
    public class SmartSearchResponse
    {
        /// <summary>
        /// 商品列表
        /// </summary>
        public List<SearchSModel> SearchList { get; set; }

        public int page = 0;
    }

    #region 搜索信息 SearchSModel
    /// <summary>
    /// 搜索信息
    /// </summary>
    public class SearchSModel
    {
        /// <summary>
        /// 搜索内容ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 搜索内容名称
        /// </summary>
        public string Name { get; set; }
        
        /// <summary>
        /// 搜索结果类型
        /// </summary>
        public SearchResultType SearchResultType { get; set; }

        /// <summary>
        /// 商品状态
        /// </summary>
        public OnSaleStatus OnSaleStatus { get; set; }
    }
    #endregion
}
