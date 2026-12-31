using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Request
{
    /// <summary>
    /// 获取享库存商品列表接口入参 
    /// </summary>
    public class GetXKCUNProductsRequest
    {

        /// <summary>
        /// 商场Id
        /// </summary>
        public long MallId { get; set; }

        /// <summary>
        /// 搜索关键字
        /// </summary>
        public string Keyword { get; set; }

        /// <summary>
        /// 省份Id
        /// </summary>
        public int PrceId { get; set; }

        /// <summary>
        /// 市区Id
        /// </summary>
        public int CityId { get; set; }

        /// <summary>
        /// 区域Id
        /// </summary>
        public int AreaId { get; set; }

        /// <summary>
        /// 排序类型
        /// </summary>
        public int SortType { get; set; }

        /// <summary>
        /// 当前页码
        /// </summary>
        public int PageIndex { get; set; }

        /// <summary>
        /// 每页数量
        /// </summary>
        public int PageSize { get; set; }

        public GetXKCUNProductsRequest() {
            PageIndex = 1;
            PageSize = 10;
            SortType = 1;
        }
    }
}
