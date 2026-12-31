using Mc.ClientUser.Enum;
using Mc.Mall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.ViewModel
{
    /// <summary>
    /// mallId, cardno, mobile, applytimestart, applytimeend, tradetimestart, tradetimeend, approvedtimestart, approvedtimeend, status
    /// </summary>
    public class SearchPosTicketBonusViewModel
    {
        public long MallID { get; set; }
        public string CardNo { get; set; }
        public string Mobile { get; set; }
        public DateTime? ApplyTimeStart { get; set; }
        public DateTime? ApplyTimeEnd { get; set; }
        public DateTime? TradeTimeStart { get; set; }
        public DateTime? TradeTimeEnd { get; set; }
        public DateTime? ApprovedTimeStart { get; set; }
        public DateTime? ApprovedTimeEnd { get; set; }
        public PosTicketBonusStatus? Status { get; set; }
        public int? VerifyErrCode { get; set; }
        public string Approver { get; set; }
        public bool? IsAssignOrIntervene { get; set; }
        public bool? IsInvoiceAutomaticPass { get; set; }
        public ReceiptActionStatus? ReceiptActionStatus { get; set; }
        public ReceiptSampleReVerifyStatus? ReceiptSampleReVerifyStatus { get; set; }
        public long Count { get; set; }
    }
}
