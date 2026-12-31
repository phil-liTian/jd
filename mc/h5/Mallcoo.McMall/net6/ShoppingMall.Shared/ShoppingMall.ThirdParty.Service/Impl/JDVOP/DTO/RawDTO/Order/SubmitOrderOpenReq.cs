using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.JDVOP.DTO.RawDTO
{
    public class SubmitOrderOpenReq
    {
        /// <summary>
        /// 自定义客户名称
        /// </summary>
        public string customerName;

        /// <summary>
        /// 订单备注（少于100字）
        /// </summary>
        public string remark;

        /// <summary>
        /// 是否预占库存，0是预占库存（需要调用确认订单接口），1是不预占库存，直接进入生产
        /// </summary>
        public int submitStateType;

        /// <summary>
        /// 第三方订单号，必须在100字符以内
        /// </summary>
        public string thirdOrderId;

        public List<SkuInfoOrderOpenReq> skuInfoList;

        public PaymentInfoOrderOpenReq paymentInfo;

        public ConsigneeInfoOrderOpenReq consigneeInfo;

        public InvoiceInfoOrderOpenReq invoiceInfo;

        public string cpin;

    }
}
