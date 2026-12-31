using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.JDVOP.DTO.RawDTO
{
    public class ApplyAfterSaleOpenReq
    {
        /// <summary>
        /// 申请批次号，同一子订单下不可重复（长度最大20）
        /// </summary>
        public string thirdApplyId { get; set; }

        /// <summary>
        /// 是否有发票
        /// </summary>
        public bool isHasInvoice { get; set; }

        /// <summary>
        /// 参数描述
        /// </summary>
        public List<ApplyInfoItemOpenReq> applyInfoItemOpenReqList { get; set; }

        /// <summary>
        /// 京东子订单号
        /// </summary>
        public long orderId { get; set; }

        /// <summary>
        /// 	用户信息
        /// </summary>
        public CustomerInfoOpenReq customerInfoVo { get; set; }

        /// <summary>
        /// 取件信息
        /// </summary>
        public PickupWareInfoOpenReq pickupWareInfoOpenReq { get; set; }

        /// <summary>
        /// 返件信息
        /// </summary>
        public ReturnWareInfoOpenReq returnWareInfoOpenReq { get; set; }

    }
}
