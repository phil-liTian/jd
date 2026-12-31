using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.YTG.Request
{
    /// <summary>
    /// 获取商品列表
    /// </summary>
    public class YtgGetProductRequest: RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 已知商品ID  集合,按照顺序返回
        /// </summary>
        public List<long> ProductIDList { get; set; }


        /// <summary>
        /// 获取数量
        /// </summary>
        public int PageSize { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public YtgGetProductRequest()
        {
            PageSize = 10;
        }
    }
}
