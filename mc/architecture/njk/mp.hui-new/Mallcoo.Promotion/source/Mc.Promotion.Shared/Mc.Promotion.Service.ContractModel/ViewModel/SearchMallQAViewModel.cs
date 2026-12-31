using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.Service.ContractModel.ViewModel
{
    public class SearchMallQAViewModel
    {
        public long MallID { get; set; }
        public string ApplyTimeStart { get; set; }
        public string ApplyTimeEnd { get; set; }
        public string UserKeyWord { get; set; }
        public string IsReply { get; set; }
        public int Status { get; set; }
    }
}
