using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.EBService.MpExportTacticCenter.ViewModel
{
    public class SearchUserViewModel
    {
        public long MallID { get; set; }

        public string NickName { get; set; }

        public string Mobile { get; set; }

        public DateTime? ApplyTimeStart { get; set; }

        public DateTime? ApplyTimeEnd { get; set; }

        public Mall.Enum.Status? Status { get; set; }

        public long? SourceMallID { get; set; }
    }
}
