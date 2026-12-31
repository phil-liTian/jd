
using System.Collections.Generic;

namespace ShoppingMall.ThirdParty.Service.Impl.JDVOP.DTO.RawDTO
{
    public class UpdateAfterSaleWayBillOpenReq
    {
        /// <summary>
        /// 第三方申请单号
        /// </summary>
        public string thirdApplyId { get; set; }

        /// <summary>
        /// 运单信息集合
        /// </summary>
        public List<WaybillInfoVoOpenReq> waybillInfoVoOpenReqList { get; set; }

        /// <summary>
        /// 订单号，京东子单号
        /// </summary>
        public long orderId { get; set; }

        /// <summary>
        /// 用户pin
        /// </summary>
        public string customerPin { get; set; }
    }
}
