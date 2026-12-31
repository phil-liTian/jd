using Mc.ClientUser.Enum;
using Mc.Mall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.EBService.MpExportTacticCenter.ViewModel
{
    public class SearchBonusHistoryUserViewModel
    {
        public long? MallID { get; set; }
        public string Mobile { get; set; }
        public string CardNo { get; set; }
        public DateTime? BonusTimeStart { get; set; }
        public DateTime? BonusTimeEnd { get; set; }
        public Status? Status { get; set; }
        public int? BonusType { get; set; }
        public BonusVerifyStatus? BonusVerifyStatus { get; set; }
        public int? BonusAsyncStatus { get; set; }
        public DateTime? CreateTimeStart { get; set; }
        public DateTime? CreateTimeEnd { get; set; }
        public DataStatus? DataStatus { get; set; }
    }
}
