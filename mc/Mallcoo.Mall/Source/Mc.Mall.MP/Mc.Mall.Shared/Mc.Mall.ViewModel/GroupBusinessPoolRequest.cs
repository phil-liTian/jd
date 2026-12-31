using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.ClientUser.Enum;

namespace Mc.Mall.ViewModel
{
   public class GroupBusinessPoolRequest
    {
        public long BusinessPoolID { get; set; }
        public long GroupID { get; set; }
        public string Name { get; set; }
        public BusinessType BusinessType { get; set; }
        public long PrivateCRMBusinessPoolID { get; set; }
        public List<long> IDList { get; set; }
    }
}
