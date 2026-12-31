
using Mc.Mall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.EBService.MpExportTacticCenter.ViewModel
{
    public class SearchCsTicketBonusViewModel
    {
        public long MallID { get; set; }
        public string CardNo { get; set; }
        public string Mobile { get; set; }
        public DateTime? ApplyTimeStart { get; set; }
        public DateTime? ApplyTimeEnd { get; set; }
        public PosTicketBonusStatus? Status { get; set; }
        public int? VerifyErrCode { get; set; }
        public bool? IsAIReceiptDiscern { get; set; }
        public int IsOpenCsTicketBonusReceiptDiscern { get; set; }
        public Enum.PayType? PayType { get; set; }
        public List<Enum.PayType> ConsumePayList { get; set; }
        public long Count { get; set; }
    }
}
