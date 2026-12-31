using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.ViewModel
{
   public  class MallCardViewModel
    {
        public string CardNo { get; set; }
        public string RefID { get; set; }
        public string CardTitle { get; set; }
        public double Bonus { get; set; }
        public DateTime CreateTime { get; set; }
        public long? HjProjectId { get; set; }
        public string HjProjectName { get; set; }
        public DateTime? HjProjectTime { get; set; }
    }
}
