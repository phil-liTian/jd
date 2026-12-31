using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.JDVOP.DTO.RawDTO
{
    public class WareDetailInfoOpenReq
    {
        /// <summary>
        /// 商品编号
        /// </summary>
        public long wareId { get; set; }

        /// <summary>
        /// 主商品编号
        /// </summary>

        public long mainWareId { get; set; }

        /// <summary>
        /// 商品名称
        /// </summary>
        public string wareName { get; set; }

        /// <summary>
        /// 商品申请数量
        /// </summary>
        public int wareNum { get; set; }

        /// <summary>
        /// 附件描述
        /// </summary>
        public string wareDescribe { get; set; }

        /// <summary>
        /// 支付金额，即“商品单价*数量”
        /// </summary>
        public decimal payPrice { get; set; }

        /// <summary>
        /// 商品类型。10主商品，20赠品
        /// </summary>

        public int wareType { get; set; }


    }
}
