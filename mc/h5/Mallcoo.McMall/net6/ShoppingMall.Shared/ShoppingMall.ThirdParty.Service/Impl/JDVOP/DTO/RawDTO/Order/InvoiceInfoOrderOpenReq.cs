using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.JDVOP.DTO.RawDTO
{
    public class InvoiceInfoOrderOpenReq
    {
        public string invoiceCompanyName { get; set; }


        public int invoiceType { get; set; }


        public int invoiceSelectedTitle { get; set; }


        public int invoiceContentType { get; set; }


        public string invoiceName { get; set; }


        public string invoicePhone { get; set; }


        public long invoiceProvinceId { get; set; }


        public long invoiceCityId { get; set; }


        public long invoiceCountyId { get; set; }


        public long invoiceTownId { get; set; }


        public string invoiceAddress { get; set; }


        public string invoiceRegCompanyName { get; set; }


        public string invoiceRegCode { get; set; }


        public string invoiceRegAddress { get; set; }


        public string invoiceRegPhone { get; set; }


        public string invoiceRegBank { get; set; }


        public string invoiceRegBankAccount { get; set; }


        public int invoicePutType { get; set; }
    }
}
