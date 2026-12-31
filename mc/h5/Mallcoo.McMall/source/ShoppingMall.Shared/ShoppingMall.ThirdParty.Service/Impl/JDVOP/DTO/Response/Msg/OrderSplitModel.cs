using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.JDVOP.DTO.Response.Msg
{
    /// <summary>
    /// 订单拆分消息Model
    /// </summary>
    public class OrderSplitModel
    {
        /// <summary>
        /// 父订单id
        /// </summary>
        public long POrder { get; set; }
    }
}
