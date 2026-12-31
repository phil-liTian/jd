using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ContractModel.HeYue.Request
{
    /// <summary>
    /// 获取秒杀详情
    /// </summary>
    public class GetHYSeckillDetailRequest
    {

        /// <summary>
        /// 活动ID
        /// </summary>
        public long SeckillID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }
    }
}
