using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.HeYue.Request
{
    /// <summary>
    /// 获取活动商品列表
    /// </summary>
    public class GetHYActiviyRequest: RequestModel
    {

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get;set; }

        /// <summary>
        /// 秒杀活动ID
        /// </summary>
        public long SeckillID { get;set; }

        /// <summary>
        /// 分页获取商品 -页数
        /// </summary>
        public int Page { get;set; }

        /// <summary>
        ///分页获取商品 - 每页数量
        /// </summary>
        public int Size { get; set; }
    }
}
