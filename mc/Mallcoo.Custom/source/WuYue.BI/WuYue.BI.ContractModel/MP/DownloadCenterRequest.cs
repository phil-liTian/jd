using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WuYue.BI.Enum;

namespace WuYue.BI.ContractModel.MP
{
    public class DownloadCenterRequest: PageRequestModel
    {
        public string Title { get; set; }
        public ExportStatus? Status { get; set; }
        public DateTime? StartTime { get; set; }
        public DateTime? EndTime { get; set; }
    }
}
