using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ViewModel
{
    public class GroupProjectRequest
    {
        public long GroupID { get; set; }
        public long ProjectID { get; set; }
        public long PrivateCRMMallID { get; set; }
        public string MainID { get; set; }
        public string Name { get; set; }
        public long MemberBonusPoolID { get; set; }
        public long MemberPoolID { get; set; }
        public long BonusPoolID { get; set; }
    }
}
