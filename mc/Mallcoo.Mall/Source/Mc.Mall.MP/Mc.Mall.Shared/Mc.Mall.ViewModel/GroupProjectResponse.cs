using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ViewModel
{
    public class GroupProjectResponse
    {
        public long ID { get; set; }

        public string Name { get; set; }
        public long PrivateCRMMallID { get; set; }
        public string MainID { get; set; }
        public string MemberPoolName { get; set; }
        public string BonusPoolName { get; set; }
    }
    public class GroupProjectEditResponse
    {
        public long ID { get; set; }
        public string Name { get; set; }
        public long PrivateCRMMallID { get; set; }
        public string MainID { get; set; }
        public long MemberBonusPoolID { get; set; }
        public long MemberPoolID { get; set; }
        public long BonusPoolID { get; set; }
    }
}
