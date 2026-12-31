using Jd.Api.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.JDVOP.DTO.Response
{
    public class QueryOrderOpenModel
    {
        public int orderType { get; set; }
        //public int orderCreateTime { get; set; }
        public DeliveryInfoOrderOpenResp orderDeliveryInfo { get; set; }
        public InvoiceInfoOrderOpenResp orderInvoiceInfo { get; set; }
        public List<SkuInfoOrderOpenResp> skuInfoList { get; set; }
        public int parentType { get; set; }
        public StateOrderOpenResp orderState { get; set; }
        public string thirdOrderId { get; set; }
        //public DateTime orderFinishTime { get; set; }
        public long jdOrderId { get; set; }
        public PaymentInfoOrderOpenResp orderPaymentInfo { get; set; }
        public PriceOrderOpenResp orderPrice { get; set; }
        public long parentJdOrderId { get; set; }
        public List<string> childJdOrderIdList { get; set; }
    }
}

