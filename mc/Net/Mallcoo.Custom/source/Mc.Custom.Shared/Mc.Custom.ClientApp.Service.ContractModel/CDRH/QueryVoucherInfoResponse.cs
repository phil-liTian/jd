using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.CDRH
{
    public class QueryVoucherInfoResponse : ResponseModel<List<QueryVoucherInfoItem>>
    {
    }

    public class QueryVoucherInfo
    {
        public int errorCode { get; set; }
        public string message { get; set; }
        public List<QueryVoucherInfoItem> infos { get; set; }
    }

    public class QueryVoucherInfoItem
    {
        public string voucherCode { get; set; }
        public string voucherType { get; set; }
        public string startDate { get; set; }
        public string endDate { get; set; }
        public string voucherStatus { get; set; }
        public string balance { get; set; }
        public string initAmount { get; set; }
        public string sendVoucherName { get; set; }
        public DateTime sendVoucherDate { get; set; }
    }
}
