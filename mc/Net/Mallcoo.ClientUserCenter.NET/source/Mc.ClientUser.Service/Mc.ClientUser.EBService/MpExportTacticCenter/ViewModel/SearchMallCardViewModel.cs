using Mc.Mall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.EBService.MpExportTacticCenter.ViewModel
{
    public class SearchMallCardViewModel
    {
        public long? UserID { get; set; }
        public long MallID { get; set; }
        public string CardNo { get; set; }
        public string Mobile { get; set; }
        public int? CardTypeID { get; set; }
        public DateTime? ApplyTimeStart { get; set; }
        public DateTime? ApplyTimeEnd { get; set; }
        public double? BonusStart { get; set; }
        public double? BonusEnd { get; set; }
        public DateTime? CreateTimeStart { get; set; }
        public DateTime? CreateTimeEnd { get; set; }
        public Status? Status { get; set; }
        public bool? IsBindUser { get; set; }
        public DataSource? DataSource { get; set; }
        public string RefID { get; set; }
        public long? SourceMallID { get; set; }
        public DateTime? ActiveTimeStart { get; set; }
        public DateTime? ActiveTimeEnd { get; set; }
    }
}
