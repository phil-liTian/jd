using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel
{
    /// <summary>
    /// 订单确认的发票DTO
    /// </summary>
    [DataContract]
    public class InvoiceForOrderConfirmResponse
    {
        [DataMember(Name = "icl")]
        public List<InvoiceContentSModel> InvoiceContentList { get; set; }

        [DataMember(Name = "itl")]
        public List<InvoiceTitleSModel> InvoiceTitleList { get; set; }
    }

    /// <summary>
    /// 发票内容
    /// </summary>
    [DataContract]
    public class InvoiceContentSModel {
        [DataMember(Name = "val")]
        public int Key { get; set; }
        [DataMember(Name = "txt")]
        public string Value { get; set; }
    }

    /// <summary>
    /// 发票抬头
    /// </summary>
    [DataContract]
    public class InvoiceTitleSModel {
        [DataMember(Name = "val")]
        public int Key { get; set; }
        [DataMember(Name = "txt")]
        public string Value { get; set; }
    }
}
