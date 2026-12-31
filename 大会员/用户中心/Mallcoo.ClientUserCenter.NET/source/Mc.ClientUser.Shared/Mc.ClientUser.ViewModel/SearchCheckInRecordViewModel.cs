using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.ViewModel
{
    public class SearchCheckInRecordViewModel
    {
        public long MallID { get; set; }

        public string NickName { get; set; }

        public string Mobile { get; set; }

        public string CardNo { get; set; }

        public string CheckinTimeStart { get; set; }  

        public string CheckinTimeEnd { get; set; }

        public string GetStatus { get; set; }

        public string GiveStatus { get; set; }
    }
}
