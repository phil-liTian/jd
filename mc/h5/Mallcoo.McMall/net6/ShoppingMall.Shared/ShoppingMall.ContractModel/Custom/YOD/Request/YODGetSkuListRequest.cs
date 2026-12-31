using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ContractModel.Custom.YOD.Request
{
    /// <summary>
    /// 获取sku级别的分页
    /// </summary>
    public class YODGetSkuListRequest
    {
        /// <summary>
        /// 商品名称或商品编号模糊搜索
        /// </summary>
        public string Keyword { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 页码
        /// </summary>
        public int PageIndex { get; set; }

        /// <summary>
        /// 页数
        /// </summary>
        public int PageSize { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public YODGetSkuListRequest() {
            PageIndex = 1;
            PageSize = 10;
        }
    }
}
