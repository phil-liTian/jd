using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Request
{
    /// <summary>
    /// 更新购物车数量
    /// </summary>
    public class UpdateQtyShoppingCartRequest : RequestModel
    {
        /// <summary>
        /// 商场Id
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 购物车ID
        /// </summary>
        public long CartID { get; set; }

        /// <summary>
        /// 数量 正数添加   负数减少
        /// </summary>
        public int Quantity { get; set; }
    }
}
