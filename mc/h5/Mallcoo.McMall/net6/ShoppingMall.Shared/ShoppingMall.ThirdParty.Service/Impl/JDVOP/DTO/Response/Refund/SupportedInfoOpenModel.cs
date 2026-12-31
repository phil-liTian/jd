using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.JDVOP.DTO.Response
{
    /// <summary>
    /// 批量查询订单下商品售后权益返回Model
    /// </summary>
    public class SupportedInfoOpenModel
    {
        /// <summary>
        /// 支持的返回京东方式，4上门取件， 7客户送货， 40客户发货
        /// </summary>
        public List<int> pickupWareType { get; set; }

        /// <summary>
        /// 支持的服务类型，10退货，20换货，30维修
        /// </summary>
        public List<int> customerExpect { get; set; }

        /// <summary>
        /// 商品可售后数量
        /// </summary>
        public int wareNum { get; set; }

        /// <summary>
        /// 商品编码
        /// </summary>
        public long wareId { get; set; }
    }
}
