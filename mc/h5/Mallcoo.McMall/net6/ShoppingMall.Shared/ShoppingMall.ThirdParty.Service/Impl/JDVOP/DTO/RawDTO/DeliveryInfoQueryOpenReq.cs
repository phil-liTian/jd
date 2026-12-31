using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.JDVOP.DTO.RawDTO
{
    public class DeliveryInfoQueryOpenReq
    {
        /// <summary>
        /// 第三方订单号
        /// </summary>
        public long thirdOrderId { get; set; }

        /// <summary>
        /// 京东订单号
        /// </summary>
        public long jdOrderId { get; set; }
    }
}
