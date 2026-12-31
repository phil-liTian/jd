using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.HeYue.Request
{
    /// <summary>
    /// 获取所有商场或者商户参与活动的秒杀商品
    /// </summary>
    public class GetHYSeckillProductRequest: RequestModel
    {

        /// <summary>
        /// 商场ID--仅商场ID，包含商户秒杀商品
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 当shopID时有效 1 商场所有包括商户  2 仅商户
        /// </summary>
        public int Type { get; set; }


        /// <summary>
        /// 分页获取商品 -页数
        /// </summary>
        public int Page { get; set; }

        /// <summary>
        ///分页获取商品 - 每页数量
        /// </summary>
        public int Size { get; set; }
    }
}
