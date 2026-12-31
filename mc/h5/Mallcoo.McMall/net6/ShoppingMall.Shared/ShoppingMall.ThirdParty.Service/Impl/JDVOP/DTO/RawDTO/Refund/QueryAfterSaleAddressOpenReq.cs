using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.JDVOP.DTO.RawDTO
{
    public class QueryAfterSaleAddressOpenReq
    {
        /// <summary>
        /// 申请批次号，同一子订单下不可重复（长度最大20）
        /// </summary>
        public string thirdApplyId { get; set; }

        /// <summary>
        /// 京东子订单号
        /// </summary>
        public long orderId { get; set; }

        /// <summary>
        /// 用户pin
        /// </summary>
        public string customerPin { get; set; }

    }
}
