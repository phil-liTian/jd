using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.JDVOP.DTO.RawDTO
{
    public class ApplyInfoItemOpenReq
    {
        /// <summary>
        /// 客户期望售后类型。10退货，20换货，30维修
        /// </summary>
        public int customerExpect { get; set; }

        /// <summary>
        /// 商品描述信息
        /// </summary>
        public WareDescInfoOpenReq wareDescInfoOpenReq { get; set; }

        /// <summary>
        /// 商品明细
        /// </summary>
        public WareDetailInfoOpenReq wareDetailInfoOpenReq { get; set; }

    }
}
